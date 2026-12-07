#!/usr/bin/env python3
"""Guard against four Unity Presentation C# errors observed at first playtest.

Source contracts are deliberately whitespace-tolerant. Real Unity compilation
is still required for full language/Unity API verification, because the
repository's .NET test project only compiles Ninefold.Core.
"""
import re
from pathlib import Path

root=Path(__file__).resolve().parents[1]
battle=(root/"Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs").read_text(encoding="utf-8")
ui=(root/"Assets/Ninefold/Runtime/Presentation/FrontiersPlaytest.cs").read_text(encoding="utf-8")

def require(ok, message):
    if not ok:
        raise AssertionError(message)

# CS0136 — an inner local named target conflicted with the later
# out var target in the containing animation block.
require(not re.search(r"\bbool\s+target\s*=\s*pulse\?", battle),
        "CS0136: bonded impact target must not be named 'target'")
require(re.search(r"\bbool\s+isImpactTarget\s*=\s*pulse\?\.TargetId\s*==\s*before\.Id", battle),
        "Bonded impact flag must still reflect the committed target ID")
require(all(token in battle for token in (
    "isImpactTarget&&healed", "newlyDefeated && isImpactTarget",
    "isImpactTarget&&(damaged||effect?.Status?.Applies==true)")),
    "Replacing target flag must not alter shelter, defeat or hit cues")

# CS0103 — use a real battle objective snapshot rather than a nonexistent
# 'rescue' local to gate the optional rescue-exit convenience control.
require(not re.search(r"\brescue\?\.Rescued", ui),
        "CS0103: undefined rescue local still referenced")
require(re.search(r"\bcarryingForExtraction\s*=\s*b\.RescueCarrierId\s*!=\s*null", ui),
        "Missing saved carrier prerequisite")
require("o.Kind == ObjectiveKind.RescueAndExtract" in ui and
        "o.Rescued && o.Status == ObjectiveStatus.Active" in ui and
        "carryingForExtraction && b.Activation?.UnitId == b.RescueCarrierId" in ui,
        "Guide-to-exit must remain gated on real active rescue state and carrier turn")

# CS0120 — the display name helper depends on current world/profile state.
require(re.search(r"\bprivate\s+string\s+TargetSummary\s*\(", ui),
        "CS0120: target summary must be an instance method")
require(not re.search(r"\bprivate\s+static\s+string\s+TargetSummary\s*\(", ui),
        "CS0120: target summary may not be static")
require(re.search(r"\bstring\s+target\s*=\s*DisplayUnitName\s*\(preview\.TargetId\)", ui),
        "Target preview must retain real profile-aware unit naming")

# CS0128 — out var stage earlier in MissionName has method-block scope;
# a second out declaration with that name is illegal C#.
name_match=re.search(r"private\s+static\s+string\s+MissionName\(string id\)(.*?)private\s+void\s+OnDestroy",
                     ui,re.S)
require(name_match is not None, "Expected MissionName function not found")
mission_name=name_match.group(1)
require(re.search(r"TryGetAny\(id\s*,\s*out\s+var\s+stage\)", mission_name),
        "Preserve mode-specific mission labels")
require(re.search(r"TryNumber\(id\s*,\s*out\s+int\s+routeNumber\)", mission_name) and
        'return "Mission "+routeNumber' in mission_name,
        "CS0128: numbered route must use a distinct local name")
require(not re.search(r"TryNumber\(id\s*,\s*out\s+int\s+stage\)", mission_name),
        "CS0128: duplicate local stage still declared")

print("PASS: four observed Unity C# compile regressions (CS0136, CS0103, CS0120, CS0128)")
print("NOTE: an actual Unity Editor compile remains the required comprehensive check")
