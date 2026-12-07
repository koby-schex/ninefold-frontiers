# Playtest-ready first expedition — PR #215

This is a navigation and readability pass, not a final-art or release build.

## The player-facing first five minutes

1. Pull latest `main` in GitHub Desktop, open existing project using Unity **6000.3.21f1** and choose **Ninefold > Playtest > Launcher > START / RESUME PLAYTEST**. Set a portrait Game view (540 × 960 baseline).
2. Home's primary action on the original abstract profile is now **BEGIN WORLD FIVE CAMPAIGN**. It uses the established `WorldFiveNativeEcology-v2` save folder, leaving the older abstract and experimental profiles in place.
3. Read the short **FIRST EXPEDITION** orientation or use **OPEN QUICK GUIDE**, which opens the existing Settings page with practical first-session instructions.
4. From the extended World Five campaign path, choose an unlocked mission, review the briefing, choose a legal squad and deploy. Inspect units, use movement and abilities, complete objectives, claim rewards.
5. Review the unit models in Collection/Units. Open **Missions** for Horde, Pathweave and World Collision. Their existing progression locks and offline saves remain unchanged.
6. For a bug, capture **Playtest diagnostics** in Settings, add the last action and expected/actual behavior, and paste the report to your development chat. A screenshot is helpful for graphic issues.

## Identity and presentation goals

- Existing **NINEFOLD / FRONTIERS** wordmark, approved World Five sanctuary, gold/silver-violet accents, typography, compact portrait nav and UI buttons are preserved.
- The start action enters the flagship playable World Five route instead of funneling players into the abstract engineering fixture.
- One concise, subordinate guide provides a recognisable expedition/tactical-game orientation without adding new fictional lore, planet art, badges or UI clutter to the actual battle.
- Mode introductions describe actual playable loops and locked progression, rather than promising features not implemented.

## Regression and save rules

- **Resume active battle** and **collect unclaimed rewards** still win over the first-run shortcut.
- The first-run World Five route is offered only when there is no current battle or unclaimed completion reward. It calls the existing guarded `OpenWildlifeFromHome` method.
- Existing profile folders, reward claims, saved combat, setup tooling, game modes, campaign content, roster ownership and UI combat input remain untouched.
- No default save deletion, migration, grant, forced tutorial or automatic mode reset.
- BuildTools contract `validate_playtest_first_run215.py` is now included in the required repository checks.

## Playtest acceptance

| Area | Check |
|---|---|
| Start | From old abstract Home, the primary gold action opens the 100-mission World Five path |
| Save | Native World Five progress resumes on reopening; old prototype profile is retained |
| Battle | Main Home CTA says Resume when a battle is active, not start or reset |
| Reward | Unclaimed campaign reward remains a higher-priority CTA |
| Navigation | Home Settings shortcut and Guide button reach the same Settings page |
| Modes | Missions describes Horde, Pathweave and World Collision with actual progression gates |
| Visual | At 540×960 and iPhone 14 resolution, text wraps inside buttons and guide cards; no overlap with bottom tab bar |
| Diagnostics | Settings continues to offer Copy of read-only report |

**Outstanding:** editor assembly compile, portrait and safe-area screenshot review, native iOS/TestFlight availability and real device 3D/animation quality remain separate validation gates. Automated Core tests are not equivalent to an actual installed Unity build.
