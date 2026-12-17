# Run: blender -b -t 2 --python-exit-code 1 --python verify.py -- <asset directory>
import bpy
import sys
import math
from pathlib import Path

root = Path(sys.argv[sys.argv.index('--') + 1])
assets = {'RiftForager':35984,'MF_LowSlabCover':3774,'MF_TallSlabCover':4344,
          'MF_SalvageScreen':3606,'MF_FractureScatter':6114}
for name, wanted in assets.items():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(root / (name + '.fbx')), use_anim=True)
    objects = list(bpy.context.scene.objects)
    meshes = [x for x in objects if x.type == 'MESH']
    assert len(meshes)==1, (name, len(meshes))
    mesh = meshes[0].data
    mesh.calc_loop_triangles()
    assert len(mesh.loop_triangles)==wanted, (name,len(mesh.loop_triangles))
    assert len(mesh.uv_layers)==1 and len(mesh.materials)>0
    assert all(math.isfinite(v) for o in meshes for p in o.bound_box for v in p)
    assert not any(o.type in {'LIGHT','CAMERA'} for o in objects)
    if name == 'RiftForager':
        armatures=[x for x in objects if x.type=='ARMATURE']
        assert len(armatures)==1 and len(armatures[0].data.bones)==17
        assert len(mesh.materials)==1
        clips={x.name for x in bpy.data.actions}
        for c in ['Idle','Moving','Attack','Hit','Heal','Defeat']:
            assert any(x==c or x.endswith('|'+c) or x.endswith('::'+c) for x in clips), (c,clips)
        assert all(abs(sum(g.weight for g in v.groups)-1)<1e-4 for v in mesh.vertices)
    print('VERIFIED', name, wanted, 'triangles', len(mesh.materials), 'materials')
