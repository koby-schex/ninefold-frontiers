#!/usr/bin/env python3
"""PR214 verifies true battle-motion integration, not merely decorative tests.

Core unit suites test bounded pure envelopes; this source gate confirms that
those envelopes are actually sampled by the wildlife and six Ashbound models
while the four bonded models retain their source-weighted rig behavior.
"""
from pathlib import Path

root=Path(__file__).resolve().parents[2]
def read(path):return (root/path).read_text(encoding="utf-8")
layers=read("Assets/Ninefold/Runtime/Core/Content/WorldFiveMotionLayers214.cs")
ashbound=read("Assets/Ninefold/Runtime/Core/Content/AshboundRosterMotion.cs")
battle=read("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
wildlife=read("Assets/Ninefold/Runtime/Presentation/FirstEncounterBattleArt.cs")
bonds=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondRig.cs")
tests=read("Tests/Ninefold.Core.Tests/FirstEncounterSculptsTests.cs")
bondtests=read("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")
def require(ok,message):
    if not ok:raise AssertionError(message)
require("public static Layers Sample(float timeline,bool attacking)" in layers and
        "float anticipation=Ease(t/.28f)" in layers and
        "float strike=Unit((t-.55f)/.45f);" in layers,
        "Battle envelopes must use normalized original .55 impact timing")
require("WorldFiveMotionLayers214.Sample(phase,attacking)" in wildlife and
        "WorldFiveMotionLayers214.Sample(phase,attacking)" in battle,
        "Both native wildlife and six Ashbound must sample the same timeline")
require("float recovery=layers.Recovery;" in wildlife and
        "float recovery=layers.Recovery;" in battle,
        "Attack follow-through needs a delayed recovery layer")
require("for(int limb=0;limb<6;limb++)" in wildlife and
        "Bones[3+limb*2]" in wildlife and "Bones[4+limb*2]" in wildlife,
        "Native wildlife six-limb connected rig must remain linked")
require("PoseAshboundDistal(token,gait,distalAction,0f,0f)" in battle and
        "AshboundRosterMotion.Sample(token.AshboundKind,gait,attack,hit,defeat)" in battle,
        "Existing role-specific elbow/knee motion must receive new layered action")
require("float counterLag=motion*MathF.Sin(phase-.47f)" in bonds and
        "float delayed=motion*MathF.Sin(phase-.61f)" in bonds and
        "float trailing=motion*MathF.Sin(phase*.65f-.42f)" in bonds,
        "Four bond species need distinct source-weighted secondary movement")
require("PlayableMotionLag214" in bondtests and
        "BattleMotionLayers214" in tests,
        "Pure Core regression tests required")
for term in ("modelAttackSignalled","modelImpactSignalled",
             "if(!modelImpactSignalled && pulse!=null && t>=.55f)",
             "if(!modelAttackSignalled && pulse!=null && t>=.16f)",
             "bool newlyDefeated"):
    require(term in battle,
            "Existing authoritative battle presentation cue must remain: "+term)
require("public static Pose Sample(" in ashbound and
        "public static QuietPose Rest(" in ashbound,
        "Established Ashbound role identities must be preserved")
print("PASS PR214 layered source-weighted native and bond animation timing integration")
print("NOTE Unity/iPhone native animation appearance remains a separate visual QA gate")
