#!/usr/bin/env python3
"""PR217 end-to-end playtest reliability source wiring.

The native Unity presentation assembly cannot be executed by this CI job;
the linked pure Core interruption policy is tested by the executable
Windows/Ubuntu test suite. This guard verifies the actual Unity event
handlers call it and that existing campaign/mode flow isn't bypassed.
"""
from pathlib import Path

root=Path(__file__).resolve().parents[2]
def read(path):return (root/path).read_text(encoding="utf-8")
ui=read("Assets/Ninefold/Runtime/Presentation/FrontiersPlaytest.cs")
policy=read("Assets/Ninefold/Runtime/Core/Content/PlaytestResumeGate217.cs")
tests=read("Tests/Ninefold.Core.Tests/FirstEncounterSculptsTests.cs")
field=read("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
modes=read("Assets/Ninefold/Runtime/Core/Content/WorldFiveModeExpansion.cs")
def check(ok,message):
    if not ok:raise AssertionError(message)

check("public static Decision Evaluate(bool previouslySuspended," in policy and
      "bool suspended=paused||!focused;" in policy and
      "previouslySuspended&&!suspended&&restorePending" in policy,
      "Resuming must require both focus and pause recovered and a pending restore")
check("PlaytestResumeGate217.Evaluate(suspended," in ui and
      "appPaused,appFocused,reloadAfterInterruption" in ui and
      "if (!decision.Restore) return;" in ui,
      "Real Unity lifecycle must use the tested pure gate")
check("private void OnApplicationPause(bool paused)" in ui and
      "private void OnApplicationFocus(bool focused)" in ui and
      "UpdateInterruption();" in ui,
      "Both iOS and editor foreground signals must converge")
check("if (suspended)" in ui and
      "reloadAfterInterruption = true;" in ui and
      "lastTapUnitId = null;" in ui,
      "Interruptions must disable touch and invalidate double-tap state")
check("if (playback != null) { StopCoroutine(playback); playback = null; }" in ui and
      "field?.Hide();" in ui and
      "input = null; battleView = null;" in ui and
      "menu.Open();" in ui,
      "Reload must stop visual playback, discard stale Core input and reopen the committed save")
check("Guard(() => input.CompleteAnimation(result.AnimationId));" in ui and
      "playback = null; dirty = true;" in ui and
      "if (error != null) { Guard(() => throw error); yield break; }" in ui,
      "Animation completion and iterator failures must be handled without silent input lock")
check("PlaytestForegroundRecovery217" in tests and
      "PlaytestResumeGate217.Evaluate(true,true,true,true)" in tests and
      "PlaytestResumeGate217.Evaluate(true,false,true,true)" in tests,
      "Execute pause-first, focus-first and no-double-reload test cases")
check("isActionPlayback=false;" in field and
      "impactLight.enabled=false; cameraImpulse=Vector2.zero;" in field and
      "world.SetActive(false)" in field,
      "Cancelling animation must reset impact effects and camera recoil")
check("WorldFiveModeExpansion.HordeRunId" in ui and
      "WorldFiveModes.ChosenPath(menuView.Progress)" in ui and
      "WorldFiveModeExpansion.IsModeMission" in ui and
      "WorldFiveModeExpansion.Available" in modes,
      "Horde, Pathweave and World Collision progression must remain connected")
check('menu.ClaimRewards(attempt);' in ui and
      'menu.ReturnToSelection(attempt);' in ui and
      "menu.AbandonBattle();" in ui,
      "Result claims, transitions and explicit abandon must retain Core ownership")
print("PASS PR217 dual-signal foreground recovery, playback cleanup, and existing mode/save contracts")
print("NOTE Unity editor/device compilation, input, graphics and user playthrough remain manual acceptance gates")
