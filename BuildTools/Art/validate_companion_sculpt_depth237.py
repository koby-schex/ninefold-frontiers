#!/usr/bin/env python3
"""PR237 real source-backed sculpt changes, protected geometry and live export."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
read=lambda name:(root/name).read_text(encoding="utf-8")
sculpt=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondSculptFinish.cs")
runtime=read("Assets/Ninefold/Runtime/Presentation/PlayableBondBattleArt.cs")
export=read("BuildTools/Art/PlayableBondMeshExport/Program.cs")
tests=read("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")
workflow=read(".github/workflows/repository-checks.yml")
def check(condition,message):
    if not condition:raise AssertionError(message)

check("float chestLoad=MathF.Exp(-(" in sculpt and
      ".004f*chestLoad" in sculpt and
      "float crescentLoad=MathF.Exp(-(" in sculpt and
      ".004f*crescentLoad" in sculpt and
      "float shoulderLoad=MathF.Exp(-(" in sculpt and
      ".0035f*shoulderLoad" in sculpt and
      "float shaftLoad=MathF.Exp(-(" in sculpt and
      ".003f*shaftLoad" in sculpt,
      "New sculpt planes must be added directly to existing Ilyth, Vaskel and Tervan source tissue")
check('Starts(part,"Ilyth_Torso")' in sculpt and
      'Starts(part,"Vaskel_CrescentTorso")' in sculpt and
      'Starts(part,"Tervan_Torso")' in sculpt and
      'Starts(part,"Tervan_Limb_")' in sculpt and
      'float taper=along*section;' in sculpt and
      'float mask=Taper(p.Y,.19f,1.36f,.22f);' in sculpt,
      "Sculpt source part names, protected contacts and attachment taper must remain intact")
check('return 0f;' in sculpt and
      'if(magnitude==0f)return sourcePosition;' in sculpt and
      'return sourcePosition+Vector3.Normalize(sourceNormal)*magnitude;' in sculpt and
      'return Vector3.Normalize(normal-tangentGradient);' in sculpt,
      "Protected source parts must remain unchanged and sculpt normals follow actual displacement")
check("SculptFinish.RefinePosition" in runtime and
      "SculptFinish.RefineNormal" in runtime and
      "SculptFinish.RefinePosition" in export and
      "SculptFinish.RefineNormal" in export,
      "Live Unity renderer and exported review mesh must consume the same source sculpt")
check("PlayableSourceLoadPlanes237" in tests and
      "delta<.001f||delta>.060f" in tests and
      'sample.Item1,"Avarin_Torso"' in tests and
      "Equal(0,R.Limbs(R.Bond.Riftwalker));" in tests,
      "Core tests must protect real geometry, amplitude and legless canon")
check("validate_companion_sculpt_depth237.py" in workflow and
      "validate_model_quality211.py" in workflow,
      "Keep every prior model-quality regression in the full suite")
print("PASS PR237 exact-source companion silhouette sculpt, protected rig anatomy and export integration")
print("NOTE Unity 6.3 and physical iPhone character render quality require manual visual QA")
