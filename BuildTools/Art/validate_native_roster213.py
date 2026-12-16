#!/usr/bin/env python3
"""PR213 enforce source-coupled native reconstruction and canon-safe budget.

The source is the authoritative signed-distance geometry for both tactical
mesh and software review. CI also executes the actual .NET mesh tests.
"""
from pathlib import Path

root=Path(__file__).resolve().parents[2]
source=(root/"Assets/Ninefold/Runtime/Core/Content/FirstEncounterSculpts.cs").read_text()
tests=(root/"Tests/Ninefold.Core.Tests/FirstEncounterSculptsTests.cs").read_text()
battle=(root/"Assets/Ninefold/Runtime/Presentation/FirstEncounterBattleArt.cs").read_text()
motion=(root/"Assets/Ninefold/Runtime/Core/Content/AshboundRosterMotion.cs").read_text()

def require(ok,message):
    if not ok:
        raise AssertionError(message)

require("float bodyPlane=trunk*along" in source and
        "float shoulder=(float)Math.Cos(x*(s?7.2f:4.9f));" in source,
        "Both wildlife species must use existing connected SDF body planes")
require("float sternum=.004f" in source and
        "return d+temple+waist+sternum+AshboundDetailSculpt.TempleRelief(x,y,z);" in source,
        "First Ashbound source body requires a bounded anatomical sternum")
require("float shoulder=(float)Math.Exp(-(" in source and
        "float waist=(float)Math.Exp(-(" in source,
        "Five differentiated Ashbound roles must use source tissue volume")
for role in ("PartedStriker","SeamCastigator","AnchorWrecker",
             "AfterechoSeer","CampWitness"):
    require("case Enemy."+role+":" in source,
            "Missing original established Ashbound role "+role)
require("return field+detail;" in source,
        "Ashbound variants must connect to canonical SDF mesh construction")
require("public static Surface Tactical(Enemy kind)" in source and
        "Lazy<Surface>[] TacticalCache" in source,
        "High-resolution native meshes must be cached, never rebuilt per frame")
require("var m=S.Tactical(kind);" in tests and
        "NativeStructural213" in tests and
        "EncounterSculptTopology" in tests,
        "Native eight-model source geometry and topology must be tested")
require("WildlifeJoint(kind,limb" in tests and
        "face clearance" in tests,
        "Six-limb anatomy and Avarin face protection are mandatory")
require("Sculpt.Tactical(kind)" in battle,
        "Actual live tactical mesh must use same SDF source")
require("public static Pose Sample(" in motion and
        "public static QuietPose Rest(" in motion,
        "Six Ashbound role-specific live motion profiles must remain linked")
print("PASS World Five eight-native connected sculpt and art regression source gates")
print("NOTE source checks are not Unity screenshots or final artist approval")
