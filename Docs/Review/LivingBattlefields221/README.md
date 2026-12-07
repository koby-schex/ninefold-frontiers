# PR #221 — Living World Five Battlefield Atmosphere

## What changed
The World Five combat arenas retain the same authoritative battle map, obstacle positions, cover, deployment points, objective zones and actor models. The changes are **render-only**, for a more varied and atmospheric tactical battlefield.

- **Exterior mineral strata:** two separately animated rings of distinctive broken geological silhouettes, each stored in one small batched mesh, placed outside the playable boundary. Their height and distribution change deterministically with the mission's existing art mood and scene seed. They have no colliders, shadows, interaction or bearing on line-of-sight.
- **Environmental motion:** 22 pooled motes instead of the previous 12, staggered into three existing material channels. Two independent drifting exterior shelves add slow large-scale movement. All scene objects belong to the encounter terrain and are recreated on mission change.
- **Color and material depth:** more differentiated cover crowns, distant strata and slow-ground outlines, while still deriving colors from the existing canon-safe scene palette. Three independently pulsing terrain accents add low-frequency changes to the scene without instantiating materials per frame.
- **Mood-aware light:** local battle light adopts distinct fill/angles for the deep fracture and mineral basin. Does not touch global RenderSettings or add per-frame Light objects.
- **Cleanup:** explicitly dispose procedural exterior meshes on battle/map rebuild and when the battle renderer is disposed. Existing terrain meshes, contact shadows, actor animations and objective guidance continue unchanged.

## Safety
The main mission remains playable as before; World Five ambience is omitted from neutral/development exercises. Everything added is exterior, non-colliding and visually subordinate to allied/enemy models and gold objective markers. This is not a claim that the environment now has approved narrative objects, environmental NPCs, fauna interactions, or production-quality realism.

## Device review checklist
1. In Unity 6.3.21f1, enter a World Five battle and confirm no Safe Mode or Console compilation errors.
2. Pan through at least one pale survey, mineral basin, broken terrace and deep fracture battle. Notice the different backdrop formations, material contrasts and fill lighting.
3. Hold still on a player turn and confirm subtle mineral motes, exterior sway and surface highlights visibly animate.
4. Move/attack/complete an objective and verify scenery never blocks a unit, selected target, movement preview, gold marker or line-of-sight.
5. Finish and replay multiple battles, reopen a saved match and confirm there are no accumulating decorative meshes or missing-material warnings.
6. Inspect an abstract non-World-Five fixture: it must not acquire World Five-specific exterior mineral elements.
7. Observe memory, stutter and frame rate on an iPhone 14-sized portrait viewport. The changes minimize per-frame allocation but have **not** been device-profiled.

## Validation
Required CI runs the existing Windows and Ubuntu Core test suites, prior Unity source-regression contracts, the existing living battlefield guard, and `validate_living_battlefields221.py`. **GitHub does not currently run a native Unity Editor compilation**, and the result should not be treated as proof of Unity rendering quality.

## Next
PR #222 should focus on model-specific motion and battle VFX using the existing rig and animation pipeline. Collect screenshots and battle videos from PR #221 before tuning those effects.
