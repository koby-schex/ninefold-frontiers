"""Run Blender FBX round-trip checks on the isolated World Five review assets.

blender -b -t 2 --python-exit-code 1 --python BuildTools/Art/verify_visual_refresh_01.py -- Assets/Ninefold/ArtProduction/VisualRefresh01
"""
import math
from pathlib import Path
import sys

import bpy

root = Path(sys.argv[sys.argv.index("--") + 1])
actors = ("RiftForager", "PartedStriker", "SeamCastigator",
          "AnchorWrecker", "AfterechoSeer", "CampWitness")
terrain = {"MF_LowSlabCover": 3774, "MF_TallSlabCover": 4344, "MF_SalvageScreen": 3606,
           "MF_FractureScatter": 6114, "MF_GroundOutwash": 1152}
motions = ("Idle", "Moving", "Attack", "Hit", "Heal", "Defeat")
for name in (*actors, *terrain):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(root / (name + ".fbx")), use_anim=True)
    scene = bpy.context.scene
    obj, = [o for o in scene.objects if o.type == "MESH"]
    mesh = obj.data
    mesh.calc_loop_triangles()
    tri = len(mesh.loop_triangles)
    assert len(mesh.uv_layers) == 1 and len(mesh.materials) == 1, name
    assert all(math.isfinite(x) for v in mesh.vertices for x in v.co), name
    assert not any(o.type in ("LIGHT", "CAMERA") for o in scene.objects), name
    if name in terrain:
        assert tri == terrain[name], (name, tri)
        assert not any(o.type == "ARMATURE" for o in scene.objects), name
    else:
        assert 0 < tri <= 43000, (name, tri)
        arm, = [o for o in scene.objects if o.type == "ARMATURE"]
        assert len(arm.data.bones) == 17, name
        assert any(m.type == "ARMATURE" and m.object == arm for m in obj.modifiers), name
        assert all(abs(sum(g.weight for g in v.groups) - 1) < 1e-4 for v in mesh.vertices), name
        player = arm.animation_data_create()
        for track in player.nla_tracks:
            track.mute = True
        for cue in motions:
            action, = [a for a in bpy.data.actions if a.name == cue or
                       a.name.endswith(("|" + cue, "::" + cue))]
            player.action = action
            first, last = map(round, action.frame_range)
            assert first < last, (name, cue)
            scene.frame_set(first)
            a = {b.name: b.matrix.copy() for b in arm.pose.bones}
            displacement = 0.0
            for t in (round((first + last) / 2), last):
                scene.frame_set(t)
                displacement = max(displacement, *(abs(f) for b in arm.pose.bones
                    for row in (b.matrix - a[b.name]) for f in row))
            assert displacement > 1e-4, (name, cue, displacement)
    print(name, tri, "triangles, one UV set and material slot", "six moving clips" if name in actors else "")
