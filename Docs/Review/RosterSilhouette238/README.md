# PR238 — World Five full-roster source geometry and silhouette pass

## Actual 3D production changes
This PR extends beyond material texture and shared animation changes. Its geometry is consumed by **the real Unity battlefield renderers and the source-equivalent offline model exporters**, not merely review thumbnails.

### Six Ashbound enemies: existing equipment
- Forager: subtle contour in its already-present route-reader surfaces
- Striker: stronger facet response in its current blunt-contact equipment
- Castigator: distinct surface definition around existing cage/forearm equipment
- Wrecker: load-bearing edges on the existing contact/anchor assembly
- Seer: finer silhouette on current Wake capture equipment
- Witness: modest finishing contours on existing camp-registry equipment

All six use the **same actual closed wearable loft builder**, no new parts or renamed equipment. The additional angular contour is <=2.9% radial variation, tapers to zero at the original cap rings, and never applies to biological skin, living sensory mantle or fieldcloth. Rig binding and physical shapes remain unchanged except for the specific cosmetic equipment surfaces.

### Four playable bonded creatures: existing anatomy
- Ilyth / Great Strider: short-neck connective tissue pressure detail
- Olyra / Living Veil: central-core relief only, five existing lobes and protective morph preserved
- Vaskel / Riftwalker: counterweight mass detail; **no legs, feet or grounding contacts**
- Tervan / Burdenbeast: existing support ridge muscle/pressure plane without adding a ninth support

These are smooth, bounded, source-vertex displacements with updated surface normals. Partner/Avarin/Veil harness and all protected tissue stay unchanged. No additional meshes, renderers, material instances, physics bodies, scripts, gameplay, AI or camera changes.

## Acceptance requirements
1. **CI:** Both Core operating-system test suites, all source/geometry validators (historical and new) and art review jobs pass on the final head commit.
2. **Unity 6.3:** Confirm actual 3D battle bodies and exported review meshes share the same source geometry. Check six Ashbound combat poses and all four bonded species, at rest and in motion.
3. **iPhone 14 portrait:** Verify silhouette legibility and equipment material coherence at normal tactical framing. No unnatural clipping of equipment into arms, no added contact limbs on Riftwalker, and no change to unit pickable footprint.
4. **Resource budget:** No new asset instances or non-cosmetic geometry; compare frame pacing and model draw budget against PR237.
5. **Canon:** Recheck the locked World Five roster and all existing approved source parts before treating the work as final artistic approval.

Source tests cannot certify final appearance, native Unity compile or physical phone performance. This PR is a bounded model-quality pass, **not** a complete replacement of all ten models.
