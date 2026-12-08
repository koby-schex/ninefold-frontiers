# PR236 — World Five Ashbound real surface-detail separation

## Purpose
Improve the actual live Ashbound character renderer, not just timing envelopes. The existing six Ashbound roles share the same approved source anatomy and equipment assembly. Until now, Avarin skin, mantle and salvaged equipment all sampled provisional wildlife normal maps. This change gives each existing material category its own gently differentiated **light response**.

## Changes
- New three-family 128×128 tileable tangent-space normal textures: Avarin skin pores, sensory mantle fibers and brushed equipment abrasion.
- Connect these to the **existing shared** skin, mantle, field-cloth, gear and Wake materials. No new materials or per-enemy textures.
- Packed AG tangent normals match the already-used runtime shader convention; maps are generated deterministically once per battlefield, uploaded as mipmapped GPU textures and released on renderer disposal.
- Wildlife Sillrunner and Seamstalker retain their existing maps; canonical skin colors, creature silhouettes, skeletal rigs, Riftwalker anatomy, collision, selection and gameplay rules remain unchanged.
- Source regression `BuildTools/Art/validate_ashbound_surface_detail236.py` accompanies all existing repository validation.

## Review and acceptance
1. In Unity 6.3 inspect Forager, Striker, Castigator, Wrecker, Seer and Witness at portrait battle-camera scale. Skin, mantle and equipment should now read as different physical materials without patterned paint, logos or new markings.
2. Confirm texture seams do not reveal obvious tiling, the mantle is not glossy plastic and equipment does not appear covered in organic pores.
3. Verify all six enemies retain identical authored geometry, bone influence, equipment shape and combat timing.
4. Run repeated mission starts/teardowns; no retained textures or progressive resource growth.
5. Validate on a physical iPhone 14 under multiple established World Five battlefield moods; confirm memory and GPU frame budget remain acceptable.

This change does not certify the final artistic quality of the meshes. Unity Editor compilation, iPhone visual review and performance benchmarking require native validation. Do not merge until every required PR check is green.
