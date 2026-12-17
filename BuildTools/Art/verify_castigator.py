import bpy,math,json,sys
from pathlib import Path
from mathutils import kdtree
p=Path(sys.argv[sys.argv.index('--')+1])
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(p/'SeamCastigator_Textured-Motion.fbx'),use_anim=True)
o,=[x for x in bpy.context.scene.objects if x.type=='MESH']
a,=[x for x in bpy.context.scene.objects if x.type=='ARMATURE']
m=o.data;m.calc_loop_triangles()
assert len(m.loop_triangles)==37080 and len(m.uv_layers)==1 and len(m.materials)==1 and len(a.data.bones)==18
assert all(abs(sum(g.weight for g in v.groups)-1)<1e-4 for v in m.vertices)
assert all(math.isfinite(q) for v in m.vertices for q in v.co)
assert not any(x.type in ('CAMERA','LIGHT') for x in bpy.context.scene.objects)
ad=a.animation_data_create()
for tr in ad.nla_tracks:tr.mute=True
sc=bpy.context.scene
def points():
 return {b.name:a.matrix_world@b.head for b in a.pose.bones}
def verts():
 z=o.evaluated_get(bpy.context.evaluated_depsgraph_get());me=z.to_mesh()
 vals=[o.matrix_world@v.co for v in me.vertices];z.to_mesh_clear();return vals
fore,spin,body=[o.vertex_groups[n].index for n in ['forearmL','spindleL','chest']]
def fully(v,idx):return any(g.group==idx and g.weight>.999 for g in v.groups)
rest=[o.matrix_world@v.co for v in m.vertices]
guard=[v.index for v in m.vertices if fully(v,fore) and rest[v.index].x<-.45 and rest[v.index].z>1.09 and rest[v.index].y<-.26]
spindle=[v.index for v in m.vertices if fully(v,spin)]
chest=[v.index for v in m.vertices if fully(v,body) and abs(rest[v.index].x)<.23 and 1.16<rest[v.index].z<1.59 and rest[v.index].y<-.10]
assert len(guard)>500 and len(spindle)>200 and len(chest)>100
r={}
for name in ('Idle','Moving','Attack','Hit','Heal','Defeat'):
 act,=[x for x in bpy.data.actions if x.name==name or x.name.endswith('|'+name) or x.name.endswith('::'+name)]
 ad.action=act
 start,last=map(round,act.frame_range);sc.frame_set(start);first=points();orig=verts()
 first_spindle=[orig[i] for i in spindle[::43]]
 # Parent-relative spindle Euler projection robust across roundtrip axis setup.
 fg=a.pose.bones['forearmL'];cg=a.pose.bones['spindleL']; q0=(fg.matrix.inverted()@cg.matrix).to_quaternion()
 excursion=feet=spinangle=pair_drift=0.; prox=999
 for i in range(start,last+1):
  sc.frame_set(i);now=points();excursion=max(excursion,max((now[n]-first[n]).length for n in first))
  feet=max(feet,*[(now['foot'+s]-first['foot'+s]).length for s in 'LR'])
  spinangle=max(spinangle,(q0.rotation_difference((fg.matrix.inverted()@cg.matrix).to_quaternion())).angle)
  if i==start or i==last or (i-start)%4==0:
   pos=verts()
   for x,y in zip(guard[::29],guard[13::29]):
    pair_drift=max(pair_drift,abs((pos[x]-pos[y]).length-(orig[x]-orig[y]).length))
   if name in ('Attack','Defeat','Heal'):
    k=kdtree.KDTree(len(chest))
    for v in chest:k.insert(pos[v],v)
    k.balance()
    prox=min(prox,min(k.find(pos[j])[2] for j in guard[::8]))
 assert excursion>.014,(name,excursion)
 assert pair_drift<.00004,(name,pair_drift)
 if name!='Moving':assert feet<.001,(name,feet)
 else:assert max((points()[n]-first[n]).length for n in first)<.001
 if name=='Attack':assert spinangle>.95
 r[name]={'peak_joint_travel_m':excursion,'peak_ankle_travel_m':feet,'spindle_relative_deg':math.degrees(spinangle),'rigid_guard_pair_error_m':pair_drift,'sampled_guard_to_center_torso_vertex_proximity_m':prox if prox!=999 else None}
print('CASTIGATOR_REIMPORT',len(m.loop_triangles),len(m.vertices),len(a.data.bones),'bones, 1 mesh/material/UV;',len(guard),'guard',len(spindle),'spindle selected vertices; six clips')
print(json.dumps(r,indent=2))
