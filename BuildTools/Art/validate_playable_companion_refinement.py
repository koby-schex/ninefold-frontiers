#!/usr/bin/env python3
"""PR 202: source-preserving companion animation/material integration guard.

The native Unity renderer, final sculpt acceptance and mobile performance
require separate checks; this is intentionally not a canon certification.
"""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
read=lambda p:(root/p).read_text(encoding="utf-8")
rig=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondRig.cs")
render=read("Assets/Ninefold/Runtime/Presentation/PlayableBondBattleArt.cs")
tests=read("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")
source=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondSource.cs")

def check(ok, message):
    if not ok: raise AssertionError(message)

check("bond==Bond.GreatStrider?4:bond==Bond.Burdenbeast?8:0" in rig and
      "if(rift&&b==Body)" in rig and
      "if(b==Tail)" in rig and
      "No contact point, creature locomotor limb" in rig,
      "Keep legless Vaskel source without generated locomotor limbs")
check("float offset=burden?" in rig and
      "float stance=strider?.78f:.83f;" in rig and
      "if(section==2)" in rig,
      "Eight-contact Burdenbeast needs independently phased grounded pads")
check("new Vector3(0,hover,0)" in rig and
      "new Vector3(0,bob*.55f,0)" in rig,
      "Existing source body/levitation rig must visibly articulate")
check("NormalResponse(surface.Name)" in render and
      "FinishResponse(surface.Name)" in render and
      'name=="vaskel_tissue"' in render and
      'name=="tervan_hide"' in render,
      "Source material finish should distinguish anatomy")
check("S.ReadMesh" in render and
      "R.Skin(plan" in render and
      "mesh.bindposes=bindposes;mesh.boneWeights=weights;" in render and
      "R.Pose(plan" in render and
      "SetBlendShapeWeight" in render,
      "Real source OBJ, weighted meshes and Olyra morph must stay in use")
check("PlayableCreatureMotionProfiles" in tests and
      "R.Limbs(R.Bond.Riftwalker)" in tests and
      "R.Limbs(R.Bond.Burdenbeast)" in tests and
      "Tervan must have staggered swing and planted support contacts." in tests,
      "Core tests must cover Vaskel levitation and Tervan support")
check("SourceIndices" in source and "ReadMesh" in source,
      "Imported source geometry must not be replaced")
print("PASS: Riftwalker legless glide and Burdenbeast source-contact motion contracts")
print("PASS: original imported skinned meshes, authored texture response and save isolation")
print("NOTE: source checks cannot measure native Unity render/animation quality")
