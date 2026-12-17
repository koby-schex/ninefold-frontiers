"""Exchange checks and matched projected silhouettes. No Unity or phone certification."""
from pathlib import Path
from mathutils import Vector
import bpy, json, math, numpy as np, sys

root=Path(sys.argv[sys.argv.index("--")+1])
samples={ "PartedStriker":("BraceTurn",30264,"handR",.28),
          "CampWitness":("Attentive",32416,"head",.40),
          "AfterechoSeer":("StrainLoop",32242,"handR",.22) }
angles=(-55,-27,0,27,55)
size=160
def imported(path):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(path),use_anim=True)
    skin,=[o for o in bpy.context.scene.objects if o.type=='MESH']
    arm,=[o for o in bpy.context.scene.objects if o.type=='ARMATURE']
    assert not any(o.type in ('CAMERA','LIGHT') for o in bpy.context.scene.objects)
    return skin,arm

def action_for(arm,name):
    ad=arm.animation_data_create()
    for tr in ad.nla_tracks:tr.mute=True
    act,=[a for a in bpy.data.actions if a.name==name or a.name.endswith(("|"+name,"::"+name))]
    ad.action=act
    return list(map(round,act.frame_range))

def silhouette(o):
    a=o.evaluated_get(bpy.context.evaluated_depsgraph_get());m=a.to_mesh()
    m.calc_loop_triangles()
    geo=np.empty((len(m.vertices),3),dtype=np.float32)
    m.vertices.foreach_get('co',geo.ravel())
    mat=np.asarray(o.matrix_world);geo=geo@mat[:3,:3].T+mat[:3,3]
    low,high=geo.min(axis=0),geo.max(axis=0)
    geo=(geo-(high+low)*.5)/(high[2]-low[2])
    idx=np.empty((len(m.loop_triangles),3),dtype=np.int32);m.loop_triangles.foreach_get('vertices',idx.ravel())
    a.to_mesh_clear()
    masks={}
    pitch=math.radians(58)
    for yaw in angles:
        theta=math.radians(yaw)
        right=np.array((math.cos(theta),math.sin(theta),0))
        up=np.array((-math.sin(theta)*math.sin(pitch),math.cos(theta)*math.sin(pitch),math.cos(pitch)))
        screen=(geo @ np.stack((right,up)).T)*108+size*.5
        screen[:,1]=size-screen[:,1]
        mask=np.zeros((size,size),dtype=bool)
        for A,B,C in screen[idx]:
            lx,hx=max(0,math.floor(min(A[0],B[0],C[0]))),min(size,math.ceil(max(A[0],B[0],C[0])))
            ly,hy=max(0,math.floor(min(A[1],B[1],C[1]))),min(size,math.ceil(max(A[1],B[1],C[1])))
            if hx<=lx or hy<=ly or mask[ly:hy,lx:hx].all():continue
            x,y=np.meshgrid(np.arange(lx,hx)+.5,np.arange(ly,hy)+.5)
            def edge(u,v):return (x-u[0])*(v[1]-u[1])-(y-u[1])*(v[0]-u[0])
            e0,e1,e2=edge(A,B),edge(B,C),edge(C,A)
            mask[ly:hy,lx:hx]|=((e0>=0)&(e1>=0)&(e2>=0))|((e0<=0)&(e1<=0)&(e2<=0))
        masks[yaw]=mask
    assert all(mask.sum()>400 for mask in masks.values())
    return masks

def qa(skin,arm,kind,cue,tri,mot,goal):
    sk=skin.data;sk.calc_loop_triangles()
    assert len(sk.loop_triangles)==tri and len(sk.materials)==1 and len(sk.uv_layers)==1
    assert len(arm.data.bones)==17
    assert all(abs(sum(vg.weight for vg in v.groups)-1)<1e-4 for v in sk.vertices)
    assert all(math.isfinite(q) for v in sk.vertices for q in v.co)
    assert len(bpy.data.actions)==1
    start,end=action_for(arm,cue)
    sc=bpy.context.scene
    sc.frame_set(start)
    def world(name):return arm.matrix_world @ arm.pose.bones[name].head
    foot_ref={s:world('foot'+s).copy() for s in 'LR'}
    start_dist=world(mot).copy()
    ref=arm.pose.bones['head'].matrix.to_quaternion().copy()
    drift=rot=path=0
    for f in range(start,end+1):
        sc.frame_set(f)
        drift=max(drift,*[(world('foot'+s)-foot_ref[s]).length for s in 'LR'])
        path=max(path,(world(mot)-start_dist).length)
        rot=max(rot,ref.rotation_difference(arm.pose.bones['head'].matrix.to_quaternion()).angle)
    assert end>start and drift<.001, (kind,drift)
    if mot=='head':assert rot>goal,(kind,rot)
    else:assert path>goal,(kind,path)
    if kind!='PartedStriker':
        assert (world(mot)-start_dist).length<.002, (kind,'observant loop failed seam')
    sc.frame_set(start)
    return {"triangles":tri,"staged_clip":cue,"foot_drift_m":drift,
         "selected_joint_travel_m":path,"head_rotation_deg":math.degrees(rot)}

old_masks={};new_masks={};results={}
for kind,(cue,tri,mot,goal) in samples.items():
    skin,arm=imported(root/(kind+'.fbx'))
    start,_=action_for(arm,'Idle')
    bpy.context.scene.frame_set(start)
    old_masks[kind]=silhouette(skin)
    skin,arm=imported(root/(kind+'V3.fbx'))
    results[kind]=qa(skin,arm,kind,cue,tri,mot,goal)
    new_masks[kind]=silhouette(skin)
pairs={}
for a,b in [('PartedStriker','CampWitness'),('CampWitness','AfterechoSeer'),('PartedStriker','AfterechoSeer')]:
    def calc(v):
        t=[float((v[a][y]&v[b][y]).sum()/(v[a][y]|v[b][y]).sum()) for y in angles]
        return dict(mean=float(np.mean(t)), values=[round(x,5) for x in t])
    pairs[f"{a}_vs_{b}"]=dict(old=calc(old_masks),new=calc(new_masks))
report={"angles_deg":angles,"pitch_deg":58,"mask_size":size,"clip_qc":results,"silhouette_iou":pairs,
        "limitations":"Rasterized review silhouettes at matched height; not phone recognition, collision certification, or device benchmarking."}
print("STANCE_QA_JSON",json.dumps(report))
