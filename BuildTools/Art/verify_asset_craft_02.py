"""Compare exported legacy and grounded FBX motion; does not run Unity."""
import bpy,json,math,sys
from pathlib import Path
from mathutils import Vector

root=Path(sys.argv[sys.argv.index("--")+1])
paths=[root/"RiftForager.fbx",root/"RiftForager_GroundedWalk.fbx"]
summary={}
def length(v):return v.length
def setup(path):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(path),use_anim=True)
    mesh,=[o for o in bpy.context.scene.objects if o.type=="MESH"]
    arm,=[o for o in bpy.context.scene.objects if o.type=="ARMATURE"]
    mesh.data.calc_loop_triangles()
    assert len(mesh.data.loop_triangles)==35984
    assert len(arm.data.bones)==17
    assert len(mesh.data.uv_layers)==1 and len(mesh.data.materials)==1
    assert all(abs(sum(g.weight for g in v.groups)-1)<1e-4 for v in mesh.data.vertices)
    assert all(math.isfinite(x) for v in mesh.data.vertices for x in v.co)
    ad=arm.animation_data_create()
    for track in ad.nla_tracks:track.mute=True
    actions={}
    for cue in ("Idle","Moving","Attack","Hit","Heal","Defeat"):
        a,=[x for x in bpy.data.actions if x.name==cue or x.name.endswith(("|"+cue,"::"+cue))]
        actions[cue]=a
    return mesh,arm,ad,actions

for p in paths:
    mesh,arm,ad,actions=setup(p)
    scene=bpy.context.scene
    groups={g.index:g.name for g in mesh.vertex_groups}
    refs={}
    for side in "LR":
        feet=[mesh.matrix_world@v.co for v in mesh.data.vertices if
              any(groups.get(g.group)=="foot"+side and g.weight>.8 for g in v.groups)]
        low=min(v.z for v in feet)
        pads=[v for v in feet if v.z<low+.065]
        b=arm.data.bones['foot'+side]
        rest=arm.matrix_world@b.matrix_local
        pivot=Vector((rest.translation.x,(min(v.y for v in pads)+max(v.y for v in pads))*.5,low))
        refs[side]=rest.inverted()@pivot
    ad.action=actions['Moving']
    first,last=ad.action.frame_range
    results={"frame_span":list(ad.action.frame_range),"flat_support_drift_m":{}}
    for side,pivot in refs.items():
        points=[]
        for i in range(10):
            phase=.15+i*.03
            t=(phase-(.5 if side=='R' else 0))%1
            frame=first+(last-first)*t
            scene.frame_set(int(frame),subframe=frame-int(frame))
            world=arm.matrix_world@arm.pose.bones['foot'+side].matrix@pivot
            world.y-=t*.92
            points.append(world)
        anchor=points[0]
        results["flat_support_drift_m"][side]=max(length(v-anchor) for v in points)
    ad.action=actions['Attack']
    a,b=map(round,ad.action.frame_range)
    scene.frame_set(a)
    origin={s:arm.matrix_world@arm.pose.bones['foot'+s].matrix@q for s,q in refs.items()}
    drift=0
    for frame in range(a,b+1):
        scene.frame_set(frame)
        drift=max(drift,*(length(arm.matrix_world@arm.pose.bones['foot'+s].matrix@q-origin[s]) for s,q in refs.items()))
    results['attack_pad_drift_m']=drift
    summary[p.name]=results
grounded=summary[paths[-1].name]
assert max(grounded['flat_support_drift_m'].values())<.012,summary
assert grounded['attack_pad_drift_m']<.003,summary
def stage(path):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(path),use_anim=True)
    mesh,=[x for x in bpy.context.scene.objects if x.type=="MESH"]
    mesh.data.calc_loop_triangles()
    assert len(mesh.data.uv_layers)==1 and len(mesh.data.materials)==1
    world=[mesh.matrix_world@v.co for v in mesh.data.vertices]
    shape=[k(q[i] for q in world) for i in range(3) for k in (min,max)]
    return shape,len(mesh.data.loop_triangles)

for name,expected in [("MF_LowSlabCover",14706),("MF_TallSlabCover",16894)]:
    before,_=stage(root/(name+".fbx"))
    after,count=stage(root/(name+"_Chipped.fbx"))
    assert count==expected,(name,count)
    assert max(abs(a-b) for a,b in zip(before,after))<=.0001,(name,before,after)
    summary[name]={"triangle_count":count,"matching_extents_within_m":.0001}
_,count=stage(root/"AnchorWreckerV3.fbx")
assert count==39704
rig,=[o for o in bpy.context.scene.objects if o.type=="ARMATURE"]
mesh,=[o for o in bpy.context.scene.objects if o.type=="MESH"]
assert len(rig.data.bones)==17
assert all(abs(sum(g.weight for g in v.groups)-1)<1e-4 for v in mesh.data.vertices)
action,=[a for a in bpy.data.actions if "BracePreview" in a.name]
ad=rig.animation_data_create()
for tr in ad.nla_tracks:tr.mute=True
ad.action=action
a,b=map(round,action.frame_range)
bpy.context.scene.frame_set(a)
origin=rig.pose.bones["forearmL"].matrix.copy()
bpy.context.scene.frame_set((a+b)//2)
change=max(abs(x) for row in rig.pose.bones["forearmL"].matrix-origin for x in row)
assert change>.20
summary["AnchorWreckerV3"]={"triangle_count":count,"left_forearm_brace_moves":True}
print(json.dumps(summary,indent=2))
