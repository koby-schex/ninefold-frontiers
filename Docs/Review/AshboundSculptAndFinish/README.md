# World Five: Ashbound silhouette and surface pass

The six existing anonymous enemy roles needed less of a horned, round
blockout appearance. The old source swept the living crescent mostly out
sideways; that made it read as a pair of horns from the front. The existing
paired shape and filaments now sweep towards the nape, stay on the same head
joint, and retain their organic roots. The head and brow now flow into the
neck, the torso and feet are less bulbous, and the common shoulder salvage
sits closer to the body.
This is actual runtime mesh work, not repainting a screenshot.

Reference: the approved World Five Ashbound canon addendum controls enemy
identity; the locked World Five Avarin Continuance showcase is the shared
species-form reference, not an exact Ashbound costume sheet. No canon file
or playable character was changed. The existing six archetypes, biological
features, gear, joints, equipment contours and combat rules are preserved.
These are provisional art values, not new faction lore or markings.

- Runtime and the offline OBJ renderer now use the same base color values.
- Ashbound skin, existing sensory mantle, textile and salvage receive distinct
  tiled albedo grain. Cloth has its own normal map instead of borrowing metal
  abrasion. Existing gear contact finishes, wildlife treatment, and the
  battle-wide resource ownership path are retained. All new maps are 128px
  and shared across actors; no new draw material per actor.
- The offline before/after is the same renderer, camera, and lighting with
  source geometry and matching flat color. It does not simulate Unity PBR
  textures, shader response, moving poses, seam clearance, or a physical iPhone.

## Verification

Run the full Core executable and repository checks, then export all six
assembled meshes and run the existing detail/tactical and silhouette audit.
Review the shared Avarin sweep, eyes, shoulders, and feet against the original
exports from the merged World Five visual pass. Native Unity 6.3 lighting,
motion clearance and physical iPhone performance are separate visual checks,
not something an offline software raster verifies.
