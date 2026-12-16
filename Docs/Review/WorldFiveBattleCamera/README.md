# World Five portrait battle-camera review

The World Five opener is the review scene, not a special-case lighting or
geometry preset. The shared staging uses the resolved terrain mood, not the
mission ID, attempt seed, or phone model. It keeps five related palettes,
stronger separation between playable action and distant scenery, and the
original neutral fixture behavior.

- The Parted Striker retains its existing ridge, palette, and rig. Its contact
  face catches a tighter highlight, and its strike settles sooner.
- The Anchor Wrecker retains its existing pad, palette, and rig. Its contact
  face gets a more matte, rough finish, with a slower recovery and lower spread.
- These finishes are only on those existing parts of the procedural fallback
  meshes. Approved prefabs still take precedence. No lore, mesh geometry,
  source artwork, gameplay, movement, hit timings, or scene files are replaced.
- The effect still follows committed damage. The pair uses four existing shards
  at most, a softer pooled light, and a tighter flash. There is no new shadow,
  resource loading per action, or device-model-specific path.

## Manual acceptance before merge
1. In Unity 6.3 LTS, import both the PR head and its base in **separate**
   checkouts. Build or run the same playtest entry in each. Check the Console
   for compile/import or shader errors.
2. At the default portrait battle camera and zoom, capture matching opening
   battle frames for idle, windup, contact, and recovery. Use an Ashbound
   encounter containing both roles if they are not both fielded in the opener.
   Their silhouette and contact finish should read without relying on the HUD.
3. Compare a generated World Five encounter with a different mood and the
   neutral fixture. Look for stable model identity, readable cover and UI,
   terrain inside the established palette, and no extra flashes on healing or
   status-only playback. Repeat with reduced motion.
4. Profile a physical iPhone 14 and the oldest supported iPhone or equivalent
   lower performance tier after verifying the exported build's minimum iOS.
   Also check a compact portrait viewport, safe areas, and sustained combat.
   Use matched quality settings and log frame time or missed frames versus the
   base. A successful iPhone 14 run does not by itself establish compatibility
   across all supported iPhones. Do not change the deployment minimum here.

The numerical tests exercise all five mood profiles and the contact curves.
Repository checks verify their wiring. Neither is a substitute for live game-
camera footage, native Unity compilation, or physical iPhone measurements.
