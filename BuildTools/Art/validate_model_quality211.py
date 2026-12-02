#!/usr/bin/env python3
"""PR211 source and optional generated-asset quality audit.

A source check can verify code integration but cannot independently certify
render quality or device performance. In export mode it additionally validates
actual C# exporter measurements for all four existing bonded models.
"""
import argparse
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
def read(relative):
    return (ROOT/relative).read_text(encoding="utf-8")
def require(ok,why):
    if not ok:
        raise AssertionError(why)

sculpt=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondSculptFinish.cs")
exporter=read("BuildTools/Art/PlayableBondMeshExport/Program.cs")
review=read("BuildTools/Art/review_playable_bond_models.py")
bondtests=read("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")
enemytests=read("Tests/Ninefold.Core.Tests/FirstEncounterSculptsTests.cs")
battle=read("Assets/Ninefold/Runtime/Presentation/PlayableBondBattleArt.cs")
require("float flank=MathF.Cos(p.X*3.35f)" in sculpt,
        "Great Strider broad trunk pressure-plane detail not connected")
require("float tether=MathF.Cos(p.Y*5.1f" in sculpt,
        "Great Strider source limb load not present")
require("float inner=MathF.Cos(p.Y*6.5f" in sculpt,
        "Living Veil central existing tissue relief not present")
require("if(Starts(part,\"Olyra_Core\"))" in sculpt and
        "if(Starts(part,\"Ilyth_Limb_\"))" in sculpt,
        "Creature-specific named source protections missing")
require("SculptFinish.RefinePosition" in battle and
        "SculptFinish.RefineNormal" in battle,
        "Refined source geometry not used by live skinned battle renderer")
require("QualityAudit(R.Bond kind,S.Model model)" in exporter,
        "Actual source part measurement missing from shared mesh exporter")
require("worldfive-source-quality-audit211.json" in exporter,
        "Per-part quantitative audit output not emitted")
require("World-Five-Source-Quality-211.png" in review,
        "Four-model tactical pose review sheet not generated")
require('("rest",155,"REAR 155°")' in review and
        '("impact",155,"IMPACT 155°")' in review,
        "Rear silhouette and impact states not reviewed")
require("PlayableQuality211" in bondtests and
        "NativeQualityAudit211" in enemytests,
        "Playable and eight-native mesh quality regressions not tested")

parser=argparse.ArgumentParser()
parser.add_argument("--exports",type=Path,
    help="Directory of actual C# PlayableBondMeshExport outputs")
args=parser.parse_args()
if args.exports is not None:
    data=json.loads((args.exports/"worldfive-source-quality-audit211.json").read_text())
    expected={"GreatStrider":4,"LivingVeil":0,"Riftwalker":0,"Burdenbeast":8}
    require(len(data)==4,"All four native source-backed bonded models required")
    for result in data:
        name=result["model"]
        require(name in expected and result["limbs"]==expected[name],
                "Canon limb count mismatch: "+name)
        require(result["realSourceVertices"]>1000 and
                result["sourceTriangles"]>50000 and
                result["modifiedVertices"]>30 and
                result["modifiedNormals"]>30,
                "Unacceptably sparse true source / failed refinement: "+name)
        require(0<result["maximumDisplacement"]<=.060001,
                "Refined vertex left protected source envelope: "+name)
        parts=result["parts"]
        require(sum(p["sourceVertices"] for p in parts)==result["realSourceVertices"],
                "Per-part audit did not cover entire source mesh: "+name)
        for part in parts:
            if part["name"].startswith(("Avarin_","VeilHarness_","Olyra_Lobe_")):
                require(part["modified"]==0,
                        "Protected source part was displaced: "+part["name"])
        print("SOURCE",name,"vertices",result["realSourceVertices"],
              "changed",result["modifiedVertices"],
              "triangles",result["sourceTriangles"])
print("PASS PR211 source-bond refinement, whole-roster geometry checks and review integration")
print("NOTE Unity imports, approved visual fidelity and iPhone frame pacing require manual verification")
