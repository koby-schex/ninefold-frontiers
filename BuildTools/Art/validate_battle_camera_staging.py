#!/usr/bin/env python3
"""Source checks for runtime wiring; measured visual/device checks are separate."""
from pathlib import Path

root = Path(__file__).resolve().parents[2]
presentation = root / "Assets/Ninefold/Runtime/Presentation"
battle = (presentation / "PlaytestBattlefield.cs").read_text(encoding="utf-8")
scenery = (presentation / "BattlefieldScenery.cs").read_text(encoding="utf-8")
organics = (presentation / "WorldFiveBattleOrganics.cs").read_text(encoding="utf-8")
workflow = (root / ".github/workflows/repository-checks.yml").read_text(encoding="utf-8")

def require(condition, message):
    if not condition:
        raise AssertionError(message)

require("WorldFiveBattleReadability.ForMood(scene.Mood)" in battle and
        "WorldFiveBattleReadability.ForMood(scene.Mood)" in scenery and
        "if(scene.Mood!=Plan.Mood.Neutral)" in scenery and
        "threads.color=Color.Lerp(floorSurface.color,threads.color,stage.ThreadWeight);" in scenery,
        "Light and scenery must share bounded, reusable mood staging")
require(battle.count("AddComponent<Light>()") == 2 and
        "battlefieldKey.shadows = LightShadows.None;" in battle,
        "Preserve the existing mobile lighting and shadow budget")
require("WorldFiveBattleReadability.ForWearable(kind,piece.Name)" in organics and
        "bones[AshboundWearablePlan.JointFor(piece.Name,kind)]" in organics and
        "materials.Add(material);" in battle and
        "strikerContact,wreckerContact);" in battle,
        "Reuse two owned signature materials on the intact existing anatomy and joints")
require("worldFiveStage && damageImpact" in battle and
        "WorldFiveBattleReadability.Contact(signature,strike)" in battle and
        "countVisible=signatureContact?4:impactShards.Length;" in battle and
        "(!signatureContact || bloom>.001f)" in battle and
        "if(!modelImpactSignalled && pulse!=null && t>=.55f)" in battle,
        "Signature flash must reuse the pool after the unchanged committed cue")
require("validate_battle_camera_staging.py" in workflow,
        "Staging wiring must run alongside existing native model review tooling")
print("PASS World Five mood, pooled contact finishes and committed impact wiring")
print("NOTE Unity build, game-camera comparison and device performance require manual review")
