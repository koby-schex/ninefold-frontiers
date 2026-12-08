#!/usr/bin/env python3
"""PR233: bounded art-only movement, counterbrace, reaction and reset."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
motion=(root/"Assets/Ninefold/Runtime/Presentation/FrontiersBattleModelMotion.cs").read_text(encoding="utf-8")
battle=(root/"Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs").read_text(encoding="utf-8")
workflow=(root/".github/workflows/repository-checks.yml").read_text(encoding="utf-8")

def check(ok,reason):
    if not ok:
        raise AssertionError(reason)

check('stanceSide=((fingerprint>>5)&1u)==0u?-1f:1f;' in motion and
      'responseWeight=.83f+.17f*((fingerprint>>13)%89u)/88f;' in motion and
      'foreach(char ch in identity) fingerprint=(fingerprint^ch)*16777619u;' in motion,
      "Asymmetric motion must derive deterministically from model identity")
check('float guard=acting?Mathf.Pow(Mathf.Sin(' in motion and
      'float settle=target&&!healing?Mathf.Sin(' in motion and
      'float counter=stanceSide*(.45f*guard+.60f*settle);' in motion,
      "Counterbrace and impact recovery must be action-bound, not idle offsets")
check('float weight=hasAuthoredController ? .56f : 1f;' in motion and
      'visualPivot.localPosition=restPosition+weight*new Vector3(' in motion and
      'visualPivot.localRotation=restRotation*Quaternion.Euler(' in motion and
      'counter*.026f' in motion and
      'counter*2.4f' in motion,
      "Changes must stay on approved art pivots with authored rig attenuation")
check('visualPivot=modelRoot==null?null:' in motion and
      'modelRoot.transform.Find("Tactical model normalization")' in motion and
      'animator.applyRootMotion = false;' in motion and
      'public void ResetPresentation()' in motion and
      'visualPivot.localPosition=restPosition;' in motion and
      'visualPivot.localRotation=restRotation;' in motion,
      "Core-owned position, prefab anatomy and exact reset must remain intact")
check('pair.Value.ModelMotion.Tick(Time.unscaledTime);' in battle and
      'token.ModelMotion.PosePlayback(moveTime,strike,' in battle and
      'token.ModelMotion?.ResetPresentation();' in battle and
      'Reconcile(update.After);' in battle and
      'if(!modelImpactSignalled && pulse!=null && t>=.55f)' in battle,
      "Battle Core, fixed impact timing and playback cleanup must be unchanged")
check('validate_combat_silhouette233.py' in workflow and
      'validate_combat_performance229.py' in workflow,
      "New checks must run with older combat performance regression")
print("PASS PR233 deterministic art-only stance, counterbrace, reaction, authored rig attenuation and cleanup")
print("NOTE Unity 6.3 compile, model fidelity, animation appearance and iPhone 14 FPS require manual QA")
