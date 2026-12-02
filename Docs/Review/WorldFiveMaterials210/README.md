# PR #210 — World Five material cohesion and isolated studio lighting

## Implemented

### Shared source-backed physical response
- Added `WorldFiveMaterialFinish210`, a Unity-only shared material finish helper. Real skinned source models and the actual Ashbound/wildlife battle materials use bounded material-property categories rather than arbitrary surface gloss.
- **Four playable bonds:** existing source material names classify soft tissue, load-bearing joints, mineral/ceramic architectural pieces, cloth, and authored membranes differently. The **same source mesh/material construction** feeds battle and Collection. Original packed normal/finish maps remain authoritative.
- **Olyra and Ilyth membranes:** preserve authored alpha, opacity and geometry. Membrane surfaces have low normal relief and are excluded from opaque shadow casting. This pass does not add new markings or anatomy.
- **Ashbound:** shared material setup separates Avarin skin, living crescent, field textile, recovered equipment, Wake hardware and dark recesses for all six existing archetypes without cloning one material per actor.
- **Native wildlife:** Seamstalker and Sillrunner now have distinct deterministic neutral-grain hide patterns, each reused across actors alongside their existing species-specific normal maps.
- **Texture memory:** existing three small reusable 128px procedurally generated neutral-grain images become five; no dynamic per-frame textures, atlas rebuild, per-character material allocation or larger texture tiles.

### Lighting
- The battlefield continues to use **one shadow-free directional key** with calibrated neutral-cool light and no per-unit key/fill lights; existing contact-shadow and impact-light behavior remains.
- Collection's isolated preview layer now uses **three shadow-free directional studio lights**: neutral key, soft warm fill, and cool rim. This adds **two lights only to the isolated Collection render camera**; they never illuminate combat.
- Collection still uses the original source-backed skinned models with PR209's capped 12Hz manual RenderTexture refresh, shared animation, rotation and zoom.

### Validation
- `BuildTools/Art/validate_worldfive_material_finish210.py` checks shared Battle/Collection integration, nonopaque membrane shadows, source texture palette scope, isolated studio light culling, texture dimensions, and 12Hz refresh limits.
- Repository checks include the new contract. Existing cross-platform .NET Core tests and art-review workflows remain untouched.

## Scope and limitations
This is a **runtime materials/light presentation pass**, not a complete professionally authored material library. No individual 4K PBR texture bakes, new game-ready retopology, creature skin groom, final canon material approval, or physical iPhone GPU proof is claimed. Original model source assets and gameplay systems stay unchanged.

## Pre-merge quality gate
1. Repository structure and Windows/Ubuntu .NET tests pass.
2. First encounter, Great Strider, Living Veil, playable roster, battlefield terrain art-review checks pass.
3. Unity 6.3 LTS URP import and compilation, shader keyword/material inspector verification on the actual Lit shader.
4. Test all four bonded models, all six Ashbound archetypes and both native wildlife species at actual portrait tactical camera scale and in Collection.
5. Inspect transparent Olyra membranes against dark and bright backgrounds, including protective pose; test preserved alpha without jagged clipping or opaque shadows.
6. Inspect material finish against approved locked World Five art. Unapproved palette changes and new lore/markings must not be introduced.
7. Profile Collection vs battle GPU render time, camera/light culling, static 128px texture residency, device thermal/fps on physical iPhone.

Next pass #211 should focus on remaining source-model sculpt deficiencies, native Unity visual test evidence, mobile performance and targeted fixes—not assume a materials-only polish achieves final model quality.
