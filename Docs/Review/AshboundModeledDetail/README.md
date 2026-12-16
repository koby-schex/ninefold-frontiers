# Ashbound modeled detail pass

Scope: all six existing Ashbound enemy archetypes, following their approved
World Five addendum and established Avarin species shapes. Same rigs, field
equipment and wearer bindings. No new glyphs, canon, equipment, combat rules,
playable characters, wildlife, or battlefields.

The phase is high-value local detail, not across-the-board mesh density:

- Two defining original gear pieces per role now use chamfered cross-sections
  and an authored combination of raised shoulders and recessed faces. Flats are
  cut into the previous equipment envelope with very shallow outward ridges
  to preserve existing straps and housings. Forager:
  reader and relay; Striker: impact housing and contact ridge; Castigator:
  cage and spool; Wrecker: contact pad and load shoulder; Seer: cassette and
  hinge; Witness: registry satchel and signal support. Original attachment
  circles and cap vertices are unchanged.
- The mesh itself carries the temple-face socket and cheek planes, folded
  fabric edges and layered hems. No extra fabric shell, floating trim, or
  new rig part was introduced; cloth uses the existing clearance check.
- Repo review exports the same 128px grayscale albedo bytes used in Unity,
  with the shared tint. The software view now interpolates source normals
  and samples those textures, so triangle shading artifacts do not stand
  in for texture or topology. It is still a static software raster, not
  a native Unity PBR, normal-map, animation or mobile profiling pass.

## Triangle budget measured on exact assembled OBJ

| Role | Before | After | Added |
| --- | ---: | ---: | ---: |
| Rift Forager | 21,876 | 22,260 | 384 |
| Parted Striker | 22,616 | 22,920 | 304 |
| Seam Castigator | 25,700 | 26,228 | 528 |
| Anchor Wrecker | 27,588 | 28,164 | 576 |
| Afterecho Seer | 26,264 | 26,656 | 392 |
| Camp Witness | 26,524 | 26,828 | 304 |

These are rest mesh source counts, a 1.15–2.09% increase, not timing estimates.
No additional render material or collider was added.

## Review

1. Export the exact runtime models from main before this change and from this
   branch with FirstEncounterMeshExport, in separate folders.
2. Run `BuildTools/Art/compare_ashbound_modeled_detail.py` with the before and
   after `FullAshboundRoster` folders and an output PNG. Repeat with
   `--detail` for matched camera aim isolating the same existing signature parts.
   Both sides use the new export's shared albedo, lighting, and camera.
3. Review the generated tactical and detail sheets from First Encounter
   Art Review and use native Unity portrait framing for an eventual animation,
   lighting, and device-cost check. The evidence here does not lock final art.
