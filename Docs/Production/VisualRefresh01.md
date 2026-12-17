# World Five visual refresh: review batch 01

The approved Rift Forager sculpt is the baseline. This draft imports separate replacement candidates; it does not replace assets in the live game, register a runtime catalog, modify saves, or affect units, objectives, map generation, cover, UI or battle rules.

| Candidate | Content |
| --- | --- |
| Ashbound | All six reviewed species variants from the existing roster; distinctive gear and silhouettes; per-actor skin, base color, URP metallic/smoothness, and six in-place clips (idle, move, attack, hit, heal, defeat). Each is one skinned mesh/material and seventeen bones, with roughly 36–39k triangles at this stage. |
| Fractured Meridian | Modular low/tall slate, a salvage screen, decorative fracture scatter, and a 6 m ground tile. One mesh/material per FBX, using shared cover or tiling ground color, normal, and metallic/smoothness maps. These are render assets, not colliders. |
| Contact VFX | Original stone chip, settling ash, and fracture stress flipbooks. Transparent start/end, padded atlas frames. Review shader only; no gameplay event or contact timing is changed. |

The limited copies in this draft are ordinary Git blobs so a private review checkout gets complete assets. All other repository LFS rules remain unchanged. Editable studio sources live outside the shipped runtime content.

## Repeatable verification

```sh
blender -b -t 2 --python-exit-code 1 \
  --python BuildTools/Art/verify_visual_refresh_01.py \
  -- Assets/Ninefold/ArtProduction/VisualRefresh01
```

This round-trips every FBX and asserts geometry, materials/UVs, clean bounds, skin weights, and pose movement across all six clip types for each actor. It is not a native Unity player build.

To prepare Unity review, run **Ninefold > Art > Visual Refresh > Build Meridian Art Review Scene**. It builds missing prefabs and a separate 58° portrait review scene with all six Ashbound, tiled terrain, and fixed visual-effects samples. The generated review scene is selected but never added to the production build. Open it and use portrait aspect in Game View. The review factory refuses to overwrite a generated scene. **Build Rift Forager Review Prefab** makes just that one actor for inspection.

## Rollout gates

1. Verify real Unity import, portrait battle-camera readability, rig clearances and motion. Compare the six roles on shared and contrasting backdrops. Add material and normal-map refinement and distant LODs where the tactical silhouette or profiling calls for it.
2. Profile on the oldest supported iPhone class and spot-check on iPhone 14, with multiple active units. Do not present workstation asset tests as device performance.
3. Enable exact gameplay identities only after approval and performance verification. Keep fallback actors. In authored and generated battles, preserve the existing tactical cover footprints, marker hierarchy, collision, and map rules; test both.
4. Remaining playable bonds, native creatures, other worlds' kits, and the broader visual effects are later batches. Vaskel/Riftwalker is still a separate study; match the locked art before a production replacement. Riftwalker has no legs. Review assets do not add new lore.

## Direction update

Terrain direction is approved. First Ashbound candidates still need more distinct, realistic shapes at battle zoom before replacement. Reference-based traits and unapproved design interpretations must not be conflated.

## Game-look material test

Run **Ninefold > Art > Visual Refresh > Build Sharper Finish Meridian Review Scene** for a separate review scene with sharpened materials on Rift Forager and Anchor Wrecker. The baseline scene stays available, and the other four actors retain their first-batch materials. Both enhanced textures use the same reviewed FBX UVs, rigs, silhouettes, and clips. The three new 1024px maps per actor are sRGB base color, normal microrelief, and linear metallic/smoothness (R/A); they do not add anatomy, lore, symbols or abilities.

The companion offline WebGL scene used those meshes, the staged Meridian terrain and a 58° view to test material switching, zoom and a sample motion sequence in a 390×844 viewport. That proof was not rendered in Unity and is not iPhone validation. Check readability and lighting under the actual URP battle camera before enabling production mappings. This material test is not the remaining role silhouette or character modeling pass.
