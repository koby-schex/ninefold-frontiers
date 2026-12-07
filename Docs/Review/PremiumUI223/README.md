# PR #223 — Premium UI refinement and Actions visibility recovery

## Scope
Based on the first full Unity playtest, refine three still-dense screens rather than adding new game systems. Do not replace canonical 3D art, battle logic, saves or mission progression.

### Squad preparation
- Tighten the portrait roster cards, strengthen selected-unit contrast, and clarify Apex/squad capacity.
- Collapse detailed selection help behind **How to select units**. Full stat and ability inspection remains available on demand.
- Make the deploy dock report *Ready* or *Squad incomplete* with useful counts, without bypassing `menu.CanStart`.

### Results
- Reframe battle outcomes as **Expedition Result**, emphasizing victory/defeat and the reward claim.
- Collapse per-unit fragment details by default behind **View unit progress** to avoid stacking huge result lists.
- Offer a compact Units / Campaigns / Home footer after saving the result, retaining next-mission and replay navigation. Existing reward claims remain a one-time Core transaction.
- Keep detailed results accessible: no resources, progress, or actions are removed.

### Settings
- Condense the initial How to Play guidance into three practical instructions.
- Keep Developer Options, all older test profiles, and diagnostic report access in their existing disclosure.

### Visual consistency
- `PremiumUI223.uss` is a final-scoped palette/spacing layer applied after `PlayerShell220.uss`. It refines squad/readiness cards, results status, next-action buttons and touch-target sizes. It does not change battle 3D meshes, environment or hit-testing.

## Validation visibility repair
On December 7, 2026, PR #222 had **no GitHub Actions workflow runs** associated with its head commit, and the only visible PR #221 art workflow was queued. This is not evidence of passed tests.

`.github/workflows/repository-checks.yml` now retains `pull_request`, adds `push` for `feature/**` and `fix/**` branches (as well as `main`), and supports `workflow_dispatch` for manually launching the workflow. The new `validate_premium_ui223.py` protects result/roster state, visual resource loading and these triggers.

**Important limitation:** these trigger changes cannot fix Actions being disabled, depleted usage allowance, an account billing issue, a GitHub-side outage or an unavailable runner. The full Unity Presentation assembly is not yet compiled in CI. Do not merge solely on a green 'mergeable' GitHub status; inspect Actions/Checks and obtain successful validation.

## Manual checks
1. Open Unity 6.3 LTS after pulling; confirm a clean C# compile, with no Safe Mode prompt.
2. Open squad selection, test selected/locked/Apex states and the guidance disclosure; verify squad counts and deployment restrictions.
3. Complete a victory and a defeat. Confirm the result can only be claimed once, the unit progress disclosure opens, and navigation reaches all destinations after a saved result.
4. Review Settings and validate the compact controls guide; Developer Options and diagnostics should still work.
5. Review all screens on the iPhone 14 portrait aspect ratio, watching for text overflow and minimum touch areas.
6. Verify GitHub Actions workflows appear on PR and feature-branch pushes; if absent, check repository Settings → Actions and account billing / usage, as this cannot be diagnosed from source alone.
