#!/usr/bin/env python3
"""Structural guard for committed-action animation ordering. Not a Unity render test."""
from pathlib import Path

root = Path(__file__).resolve().parents[1]
s = (root / "Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs").read_text(encoding="utf-8")
def require(value, why):
    if not value:
        raise AssertionError(why)

require("bool modelAttackSignalled = false;" in s and
        "bool modelImpactSignalled = false;" in s and
        "t>=.16f" in s and "t>=.55f" in s,
        "Windup and committed impact must use distinct art cue timings")
require("bool newlyDefeated = impactAfter?.Health?.IsDefeated == true &&" in s and
        "impactBefore?.Health?.IsDefeated != true;" in s,
        "Defeat cue must be gated by before/after Core health transition")
require("if(newlyDefeated) targetToken.ModelMotion?.Fall();" in s and
        "if (newlyDefeated && pulse?.TargetId == before.Id)" in s and
        "float dead=newlyDefeated && isImpactTarget?strike:0f;" in s,
        "Prefab, procedural and bonded visuals must all avoid replaying old defeats")
require("if (!healing)" in s and
        "impactShardRenderers[i].sharedMaterial = burstMaterial;" in s and
        "abilityRing.SetActive(healing);" in s,
        "Healing must not animate hidden damage shards")
require("Reconcile(update.After);" in s and
        "impactLight.enabled=false; cameraImpulse=Vector2.zero;" in s,
        "Animation must restore presentation to Core state")
print("PASS committed windup/impact cue ordering and first-knockout visual gate")
print("PASS healing shard culling, preserved authoritative battle reconciliation")
print("NOTE requires native Unity compile, iPhone profiling and motion QA")
