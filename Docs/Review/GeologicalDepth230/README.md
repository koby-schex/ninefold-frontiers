# PR #230 — World Five Geological Depth & Distinct Terrain Identity

## Intent
The World Five battlefields still resemble flat game-table surfaces, even after palette and atmospheric improvements. This pass upgrades the existing scenery renderer without changing mission layouts, movement, collision, targets, saves or canon.

## Visible changes
- The **two existing exterior-only mineral shelves** now contain faceted low-poly 3D stone silhouettes rather than flat two-sided triangles. A common batched mesh per shelf preserves the existing draw-call budget; facets point outward from the playable arena.
- Silhouette structure changes with existing Core-authored World Five mood: Deep Fracture gets sharp peaks, Broken Terrace broader stepped rock, Mineral Basin lower slopes, Violet Shelves asymmetric swept spurs, and Pale Survey subdued scenery. These are artistic studies of geology, not approved new canonical landmarks.
- Terrain, floor and cover now vary the frequency and relief of existing paired albedo/normal maps by mood. Fractures get tighter grain and basins a broader, softer pattern. These settings use existing materials, not new per-tile shaders.

## Safety, performance and canon
- Enhanced geometry sits outside the playable rectangle. Its parent is scene-owned, noncolliding, shadowless and disposed between battles.
- Exactly two batched distant shelf meshes and 22 ambient motes remain; no extra lights, particles, colliders, targets or camera changes.
- Authored maps, spawns, cover, movement, objectives, combat, saves and unit models remain untouched.
- The new validate_geological_depth230.py is included in Repository Checks alongside Windows/Ubuntu Core and prior source regression checks.

## Native Unity and iPhone review
1. Pull PR branch and open Unity 6.3 LTS; stop if there are red compiler errors or Safe Mode prompts.
2. Compare Pale Survey, Mineral Basin, Broken Terrace, Deep Fracture and Violet Shelves at the actual portrait battle camera. Geometry profile should visibly differ, particularly Fracture versus Basin.
3. Inspect floor and cover materials under grazing light, looking for seams or missing-purple URP materials.
4. Test selection and path taps at arena edges. Decorative rock must not block the field or intercept interactions.
5. Change missions and reload a saved battle several times, checking for duplicate distant shelves or memory growth.
6. Profile real iPhone 14 frame rate and memory. Source checks cannot establish device performance.

## Limitations and merge gate
This adds geometry and material depth, not photorealism or final canon environment assets. Keep PR in draft until its own required Actions checks pass. Queued checks and GitHub mergeability are not equivalent to a green build. Unity Presentation compilation and visual approval require manual review.
