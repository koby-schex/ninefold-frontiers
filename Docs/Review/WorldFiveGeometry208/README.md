# PR #208 — World Five sculpted source-backed roster and Ashbound body identity

## Shipped code scope

This is a **real mesh geometry pass**, not a UI color swap. The existing connected and skinned source models remain authoritative; the same bounded source-surface finishing math is used in live Unity and the independent .NET model review exporter.

### Four current playable bonded models
- **Ilyth / Great Strider**: existing thoracic body, short neck and four limb tissue regions gain gently feathered directional relief. Named armor, sail geometry, four ground contacts, Avarin partner, and existing rig remain unmodified.
- **Olyra / Living Veil**: the established central organism gets restrained five-sector and longitudinal sculpt relief. **All five homologous membranes, protective source correspondence, sensory crest and Avarin/harness attachments remain unchanged.** The Unity and offline exporters share the same source finishing.
- **Vaskel / Riftwalker** and **Tervan / Burdenbeast**: preserve PR #206 source resculpt, all existing source parts, the completely **legless Vaskel**, and Tervan's **eight contacts**, including the established bounded secondary tissue sculpt. This PR does **not** misrepresent those existing shapes as newly replaced final meshes.

### Enemies
- All five differentiated post-Forager **Ashbound Avarin** body mesh fields gain role-specific *continuous* surface-plane relief that follows existing anatomical masses. Their helmets/gear, facial landmarks, source bone coordinates, stitched cloth, locomotion/strike motion, and unit identifiers remain intact.
- **Sillrunner** and **Seamstalker** retain their existing six articulated limbs, skull, eyes and tail identities, with distinct shallow continuous trunk-muscle relief in their connected geometry. These changes remain within previously proposed ecology and do not claim locked public canon.
- The Rift Forager continues to use its existing connected skinned mesh, with no unsupported creature anatomy invented.

### Source and review checks
- Original vs sculpted mesh output, attack and impact views are generated for **all four** playable bonds. A new side-by-side `World-Five-Four-Bonds-Geometry-208.png` software render uses the actual source-backed meshes at the established tactical camera angle. The earlier Riftwalker/Tervan render names remain available.
- Quantitative exported geometry metrics now account for all four bonds while keeping prior metric file compatibility.
- Core tests verify per-part isolation, finite bounded displacement, non-moving partner/harness/contact parts, five Olyra lobes, and independent Ashbound facial clearance, profile and rig identity.
- A required repository validation script protects exact shared Unity/export behavior.

## Limits — do not claim final professional art
This is meaningful source-aligned **runtime geometry finishing** and enemy SDF shaping. It does **not** rewrite original OBJ files for Ilyth and Olyra, implement high-poly manually retopologized assets, bake new 4K textures, approve faction markings, or replace every unapproved Apex/faction model. High-quality studio renders must be visually reviewed before canon acceptance. No test certifies appearance as AAA.

## Merge/review gate
1. Required GitHub repository and .NET Windows/Ubuntu tests pass (pay special attention to existing rest-geometry, cloth-intersection and preview contracts).
2. Unity 6.3 URP compile/import and both Collection and battle source-backed model rendering verified.
3. Original-versus-sculpted tactical renders inspected for Ilyth tissue seams, Olyra's five lobes/protective form, Vaskel leglessness, and Tervan eight-pad stance.
4. Review all six Ashbound enemies and both wildlife species at portrait battle scale; check for creases, contour stepping, cloth intersections and source-mesh normal artifacts.
5. Compare every model against the locked World Five visual master and the Master Lore & World-Building Archive **before** approval. No new markings or lore are asserted.
6. Physical iPhone device test confirms acceptable skinned-mesh GPU cost, shadows, memory and frame pacing.

Gameplay Core, damage, moves, initiative, inventory, missions, saves, ownership, Horde, Pathweave and World Collision are unchanged.

## Remaining production passes
Individually authored sculpt/retopology and final atlas textures for all player/enemy models; more polished materials/rigs and animations; additional canon-approved roster model/preview coverage; physically inspected battle and Collection lighting and size-specific LOD/performance. This PR alone does not complete the user's final high-quality model approval requirement.
