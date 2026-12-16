#!/usr/bin/env python3
"""PR216 regression contracts for in-game playtest navigation and reports.

Source integration only; Unity UI compilation and device playthrough remain
independent signoff gates. A dry-run of these checks must pass in CI.
"""
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
def source(path):
    return (ROOT/path).read_text(encoding="utf-8")

shell=source("Assets/Ninefold/Runtime/Presentation/FrontiersPlaytest.cs")
diagnostics=source("Assets/Ninefold/Runtime/Presentation/FrontiersPlaytest.Diagnostics.cs")
scene=source("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
modes=source("Assets/Ninefold/Runtime/Core/Content/WorldFiveModeExpansion.cs")

def require(ok,why):
    if not ok:raise AssertionError(why)

navigation=source("Assets/Ninefold/Runtime/Core/Content/FrontiersMenuNavigation.cs")
require("bool topLevel = Nav.IsPrimary(page) && !unitDetail;" in shell and
        "page==Page.OtherModes" in navigation and
        "MainTabs = { Page.Home, Page.Battles, Page.OtherModes, Page.Collection }" in shell,
        "Missions must be a true sibling tab, not a nested back-only view")
require('Page.OtherModes => "Missions"' in navigation and
        '"HORDE · PATHWEAVE · WORLD COLLISION"' in shell,
        "The Missions top-level tab needs a coherent name and explanatory header")
require('"The Fractured Meridian' in shell and 'CampaignName(selectedCampaign)' in shell,
        "World Five identity must remain on World Five campaign content")
# PR224 consolidates disabled reasons into one touch-visible HUD status row.
# Accept the original per-ability label or the compact aggregated equivalent,
# but reject hover-only tooltips without any visible rendering path.
touch_visible_reasons = (
    'Text(controls,title + " · " + readiness,' in shell or
    ('unavailable.Add(title + " · " + readiness);' in shell and
     'if (ready && unavailable.Count > 0)' in shell and
     'Text(controls, string.Join("    /    ", unavailable),' in shell)
)
require('if (ready && !a.CanSelect)' in shell and
        'string readiness=AbilityReadiness(a,active);' in shell and
        touch_visible_reasons,
        "Disabled ability reasons must be visible on touch, not hover-only")
require('WorldFiveModeExpansion.TryGetAny(definition.Id,out var modeStage)' in shell and
        '"PLAY STYLE · Defend through six waves' in shell and
        '"PLAY STYLE · Your route decisions persist' in shell and
        '"PLAY STYLE · Coordinate a larger squad' in shell,
        "Briefings must communicate each mode's distinct active gameplay")
require('var nextPlayable=stages.Select(' in shell and
        'm!=null && m.Available && !m.IsReplay' in shell and
        'MissionName(nextPlayable.Definition.Id)' in shell and
        '"LOCKED · PROGRESS THROUGH WORLD FIVE TO UNLOCK"' in shell,
        "Playable/locked/replay indicators must derive from current mission state")
require('if(mission.Available)' in shell and
        'WorldFiveModeExpansion.Consequence(menuView.Progress)' in shell and
        'WorldFiveModes.ChosenPath(menuView.Progress)' in shell,
        "Locked launches must remain inaccessible and Pathweave consequence visible")
require('System.IO.Path.GetFileName(savePath.TrimEnd(' in diagnostics and
        'report.AppendLine("Profile: " + profileId' in diagnostics and
        'report.AppendLine("World Five: " + worldFiveSlice' in diagnostics and
        '" | Extended campaign: " + wildlifeStudy' in diagnostics,
        "A bug report must name the actual active profile without local absolute paths")
require('report.AppendLine("Profile: AbstractPlaytest-v1 | Initialized: "' not in diagnostics,
        "A hardcoded legacy profile hides actual World Five bug reproduction")
require('if (!string.IsNullOrEmpty(path))' in diagnostics and
        'text.Replace(path, "<local path>")' in diagnostics and
        'Application.persistentDataPath' in diagnostics and
        'Application.temporaryCachePath' in diagnostics,
        "Diagnostic local-path redaction must remain")
require('BuildDiagnostics(diagnosticsScroll);' in shell and
        'if (diagnosticErrors.Count == 5) diagnosticErrors.Dequeue();' in diagnostics,
        "Fatal errors must retain bounded, copyable diagnostics")
require('menu.AbandonBattle();' in shell and
        'if (menu.Read().Phase != MissionFlowPhase.Selection)' in shell and
        'savePath=Path.Combine(Application.persistentDataPath,"WorldFiveNativeEcology-v2")' in shell,
        "Saved battles and campaign profiles may not silently switch")
require('modelImpactSignalled=true;' in scene and
        'modelAttackSignalled=true;' in scene,
        "Already committed battle cues must not be modified")
require("Horde" in modes and "Pathweave" in modes and "WorldCollision" in modes,
        "Existing canonical mode identities must remain active")
print("PASS PR216 live UI, three-mode briefing, save-safe navigation and accurate diagnostic source gates")
print("NOTE Unity compilation, portrait touch usability and native iPhone playtest are not validated by this script")
