#!/usr/bin/env python3
"""PR222 visual-only unit-movement and committed combat feedback checks.

These checks inspect the exact Unity runtime source and do not substitute for
a Unity Editor C# compile, real animated model review or physical phone QA.
"""
from pathlib import Path

root=Path(__file__).resolve().parents[2]
def source(path):return (root/path).read_text(encoding="utf-8")
motion=source("Assets/Ninefold/Runtime/Presentation/FrontiersBattleModelMotion.cs")
battle=source("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
catalog=source("Assets/Ninefold/Runtime/Presentation/FrontiersBattleVisualCatalog.cs")
def require(ok,msg):
    if not ok:raise AssertionError(msg)

require('modelRoot.transform.Find("Tactical model normalization")' in motion and
        "visualPivot.localPosition=restPosition" in motion and
        "visualPivot.localRotation=restRotation" in motion,
        "Procedural motion must affect only the preexisting art pivot and be reversible")
require("animator.applyRootMotion = false;" in motion and
        "bool Moving" in motion and "trigger Attack, Hit, Heal, Defeat" in motion and
        "FireExclusive(Attack)" in motion and "FireExclusive(Defeat)" in motion,
        "Art motion must never move actors or remove authored Animator support")
require("public void Tick(float unscaledTime)" in motion and
        "public void PosePlayback(float movementTime,float strike," in motion and
        "float footfall=moving?" in motion and
        "float recoil=target?" in motion and
        "float defeat=defeated?" in motion and
        "float brace=acting?" in motion,
        "All approved prefabs must support idle, move, windup, reaction and defeat motion")
require("if(!isActionPlayback && pair.Value.Body.activeSelf)" in battle and
        "pair.Value.ModelMotion.Tick(Time.unscaledTime);" in battle and
        "token.ModelMotion.PosePlayback(moveTime,strike," in battle,
        "The live battle frame and committed action path must actually animate prefabs")
require("windupRing = MarkerRing(" in battle and
        "shockwaveRing = MarkerRing(" in battle and
        "windupRing.SetActive(true);" in battle and
        "shockwaveRing.SetActive(!healing);" in battle,
        "New VFX must be reusable rings driven by real committed actions")
# PR225 and later refinements use 'source' for the same committed
# caster token and wrap the health comparison onto multiple C# lines.
# Validate the actual linkage and healing split, not a local variable name.
require(("tokens.TryGetValue(pulse.UnitId,out var caster)" in battle or
         "tokens.TryGetValue(pulse.UnitId,out var source)" in battle) and
        "tokens.TryGetValue(pulse.TargetId,out var target)" in battle and
        "bool healing=pulse.AbilityEffect?.Health!=null &&" in battle and
        "pulse.AbilityEffect.Health.HealthAfter>" in battle and
        "pulse.AbilityEffect.Health.HealthBefore;" in battle and
        "shockwaveRing.SetActive(!healing);" in battle and
        "abilityRing.SetActive(healing);" in battle,
        "Effects must follow the committed source and target, separating healing")
require("if(newlyDefeated) targetToken.ModelMotion?.Fall();" in battle and
        "impactBefore?.Health?.IsDefeated != true;" in battle,
        "Previously defeated units must never replay death reactions")
require("foreach(var token in tokens.Values)" in battle and
        "token.ModelMotion?.ResetPresentation();" in battle and
        battle.count("windupRing.SetActive(false); shockwaveRing.SetActive(false);")>=3,
        "Cancel, finish and next combat must clear all transient art cues")
require("modelRoot.GetComponentsInChildren<Animator>(true)" in motion and
        "GetComponentsInChildren<MonoBehaviour>(true)" in catalog and
        "MaxModelTriangles" in catalog,
        "Prefab art safety and mobile geometry budgets must remain in place")
require("Reconcile(update.After);" in battle and
        "new Plane(Vector3.up, Vector3.zero).Raycast" in battle and
        "if (duration>0" not in motion,
        "Core battle outcome, selection and movement authority must be unchanged")
print("PASS PR222 live approved-model motion, pooled telegraph/impact effects, cleanup and no combat-rule changes")
print("NOTE Unity compilation, mobile visual review, animation quality and FPS remain native QA gates")
