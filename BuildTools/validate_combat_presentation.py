#!/usr/bin/env python3
"""Source-level contract for tactical effect playback; native Unity QA remains required."""
from pathlib import Path

root = Path(__file__).resolve().parents[1]
battle = (root / "Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs").read_text(encoding="utf-8")
motion = (root / "Assets/Ninefold/Runtime/Presentation/FrontiersBattleModelMotion.cs").read_text(encoding="utf-8")

def require(condition, description):
    if not condition:
        raise AssertionError(description)

require("var visibleBefore = update.Before.Units.Where(u => u.Position.HasValue).ToArray();" in battle,
        "Actor positions must be snapped once per committed playback")
require("var afterById = update.After.Units.ToDictionary(u => u.Id);" in battle and
        "afterById.TryGetValue(before.Id,out var after);" in battle,
        "Core after-state must use cached lookup during playback")
require("FieldPoint[] movementRoute = null;" in battle and
        "position = AlongRoute(movementRoute,moveTime);" in battle and
        "new[]{before.Position.Value}.Concat(movement.Movement.Path).ToArray()" not in battle,
        "Do not allocate movement arrays for every actor and frame")
require("impactRenderer.sharedMaterial" in battle and
        "impactShardRenderers[i].sharedMaterial" in battle and
        "abilityArc.SetPosition(i,point+Vector3.right*shimmer);" in battle and
        "abilityEcho.SetPosition(i,point+Vector3.right*(shimmer+.075f)-" in battle,
        "Reuse pooled ability ribbons and existing impact renderers during hits")
require("abilityRing.SetActive(healing);" in battle and
        "impactBurst.SetActive(!healing);" in battle and
        "abilityRing.SetActive(false);" in battle,
        "Show distinct pooled health recovery and reset all temporary art")
require("impactLight.enabled=false; cameraImpulse=Vector2.zero;" in battle and
        "Reconcile(update.After);" in battle,
        "Presentation must resolve to authoritative Core outcome")
require("animator.applyRootMotion = false;" in motion and
        "public void ResetPresentation()" in motion,
        "Approved model motion must remain purely decorative")
print("PASS: cached action snapshots, movement paths and reusable impact presentation")
print("PASS: authored heal/attack visual distinction and Core-owned state preserved")
print("NOTE: source checks do not establish Unity compilation, FPS or visual quality")
