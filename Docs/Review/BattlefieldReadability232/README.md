# PR232 — World Five battlefield readability

## Intent
Make an already established World Five battle arena more readable at portrait battle-camera scale. Only existing material colors are adjusted; no new gameplay cells, colliders, terrain shapes, lighting sources, prefabs, units, canon locations or resources are introduced.

- When authored floor and cover colors have similar luminance, apply a small bounded value separation to existing floor and cover materials.
- Carry the distinction through existing cover-band, cover-crown and rim materials without adding a bright selection outline.
- Reset material color from the authoritative Core palette on each `Build`, and leave non-World Five neutral scenes untouched.
- Preserve PR230/231's geological material normal maps, grain, mesh lifetimes, and shader allocations.

## Acceptance checklist
1. In Unity 6.3 portrait view, compare Deep Fracture, Broken Terrace, Mineral Basin, Violet Shelves and Pale Survey: units and objective markers must remain visually dominant.
2. Cover should read as cover without looking like an illuminated obstacle; the arena boundary should remain apparent without looking like a selectable target.
3. Move between two World Five encounters and then a neutral fixture. Verify no color treatment leaks across maps.
4. Check dark and bright authored palettes and a range of supported phone screen brightness levels; avoid blown-out cover crowns or muddy floor.
5. Check an iPhone 14 for touch target interaction, stable frame time and no increase in objects, textures, lights or geometry.

## Automated gate
`python BuildTools/Art/validate_battlefield_readability232.py` is in Repository checks alongside previous source contracts, Linux and Windows Core rules, and art reviews. **Every required check on this PR must pass before merge.** Automated source tests do not prove Unity Editor compilation or native-device visual quality.
