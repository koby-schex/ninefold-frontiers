# Ninefold: Frontiers — PR #203 — Source-preserving Vaskel & Tervan geometry sculpt study

## Actual 3D geometry changes
This change **deforms real existing skinned mesh vertices** from the approved-to-review OBJ source, rather than only animating bones or recoloring materials. The new pure-Core `PlayableBondSculptFinish` implements bounded, deterministic, part-specific secondary relief:

- **Riftwalker / Vaskel:** actual crescent torso and flexible counterweight vertex relief follows longitudinal organic tissue folds. No legs, feet, contact pads or grounding geometry have been introduced.
- **Burdenbeast / Tervan:** existing long torso, eight limbs and attached support-ridge vertices receive restrained structural muscle/ridge displacement aligned with their source geometry. The eight existing contacts remain the only locomotor pads.
- Only original named anatomy source parts receive displacement; Avarin partners, accessories, other companions, their surfaces and all combat geometry are untouched.
- Source normals are adjusted to follow the real displaced surface using the local relief gradient. The original source positions still determine skin weights and rig pivots.
- Magnitude is limited by Core tests to at most 0.018 model-space units. No invented silhouette-changing organs, runes, equipment, topology, unit skills or lore.
- The complete original OBJ/MTL/PNG sources remain byte-identical, so locked art and procedural build provenance are not overwritten.

## Live Unity integration
`PlayableBondBattleArt` applies this mesh sculpt directly to the skinned GPU mesh once per companion type at asset-load time. Unity combines the sculpted vertex positions with the **existing** multi-bone motion, URP materials, and Olyra protective morph. There are no per-frame mesh rebuilds or gameplay colliders. Olyra and Great Strider are unchanged.

## Before/after tactical review
The shared offline mesh exporter uses **exactly the same sculpt math**, producing original rest geometry and sculpted rest/movement/attack/impact meshes. `BuildTools/Art/review_playable_bond_models.py` now creates `Vaskel-Tervan-Source-Sculpt-Comparison.png` at 58-degree portrait battlefield tilt, next to the existing motion review sheets. These are source-derived software projections, **not** true Unity screenshots. Reviewers must inspect whether the result is actually more natural and identifiable at mobile scale.

## Acceptance / limits
- New Core tests check that more than 200 actual vertices and normals change per affected creature while preserving a bounded displacement, with no changes to partners or other models.
- New CI structure validator asserts shared runtime/export math, original source and partner isolation, preserved skin weights, and before/after review output.
- This pass is *not* complete commercial-quality sculpt/retopology, UV overhaul or final art approval. A final source mesh resculpt and real material artistry will require further model-production PRs.
- Unity 6.3 LTS native compile, real Game view visual review against the Master Lore & World-Building Archive/locked visual references, device shading and FPS profiling, and accurate iPhone portrait-scale comparisons remain necessary before promoting a model to final art.
- Existing campaign, Horde, Pathweave, World Collision, unit abilities, saves and battle authority remain unchanged.
