# PR #209 — World Five creature motion and Collection studio playback

## What changed
- **Great Strider (Ilyth):** the existing shared authored source rig now uses a bounded four-contact body-follow response and trailing sensory-sail joint movement. It neither moves collision roots nor invents new anatomy.
- **Living Veil (Olyra):** the body now exhibits restrained buoyant motion and attack response without changing the five authored membrane lobes or triggering protective morph on idle.
- **Riftwalker / Burdenbeast:** their established legless counterweight hover and eight staggered planted support joints remain the authoritative shared animation plans; this PR does not claim replacement or newly authored animation clips.
- **World Five wildlife:** Sillrunner and Seamstalker use differing tail-balance timing and strike counterturn while retaining their connected skinned source meshes and six limbs.
- **All six Ashbound:** a new deterministic pure-Core role-dependent quiet pose affects the already weighted body/head/arm joints during battle idle; existing role-specific combat, distal joint and equipment gestures remain.
- **Collection:** when a user inspects one of four existing bonded standard units, the model studio now retains the *same* live skinned animation Instance as battle and updates its posed RenderTexture at a capped 12Hz. It renders only while Collection is open and the inspected unit has a cached studio model; there is no animation simulation/gameplay coupling.

## Mobile and lore guardrails
- No skeleton/mesh regeneration per frame; all runtime changes drive existing Transform joints and the existing source mesh.
- Collection updates **one** active model and does not render studio previews on the battle screen; the same model still supports rotation and zoom.
- No root motion, colliders, hit logic, damage, statuses, movement distances, save data or progression are changed.
- Canon invariants: **Vaskel has no legs**; **Tervan has eight contacts**; **Olyra has five homologous lobes**; Ilyth retains four limbs; independent Avarin and original field gear remain intact.
- The same precise source geometry and skinning are used by the roster and battle. Studio refresh is render-budgeted at 12fps, not guaranteed 60fps; actual performance needs device measurement.

## Validation
- Core tests check exact neutral rest, bounded motion, independent living-creature response, role-specific idle differentiation, and preservation of all four companion limb counts.
- Repository structure CI checks that actual battle rigs, studio animation, and page visibility gating remain wired.
- Verify Unity 6.3 build/import, Collection rotation and zoom with moving preview, live combat movement/hit/defeat interpolation, all ten enemy/wildlife actors, repeated scene changes and memory disposal.
- Test physical iPhone for UI frame pacing, long-lived RenderTextures, battery/thermal behavior and animation appearance at battle-camera distance.

## Important remaining work
This is a real **procedural articulation and presentation improvement**, not hand-authored studio animation clips, professional animal locomotion capture, IK planting, secondary soft-body membrane simulation, animator transition graphs, or a finished AAA asset pipeline. Full battle and Collection visual acceptance requires native Unity/iPhone observation against the locked Ninefold references.
