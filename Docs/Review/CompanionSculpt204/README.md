# Ninefold: Frontiers — PR #204 — Anatomically tapered source sculpt and measurable art QA

## Implementation
This PR advances the real source-mesh geometry work introduced in #203. It is NOT an approved or production-quality replacement sculpt.

- Refine the Vaskel Riftwalker's original crescent torso and legless counterweight with broad longitudinal folds and gentler cross-flow. Each geometric displacement is multiplied by a smooth attachment mask, so relief fades into the original geometry near crescent/contactless ends.
- Refine the Tervan Burdenbeast's original long muscular torso, eight actual weight-bearing limbs, and attached support ridges. Mid-limb structure fades before the original foot pads and shoulder transitions, rather than breaking abruptly at attachment lines.
- Keep geometry offsets bounded and deterministic, computed from *existing source vertex coordinates and normals*; all Olyra/Great Strider geometry, independent Avarin anatomy, original OBJ/MTL/PNG files, skin weights, bone indices and gameplay colliders remain unchanged.
- Keep Unity runtime and offline source mesh exporter on the **same pure-Core sculpt implementation**. Real exported geometry continues to generate original-versus-sculpted portrait battle-camera comparisons, not illustrative substitute models.
- Add measured sculpt data in the dedicated art-review output `vaskel-tervan-sculpt-metrics.json`: modified source vertices, untouched vertices, affected source parts, maximum displacement and RMS displacement. This supports rejecting technically passing but visually inconsequential art updates.
- Add Core tests for zero displacement at sampled source attachment boundaries, nonzero interior sculpt, and zero changes to the Avarin partner. Existing >200 actual modified vertices and maximum 0.018-unit displacement checks remain.
- Add a CI regression gate for source specificity, attachment taper, partner isolation, and quantitative export.

## Lore controls
The Riftwalker's Vaskel is completely legless; no creature limbs, feet or ground contact joints are introduced. Tervan retains its eight established support limbs. Neither has new abilities, physiology, faction status or civic structures. All current art is still provisional pending comparison with locked images and the Master Lore & World-Building Archive.

## Release review
- Examine the **actual source sculpt comparisons** from the playable starter roster model review workflow. Reject if silhouette or relief is less convincing than baseline.
- Native Unity 6.3 import/compile and portrait-device screenshots are still required. Source tests and offline mesh projections do not verify URP lighting, transparency, animation clipping or iPhone frame time.
- Real artist-led retopology, bespoke high-resolution sculpting, production UVs/texture finishing, authored animation clips, LODs and final canon approval are still outstanding. Do not describe this as fully polished AAA art.

No changes to Core combat rules, initiative, campaign, Horde, Pathweave, World Collision, save format or monetization.
