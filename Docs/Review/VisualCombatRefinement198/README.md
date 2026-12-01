# Ninefold: Frontiers — PR #198 — Combat visual pipeline hardening (first slice)

## Intent and boundaries
A first incremental code slice toward the requested major character model, combat animation, battlefield art and mobile UI refinement. **This PR does not contain newly sculpted canon-final models, new animations, or a finished art overhaul.** The existing approved-prefab handoff is made safer before introducing new art.

The World Five campaign, Horde, Pathweave and World Collision stay playable using the existing fallbacks; no changes are made to rules, roster, branching, rewards, mission progression, player input or save schema.

## Implemented
- Approved combat prefab handoff audits source-art prefabs *before Instantiate*: reject attached MonoBehaviour scripts, unusually large renderer counts, excessive mesh triangles, excessive skin bones or Animator component counts. Audit uses index counts rather than allocating triangle arrays.
- Conservative **per-instance** device screening limits: at most 48 renderers, 160,000 triangle faces, 192 bones per skinned renderer and four Animators. Limits are quality-review guardrails, **not** proof of good phone frame rates. The actual iPhone target must be profiled with real Horde and World Collision battles.
- Animator bridge now sends mutually exclusive transient reaction cues (Attack, Hit, Heal, Defeat), preventing stale queued triggers from appearing several actions late. Missing optional animation parameters remain safe.
- Leaving a battle clears pending animation triggers and the Moving flag, preserving simulation ownership of unit positions and outcomes. All animation effects remain decorative; Unity root motion is disabled.

## Art direction — review gates for future follow-up commits
1. **Canon-first anatomy:** review models against Master Lore & World-Building Archive v26.0 and locked visual references. Riftwalker must remain legless. Never treat procedural prototype primitives as finished creatures.
2. **Factions and scale:** recognizable silhouettes at actual battle-camera distance, clearly readable standard vs Apex Unit, distinct faction materials; no arbitrary anatomy, outfits or world scenery.
3. **Animation:** idle, locomotion, attack, reaction, defeat, and signature timings authored in Unity/Blender and tested with the opt-in animation bridge. Visual events must never determine when Core resolves damage.
4. **Combat visuals:** distinct restraint of effects by ability and type; legible range, selection and objective markings in vertical mobile; honor reduced motion.
5. **Environments:** World Five only uses canon-safe visual direction and existing provisional scene studies until location assets are approved. Horde/Pathweave/World Collision must gain mode identities without inventing cosmological laws.
6. **Performance:** record physical iPhone FPS and memory during a full 21-actor Horde run and a seven-slot World Collision scenario; inspect overdraw and animation culling; reduce geometry/material complexity where necessary.

## Manual QA / remaining release blockers
- Open a battle with approved-prefab assets: eligible models should render, over-budget prefabs should warn and fall back to their existing abstract/procedural bodies.
- Verify attacks, healing and defeated models do not replay stale cue triggers; exit a battle mid-action and reopen a new encounter.
- Test World Five campaign, saved Horde wave transitions, both exclusive Pathweave routes, and large World Collision squads without altering Core saves.
- Native Unity compile, device frame pacing, physical iPhone interaction and all final model/animation art remain **unverified here**. GitHub CI status must be examined before merging.
