#!/usr/bin/env python3
"""PR234 presentation response is determined by a committed Core effect."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
battle=(root/"Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs").read_text(encoding="utf-8")
motion=(root/"Assets/Ninefold/Runtime/Presentation/FrontiersBattleModelMotion.cs").read_text(encoding="utf-8")
workflow=(root/".github/workflows/repository-checks.yml").read_text(encoding="utf-8")
def require(ok,why):
    if not ok:raise AssertionError(why)

require('var committedEffect=pulse?.AbilityEffect;' in battle and
        'bool healingImpact=committedEffect?.Health!=null &&' in battle and
        'committedEffect.Health.HealthAfter>committedEffect.Health.HealthBefore;' in battle and
        'bool damageImpact=committedEffect?.Health!=null &&' in battle and
        'committedEffect.Health.HealthAfter<committedEffect.Health.HealthBefore;' in battle and
        'bool statusOnlyImpact=committedEffect?.Health==null &&' in battle,
        "Target presentation must be driven by committed healing/damage/status")
require('float lift=healingImpact?.045f:' in battle and
        'statusOnlyImpact?.032f:damageImpact?.11f:.045f;' in battle and
        'float swell=healingImpact?.025f:' in battle and
        'statusOnlyImpact?.018f:damageImpact?.07f:.02f;' in battle and
        'token.Body.transform.position += Vector3.up * reaction * lift;' in battle and
        'token.Body.transform.localScale = token.Scale*(1f+swell*reaction);' in battle,
        "Healing, status and damage must have clearly bounded separate target responses")
require('float flinch=Mathf.Sin(strike*Mathf.PI);' in battle and
        'flinch*=healingImpact?0f:statusOnlyImpact?.28f:1f;' in battle and
        'PoseAshboundDistal(token,0f,0f,flinch,0f);' in battle,
        "Healing may not cause Ashbound damage recoil")
require('if (!shown && t>=.55f)' in battle and
        'if(!modelImpactSignalled && pulse!=null && t>=.55f)' in battle and
        'Reconcile(update.After);' in battle and
        'token.ModelMotion?.ResetPresentation();' in battle and
        'animator.applyRootMotion = false;' in motion and
        'modelRoot.transform.Find("Tactical model normalization")' in motion,
        "Core authority, hit timing, approved rigs and cleanup are unchanged")
require('validate_committed_impact234.py' in workflow and
        'validate_combat_silhouette233.py' in workflow,
        "Regression must run beside existing source and combat checks")
print("PASS PR234 committed effects control bounded heal/status/damage silhouette responses")
print("NOTE Unity compilation, native touch/visual quality and iPhone frame time require manual QA")
