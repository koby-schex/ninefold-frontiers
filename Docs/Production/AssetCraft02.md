# World Five: grounded motion and standalone asset craft

This review batch adds assets; it does not replace the existing characters, change a scene, change movement speed or timing, or touch map construction, cover rules, saves, objectives, or generation.

| Candidate | What changed | Review status |
| --- | --- | --- |
| Rift Forager | Existing mesh and 17-bone rig. New in-place walk with heel-to-toe support, ankle clearance, weight transfer, restrained counter-swing, and trailing cloth motion. The revised attack clip adds a planted brace, weight transfer, a quicker reader-hand gesture and follow-through. No new ability or root-motion movement. | Six clips preserved; Blender round-trip sampled actual foot and bone motion. Native Unity blending with real combat timing remains untested. |
| Anchor Wrecker | Has the established Avarin face and living crescent, a rebuilt curved contact pad with a contrasting worn sacrificial face, offset metal tracks, detailed cloth wraps, harness, fitted plates, and richer palette/material separation. | One 39,704-triangle skin with 17 named bones, one atlas and a verified brace study. Not a runtime replacement: full movement/combat clips and a normal bake are still needed. Its shape/finish is an art interpretation, not additional lore. |
| Meridian slate | Separate chipped low/tall close-detail props with more rock layers, worn edges, mineral color, and albedo/normal/metallic-smoothness maps. | Old extents retained to 0.1 mm on all axes after FBX reimport. High-detail variants are 14,706 and 16,894 triangles. Existing lighter versions remain untouched; do not use the detailed pieces as a blanket mobile replacement. |

Ilyth's creature-only sculpt and richly differentiated surface study remains a separate Blender source review until material baking, rigging and artist comparison. The exact locked Continuance showcase controls its plant contacts, crest, proportions and keeper linkage; no new creature anatomy or lore is added.

## Verify locally

```sh
blender -b -t 2 --python-exit-code 1 \
  --python BuildTools/Art/verify_asset_craft_02.py \
  -- Assets/Ninefold/ArtProduction/VisualRefresh01
```

In the standardized reimport check, the 1.25-second in-place walk was translated by 0.92 scene meters per cycle (0.736 m/s) for comparison. Flat-support sample drift was under 0.3 mm; the brace clip's two feet remained planted over the sampled frames. This is a controlled asset test, not a claim that the same gait will automatically plant at every runtime movement speed. Before enabling in the catalog, tune playback stride rate against actual movement, point turns and slope/contact motion; verify interruption/blending and iPhone readability/performance at device scale.

In the Unity editor, use **Ninefold > Art > Visual Refresh > Build Grounded Rift Forager Motion Prefab** or **Build Chipped Slate Review Prefabs**. These create isolated review prefabs, leave existing output folders alone, and do not register any asset or touch the battlefield scene. Use the Wrecker FBX as a separate brace/source inspection candidate. Native Unity import and device performance have not been run for this batch.
