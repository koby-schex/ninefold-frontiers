#!/usr/bin/env python3
"""PR225: event-bound ability-ribbon presentation contract.

These are source integration checks, NOT a substitute for a Unity Editor
compilation, physical-device FPS test or visual-art approval.
"""
from pathlib import Path

root=Path(__file__).resolve().parents[2]
def read(path): return (root/path).read_text(encoding="utf-8")
battle=read("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
motion=read("Assets/Ninefold/Runtime/Presentation/FrontiersBattleModelMotion.cs")
def check(predicate,why):
    if not predicate: raise AssertionError(why)

check("private readonly LineRenderer abilityArc, abilityEcho;" in battle
      and "arcObject.AddComponent<LineRenderer>()" in battle
      and "echoObject.AddComponent<LineRenderer>()" in battle,
      "Use exactly two allocated-once effect ribbons")
check("abilityArc.useWorldSpace=true;" in battle
      and "abilityEcho.useWorldSpace=true;" in battle
      and "abilityArc.positionCount=count; abilityEcho.positionCount=count;" in battle
      and "int count=6;" in battle,
      "Source-to-target trails should render a restrained curved six-point envelope")
check("abilityDamageInk=new Material(fxShader)" in battle
      and "abilityRecoveryInk=new Material(fxShader)" in battle
      and "abilityStatusInk=new Material(fxShader)" in battle
      and "materials.Add(abilityDamageInk);" in battle
      and "materials.Add(abilityRecoveryInk);" in battle
      and "materials.Add(abilityStatusInk);" in battle,
      "Pooled material colors must separate damage, healing and status")
check("var pulse = update.Events.FirstOrDefault(e => e.Kind == BattleEventKind.AbilityUsed);" in battle
      and "tokens.TryGetValue(pulse.UnitId,out var source)" in battle
      and "tokens.TryGetValue(pulse.TargetId,out var target)" in battle
      and "pulse.AbilityEffect.Health.HealthAfter>" in battle
      and "pulse.AbilityEffect?.Status?.Applies==true;" in battle,
      "Only committed Core source/target/effects may drive the ribbons")
check("path.positionCount=0;" in battle and
      "abilityArc.SetPosition(i,point+Vector3.right*shimmer);" in battle
      and "abilityEcho.SetPosition(i,point+Vector3.right*(shimmer+.075f)-" in battle,
      "A curved ability effect must not reuse the player's tactical path preview")
check("string.IsNullOrEmpty(pulse.TargetId)" in battle
      and "abilityArc.positionCount=0;abilityEcho.positionCount=0;" in battle
      and battle.count("abilityArc.positionCount=0;")>=4
      and battle.count("abilityEcho.positionCount=0;")>=4,
      "Untargeted actions, cancellation, completion and hide must clear every ribbon")
check("Reconcile(update.After);" in battle
      and "new Plane(Vector3.up, Vector3.zero).Raycast" in battle
      and "animator.applyRootMotion = false;" in motion,
      "Core still owns battle results, picking and model motion")
print("PASS PR225 event-driven pooled curved abilities, distinct effect types and complete interruption cleanup")
print("NOTE native Unity compilation and battle-camera visual quality are not established by this guard")
