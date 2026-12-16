#!/usr/bin/env python3
"""Runtime detail wiring and the same source inputs for the art review."""
from pathlib import Path
root = Path(__file__).resolve().parents[2]
def read(path):
    return (root/path).read_text(encoding="utf-8")

core = "Assets/Ninefold/Runtime/Core/Content/"
asset = read(core + "AshboundWearablePlan.cs")
cloth = read(core + "FirstEncounterForagerCloth.cs")
skin = read(core + "FirstEncounterSculpts.cs")
unity = read("Assets/Ninefold/Runtime/Presentation/WorldFiveBattleOrganics.cs")
export = read("BuildTools/Art/FirstEncounterMeshExport/Program.cs")
render = read("BuildTools/Art/review_ashbound_full_roster.py")
tests = read("Tests/Ninefold.Core.Tests/FirstEncounterSculptsTests.cs")
work = read(".github/workflows/repository-checks.yml")

assert "AshboundDetailSculpt.EquipmentRadius(profile,i/(float)(rings-1),a)" in asset
assert "AshboundDetailSculpt.TurnedHem(kind,panel,u,v)" in cloth
assert "AshboundDetailSculpt.TempleRelief(x,y,z)" in skin
assert "AshboundWearablePlan.Geometry(piece)" in unity and "AshboundWearablePlan.Geometry(piece)" in export
assert "AshboundSurfacePlan.EncodedTone(grain,x,y)" in unity and "Finish.EncodedTone(grain,x,y)" in export
assert "tiles_from_export(out,required=True)" in render and "texcoords=uv" in render
assert "AshboundModeledConstruction" in tests and "AshboundDeepSurfaceBounds" in tests
assert "validate_ashbound_modeled_detail.py" in work
print("PASS modeled bevels, stepped hardware, turned cloth, temple planes and source-textured review share runtime source")
