#!/usr/bin/env python3
"""PR235 species/role-specific presentation envelopes tied to the actual Core playback.

Only source integration; real Core tests run separately on both operating systems.
"""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
read=lambda path:(root/path).read_text(encoding="utf-8")
profile=read("Assets/Ninefold/Runtime/Core/Content/WorldFiveCombatPerformance229.cs")
battle=read("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
bonds=read("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")
enemies=read("Tests/Ninefold.Core.Tests/FirstEncounterSculptsTests.cs")
workflow=read(".github/workflows/repository-checks.yml")
def require(ok,msg):
    if not ok:raise AssertionError(msg)

require("float recoveryStart=kind switch" in profile and
        "float recoveryWeight=kind switch" in profile and
        "PlayableBondRig.Bond.Riftwalker=>.68f" in profile and
        "PlayableBondRig.Bond.LivingVeil=>.64f" in profile and
        "Bell(t,recoveryStart,1f)*recoveryWeight" in profile,
        "Four existing bonded creature recovery envelopes must differ by species")
require("float amplitude=role switch" in profile and
        "0=>.96f" in profile and "1=>.88f" in profile and
        "float prepare=role switch" in profile and
        "float releaseEnd=role switch" in profile and
        "float settleStart=role switch" in profile and
        "float settleWeight=role switch" in profile and
        "Bell(t,.55f,releaseEnd)*amplitude" in profile and
        "Bell(t,settleStart,1f)*settleWeight" in profile,
        "All six Ashbound roles must own distinct authored performance timings")
require("float.IsFinite(timeline)" in profile and
        "if(!acting&&!struck)return new Frame(0,0,0,0);" in profile and
        "return new Frame(Unit(brace),Unit(strike),Unit(recovery),Unit(hit));" in profile and
        "struck?Bell(t,.55f,.94f):0f" in profile,
        "Presentation must remain bounded, idle-neutral and .55-impact locked")
require("WorldFiveCombatPerformance229.Bond(" in battle and
        "WorldFiveCombatPerformance229.Ashbound(" in battle and
        "if(!modelImpactSignalled && pulse!=null && t>=.55f)" in battle and
        "Reconcile(update.After);" in battle,
        "Live battlefield must consume profiles with unchanged Core hit authority")
require("amplitudes.Count!=4||recoveries.Count!=4" in bonds and
        "amplitude.Count!=6||recoveries.Count!=6" in enemies and
        "for(int sample=0;sample<=40;sample++)" in bonds and
        "for(int frame=0;frame<=40;frame++)" in enemies,
        "Core tests must verify distinct motion and full-timeline bounds")
require("R.Limbs(R.Bond.Riftwalker)!=0" in bonds and
        "validate_role_performance235.py" in workflow and
        "validate_combat_performance229.py" in workflow,
        "Riftwalker canon and full legacy regression suite must remain enforced")
print("PASS PR235 six Ashbound and four bonded creature combat performance profiles, verified integration and canonical anatomy")
print("NOTE Unity 6.3 visual QA, iPhone 14 FPS and physical model review remain manual")
