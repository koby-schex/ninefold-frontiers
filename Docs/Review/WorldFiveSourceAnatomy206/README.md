# Ninefold: Frontiers — PR #206: Source-model anatomy revision

## What is new
For the first time in this art sequence, the **committed original source OBJ geometry itself** is revised, and Unity's packaged runtime meshes are updated **byte-for-byte to match**. This differs from PR #203–205, which operated through source-preserving runtime vertex-displacement effects.

### Riftwalker — Vaskel
- Updated 894 source vertices in the original suspended crescent torso and counterweight, up to about 0.0402 model units, shaping its actual primary organic cross-section rather than only adding surface ripples.
- No leg, ankle, foot, contact pad, or inferred propulsion anatomy is introduced. The standing Avarin partner remains separate and untouched.
- Retained exact original named parts, vertex/face indices, original UV indexing and original materials.

### Burdenbeast — Tervan
- Updated approximately 4,483 source vertices in the original body, eight weight-bearing limbs and associated support ridges, up to approximately 0.1031 model units.
- Adjusted broad body mass, limb support width and ridge seating, with smooth boundary falloff to retain the existing eight contact pads and original equipment placement.
- Preserved all original parts, triangles, UV indices and Avarin partner. To pass full OBJ data through the source Git API, source vertex and UV decimal representation is now 0.0001-unit precision (~0.1 mm in source meters). It does not change vertex/face counts or UV topology; visual inspection remains required for fine UV seams.

## Authoring pipeline and runtime
- Added `BuildTools/Art/worldfive_source_sculpt.py`, the reproducible anatomy transformation used by `build_worldfive_roster.py` when rebuilding either source model.
- Both updated `SourceArt/<Model>/<Model>.obj` and `Assets/Ninefold/Resources/WorldFiveBondModels/<Model>/<Model>.obj.bytes` use matching Git blob hashes.
- The existing Unity source parser, GPU skinning, materials, weighted rigs, art-review mesh exporter, and bounded secondary surface detailing continue to run on the **new actual source geometry**.
- New required CI validator confirms source-to-runtime SHA256 equality, original vertex/triangle/part counts, no Vaskel legs and exactly eight original Tervan legs/contacts. Existing Core tests still verify the packed asset copies.

## Art acceptance boundaries
This is a **genuine source mesh replacement pass**, not an assertion that the models now look like polished AAA or final canon-approved assets. In particular, it does not yet add manual artist-authored topology/UV islands, high-resolution authored sculpt maps, new animation clips, or professionally approved texture paint. All procedural silhouette changes are provisional and must be evaluated against the locked World Five visual master and the Master Lore & World-Building Archive.

Before promoting these assets to approved models: inspect full and battle-camera review renders, specifically Vaskel counterweight volume, Tervan limb intersections and foot placement, body/platform relationships, UV seams, skinning deformation, Unity native compilation and iPhone 14 device frame time. Reject changes that introduce a swollen/generic look or contradict the locked visuals.

No combat, ability, campaign, Horde, Pathweave, World Collision, monetization or save-format changes.
