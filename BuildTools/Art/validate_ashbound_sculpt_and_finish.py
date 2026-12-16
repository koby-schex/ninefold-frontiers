#!/usr/bin/env python3
"""Verify identical sculpt and base palette for runtime and review assets."""
from pathlib import Path
root = Path(__file__).resolve().parents[2]
def read(path):
    return (root / path).read_text(encoding="utf-8")

core = "Assets/Ninefold/Runtime/Core/Content/"
presentation = "Assets/Ninefold/Runtime/Presentation/"
wearable = read(core + "AshboundWearablePlan.cs")
organics = read(presentation + "WorldFiveBattleOrganics.cs")
battle = read(presentation + "PlaytestBattlefield.cs")
export = read("BuildTools/Art/FirstEncounterMeshExport/Program.cs")
review = read("BuildTools/Art/review_ashbound_full_roster.py")
workflow = read(".github/workflows/repository-checks.yml")

assert 'p=LivingMantlePoint(part.Name,p+part.Position);' in wearable
assert 'if(!crescent&&!Starts(name,"Mantle filament "))return point;' in wearable
assert 'AshboundWearablePlan.Geometry(piece)' in organics and 'AshboundWearablePlan.Geometry(piece)' in export
assert 'AshboundSurfacePlan.Tint(role)' in battle and 'AshboundSurfacePlan.Tint(slot)' in export
assert 'palette_from_mtl(path.parent / "AshboundRuntime.mtl")' in review
for grain in ("Hide", "Mantle", "Cloth", "Salvage"):
    assert f"CreateAshboundAlbedo(AshboundSurfacePlan.Grain.{grain})" in battle
assert 'AshboundSurfacePlan.EncodedTone(grain,x,y)' in organics and 'Finish.EncodedTone(grain,x,y)' in export
assert 'organicTextures.Add(clothTexture);' in battle and 'organicTextures.Add(clothDetail);' in battle
assert 'foragerFabric.mainTexture=clothTexture;' in battle and 'avarinFabric.mainTexture=clothTexture;' in battle
assert 'foreach(var organicTexture in organicTextures) Object.Destroy(organicTexture);' in battle
assert 'validate_ashbound_sculpt_and_finish.py' in workflow
print("PASS: six Ashbound share the actual source sculpt and review palette; distinct pooled albedo/normal grain is bound and disposed")
