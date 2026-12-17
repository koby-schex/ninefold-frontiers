# World Five asset review: grounded life and interactions

This is a private work checkpoint. It does not register a playable art replacement, add an ability, alter pacing, terrain scale, collision, environment generation, or touch the saved battlefield. Existing variants remain available.

## New review assets

- **Rift Forager:** long imperfect breathing and scanning idle, no synthetic scale pulsing; grounded weight transfer and lagging cloth. The new viewer-only route-reader inspection has a carry, reach, hold and recover. It manipulates only the existing external wrist gear. FBX reimport verified all eleven clip names on the existing 17-joint skin; the selected glove/panel surface proxies stay within 11 mm for the 16 held frames. Planted ankles and head movement are verified separately. That is a sampled mesh-point check, not a guarantee of finger-level contact or full-body clearance.
- **Seam Castigator:** textured V3, six exchange-verified role-specific clips with a grounded guarded approach, brace, recoil and recovery. An extra separate 18th **art** pivot keeps the visible fictional spindle moving independently of the guarded housing. Lead gear bindings are checked for rigid attachment, actual relative pivot change, and selected guard-to-central-torso separation. This is animation of fictional equipment only, not a new mechanic, loadout or biological feature. Full cape and hand/torso collision, scene retargeting, animation events and device performance are unverified.
- **Meridian decorative fracture scatter and outwash tile:** separately textured variants. Fracture scatter stays low, below 20 cm at authored scale, and preserves the earlier bounds. The outwash keeps its 6 × 6 m footprint, unchanged 1,152 triangles, repeating planar UVs, a flat seam and a flat adjacent ring. It adds broken-slate color and gentle sediment relief without making the ground read as cover.

Olyra’s reference-based membrane material work remains separate from this commit. No move is made to replace the existing protected runtime anatomy or shaders.

## Re-check the imported assets

From the repository root:

```sh
for script in verify_forager_life.py verify_castigator.py verify_terrain_life.py; do
  blender -b -t 2 --python-exit-code 1 --python "BuildTools/Art/$script" \
    -- Assets/Ninefold/ArtProduction/VisualRefresh01
done
```

Optional Unity editor commands under **Ninefold > Art > Visual Refresh** create just the named review prefabs. The ordinary six clips are available in the two actor review controllers; the extra route-reader interaction is an offline review clip and can be opened in the FBX importer preview. These commands write only to new isolated output folders and do not add to build settings, modify a battle scene, or auto-map a production unit. Test clean import, accurate hand/foot contact, blending on interruption, frame timing in the real battle camera, and iPhone cost before approving replacements. None of those native gates was executed for this checkpoint.
