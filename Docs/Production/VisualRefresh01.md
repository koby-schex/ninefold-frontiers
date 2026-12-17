# World Five visual refresh, batch 01

Koby approved the Rift Forager sculpt as the new baseline. This additive draft stages actual replacement candidates for review, not a switch in live battles. Save data, current models, combat IDs, procedural map generation, objectives, navigation, and collision definitions are unchanged.

## Staged in this PR

- **Rift Forager:** FBX from the approved sculpt; 35,984 triangles versus the source's 68,640; one skinned mesh and one material, 17 joints. 1K base color and URP metallic/smoothness. Six first-pass in-place motions: idle, moving, attack, hit, heal, defeat. The visual parts follow an exact rig, but these are not final animations. Further finish should include a normal map, texture cleanup, character-specific motion tuning, and a measured distant LOD if profiling calls for it.
- **Fractured Meridian:** re-usable low slate cover, tall slate cover, salvage screen, and decorative fracture scatter. Each FBX is one mesh with UVs; 3,606–6,114 triangles each. The Blender textures are not baked into these FBXs. Review-only environments should distinguish untraversable cover from decorative scatter. Set dressing cannot change combat footprints or hide standing units.
- Other Ashbound and playable actors belong in further review batches. A source sculpt is not a production replacement. Check locked World Five references for each silhouette and equipment family; in particular Riftwalker is legless, while Rift Forager's crescent is living anatomy and the route reader is external. Don't treat unsupported design details as new lore.

## Verify

`blender -b -t 2 --python-exit-code 1 --python BuildTools/Art/verify_visual_refresh_01.py -- Assets/Ninefold/ArtProduction/VisualRefresh01`

In Unity, run **Ninefold > Art > Build Rift Forager Visual Refresh Review Prefab**. The command imports the six actions and builds an isolated URP prefab and controller. It never assigns a battle catalog entry. The command creates a new review folder; it refuses to overwrite an existing output. The imported model's settings are changed only in this new asset area.

Before live rollout: verify native Unity import, normal portrait battle-camera readability and idle/move/attack/hit timing, portrait silhouettes against both slate and salvage, and device performance with multiple active units on the oldest supported iPhone class plus the iPhone 14 test device. Compare an authored and a generated map. Stage exact approved unit/cover mappings only after those checks. Preserve current fallbacks and do not change collision or mission rules. No native Unity or iPhone pass is claimed.
