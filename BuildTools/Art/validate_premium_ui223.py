#!/usr/bin/env python3
"""PR223 native shell source contract: UX polish and GitHub Actions recovery.

This does not replace a Unity Editor compile or guarantee that GitHub will
actually schedule a runner (billing/organization Actions settings are external).
"""
from pathlib import Path

root=Path(__file__).resolve().parents[2]
def read(path):return (root/path).read_text(encoding="utf-8")
ui=read("Assets/Ninefold/Runtime/Presentation/FrontiersPlaytest.cs")
styles=read("Assets/Ninefold/Resources/Home/PremiumUI223.uss")
meta=read("Assets/Ninefold/Resources/Home/PremiumUI223.uss.meta")
workflow=read(".github/workflows/repository-checks.yml")
def require(condition,description):
    if not condition:raise AssertionError(description)

require('Resources.Load<StyleSheet>("Home/PremiumUI223")' in ui
        and '.root.player-experience-mode' in styles and 'guid:' in meta,
        "New premium layer must be a real loadable Unity Resources asset")
require('showResultDetails' in ui and
        'showResultDetails=!showResultDetails' in ui and
        'if(showResultDetails)' in ui,
        "Unit results progress must be optional instead of overwhelming default results")
require('"VIEW UNIT PROGRESS  +"' in ui and
        '"HIDE UNIT PROGRESS  −"' in ui and
        'results-disclosure-223' in styles,
        "The results detail disclosure must be legible and interactive")
require('menu.ClaimRewards(attempt);' in ui and
        'menu.ReturnToSelection(attempt);' in ui and
        'menu.AbandonBattle();' in ui and
        'showResultDetails=false;' in ui,
        "Result claiming, transition, abandoning and detail-reset must remain safe")
require('results-shortcuts-223' in ui and
        'results-shortcut-223' in styles and
        'LeaveResults(attempt, Page.Collection)' in ui and
        'LeaveResults(attempt, Page.Battles)' in ui and
        'LeaveResults(attempt, Page.Home)' in ui,
        "Post-battle navigation must retain all core destinations")
require('showSquadHelp=!showSquadHelp' in ui and
        'squad-guidance-223' in ui and
        'showSquadHelp' in ui and
        'menu.SetSquad(squad);' in ui and
        'menu.Start(plan);' in ui,
        "Squad help is optional; squad membership and deployment remain core-owned")
require("showDeveloperTools" in ui and
        'BuildDiagnostics(tools);' in ui and
        'Save' not in styles,
        "Developer profile access and diagnostics must remain independent")
require("workflow_dispatch:" in workflow and
        "branches: [main, 'feature/**', 'fix/**']" in workflow and
        "pull_request:" in workflow and
        "validate_premium_ui223.py" in workflow,
        "Required CI must run on pull requests, branch pushes and manual dispatch")
require("validate_unity_compile_regressions219.py" in workflow and
        "validate_unit_motion_combat_fx222.py" in workflow and
        "dotnet run --project Tests/Ninefold.Core.Tests/Ninefold.Core.Tests.csproj" in workflow,
        "Restore CI triggers without removing existing Core/Unity-source checks")
print("PASS PR223 squad/result/help UI, safe progression, developer access and three CI trigger paths")
print("NOTE GitHub runner startup and actual Unity Editor compilation remain unverified")
