# PR #220 — Player-facing shell and Ninefold menu visual foundation

## Goal
Make the existing playable 3D World Five route feel like an actual mobile game rather than a menu of disconnected QA profiles. No changes to Core rules, canon models, animations, save formats, or battle mechanics.

## Player-facing experience
- **Startup:** after loading the existing legacy profile, automatically open the established World Five `WorldFiveNativeEcology-v2` save when the legacy flow is at ordinary mission selection. **An unfinished legacy battle or unclaimed result is not switched away from.** All existing profile directories remain intact.
- **Home:** one recommended Continue/Resume/Claim/Begin action, a small How to Play link, and an explicit End Saved Battle button only when an encounter is active. The four primary tabs remain Home, Campaigns, Missions, Units.
- **Campaigns:** show the real World Five campaign by default. The provisional transfer study is not represented as a finished world campaign; developers can still inspect it through advanced controls.
- **Missions:** Horde, Pathweave and World Collision remain visible, but their long descriptions are concise. Each card presents a single next available battle or replay, and an All Encounters disclosure expands the complete roster. Locked missions remain locked; read-only saved-battle browsing cannot start another mission.
- **Settings:** reduced motion and practical instructions remain player-facing. A new **Developer Options** disclosure retains original playtest, ten-mission slice, encounter variety, Act One, quick combat, and diagnostic report actions without cluttering the normal flow. Opening advanced controls never migrates or deletes a profile.
- **Visual layer:** new `PlayerShell220.uss` loads last with a more deliberate dark mineral, gold and parchment palette, tighter screen headers, consistent cards, clearer mode actions and restrained navigation selection. Legacy fixture disclaimers are hidden in normal player-facing presentation only.

## Recommended manual QA after pulling PR #220
1. Launch normally at 540×960 portrait and confirm the first screen uses the existing World Five progress rather than showing an abstract QA save selector.
2. Start and save a World Five mission, quit the Editor, reopen and confirm **RESUME BATTLE** returns to that checkpoint.
3. Complete a battle, collect rewards once and visit Campaigns / Units / Missions. Test their bottom navigation and the top-level headers.
4. In Missions inspect each mode card, tap **ALL ENCOUNTERS**, confirm the correct list expands, and verify locked encounters cannot launch.
5. Check Settings → Developer Options. All old study/testing profile actions and diagnostics must still be accessible.
6. Verify a legacy saved battle or unclaimed result is never abandoned by the startup transition.
7. Inspect text wrapping, button sizing, safe areas, title hierarchy and contrast on an actual iPhone preview.
8. Confirm the same existing 3D models and combat behavior are present; **PR #221** is reserved for an intentional battlefield/atmosphere pass, and **PR #222** for animation/VFX fidelity.

## Build and review
- Core tests and repository source validations run on GitHub Windows/Ubuntu.
- Added `validate_player_shell220.py` to enforce the user-facing versus developer-only split, original saved-profile path, result/abandon gates, and mode unlocks.
- Core tests do not compile Unity `Ninefold.Presentation`; a clean Unity 6.3 Editor compile and device layout review are still mandatory. Do not represent source-validation success as a completed device playtest.
