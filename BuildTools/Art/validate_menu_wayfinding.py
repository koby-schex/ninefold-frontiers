#!/usr/bin/env python3
"""Verify live Unity menu wiring, without claiming an Editor or device run."""
from pathlib import Path

root = Path(__file__).resolve().parents[2]
def read(path):
    return (root / path).read_text(encoding="utf-8")

source = read("Assets/Ninefold/Runtime/Presentation/FrontiersPlaytest.cs")
css = read("Assets/Ninefold/Resources/Home/MenuWayfinding.uss")
workflow = read(".github/workflows/repository-checks.yml")

def require(condition, why):
    if not condition:
        raise AssertionError(why)

require("if (menu.Read().Phase == MissionFlowPhase.Selection)\n                    OpenWildlifeAt(Page.Home);" in source and
        "OpenWildlifeAt(Page.OtherModes)" in source,
        "Normal startup should land on Home; the Missions bridge must stay on Missions")
require("Nav.Back(page, briefingParent, guideParent, unitDetail)" in source and
        "Nav.ActiveTab(page, briefingParent)" in source and
        "briefingParent = Nav.BriefingParent(page, definition.IsCampaign," in source,
        "Back targets and active tabs must share the tested route policy")
require("missionWindow = missionListReturnWindow;" in source and
        "menuReturnOffset = missionListReturnOffset;" in source and
        "menuReturnOffset = modesReturnOffset;" in source and
        "menuReturnOffset = rosterReturnOffset;" in source and
        "RestoreMenuScroll(scroll, scrollOffset);" in source and
        "scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(OnGeometry);" in source,
        "Back to long parent lists must restore the previous view")
require("unit-profile-back" not in source and "mission-path-back" not in source and
        "if (renderedOffer)\n                {\n                    menu.Collection.Cancel();\n                    return;" in source,
        "Remove duplicate Back buttons and cancel pending offers before leaving profile")
require("Nav.TabChangesPage" in source and "menu-missions-glyph" in source and
        ".menu-tab-indicator" in css and ".root.short-home.primary-tab-mode" in css and
        "white-space: nowrap;" in css and "Screen.safeArea" in source and
        "!showDeveloperTools" in source,
        "Retain safe areas, distinct tab labels, compact chrome and developer disclosure")
require('Resources.Load<StyleSheet>("Home/MenuWayfinding")' in source and
        "validate_menu_wayfinding.py" in workflow,
        "Load styles in the real Unity shell and validate wiring in CI")
print("PASS Home entry, context-sensitive Back, fitted nav, and saved list view wiring")
