# PR #224 — Focused tactical HUD clarity and action readability

## The problem
On the first playtest, the 3D battlefield was playable but the tactical interface felt visually busy. At battle camera scale, the existing footer can show a long enemy threat readout and multiple disabled ability explanations at once, competing with health, actual player actions and target feedback.

## Player-visible changes
- **Active unit:** labels now explicitly distinguish `ACTION READY` versus `ACTION SPENT`.
- **Inspected enemy:** the fixed dock shows its name, health, armor, basic attack and short threat role. The **long enemy threat readout is available in the existing details overlay** (tap the small information button); no enemy information is discarded.
- **Unavailable abilities:** reasons are combined into one compact line rather than several stacked alerts. Existing disabled buttons and ability tooltips are unchanged.
- **Committed action:** pending confirmation continues to use explicit `CONFIRM` and `CANCEL`; the guidance copy is clearer.
- **Appearance:** `TacticalHUD224.uss` loads after the existing styles and is scoped to `.root.visual-hud-mode`. It refines readable status labels, inspected unit chips, contextual info and confirm/cancel contrast, without enlarging the dock or altering the fixed battlefield camera.

## Preservation
The code does not alter Core battle state, movement, initiative, targets, ability costs, double-tap normal attack, objective interactions, Horde, Pathweave or rescue-carrier movement. It does not affect 3D model rigging, materials, lighting, mesh collisions or save profiles.

## Validation
New `validate_tactical_hud224.py` is required by the repository check workflow and guards the ability/readiness label rules, inspection details, Core command wiring, double-tap attacks and rescue interactions. Existing checks are retained.

**Actions status:** At the time this PR was started, PR #223 was already merged but had no recorded workflow runs; the only visible PR #221 art job was still queued. A missing check is **not** a successful check. Keep this PR unmerged until the repository Actions checks actually run successfully. If no checks appear, investigate the repository Actions settings, spending limit/billing and GitHub runner availability. The workflow already includes pull-request, feature-branch push and manual-dispatch triggers, but these cannot override platform-side scheduling restrictions.

## Unity playtest after validation
1. Open in Unity 6.3 and confirm no Safe Mode compilation prompt.
2. Start a World Five encounter with two disabled abilities; confirm one compact explanation rather than repeated text.
3. Tap an enemy once to inspect its visible vitals, then expand the information overlay for the full enemy readout.
4. Double-tap the same enemy to attack. Confirm normal attack remains Core-authorized and target preview is honored.
5. Use a special attack and test Confirm/Cancel. Confirm no loss of control or viewport movement.
6. Play a rescue mission and verify that selecting the carrier and moving to the extraction zone remain intact.
7. Inspect compact HUD at an iPhone 14 portrait aspect ratio for clipped labels and touch overlap.

This is not a claim that the entire tactical UI or animated characters are now production-quality.
