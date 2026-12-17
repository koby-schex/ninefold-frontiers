"""Reimport the finished asset, sample frames, and check actual weighted hold points."""
import json,sys
from pathlib import Path
from mathutils import Vector
import bpy

root=Path(sys.argv[sys.argv.index("--")+1])
metrics=json.loads((Path(__file__).with_name("RiftForager_LifeMetrics.json")).read_text())
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(root/"RiftForager_AliveInteraction.fbx"),use_anim=True)
arm,=[o for o in bpy.context.scene.objects if o.type=="ARMATURE"]
mesh,=[o for o in bpy.context.scene.objects if o.type=="MESH"]
mesh.data.calc_loop_triangles()
assert len(arm.data.bones)==17 and len(mesh.data.loop_triangles)==35984
assert len(mesh.data.materials)==1 and len(mesh.data.uv_layers)==1
assert all(abs(sum(g.weight for g in v.groups)-1)<1e-4 for v in mesh.data.vertices)
expected=('Idle','Moving','Attack','Hit','Heal','Defeat','WalkStart','WalkStop','TurnLeft60','TurnRight60','InspectRouteReader')
actions={}
for cue in expected:
    a,=[x for x in bpy.data.actions if x.name==cue or x.name.endswith(("|"+cue,"::"+cue))]
    actions[cue]=a
ad=arm.animation_data_create()
for tr in ad.nla_tracks:tr.mute=True
sc=bpy.context.scene
def bindpoint(name,p):
    bind=arm.matrix_world@arm.data.bones[name].matrix_local
    local=bind.inverted()@Vector(p)
    # Ensure chosen bind point is still on the exported mesh and had the asserted dominant weights.
    index=mesh.vertex_groups[name].index
    candidates=[mesh.matrix_world@v.co for v in mesh.data.vertices if any(x.group==index and x.weight>.97 for x in v.groups)]
    error=min((x-Vector(p)).length for x in candidates)
    assert error<.0007,(name,error)
    return local
world=metrics['rest_surface_world_m']
refs={"handL":bindpoint("handL",world["palm"]),"forearmR":bindpoint("forearmR",world["reader_panel"])}
ad.action=actions['InspectRouteReader'];first=round(ad.action.frame_range[0])
dist=[]
for frame in metrics['frames_of_contact']:
    sc.frame_set(first+frame-1)
    actual=[arm.matrix_world@arm.pose.bones[k].matrix@p for k,p in refs.items()]
    dist.append((actual[0]-actual[1]).length)
assert max(dist)<.011,dist
for cue in ('Idle','InspectRouteReader'):
    ad.action=actions[cue]
    start,end=map(round,ad.action.frame_range)
    sc.frame_set(start)
    zero={n:arm.matrix_world@arm.pose.bones[n].head for n in ('footL','footR')}
    head0=arm.matrix_world@arm.pose.bones['head'].matrix
    foot=0; head=0
    for f in range(start,end+1):
        sc.frame_set(f)
        foot=max(foot,*( ((arm.matrix_world@arm.pose.bones[k].head)-v).length for k,v in zero.items()))
        turn=(arm.matrix_world@arm.pose.bones['head'].matrix)-head0
        head=max(head,max(abs(x) for row in turn for x in row))
    assert foot<.003 and head>.013,(cue,foot,head)
    print(cue,'max planted ankle drift (m)',foot,'head motion ratio',head)
print("FBX reimport:",len(expected),"clips; physical proxy hold",len(dist),"frames; max separation (m)",max(dist))
