# PR #227 — Character Motion & Geological Material Depth

## Goal
A meaningful in-game presentation upgrade for *Ninefold: Frontiers*, based on the first 3D playtest: make existing canon-safe character models feel less synchronized and make the World Five battlefield environments look physically different, not just recolored.

## Implemented character animation
The actual in-battle approved prefab bridge `FrontiersBattleModelMotion` now gives different units a stable, deterministic motion phase derived from their existing visual object name. The motion remains on the *Tactical model normalization* art pivot; it cannot change the Core movement destination, targeting collider, animation root, or any source mesh/anatomy.

- Idle: variable breathing, slight asymmetrical silhouette tilt and settling instead of synchronized movement.
- Movement: eased pace with bounded repeated footfall response in the model's cosmetic pivot.
- Attack: staged anticipation/bracing and a separate release as the authoritative action plays.
- Hit and heal: more defined but small recoil and restorative lift.
- Newly defeated: controlled finishing pose that remains tied to the existing combat event.
- Approved prefabs that **already have authored Animator clips** get reduced procedural overlays, preserving their actual skeletal work.
- Existing bonded creatures, wildlife and Ashbound rigs retain their distinct source-authored motion; legless creature canon is untouched.

**Scope limitation:** This is improved *procedural visual response* on existing 3D models, not a claim that all roster members now have individually authored skeletal motion capture or final-quality animations. That requires model-specific animation source work and in-editor review.

## Implemented terrain/material variation
`BattlefieldScenery` now caches three genuinely different 256×256 geological texture families, each with its **own albedo and corresponding tangent-space normal map**, generated once per battle renderer:

- **Pale survey / neutral fixtures:** existing finer weathered-strata texture
- **Deep fracture / broken terrace:** sharper long mineral crack and etched grain
- **Mineral basin / violet shelves:** broader flowing strata and gentle mineral deposition

The existing authoritative `BattlefieldArtPlan.Scene.Mood` selects which of these three material families is used across terrain, floor and cover. This is art variation, **not a terrain or map-generation change**. No new decorative objects, colliders, lights, pathfinding, unit materials or Canon locations are introduced. All six texture resources are explicitly destroyed when the renderer closes.

## Validation and review checklist
1. Confirm PR branch compiles in Unity 6.3 LTS without Safe Mode. GitHub Core tests do **not** prove Unity assembly compilation.
2. Test idle, movement, attack, hit, healing and defeat for at least two different approved 3D models. Confirm their idle rhythms differ and their Core movement destinations remain exact.
3. Review a prefab with a real Animator controller to ensure procedural overlays do not exaggerate animation.
4. Walk through World Five Pale Survey, Deep Fracture and Mineral Basin missions. Verify rock microstructure and highlights differ, with no missing purple materials or URP shader warnings.
5. Check a non-World-Five test fixture: the neutral surface remains intact.
6. Play 3+ battles consecutively and monitor for memory growth, texture allocation warnings and GPU costs on an iPhone 14.
7. Confirm normal attack double-tap, objective interactions, mission saves and all abilities still work.
8. Preserve the canon model geometry exactly, including the Riftwalker partner creature's legless design.

## Automated checks
Required GitHub Repository checks now include `BuildTools/Art/validate_character_material_depth227.py` alongside the existing Windows/Ubuntu Core suite and all prior battle/model source guards. Two historical source guards are updated to accept the more advanced staged motion and matched terrain normal maps.

Do not merge until **this PR's own** required GitHub checks have finished successfully. As of December 7, 2026, workflow runs have been queuing in GitHub Actions; a queued status is not a pass. Unity compilation, subjective quality and physical-device performance are still manual review gates.
