#!/usr/bin/env python3
"""PR220 player-facing Unity shell contracts.

These source checks protect the original save/profile behavior while the
normal UI hides development-only controls. They do NOT claim Unity native
compilation or device visual quality.
"""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
ui=(root/"Assets/Ninefold/Runtime/Presentation/FrontiersPlaytest.cs").read_text(encoding="utf-8")
uss=(root/"Assets/Ninefold/Resources/Home/PlayerShell220.uss").read_text(encoding="utf-8")
meta=(root/"Assets/Ninefold/Resources/Home/PlayerShell220.uss.meta").read_text(encoding="utf-8")
def require(test, message):
    if not test:raise AssertionError(message)

# A new opening should select the same authoritative World Five V2 save;
# an unfinished original battle/result must never be implicitly abandoned.
require("if (menu.Read().Phase == MissionFlowPhase.Selection)" in ui and
        "OpenWildlifeAt(Page.Home);" in ui and
        "OpenProfile();" in ui, "Default campaign launch must preserve unfinished legacy flows")
require('savePath=Path.Combine(Application.persistentDataPath,"WorldFiveNativeEcology-v2")' in ui,
        "Do not fork existing World Five saves")
require("menu.AbandonBattle();" in ui and
        "battleExitPrompt = true" in ui and
        "ClaimRewards(attempt)" in ui, "Resuming / forfeiting and claims must remain explicit")
require("if (wildlifeStudy && !showDeveloperTools &&" in ui and
        "id != WorldFivePlayableSlice.CampaignId" in ui,
        "Incomplete transfer/fixture campaigns must not appear as full consumer campaigns")

# The normal Home screen must not construct test-profile launch buttons.
home=ui.split("private void BuildHomeScreen()",1)[1].split("private static void HomeIcon",1)[0]
settings=ui.split("private void BuildSettings(",1)[1].split("private static string AbilityName",1)[0]
require("OpenCampaignPrototypeFromHome" not in home and
        "OpenEncounterVarietyFromHome" not in home and
        "OpenActOneFromHome" not in home and
        'SelectMission("fixture-mixed")' not in home,
        "Remove competing development paths from visible Home")
require("OpenCampaignPrototypeFromHome" in settings and
        "OpenEncounterVarietyFromHome" in settings and
        "OpenActOneFromHome" in settings and
        'SelectMission("fixture-mixed")' in settings and
        "if(showDeveloperTools)" in settings,
        "All legacy testing workflows must be retained in disclosed developer tools")
require("BuildDiagnostics(tools);" in settings and
        "BuildDiagnostics(diagnosticsScroll);" in ui,
        "Developer and fatal diagnostics must remain usable")
require("showDeveloperTools=!showDeveloperTools" in settings and
        'root.EnableInClassList("player-experience-mode", !showDeveloperTools);' in ui,
        "Developer tools disclosure must control the player-facing shell")

# On normal phones, the Modes page presents one next step per mode while
# hiding the exhaustive stage list behind an explicit interaction.
modes=ui.split("private void BuildOtherModes(",1)[1].split("private void BuildSettings(",1)[0]
require("var primaryStage=nextPlayable ??" in modes and
        "m!=null && m.Available" in modes and
        "var deploy=Button(card," in modes and
        "SelectMission(nextId)" in modes and
        "!readOnly" in modes,
        "Mode card must use Core availability and saved-battle read-only gate")
require("if(expanded)" in modes and
        "expandedModeDetails=expanded?" in modes and
        "if(mission.Available)" in modes,
        "Exhaustive stages must require expansion and never launch locked missions")
require("WorldFiveModeExpansion.Consequence(menuView.Progress)" in modes and
        "WorldFiveModes.ChosenPath(menuView.Progress)" in modes,
        "Pathweave decisions and persisted consequences must stay visible")

require('Resources.Load<StyleSheet>("Home/PlayerShell220")' in ui and
        ".root.player-experience-mode" in uss and
        "mode-disclosure-220" in uss and
        "player-dev-toggle-220" in uss and
        "guid:" in meta, "Premium menu style must import as a real Unity resource")
print("PASS PR220 consumer lobby, preserved saves, hidden developer tools, compact safe mode cards")
print("NOTE Unity editor import, iPhone layout and battle visuals are separate native QA gates")
