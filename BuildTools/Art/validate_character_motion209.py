#!/usr/bin/env python3
"""Validate the source-backed PR209 animation integration at existing API boundaries."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
def source(path):
    return (root/path).read_text(encoding="utf-8")
rig=source("Assets/Ninefold/Runtime/Core/Content/PlayableBondRig.cs")
studio=source("Assets/Ninefold/Runtime/Presentation/WorldFiveRosterPreviewSource.cs")
ui=source("Assets/Ninefold/Runtime/Presentation/FrontiersPlaytest.cs")
wildlife=source("Assets/Ninefold/Runtime/Presentation/FirstEncounterBattleArt.cs")
ashbound=source("Assets/Ninefold/Runtime/Core/Content/AshboundRosterMotion.cs")
battle=source("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
bond_tests=source("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")
enemy_tests=source("Tests/Ninefold.Core.Tests/FirstEncounterSculptsTests.cs")
def require(text,fragment,why):
    assert fragment in text, why
require(studio,"internal void Tick(", "Roster live animation missing")
require(studio,"view.Rig.Pose(", "Roster must pose the same source-weighted battle rig")
require(studio,"1f / 12f", "Roster studio redraw budget missing")
require(studio,"LastRenderedAt = unscaledTime", "Roster animation throttle missing")
require(ui,"rosterStudio.Tick(inspectedUnit, Time.unscaledTime)", "Collection page must drive animation")
require(ui,"page == Page.Collection", "Offscreen roster redraw must be excluded")
require(rig,"plan.Kind==Bond.LivingVeil&&b==Body", "Olyra source-body motion missing")
require(rig,"strider&&b==Body", "Ilyth four-contact weight response missing")
require(rig,"if(b==Tail)", "Legless Vaskel tail motion missing")
require(rig,"if(b>=FirstLimb)", "Source-based planted contacts must remain")
require(wildlife,"float balance=moving?", "Wildlife tail balance motion missing")
require(wildlife,"Bones[2].localRotation", "Wildlife source tail pivot unused")
require(ashbound,"public static QuietPose Rest(", "Enemy role quiet profiles missing")
require(battle,"AshboundRosterMotion.Rest(", "Enemy battle idle not using role profiles")
require(bond_tests,"PlayableLivingMotion", "Bond motion regression tests missing")
require(enemy_tests,"RosterQuietMotion", "Enemy neutral pose regression tests missing")
print("PASS source rigs, Collection studio animation budget and enemy role-motion integration")
print("NOTE native Unity compile, finished animation quality, 60fps and iPhone GPU are unverified")
