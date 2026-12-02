# PR #211 — Actual World Five model-quality audit and local source sculpt pass

## Implemented source refinements

The same existing tissue source vertices remain the authority in both Unity battle and Collection. PR #211 adds modest silhouette-readable **actual vertex displacement** to:
- **Ilyth / Great Strider:** broad central torso compression planes, continuous load-bearing neck variation and soft support-muscle relief along the **existing four limbs**. No new sail, horns, feet or rider anatomy.
- **Olyra / Living Veil:** richer central tissue relief only; the original **five membrane lobes**, protective correspondence and independent Avarin equipment remain untouched.
- **Vaskel / Riftwalker:** already present PR #206–#208 non-destructive sculpt, **legless body and counterweight** retained and audited with no speculative new anatomy.
- **Tervan / Burdenbeast:** already present PR #206–#208 eight-limb source sculpt, retained, with shared quantitative audit of original eight planted contacts.
- **Ashbound and native wildlife:** all **six Ashbound** and **both six-legged proposed wildlife species** now receive explicit native-mesh silhouette/material-region/bone inventory checks in Core tests. Their established source geometry is unchanged in this PR to avoid arbitrary changes to authoritative game silhouettes.

## Source evidence
- `BuildTools/Art/PlayableBondMeshExport/Program.cs` emits **worldfive-source-quality-audit211.json** covering all four original packed source meshes: total real vertices, triangles, source material sections, limb counts, source-part names, modified vertices, changed normals, peak displacement, per-part RMS and altered geometry. This runs against the same non-destructive `PlayableBondSculptFinish` applied in-game.
- `BuildTools/Art/review_playable_bond_models.py` emits **World-Five-Source-Quality-211.png**: four species × front/rear/attack/impact from exported actual source geometry at 58-degree tactical tilt. This is a **software depth-raster review**, not a native Unity screenshot or new canon art.
- `BuildTools/Art/validate_model_quality211.py` checks integration, and optionally runs with `--exports <folder>` to enforce real quantitative bounds, protected source parts and exact canonical limb counts. Required repository CI runs source checks; art-review workflows still own export operation.
- All four original packed OBJ/MTL/PBR assets are unchanged. No save schema, AI, combat stats, collision, target IDs, attacks or gameplay outcomes change.

## Review matrix / acceptance
| Source model | Canon and silhouette must remain | Inspect manually next |
|---|---|---|
| Great Strider / Ilyth | Four support limbs, separate Avarin, source sensory structures | Neck torso transitions, smooth leg supports, visible but subtle muscle planes |
| Living Veil / Olyra | Exactly five original membranes, shelter morph correspondence | Translucent lobes, source central core, protected form in Collection and battle |
| Riftwalker / Vaskel | **Absolutely no legs**; hover/counterweight anatomy only | Creature recognizability, chest/flank silhouette, correct motion at portrait tactical tilt |
| Burdenbeast / Tervan | Eight load-bearing limbs, distinct body mass | Feet, load-bearing transitions, clear eight-limb readability |
| Ashbound / six archetypes | Original six Avarin role kits and anatomy | Visual role differentiation, real fitted equipment, material and combat readouts |
| Native ecology / Seamstalker & Sillrunner | Distinct six-limbed speculative fauna (not locked canon) | Contrast of actual silhouettes/eyes/sensory folds, planted foot poses |

## Unverified limitations
No final hand-authored Blender retopology, individually baked high-resolution texture atlas, professionally keyframed animation clips or production-approved master reference is claimed. For a real visual acceptance decision, run **Unity 6.3 LTS** on the project and inspect two perspectives (roster and actual battle-camera), compare to locked reference images, and test the physical iPhone for memory, thermal and render-frame timing. The software renderer and unit tests cannot certify those outcomes.

## Follow-up
Use the reported per-part audit to prioritize **new independently artist-authored asset replacements** with formal canon approval in later PRs. Do not represent incremental mathematical surface relief as a finished AAA model.
