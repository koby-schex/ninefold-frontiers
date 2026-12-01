#!/usr/bin/env python3
"""Protect live large-form Vaskel/Tervan sculpt and review-camera fit."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
read=lambda p:(root/p).read_text(encoding="utf-8")
rig=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondSculptFinish.cs")
runtime=read("Assets/Ninefold/Runtime/Presentation/PlayableBondBattleArt.cs")
exporter=read("BuildTools/Art/PlayableBondMeshExport/Program.cs")
tests=read("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")
def require(value,message):
    if not value:raise AssertionError(message)
for fragment in (
    "float mass=.027f*crest*Smooth01(mask);",
    "float flank=MathF.Cos(p.Z*10.2f-p.X*2.8f);",
    "float support=MathF.Cos(p.X*3.5f)*",
    "float muscle=MathF.Cos(p.Y*4.2f+p.Z*.7f);",
    "Tervan_SupportRidge_", "Vaskel_CrescentTorso",
    "Vaskel_Counterweight", "Tervan_Limb_",
):
    require(fragment in rig,"Missing primary animal anatomy profile "+fragment)
require("asset.Min=N.Min(asset.Min,finished);" in runtime and
        "asset.Max=N.Max(asset.Max,finished);" in runtime,
        "Real skinned model bounds must include larger form")
require("min=Vector3.Min(min,finished);" in exporter and
        "max=Vector3.Max(max,finished);" in exporter,
        "Tactical review framing must use same refined model extents")
require("PlayableCreaturePrimaryVolume" in tests and
        "vaskel<.018f||tervan<.023f" in tests and
        "distance>.060f" in tests,
        "Core needs measurable nontrivial silhouette changes and envelope limit")
require("PlayableSculptAttachmentTapers" in tests and
        "Sculpt spilled into independent partner/gear" in tests,
        "Existing source anatomy/independent Avarin protection required")
print("PASS large-form sculpt integration, bounds, before-after review and isolation gates")
print("NOTE author source files are unchanged; art approval and native Unity/iPhone tests remain separate")
