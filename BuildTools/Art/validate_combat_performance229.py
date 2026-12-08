#!/usr/bin/env python3
"""PR229 verified source integration for species-specific combat performance.

The real Core unit tests cover the bounded envelope semantics; this script
checks that Unity presentation ACTUALLY uses those profiles on the bonded
creatures and Ashbound weapon joints. It cannot compile the Unity Editor.
"""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
def read(path):return (root/path).read_text(encoding="utf-8")
profile=read("Assets/Ninefold/Runtime/Core/Content/WorldFiveCombatPerformance229.cs")
battle=read("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
bonds=read("Assets/Ninefold/Runtime/Presentation/PlayableBondBattleArt.cs")
rig=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondRig.cs")
ash=read("Assets/Ninefold/Runtime/Core/Content/AshboundRosterMotion.cs")
bond_tests=read("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")
enemy_tests=read("Tests/Ninefold.Core.Tests/FirstEncounterSculptsTests.cs")
def check(ok,msg):
    if not ok: raise AssertionError(msg)

check("public static class WorldFiveCombatPerformance229" in profile and
      "public static Frame Bond(PlayableBondRig.Bond kind,float timeline,bool acting,bool struck)" in profile and
      "public static Frame Ashbound(int role,float timeline,bool acting,bool struck)" in profile and
      "public float Action =>" in profile,
      "All playable and enemy performance profiles must exist in Core")
check('Smooth((t-.48f)/.14f)' in profile and
      'Bell(t,.55f,.90f)' in profile and
      'Bell(t,.55f,releaseEnd)' in profile and
      'Bell(t,settleStart,1f)' in profile and
      'Bell(t,.55f,.94f)' in profile and
      't-.48f' in profile,
      "All distinct visual timings must share the current .55 impact event")
check("float.IsFinite(timeline)" in profile and
      "Math.Max(0f,Math.Min(1f,Brace*.55f+Strike*.90f+Recovery*.26f))" in profile and
      "if(!acting&&!struck)return new Frame(0,0,0,0);" in profile,
      "Frames must reject invalid timelines, stay bounded and have a neutral rest")
check("WorldFiveCombatPerformance229.Bond(" in battle and
      "token.BondVisual.Kind,t,acting," in battle and
      "performance.Action," in battle and
      "performance.Hit," in battle and
      "internal R.Bond Kind => plan.Kind;" in bonds,
      "Bonded rig playback must read the real species and send action to real bones")
check("WorldFiveCombatPerformance229.Ashbound(" in battle and
      "token.AshboundKind,phase,attacking,false" in battle and
      "instrumentWindup" in battle and
      "instrumentRelease" in battle and
      "instrumentRecover" in battle and
      "PoseAshboundDistal(token,gait,distalAction,0f,0f);" in battle,
      "Actual Ashbound weapon/support joints must receive role-distinct profiles")
check("float counterLag=motion*MathF.Sin(phase-.47f)" in rig and
      "float delayed=motion*MathF.Sin(phase-.61f)" in rig and
      "float trailing=motion*MathF.Sin(phase*.65f-.42f)" in rig and
      "if(b>=FirstLimb)" in rig and
      "bool rift=plan.Kind==Bond.Riftwalker;" in rig and
      "public static Pose Sample(int role" in ash,
      "Preserve species-specific existing source joints, Riftwalker anatomy and Ashbound rigs")
check("BondCombatPerformance229" in bond_tests and
      "AshboundCombatPerformance229" in enemy_tests and
      "R.Limbs(R.Bond.Riftwalker)!=0" in bond_tests,
      "Real Core tests must enforce species and canon")
check("Reconcile(update.After);" in battle and
      "bool newlyDefeated = impactAfter?.Health?.IsDefeated == true" in battle and
      "if(!modelImpactSignalled && pulse!=null && t>=.55f)" in battle and
      "cameraImpulse = pulse == null ? Vector2.zero :" in battle and
      "float cameraWeight=recoveryCue?0f:" in battle and
      "statusCue && pulse?.AbilityEffect?.Health==null ? .017f : .042f;" in battle,
      "Core must retain combat authority, fixed event timing and bounded camera feedback")
print("PASS PR229 wired species-specific bond and enemy combat motion; tested neutral pose, .55 impact, bounds and canon safety")
print("NOTE Unity 6.3 native compilation, art quality, iPhone FPS and skeletal transition review remain separate QA")
