# PR #217 — Final World Five playtest stabilization

This PR fixes two concrete interruption/recovery risks in the live Unity integration. It does not claim a fully tested native iOS build or a completed professional game.

## Fix 1 — focus and pause are independent
Unity can emit application pause and focus callbacks in either order. The old playtest called `Reload()` immediately on `OnApplicationPause(false)` and separately toggled `suspended` using `OnApplicationFocus`. That could reopen the saved game while focus was still lost, or leave the UI unsuspended when the app remained paused.

`PlaytestResumeGate217.Evaluate` is an engine-independent, testable policy used by the actual host. It treats either pause **or** focus loss as a suspended session, and requests exactly one restore only when both have recovered. All previous accepted game commands are already persisted; transient previews and unfinished art playback must not become new actions.

## Fix 2 — interrupted art playback is not a gameplay action
The old `Reload` stopped the coroutine but did not explicitly clear the `PlaytestBattlefield` animation state, camera impulse, particles or cached move/attack model gestures. The new path stops the coroutine, calls the battlefield's existing safe `Hide` reset, discards stale input/view references, and then reopens the last saved authoritative state. `Refresh` re-shows the current battlefield from Core.

The final `CompleteAnimation` acknowledgement now passes through the existing `Guard` fatal-diagnostics boundary. If an expired session rejects acknowledgement, it cannot leave a silent coroutine exception that permanently locks input.

## Automated regression
- New `PlaytestResumeGate217` Core code and Unity .meta file.
- Executable test in `FirstEncounterSculptsTests.cs` covers pause-first, focus-first, both-signals re-entry, duplicate callbacks and no-pending-reload cases.
- `BuildTools/Art/validate_playtest_stabilization217.py` verifies actual Unity host wiring, cosmetic reset, guarded completion, real Horde/Pathweave/World Collision Core gates, saved result receipts and explicit battle abandonment.
- Required GitHub repository checks run the source gate and original executable Core tests on Windows/Ubuntu.

## Manual playtest matrix
| Scenario | Expected result |
| --- | --- |
| Start full World Five route | Home leads to the correct saved campaign and briefing |
| Start normal mission and switch away from Unity | No command plays while unfocused; return resumes the last committed state |
| Interrupt a movement/attack animation | No stuck screen, camera shake or ghost effect; accepted damage/movement occurs once |
| Pause/resume twice or focus/pause in opposite orders | Exactly one recovery after both foreground signals are restored |
| Open a saved encounter | Resume/finish explicitly; campaign and mode launches respect existing locks |
| Complete rescue/hold/stabilize mission | Mission reaches results; claim once; follow-up mission/menu is accessible |
| Horde | Surviving squad state persists across waves, score reflects real clear progress |
| Pathweave | Persistent choice cannot be bypassed by a reload |
| World Collision | Campaign/Apex and squad gates remain enforced |
| Units/Collection | Character preview and unit upgrades render correctly, save once |
| Force an error during presentation | Fatal diagnostics can still be copied and no save files are silently reset |

## Remaining native gates
GitHub's Core/.NET and source validators do not compile Unity Presentation or play an iPhone build. After merging, perform one end-to-end Unity 6000.3.21f1 playthrough and capture a diagnostics report for anything that looks wrong. Native touch, camera safe areas, graphics, loading, performance and subjective model fidelity remain to be evaluated.
