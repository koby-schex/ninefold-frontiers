#!/usr/bin/env python3
"""PR215 first-play navigation contract.

This is a source integration guard, not a substitute for Unity runtime
compilation or touch-device screenshot review.
"""
from pathlib import Path

root=Path(__file__).resolve().parents[2]
read=lambda name:(root/name).read_text(encoding="utf-8")
ui=read("Assets/Ninefold/Runtime/Presentation/FrontiersPlaytest.cs")
home=read("Assets/Ninefold/Resources/Home/HomePolish.uss")
shell=read("Assets/Ninefold/Resources/Home/GameWideConsistency02.uss")

def check(ok,reason):
    if not ok:raise AssertionError(reason)

# The one-click route uses the same established, independently saved
# 100-mission campaign; no new profile is created or erased.
check('bool enterWorldFive = !active && claim == null && !wildlifeStudy;' in ui,
      "Only first-run selection may redirect the primary action")
check('actionLabel = "BEGIN WORLD FIVE CAMPAIGN";' in ui and
      'main = Button(panel, "", OpenWildlifeFromHome);' in ui,
      "First-run primary CTA must open the real World Five campaign profile")
check('savePath=Path.Combine(Application.persistentDataPath,"WorldFiveNativeEcology-v2")' in ui,
      "Existing native World Five save profile must remain unchanged")
check('if (menu.Read().Phase != MissionFlowPhase.Selection)' in ui and
      'menu=oldMenu; catalog=oldCatalog; savePath=oldPath;' in ui,
      "Profile switching must reject saved encounters and roll back on errors")
check('actionLabel = "RESUME BATTLE";' in ui and
      'actionLabel = "COLLECT REWARDS";' in ui and
      'actionLabel = "VIEW NEXT MISSION";' in ui,
      "Saved battles, rewards and returning campaign progress keep priority")
check('showDeveloperTools' in ui and
      'OPEN ORIGINAL PLAYTEST PROFILE' in ui and
      'QUICK COMBAT TEST' in ui and
      'OpenCampaignPrototypeFromHome' in ui,
      "Engineering-fixture and prototype paths must remain available under developer disclosure")
check('Text(orientation, "YOUR FIRST EXPEDITION", "eyebrow");' in ui and
      'guide.AddToClassList("playtest-guide-link");' in ui and
      'var guide = Button(orientation, "HOW TO PLAY  ›", OpenGuide);' in ui and
      'else if (page == Page.Guide) BuildGuide(scroll);' in ui,
      "The simplified first-play orientation must link directly to the guide")
check('Text(journey,"YOUR FIRST EXPEDITION","eyebrow");' in ui and
      'wildlifeStudy?(Action)(()=>Navigate(Page.Battles)):OpenWildlifeFromHome' in ui,
      "Guide must support both new and returning players")
check('FrontierMode.Horde,FrontierMode.Pathweave,FrontierMode.WorldCollision' in ui and
      'SAVED BATTLE · Finish the active encounter' in ui and
      'if(mission.Available)' in ui,
      "Mode selection must obey actual progression and saved-battle gates")
check(".world-five-playtest-entry" in home and ".playtest-guide-panel" in home and
      ".playtest-guide-card" in shell,
      "Home/guide must use scoped mobile presentation styling")
check('PlayerPrefs.SetInt("Ninefold.ReducedMotion"' in ui and
      "BuildDiagnostics(tools);" in ui,
      "Playtest diagnostics and accessibility controls must remain accessible")
print("PASS PR215 World Five primary play route, resumable profile and guided menu navigation")
print("NOTE native Unity UI layout, safe area, touch interaction and iPhone performance remain unverified")
