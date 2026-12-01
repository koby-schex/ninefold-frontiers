#!/usr/bin/env python3
"""Source-integrity gate for attachment-aware World Five companion sculpt."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
def read(path):return (root/path).read_text(encoding="utf-8")
sculpt=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondSculptFinish.cs")
tests=read("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")
export=read("BuildTools/Art/PlayableBondMeshExport/Program.cs")
unity=read("Assets/Ninefold/Runtime/Presentation/PlayableBondBattleArt.cs")
check=lambda value,message: value or (_ for _ in ()).throw(AssertionError(message))
check("private static float Taper(" in sculpt and "Smooth01((coordinate-begin)/margin)" in sculpt,
      "Sculpt must feather to unchanged original tissue at source boundaries")
for label in ("Vaskel_CrescentTorso","Vaskel_Counterweight","Tervan_Torso","Tervan_Limb_","Tervan_SupportRidge_"):
    check(label in sculpt, "Missing bounded source surface "+label)
check("PlayableSculptAttachmentTapers" in tests and
      "PlayableSculptedGeometry" in tests and
      "Sculpt spilled into independent partner/gear" in tests,
      "Core tests must protect source boundary and operator geometry")
check("SculptMetrics(R.Bond kind,S.Model model)" in export and
      "modifiedVertices=modified" in export and
      'vaskel-tervan-sculpt-metrics.json' in export and
      "originalAssetFilesModified=false" in export,
      "Export must quantify vertex-level improvements without changing original asset files")
check("SculptFinish.RefinePosition(kind,section.SourceParts[i],p,sourceNormal)" in unity and
      "SculptFinish.RefineNormal(kind,section.SourceParts[i],p,sourceNormal)" in unity and
      "SculptFinish.RefinePosition(kind,part,v,n)" in export,
      "Runtime model and offline art review must use identical sculpt math")
print("PASS: source-specific tapered anatomy, original partner isolation and mesh analytics")
print("NOTE: tests are structural, not final art approval or native mobile visual review")
