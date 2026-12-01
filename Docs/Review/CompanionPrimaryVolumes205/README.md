# Ninefold: Frontiers — PR #205 — Large-form Vaskel & Tervan sculpt at battle camera scale

## Implemented in the live Unity meshes
The existing source art for Vaskel and Tervan is large, multi-megabyte OBJ/MTL/PNG data. This PR **does not claim to have replaced or retopologized those source files**. It works on the actual skinned vertices during Unity's one-time mesh import pipeline, sharing identical geometry with the independent offline review exporter.

- **Riftwalker / legless Vaskel:** stronger broad anatomical ridge down the original suspended crescent torso and directional counterweight/flank volume; no new limbs, floor contacts, or unapproved biology.
- **Burdenbeast / eight-legged Tervan:** deliberately sculpted large support masses along existing back, paired muscle bundles on the original eight weight-bearing legs and visible integrated support ridges; unchanged contacts, shoulder/end attachments and independent Avarin partner.
- The previous smooth anatomical taper remains in place. The per-vertex displacement safety limit is expanded from 0.018 to **0.060 source units** to permit meaningful silhouettes without detached geometry or radical invention; actual maxima are tracked in the established JSON sculpt report.
- Both Unity and the offline source exporter now include the refined extents in their render fits. This prevents more prominent anatomy from clipping in the portrait battle camera or creating misleading comparison framing.
- The same existing exact-source review workflow produces real rest/motion/attack/hit model comparisons and before-versus-after sculpt sheets. These are software-projected geometry, **not Unity screenshots**.

## Automated acceptance
- The original packed OBJ/MTL/PNG byte-identical checks remain. No source files or lore master are rewritten.
- Existing Core tests enforce unmodified partner/gear, unchanged Olyra/Great Strider, anatomical boundary taper, finite normalized relief and a 0.060-unit displacement ceiling.
- A new Core test requires actual large-form profile amplitudes on both Vaskel and Tervan, and adds regression coverage to the mandatory repository checks.
- Stats, combat outcomes, Pathweave, Horde, World Collision, campaign and player saves are unchanged.

## Outstanding art-production tasks
This is a substantially more visible **in-game sculpt pass**, not an artist-approved final creature. Exact source replacement, detailed topology retargeting, new texture/UV painting, authored rig animations, true Unity battle screenshots, iPhone 14 GPU/frame-time checks and visual approval against the Master Lore & World-Building Archive remain outstanding. Do not promote it as commercial-quality finished art.

Compare actual review renders at 58° portrait battle camera scale, and reject if broad forms look swollen or inconsistent with authoritative locked art. The legless Vaskel correction and eight Tervan limbs are mandatory.
