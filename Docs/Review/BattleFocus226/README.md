# PR #226 — Battlefield Focus, Selection and Objective Readability

## Why this pass
The 3D roster, environments and combat visuals now have a real starting point, but the mobile tactical view still asks the player to infer which unit is active, which other unit is inspected, and which objective can be used right now. This pass strengthens those distinctions without further cluttering menus or adding combat buttons.

## New scene-owned visual language
- **Active actor:** a restrained second open-center ring beneath the actual active unit provides a gently breathing, slowly rotating selection cue.
- **Inspection:** a separate white quiet ring follows the currently inspected eligible unit and never competes with the active unit.
- **Actionable objectives:** the first active, visible objective that the authoritative planning view says can be interacted with gets a small gold beacon at the real marker's ground position. Merely nearby, locked, completed and future-stage objectives do not receive this cue.
- **Safe presentation:** uses the pre-existing shared marker-ring mesh and pooled materials. No extra mesh asset, particle emitter, collider, light or gameplay target; only the three small scene-owned ring renderers are added.
- **Motion:** independently timed, low-amplitude scale/rotation improves visibility at battle-camera distance without shaking the camera or displacing the unit.

## Guardrails
- Core continues to own turn selection, target validity, objective readiness, all positions and mission completion.
- Save data, mission definitions, canon models and campaign content are unchanged.
- Indicators are explicitly hidden when battle playback starts or the screen closes, and rebuilt from live state at the next interaction frame.
- Neutral / unapproved world scenery, battle bounds, movement and pathfinding remain unchanged.

## Manual Unity testing
1. Open Unity 6.3 LTS; check **Console for red compiler errors** before entering Play mode.
2. Enter a World Five encounter. The active unit should have a readable cyan double-rim with quiet movement.
3. Tap a different ally or enemy once: its white inspection rim should be independent of the active cyan rim.
4. Open an interactable objective (rescue pickup, rally marker, or other interaction). The gold objective cue should appear only when the game's planning rules say it is actionable; changing stages must move it to the new real objective.
5. Confirm the rings never block tapping a unit, objective or map location. Abilities, double-tap attacks, Confirm/Cancel and End Turn must remain unchanged.
6. Finish, reload or background a battle while action playback is in progress; no stale rings should persist over the next scene.
7. Assess ring visibility at iPhone 14 battle-camera scale and note whether the gold/cyan/white differentiation is clear under varying battlefield light.

## CI
`BuildTools/Art/validate_battle_focus226.py` is included in the Repository checks workflow alongside all existing Windows/Ubuntu Core checks and prior Unity-source regression tests. A green source-check run **does not** prove Unity Editor compilation or iPhone visual quality. This PR should not be merged until its own required GitHub runs succeed.
