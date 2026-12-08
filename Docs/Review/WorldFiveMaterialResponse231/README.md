# PR231 — World Five mineral material response

## Intent
Add a restrained premium finish to the already-authoritative geological art. This is an additive visual pass, not a new World Five location or material canon claim.

- Deep Fracture / Broken Terrace: sharp, dry cover, subtle crown sheen and high-frequency stone breakup.
- Mineral Basin: flatter surface response and softer sheen.
- Other established moods: neutral, bounded intermediate material response.
- Geological terrain floor, cover, distant strata and crowns now carry distinct texture tiling/smoothness *using already-allocated shared materials*, rather than reading as one flat surface.
- A scene build resets every shared terrain material response from the current Core mood; no stale finish remains across missions.
- No extra lights, shaders, materials, geometry, GameObjects, colliders, or simulation changes.

## Automated validation
`python BuildTools/Art/validate_worldfive_material_response231.py` is included in **Repository checks**. Existing PR227–230 regressions remain in place. All validation steps continue despite earlier failures to expose the full list in one run; do not merge unless **all** required CI checks pass.

## Manual Unity 6.3 / iPhone 14 acceptance
1. In a Deep Fracture encounter, inspect the cover crown, vertical wall, far shelf and arena floor at the standard vertical battle camera scale. Edges should be readable without a glossy toy-like look.
2. Repeat in Broken Terrace, Mineral Basin, Violet Shelves and Pale Survey; confirm the differences remain grounded in established scene palettes.
3. Transition between these environments and a non-World Five neutral fixture; confirm no residual smoothness or texture grain from the last World Five scene.
4. Check the full arena perimeter: nothing affects line of sight, taps, selection, paths, objectives or framed combat.
5. Watch texture shimmer and frame time on a physical iPhone 14 during combat and mission transitions. Verify no new artifacts or performance regression.

Automated source checks do not certify native Unity compilation, actual material quality or physical device performance.
