#!/usr/bin/env python3
"""PR208 shared actual-model sculpt contract (source checks, not Unity visual acceptance)."""
from pathlib import Path
r=Path(__file__).resolve().parents[2]
def read(s):return (r/s).read_text(encoding="utf-8")
finish=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondSculptFinish.cs")
source=read("Assets/Ninefold/Runtime/Core/Content/FirstEncounterSculpts.cs")
unity=read("Assets/Ninefold/Runtime/Presentation/PlayableBondBattleArt.cs")
export=read("BuildTools/Art/PlayableBondMeshExport/Program.cs")
review=read("BuildTools/Art/review_playable_bond_models.py")
tests=read("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")
enemytests=read("Tests/Ninefold.Core.Tests/FirstEncounterSculptsTests.cs")
for part in ("Ilyth_Torso","Ilyth_ShortNeck","Ilyth_Limb_","Olyra_Core",
             "Vaskel_CrescentTorso","Vaskel_Counterweight",
             "Tervan_Torso","Tervan_Limb_","Tervan_SupportRidge_"):
    assert part in finish, f"Missing bound anatomical profile {part}"
for term in ("GreatStrider","LivingVeil","Riftwalker","Burdenbeast"):
    assert "Bond."+term in finish, f"Missing World Five sculpt for {term}"
assert 'return 0f;' in finish and "private static float Taper(" in finish
for term in ("RefinePosition","RefineNormal"):
    assert "SculptFinish."+term in unity
    assert "SculptFinish."+term in export
# The actual C# tests count the five named Olyra lobes from the packed
# source mesh instead of relying on hard-coded example labels. The sculpt
# isolates Olyra_Core, while the correspondence test protects the alternate
# shelter form and the paired Avarin source.
assert 'Count(s=>s.StartsWith("Olyra_Lobe_",StringComparison.Ordinal))' in tests, (
    "C# tests must assert all five original Olyra membranes")
assert 'S.ValidateCorrespondence(rest,shelter);' in tests, (
    "Olyra protective source correspondence must remain tested")
assert 'part=="Olyra_Core"' in export, (
    "Export may sculpt only Olyra's existing core, not her membranes")
assert "PlayableExpandedWorldFiveRelief" in tests
assert "Sculpt spilled into independent partner/gear" in tests
assert 'name+"-original"' in export
assert 'World-Five-Four-Bonds-Geometry-208.png' in review
assert "modifiedVertices=modified" in export
for archetype in ("PartedStriker","SeamCastigator","AnchorWrecker",
                  "AfterechoSeer","CampWitness"):
    assert "Enemy."+archetype in source
assert "return field+detail;" in source
assert "return d+trunk*" in source and "float ribs=s?" in source
assert "RosterSurfacePlanes" in enemytests
assert "face clearance" in enemytests
# Restrict scope to purely visual Core maths and renderer, never gameplay state.
assert "S.ReadMesh" in unity and "R.Skin(plan,section.SourceParts[i],p)" in unity
print("PASS World Five four-bond and Ashbound real geometry source contract")
print("NOTE CI source checks do NOT certify visual quality, Unity or mobile performance")
