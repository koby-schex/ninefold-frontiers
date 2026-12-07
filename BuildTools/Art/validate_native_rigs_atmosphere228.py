#!/usr/bin/env python3
"""PR228: existing wildlife skeletal movement and lore-safe atmosphere.

Source integration checks only. Full Unity Editor C# compilation and phone
performance require native Unity validation.
"""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
def read(p):return (root/p).read_text(encoding="utf-8")
wild=read("Assets/Ninefold/Runtime/Presentation/FirstEncounterBattleArt.cs")
env=read("Assets/Ninefold/Runtime/Presentation/WorldFiveSceneryKit.cs")
battle=read("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
bond=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondRig.cs")
def check(ok,why):
    if not ok:raise AssertionError(why)
check("Kind==Sculpt.Enemy.Seamstalker" in wild and
      "float quiet=idle?" in wild and "float survey=idle?" in wild and
      "float settle=idle?" in wild,
      "Sillrunner and Seamstalker must retain separate source-rig resting cadences")
check('Bones[0].localRotation=Quaternion.Euler(' in wild and
      'Bones[1].localRotation=Quaternion.Euler(' in wild and
      'Bones[2].localRotation=Quaternion.Euler(' in wild and
      'float idleLoad=idle?' in wild and
      'Bones[3+limb*2].localRotation=Quaternion.Euler(' in wild and
      'Bones[4+limb*2].localRotation=Quaternion.Euler(' in wild,
      "Quiet motion must animate existing torso, head, counterbalance and original joint pivots")
check('float wave=moving?Mathf.Sin(elapsed+offset):0f;' in wild and
      'float lift=Mathf.Max(0,wave);' in wild and
      'if(token.OrganicCore!=null)' in battle and
      'pair.Value.WildlifeRig.Pose(phase,false,false,0f,true);' in battle,
      "Original alternating tripod and real battle integration must remain intact")
check('BattlefieldArtPlan.Mood mood)' in env and
      'drift=mood==BattlefieldArtPlan.Mood.DeepFracture' in env and
      'verticality=mood==BattlefieldArtPlan.Mood.VioletShelves' in env and
      'tectonicPulse=mood==BattlefieldArtPlan.Mood.DeepFracture' in env and
      'scene.Mood);' in env,
      "Environment must derive atmosphere from existing authored World Five mood")
check('const int count=22;' in env and
      'new Transform[2]' in env and
      'renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;' in env and
      'UnityEngine.Object.Destroy(collider)' in env and
      'foreach(var mesh in shelfMeshes)' in env,
      "Existing bounded, collision-free scenery budgets and disposal must remain intact")
check('if(scene.Mood==BattlefieldArtPlan.Mood.Neutral)' in env and
      'ambientField?.Update(Time.unscaledTime)' in battle and
      'ambientField?.Dispose();' in battle,
      "Neutral exercises and battle transitions must remain safe")
check('bool rift=plan.Kind==Bond.Riftwalker;' in bond and
      'No contact point, creature locomotor limb, or floor IK.' in bond and
      'Reconcile(update.After);' in battle,
      "Legless Riftwalker anatomy and authoritative combat rules cannot change")
print("PASS PR228 native wildlife pose detail, mood-responsive bounded scenery, unchanged canon & gameplay")
print("NOTE Unity compilation, iPhone frame budget and actual art quality remain manual QA")
