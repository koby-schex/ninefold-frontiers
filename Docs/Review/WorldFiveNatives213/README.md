# PR #213 — World Five connected native enemy body refinement

## Actual implementation

This pass changes the **connected 3D signed-distance fields** consumed by the game's live tactical skinned mesh generator for all eight existing native enemies. It does **not** claim to replace the models with newly hand-authored Blender sculpts.

- **Rift Forager:** modest sternum/shoulder tissue plane within the original Avarin source; existing face, bipedal contact anatomy, gear and fabric are preserved.
- **Parted Striker:** targeted lateral shoulder pressure plane in existing bulk.
- **Seam Castigator:** subtle upper shoulder texture-plane modulation of established anatomical mass.
- **Anchor Wrecker:** deeper shoulder/waist mass definition consistent with original heavy silhouette.
- **Afterecho Seer:** localized asymmetrical-appearing directional upper pressure surface, without additional organs.
- **Camp Witness:** waist-plane response within the existing body.
- **Seamstalker:** targeted narrow forequarter volume modulation, preserving all six original joints and its predatory profile.
- **Sillrunner:** broader lower trunk plane with the original six planted limb positions and rounded ecology silhouette.

All modifications are blended into existing connected model surfaces **before** cached triangulation, rigging and battle rendering; no separate primitive parts, hidden per-frame geometry allocations, stat changes, new weapons or faction marks.

## Review / acceptance matrix

| Enemy | Keep intact | Inspect in native Unity |
|---|---|---|
| Rift Forager | Original Avarin face and two fitted garment panels | Shoulder continuity, head/arm fit |
| Parted Striker | Original contact equipment and pivots | Distinguishable attack profile |
| Seam Castigator | Existing right cage and material regions | Crown/shoulder clarity |
| Anchor Wrecker | Existing anchor contact hardware and heavy mass | Stability of waist and arm attachment |
| Afterecho Seer | Established Wake instrument arrangement | Silhouette without face intrusion |
| Camp Witness | Existing registry and left/right relay equipment | Garment/body separation |
| Seamstalker | Six joints, eyes, crown, tail | Front/rear torso and foot continuity |
| Sillrunner | Six joints, eyes, original sensory folds | Broad runner body vs narrow stalker |

## Verification

- Added **NativeStructural213** core test for all six Ashbound roles, source SDF finite values, differentiated regional form, Avarin face clearance, skin-weight indices, and both wildlife body fields and six-limb joint coordinates.
- All existing closed connected mesh topological checks (single connected component, no open edges, bounded triangle and vertex budgets) remain required in the Windows and Ubuntu core suite.
- Added `BuildTools/Art/validate_native_roster213.py` to required repository structure CI. It confirms actual battle model source use and preservation of existing six-role animation interfaces.
- All previously approved anatomy and source wearables remain unmodified. Existing role-specific attack and rest animations are preserved.

## Limitations

These are **targeted mathematical source geometry refinements**, not comprehensive professionally authored final meshes, new animation clips, cinematic 3D remeshing, or canon approvals. Actual Unity 6.3 URP battle renders, 3D inspection and device GPU performance have not been completed by this patch. Final art direction still requires authoritative Ninefold reference-image comparison and source-sculpt replacements that can be inspected in battle and Collection at the correct size.
