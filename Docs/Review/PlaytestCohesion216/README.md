# PR #216 — World Five playtest cohesion and bug-report readiness

## What changed
- **Missions is now a true sibling tab** with the same full-width header pattern as Home/Campaigns/Units/Settings instead of a nested-looking navigation bar.
- **World Five full campaign branding** shows `THE FRACTURED MERIDIAN` rather than the old "opening study" label.
- **Mode briefings** now say how each mode plays: Horde's continuous six-wave defense, Pathweave's persistent branching consequences, and World Collision's multiple-front squad positioning. These are presentation-only descriptions of existing rules, not new modes or canon.
- **Missions mode cards** show the next actually available encounter when appropriate; a fully cleared mode is marked replay-ready, while a progression-gated mode is marked locked. Status is calculated from the live menu mission state. No unlocks are bypassed.
- **Battle ability dock** now shows the reason a disabled Main or Signature command cannot be used (when it is the player's actionable turn), rather than hiding important information exclusively in a mouse-hover tooltip. Normal attack remains the established double-tap unit command.
- **Diagnostics now identify the active saved profile** from its directory leaf name, and identify whether the current playtest is the extended World Five campaign, opening slice, Act One, or encounter study. Previously every bug report misleadingly claimed `AbstractPlaytest-v1`. The report still has path redaction, only read-only state and no uploaded saves.

## What deliberately did not change
Damage, action order, attack timing, double-tap semantics, pathfinding, save data, profile switching, campaign unlock requirements, tutorial/canon details, artist assets and battle effect amounts remain untouched. An active saved battle must still be completed or explicitly ended before choosing another profile. Passive remains informational and cannot be used as a new attack.

## First-session acceptance checklist
1. Pull the merged branch; in Unity 6000.3.21f1 open `Ninefold > Playtest > Launcher` and start the existing scene at 540 × 960 portrait.
2. From Home choose the World Five 100-mission campaign. Confirm Missions is a **top-level** tab with the same header scale as Campaigns, Units and Settings.
3. Open a mission briefing then Squad. Back, Cancel, Deploy, Resume and return to Home must not lose the current mission or profile.
4. Start a battle, examine an unavailable Main/Ultimate: its specific `cooldown`, `condition needed` or `already used` reason should appear without requiring mouse hover.
5. Complete a mission and claim rewards; confirm the next available campaign mission and modes are unchanged.
6. In Missions inspect Horde, Pathweave and World Collision cards. Check their distinct gameplay explanations, meaningful `NEXT READY`/replay/locked status, and that locked missions never launch.
7. From Settings open diagnostics in the native World Five profile. Check **Profile: WorldFiveNativeEcology-v2** and **Extended campaign: True**, then copy the report. Avoid sending any accidental personal information shown inside Unity errors.
8. Resume an interrupted battle, verify the active state returns, and confirm diagnostics display the relevant mission and round.

## Verification boundaries
- Added `BuildTools/Art/validate_playtest_cohesion216.py` to required repository CI, alongside all established Windows/Ubuntu engine-independent Core and art-source validation.
- Unity Presentation assembly compilation, real touch handling, 3D renders, safe-area layout and iPhone GPU performance cannot be certified by a source-only checker and remain native playtest work.
- Keep PR draft until GitHub actions turn green. A green Core suite does not constitute native Unity import/device testing.
