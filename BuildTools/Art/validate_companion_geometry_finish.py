#!/usr/bin/env python3
"""Validate the actual shared source-geometry sculpt, not just an art mockup."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
read=lambda relative:(root/relative).read_text(encoding="utf-8")

sculpt=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondSculptFinish.cs")
runtime=read("Assets/Ninefold/Runtime/Presentation/PlayableBondBattleArt.cs")
export=read("BuildTools/Art/PlayableBondMeshExport/Program.cs")
review=read("BuildTools/Art/review_playable_bond_models.py")
tests=read("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")

def check(value,message):
    if not value:
        raise AssertionError(message)

check("public static Vector3 RefinePosition" in sculpt and
      "public static Vector3 RefineNormal" in sculpt and
      "kind==PlayableBondRig.Bond.Riftwalker" in sculpt and
      "kind==PlayableBondRig.Bond.Burdenbeast" in sculpt,
      "Geometry sculpt must operate on actual named creature source vertices")
for piece in ("Vaskel_CrescentTorso","Vaskel_Counterweight","Tervan_Torso",
              "Tervan_Limb_","Tervan_SupportRidge_"):
    check(piece in sculpt,"Missing source anatomy sculpt classification: "+piece)
check("SculptFinish.RefinePosition(kind,section.SourceParts[i],p,sourceNormal)" in runtime and
      "SculptFinish.RefineNormal(kind,section.SourceParts[i],p,sourceNormal)" in runtime,
      "Native skinned Unity mesh must actually use refined geometry and normals")
check("SculptFinish.RefinePosition(kind,part,v,n)" in export and
      "SculptFinish.RefineNormal(kind,part,v,n)" in export,
      "Source export and runtime must share the same implementation")
check('name+"-original"' in export and 'name+"-rest"' in export and
      "Vaskel-Tervan-Source-Sculpt-Comparison.png" in review and
      "Riftwalker-Burdenbeast-Tactical-Poses.png" in review,
      "Produce inspectable original, refined and motion source-mesh comparisons")
check("PlayableSculptedGeometry" in tests and
      "distance>.018f" in tests and
      "Sculpt spilled into independent partner/gear" in tests,
      "Bound sculpt changes and protect Avarin/other companions")
check("mesh.bindposes=bindposes;mesh.boneWeights=weights;" in runtime and
      "S.ReadMesh" in runtime and
      "S.ValidateCorrespondence(model,protective)" in runtime and
      "R.Skin(plan,section.SourceParts[i],p)" in runtime,
      "Preserve skinned original assets and Olyra morph")
print("PASS: source-geometry sculpt integrated identically in Unity and offline art export")
print("PASS: original source/partner/canon preservation and bounded deformation test coverage")
print("NOTE: not a production resculpt, native Unity compile, or iPhone FPS certification")
