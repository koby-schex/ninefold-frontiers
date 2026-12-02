#!/usr/bin/env python3
"""Source-contract checks for World Five shared battle/roster visuals.

These are structural regressions only; they cannot replace native Unity
compilation, an actual camera render, device profiling, or canon art approval.
"""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
presentation = ROOT / "Assets/Ninefold/Runtime/Presentation"
studio = (presentation / "WorldFiveRosterPreviewSource.cs").read_text()
shell = (presentation / "FrontiersPlaytest.cs").read_text()
bond = (presentation / "PlayableBondBattleArt.cs").read_text()
enemy = (presentation / "FirstEncounterBattleArt.cs").read_text()
ui = (presentation / "FrontiersVisualPrimitives.cs").read_text()
meta = (presentation / "WorldFiveRosterPreviewSource.cs.meta").read_text()

assert "IFrontiersInteractivePreviewSource, IDisposable" in studio
assert "WorldFivePlayableAbilityStudy.StandardIds" in studio
assert "art.TryBuild((PlayableBondRig.Bond)index" in studio
assert "camera.cullingMask = 1 << PreviewLayer" in studio
assert "camera.targetTexture = view.Target" in studio
assert "camera.targetTexture = null" in studio
assert "GetCampaignPreview(string campaignId) => null" in studio
assert "view.Target.Release()" in studio and "art.Dispose()" in studio
assert "FrontiersPreviewRegistry.Source = rosterStudio" in shell
assert "ReferenceEquals(FrontiersPreviewRegistry.Source, rosterStudio)" in shell
assert "rosterStudio.Dispose()" in shell
assert "ScaleMode.ScaleToFit" in ui
assert "anisoLevel=4" in bond
assert "skin.receiveShadows=!translucent" in bond
assert "renderer.receiveShadows=true" in enemy
assert "guid:" in meta
# No unapproved enemy artwork is fabricated for Collection.
assert "Array.IndexOf(WorldFivePlayableAbilityStudy.StandardIds, unitId)" in studio
assert "if (index < 0 || index > 3) return null" in studio
# Shadow/raster changes must remain outside the engine-independent rules.
assert not any((ROOT / "Assets/Ninefold/Runtime/Core").rglob("*PreviewSource.cs"))
print("World Five battle/roster source presentation contract: OK")
