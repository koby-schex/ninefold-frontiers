# PR #229 — Species-specific combat performance

## Intent
The game has 3D model source rigs, but generic hit animation and weapon gestures make multiple species feel too similar. This PR makes *existing skeletal and presentation pivots* express the actual World Five roles during already-committed combat actions.

**This is not an additional gameplay system, not a new ability, and not a replacement for authored animation clips.** Core still owns every combat command, damage, move, target, win state and save.

## Changes

### Bonded creatures
New pure Core class `WorldFiveCombatPerformance229` supplies bounded species-specific **brace, strike, recovery, and reaction** visual envelopes while preserving the common `t=0.55` committed impact boundary. The live battle renderer now passes these through the existing source-weighted mesh/skeleton `PlayableBondBattleArt.Instance.Pose` instead of giving all four species the same sine attack pulse.

- **Great Strider / Ilyth** — deliberate forebody bracing and weighted release over its original four-contact source skeleton.
- **Burdenbeast / Tervan** — restrained, heavy action response over its original eight-support rig.
- **Riftwalker / Vaskel** — gliding, counterbalanced body and tail release. Its original legless anatomy remains absolutely unchanged.
- **Living Veil / Olyra** — lighter but sustained organic unfolding over the existing living form, with the already-authoritative healing/shelter presentation preserved.

These envelopes affect only existing source bones and morphs; no mesh topology, new limb, hitbox or simulation movement is created.

### Ashbound
All six existing role IDs now have a *separate* staged equipment-gesture profile, coupled to the existing layered action renderer. The Striker, Castigator, Wrecker, Seer and Witness show different visual emphasis. The pre-existing `AshboundRosterMotion.Sample` still owns actual distal joints, while these extra accents affect existing torso, head and arm transforms.

### Regression protection
- Real Windows/Ubuntu Core test cases added to `PlayableBondVisualTests.cs` and `FirstEncounterSculptsTests.cs`: zero action at rest, bounded visual poses, unique species profiles, valid roles, rejection of nonfinite timeline input, unchanged canonical limb counts, and fixed `0.55` impact transition.
- `validate_combat_performance229.py` added to Repository Checks to ensure the *real Unity battle renderer* calls the new profiles and does not change Core event timing, defeat logic, camera feedback or combat outcomes.
- Added Unity `.meta` for the new Core source script; existing saves and content are untouched.

## How to test in Unity 6.3 LTS
1. Pull the PR branch and open in Unity. **If Safe Mode or a red Console compile error appears, do not merge; report its path and line.**
2. Observe Great Strider, Burdenbeast, Riftwalker and Living Veil idle, move and perform an actual committed attack. They should no longer use identical attack motion curves.
3. Check Vaskel is still legless, hovering/gliding with body-tail counterbalance, and that Tervan's eight support legs remain grounded at tactical camera scale.
4. Check an actual healing ability on Living Veil: movement may unfold only the existing shelter form and must not assert an invented shield or extra effect.
5. Attack with several Ashbound roles. Confirm their existing equipment limbs gesture differently while results and target selection remain unchanged.
6. Play the same mission with reduced motion enabled. Ensure the short-circuited battle playback does not create floating visual parts or stale offsets.
7. Resume a saved battle and replay three or more missions. Verify no animation state leaks into subsequent battles.
8. Profile in iPhone 14 portrait; look for clipped feet, excessive lurching, camera obstruction or stutter.

## Validation limitations
GitHub Core test coverage plus source gates is necessary but **does not compile Unity Presentation**; only a real Unity Editor build and playtest can establish that. GitHub Actions has recently shown lengthy queued runs. This PR must not be merged until its required checks complete successfully.

Further truly authored per-species animation sequences would require source-keyed animation assets/controller work and a visual review of the actual model rigs. This PR delivers a bounded, integrated intermediate improvement, not a claim that all finished animations exist.
