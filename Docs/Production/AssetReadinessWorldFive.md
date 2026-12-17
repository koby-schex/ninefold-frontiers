# World Five asset acceptance register

This is a production checklist, not lore or a claim that any asset is AAA-ready. Scope: existing World Five 3D actor and cover families. No battlefield layout, procedural generation, navigation, collider, camera, or save changes are authorized in the asset workstream.

## Release standard

- **Canon source:** compare each playable species/body, companion, material palette and equipment to the locked World Five showcase and applicable Master Lore Archive. Use the Ashbound Canon Addendum for Ashbound anatomy and salvage. Mark design interpretations separately; no new canon by inference. Native wildlife with only prototype specifications is provisional and cannot be called canon-verified.
- **Art:** identifiable by silhouette even in grayscale at normal 58° portrait battle zoom. Keep skin, cloth, metal and stone visually distinct by actual geometry where silhouette changes, and by albedo, roughness and normal relief where they do not. Check front, rear, turned and occluded poses. Presentation close-ups do not clear this gate.
- **Motion:** deliberate weight transfer; credible foot plants and contact timing across straight motion, starts/stops and turns. Native test must include a walk into an interrupted or cancelled action, hit, heal and defeat with no clipping, sliding or root drift. Structural FBX checks and a reference path do not prove this in-engine.
- **Mobile:** review mesh/UV/material/skin budgets and LOD changes together, not individual triangle counts alone. Verify readability, animation blending, GPU/CPU time and texture pressure with multiple actors on the oldest supported device class and spot-check on iPhone 14. Keep existing fallbacks rehearsed; no automatic production mapping just because a draft passes CI.

| Family | Current review work | Still required before production |
| --- | --- | --- |
| Rift Forager | Existing approved direction; baked maps; grounded walk and reader gesture; discrete starts/stops and turns; new breathing, head scan, and received reader-hand contact checks. | Native blending, speed matching, device profile; tightening face and small forms at battle zoom. |
| Anchor Wrecker | Rebuilt pad, shoulder and harness; normal bake and six weighted starter clips with a different gait. | Native motion/texture review and hardware profile. |
| Parted Striker & Camp Witness | Rigged first-pass assets and separate v2 silhouette studies. | Further profile separation, distinct material finish, production motions. |
| Seam Castigator | Distinct V3 spool guard and materials; six character-specific clips, rigid-guard attachment, grounded recoil, and a rotating art-only spindle. | Native blend and contact review; mobile budget at real tactical scale. |
| Afterecho Seer | First rigged candidate and revised source design. | Stronger outer contours, realistic forms and role-specific grounded motion. |
| Ilyth / Great Strider | Creature and keeper remain separate. Locked-reference source study plus reduced 24,420-triangle static FBX with baked atlas. | Finish review, full rig, keeper alignment, grounded four-contact motion, native test. |
| Vaskel / legless Riftwalker | Locked-reference source study and separate import previews. | Match locked likeness, materials, levitation/turn treatment and native integration; no legs. |
| Olyra / Living Veil (rest and protective) | Existing runtime forms preserved; locked-reference Blender rest/protective mesh and membrane study. | Portable material, matched transitions, native render and performance. |
| Tervan / Burdenbeast | Existing runtime form, not replaced here. | Source-locked weight, hide/rigging detail and gait. |
| Serai Venn & Nethra | Locked panel controls their relative heights and integrated biological halo; not a replacement item in this draft. | If and when staged, independently check exact locked likeness and protect reveal context. |
| Sillrunner & Seamstalker | Existing situational wildlife has game prototypes. | Find exact approved references before declaring anatomy or final redesign canon; do not promote placeholder specifications. |
| Low and tall slate cover | High- and mid-detail FBXs, same bounds and maps, >99% mean silhouette overlap in sampled views. | Native LOD switching and readability/footprint comparison. |
| Salvage screen, fracture scatter, tile, remaining reusable scenery | First textured screen, fracture scatter and tile review meshes exist. | The crafted salvage, decorative scatter and seamed tile each have separately checked variants. Other reusable scenery still needs per-piece finish and native review. No map layout/generation work in this pass. |

Print test measurements next to their conditions and leave uncertain design details in the review queue. Add other existing 3D families here as they become visible in the production asset inventory; do not count placeholders or every repeated map placement as a finished asset.

**Stance checkpoint:** Striker, Witness and Seer now have separate sculpted/baked one-clip candidates; see `AshboundStance04.md` for multi-angle evidence. Their complete controller clip sets and live Unity/iPhone reviews are still open. Do not replace the original role bindings with these single clips.
