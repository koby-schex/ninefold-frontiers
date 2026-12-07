# PR #214 — Layered World Five animation and action presentation

## Implementation — actual battle scene
- Added `WorldFiveMotionLayers214` (Core-only), an allocation-free visual envelope sampled from the **existing** normalized action playback clock. It provides three bounded channels:
  1. Anticipation ramps up and remains visible through the existing **0.55 action impact cue**;
  2. Follow-through peaks after that cue;
  3. A small secondary recovery returns to exact neutral at the end of playback.
- **Six Ashbound:** the real `PlaytestBattlefield.PoseAshbound` connected skinned rig now samples those envelopes. Established role-specific shoulders, upper arms, elbow/knee gestures and equipment remain independent; a small body/head recovery avoids a single abrupt snap.
- **Seamstalker and Sillrunner:** their real `FirstEncounterBattleArt.WildlifeRig` samples the same timeline; each native species keeps six articulated legs and alternating tripod support. Stalker uses larger head/foreleg/counter-tail movement; Runner uses a more restrained response and its original balancing fan.
- **Four bonded models:** enhanced their existing source-weighted rig poses with **different delayed secondary movement**. Vaskel's counterweight trails independently from its **legless** hovering torso; Tervan body mass lags its staggered eight foot contacts; Ilyth torso follows the four-limbed load cycle; Olyra floating core trails its original five protective membranes.
- No changes to canonical body geometry, bone counts, meshes, model colors, UI, abilities, healing, damage, hit certainty, action order, movement rules, data serialization or camera targeting.

## Native code ownership and validation
- Core unit tests now verify three-channel animation envelope bounds, exact neutral start/end, original .55 impact boundary, four distinct bond motion signatures and existing leg-count invariants.
- New `BuildTools/Art/validate_layered_motion214.py` verifies **actual runtime usage** rather than only asserting a utility exists. The repository-check workflow executes this and the existing Windows/Ubuntu comprehensive Core tests.
- Motion itself never emits gameplay events: the existing playback still signals model wind-up at **t >= .16**, hit/healing/defeat at **t >= .55**, and movement continues to use Core-owned positions. When reduced-motion playback skips the action loop, no additional event or persistent animation state is stored.

## QA matrix
| Model | Animation to inspect | Invariant |
|---|---|---|
| Riftwalker / Vaskel | Floating glide, independent counterweight and impact tilt | No legs or grounding contacts |
| Burdenbeast / Tervan | Staggered eight-foot gait, body mass following a beat later | Planted contact feet stay grounded outside swing |
| Great Strider / Ilyth | Four-legged load response, body and sensory lag | Separate Avarin partner and four source limbs |
| Living Veil / Olyra | Buoyant living core, undulating five source lobes | Shelter morph correspondence unchanged |
| Rift Forager | Anticipation followed by right-arm attack and rest | Original eye/face and field gear |
| Parted Striker | Committed right strike and returned elbow | Role identity, equipment |
| Seam Castigator | Cage-side shoulder/arm recoil | Right cage not detached |
| Anchor Wrecker | Heavy body brace and recovery | Heavy contact equipment |
| Afterecho Seer | Controlled head and two-instrument reaction | Canon instrument arrangement |
| Camp Witness | Left relay gesture and delayed rest | Registry/relay preserved |
| Seamstalker | Strong foreleg strike, split phase tripod, tail balance | Six legs and exact joints |
| Sillrunner | Shorter strike, supported gait and balance fan | Six legs and original native silhouette |

## Limitations
These are nuanced **procedural, source-weighted** motion improvements, not hand-keyframed cinematic animations or newly authored Maya/Blender rig assets. Real-device Unity playback, clip-import QA, GPU profiling and subjective model-quality approval remain separate. The review must confirm motion during battle and at actual portrait phone scale before signing off the art.

## Next
A device-level visual integration pass (#215) should capture native iPhone/Unity footage, check frame pacing/thermal behavior and resolve perceived jumps, contact foot sliding, overlapping battle UI and mismatched creature style.
