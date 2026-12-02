# PR #207 — source-backed Collection model studio and World Five rendering

## Implemented
- Collection model preview and roster portraits now receive an **actual isolated RenderTexture image of the same source-backed skinned companion + Avarin model used in World Five battle** for the four standard World Five playable IDs. The previous fallback remains for unsupported IDs; no speculative Apex or enemy artwork is invented.
- The isolated studio has a dedicated camera/layer, a soft directional key, full-model orthographic framing and controlled rotation/zoom. No object is added to gameplay or the battle camera. Each preview is rendered only on request, not per frame; textures are recycled on host destruction.
- For existing source-backed companion models: trilinear mip sampling with anisotropy, reduced mip bias at portrait scale, restrained metallic treatment based on existing named *mineral / ceramic / frame* source materials, and opaque-only shadow casting/receiving. Transparent membranes do not cast opaque shadows.
- Connected World Five Ashbound and wildlife skinned meshes can participate in directional shadows. This changes *visual presentation only*, not their anatomy, target hitboxes, combat outcomes or movement logic.
- Added a mandatory source-structure validator to the repository workflow. The existing source geometry, unit kits, ability logic, save schema, Horde, Pathweave and World Collision remain untouched.

## Exact scope and important limitations
This is **not a complete all-roster AAA model overhaul**. This source-backed preview is enabled for four existing World Five standard bond IDs; unapproved Apex/other faction models and enemy units do not suddenly become canon-approved source models. The enemy shadow improvement applies to existing connected Ashbound/wildlife battle models, not generic placeholders. Existing world source assets have not received new authored high-resolution textures or a new manually sculpted high-poly bake.

**Native Unity compilation, URP camera RenderTexture support, screen presentation and memory footprint, iPhone 14 performance (including shadows), and locked-canon visual comparison have not been verified by repository source checks.** The preview camera's render behavior and device frame time need an Editor/mobile review. If shadow cost is excessive, gate shadow casting by quality level rather than reducing model identity. Do not mark any source mesh as final canon art without explicit approval.

## Required manual visual review
1. In Unity 6.3, open Collection and inspect the four World Five bond entries: Great Strider, Living Veil, Riftwalker and Burdenbeast. Verify their same source-backed meshes appear in full in the model viewer and portrait thumbnails, with rotation and zoom functional.
2. Verify Living Veil's broad silhouette is not clipped, the Vaskel Riftwalker stays fully legless and the Burdenbeast retains exactly eight contacts.
3. Compare models in battle and Collection for matching surface response, facial readability and silhouettes, including multiple lighting angles. Verify camera RenderTexture behavior under URP on device.
4. Play Ashbound and wildlife encounters. Check enemy mesh rendering, shadow readability, GPU frame times, battery/thermal behavior and absence of seams or dark artifacts.
5. Inspect model assets against the Master Lore & World-Building Archive and locked art. The tasteful material response is **not** a new canon symbol or marking.

## Production follow-ups
Actual artist-quality overhaul of **every** enemy and roster model still requires original high-density source sculpt/retopology, UV refinement, authored normal/roughness/albedo texture baking, polished rigs/animations, and individually reviewed output. Add source-backed preview coverage for additional playable and enemy models only when authoritative, approved mappings and render assets exist.
