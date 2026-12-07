#!/usr/bin/env python3
"""Unity CS0246 regression guard for World Five scenery.

Core tests compile independently of Unity; this presentation source check
protects the namespace boundary found by the first Unity Editor import.
It does not certify full Unity compilation.
"""
from pathlib import Path

root=Path(__file__).resolve().parents[2]
scenery=(root/"Assets/Ninefold/Runtime/Presentation/WorldFiveSceneryKit.cs").read_text(encoding="utf-8")
art=(root/"Assets/Ninefold/Runtime/Core/Content/BattlefieldArtPlan.cs").read_text(encoding="utf-8")
presentation=(root/"Assets/Ninefold/Runtime/Presentation/Ninefold.Presentation.asmdef").read_text(encoding="utf-8")
import json

assert "public static class BattlefieldArtPlan" in art, "Core terrain plan definition missing"
assert "namespace Ninefold.Core.Content" in art, "Core terrain plan namespace changed"
assert "using Ninefold.Core.Content;" in scenery or "using BattlefieldArtPlan=Ninefold.Core.Content.BattlefieldArtPlan;" in scenery, (
    "WorldFiveSceneryKit references BattlefieldArtPlan without importing its Core namespace"
)
assert "BattlefieldArtPlan.Scene scene" in scenery and "BattlefieldArtPlan.Mood.Neutral" in scenery, (
    "Scenery must continue using the actual Core terrain plan and mood gate"
)
assert "Ninefold.Core" in json.loads(presentation)["references"], (
    "Unity presentation assembly must explicitly reference the Core assembly"
)
print("PASS Unity CS0246 BattlefieldArtPlan namespace and assembly reference regression")
print("NOTE complete Unity Editor compilation requires running Unity 6000.3.21f1")
