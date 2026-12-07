# PR #212 — Structural creature polish and quarantined authored-asset pipeline

## Scope of actual changes
This patch moves beyond surface shader tuning in two targeted locations, **without replacing any canon mesh or claiming that the result is a complete hand-sculpted AAA creature**.

1. **Riftwalker / Vaskel** — More continuous existing crescent-torso medial/lateral supporting volumes and bounded counterweight mass, fading through the original source junctions. **No legs, contacts, extra body parts, new materials, special powers or rider changes.**
2. **Burdenbeast / Tervan** — Additional low-frequency load-bearing torso planes and tapered mid-limb mass along the **same eight existing limbs**. Foot-contact and shoulder-end deformation fades to zero; all source parts and independent Avarin remain unchanged.
3. **All four bonds** — Existing locked source assets, named parts, source rigs, skinning weights and materials remain unchanged. The production renderer and source review exporter both use `PlayableBondSculptFinish` so there is no mismatched alternate geometry.

## Replacement asset workflow (new)
`BuildTools/Art/validate_bond_replacement212.py` offers strict **candidate-only** review for any later externally sculpted OBJ. It **does not import, activate or canon-approve** replacement geometry.

Example:
```bash
python BuildTools/Art/validate_bond_replacement212.py \
  --bond Riftwalker \
  --original Assets/Ninefold/Resources/WorldFiveBondModels/Riftwalker/Riftwalker.obj.bytes \
  --candidate /path/to/artists/Riftwalker.obj \
  --report /path/to/output/Riftwalker-preflight.json
```

The preflight rejects duplicate names, unsupported OBJ statements, invalid numeric coordinates, missing source parts, unsupported material symbols, unexpected material assignments, missing/degenerate triangles, excessive scale drift and impractically dense candidates. Vaskel forbids new limb terms. Olyra's original base/protective correspondence requires a specialized artist-approved, exact-topology replacement and remains under strict quarantine.

The next production step for externally authored candidates is **not a blind rename into Resources**. A proposed replacement must undergo separate QA of the rig pivots, UVs, protective blend shape, skinned surface deformation, native Unity import, mobile draw cost, and visual agreement against locked canon. The existing source assets should remain the fallback until that approval.

## Automated validation
- `Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs` checks representative changed physical volumes, stable contact/anatomy and existing numerical sculpt bounds across the real source meshes.
- `BuildTools/Art/validate_structural_rebuild212.py` exercises candidate OBJ rejection of new Vaskel anatomy, over-scale meshes, unsupported group statements and duplicate source part names, while validating live battle/offline export integration.
- The required repository CI now runs the additional contract.
- Existing Windows/Ubuntu Core tests, source art-review workflows and source-wide topology tests remain unchanged.

## Acceptance limits and quality risks
This PR improves **bounded source-vertex geometry and the professional asset replacement workflow**, not a full Blender-authored character replacement. Anatomical transformations are small by design, so major improvements to creature silhouette still require approved source remeshing, UV retopology, material bakes, rig weight review, and artist-direction signoff. No physical Unity or iPhone test was run by the authoring tool. High-fidelity replacements will be prepared and reviewed individually rather than inventing lore-inaccurate components.

**Recommended review order**: Vaskel profile from front and side in Collection; Vaskel legless battle motion; Tervan eight-contact planted silhouette; Tervan actor at portrait tactical camera; Ilyth four limbs; Olyra membrane/protective shape; all six Ashbound and both wildlife unchanged.
