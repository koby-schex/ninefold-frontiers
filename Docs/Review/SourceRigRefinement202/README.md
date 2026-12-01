# Ninefold: Frontiers — PR #202: Riftwalker & Burdenbeast source-rig refinement

## Status and scope
This is an implementation tranche for the requested major World Five 3D character milestone, **not a claim that the original source meshes have been resculpted or declared production-ready**. The live battle already renders complete original World Five OBJ/MTL/PNG pairs with source skinning, not single-block placeholder tokens. No mesh, anatomy or locked reference art is replaced, and no new unit abilities are authored.

### Implemented improvements

**Riftwalker — Vaskel (legless)**
- A new source-weighted suspension/glide motion on its existing body joint, with bounded elevation and heading response.
- Counterweight/tail articulates independently with a slower opposing recovery to attacks and hit recoil.
- The animation rig contains **zero Vaskel locomotor limb chains**; the separate Avarin partner retains the original authored anatomy. No grounded feet, leg joints or floor IK are introduced.

**Burdenbeast — Tervan (eight contacts)**
- Reworked the source-weighted eight-contact support timing: four staggered paired phases, extended stance and shortened swing.
- Individual existing foot pads lift only during their swing and return to their authored rest placement; no simultaneous full-body hop or gameplay position changes.
- Added restrained heavy body sway and attack bracing, distinct from the Great Strider's four-contact gait.
- Preserved original civic platform, Avarin partner, gear and full paired source shapes.

**Original source materials**
- Refined URP normal strength and packed finish response for the existing named Vaskel tissue/flexure, Tervan hide/joint, cloth and membrane sources. Original author-created color, normal and finish maps remain in use.
- No arbitrary emissive effects, new limbs, invented traits or source texture replacement.

### Tactical-angle source comparison
The existing model-review exporter now writes additional **actual source mesh** states for Riftwalker and Burdenbeast: rest, movement, attack and impact. The software review produces `Riftwalker-Burdenbeast-Tactical-Poses.png` at the 58-degree battlefield tilt. This is an inspectable review artifact, not a Unity screenshot, art approval or replacement for iPhone testing.

### Regression/CI
- Added Core unit test covering Vaskel's zero limbs, visible hover/counterweight articulation, Tervan's eight pads and staggered planted gait at rest/movement.
- Existing exact-asset SHA256 checks remain authoritative; source and Resources bytes are not changed.
- Added a source-structure validation script to the required Repository checks workflow, explicitly guarding original source skinning and materials.
- No changes to stats, damage, tactical movement, campaign, Horde, Pathweave, World Collision, offline behavior, or saves.

### Art acceptance required
The Master Lore & World-Building Archive and locked images remain the only basis for final canon acceptance. This code-level refinement **does not** meet the user's requested final sculpt quality by itself. Next art-production steps must include actual source sculpt/retopology refinement, detailed material/UV reviews, complete animation-clip review, LOD optimization, approval against locked visual reference and 390×844 / 320×568 portrait battle-camera captures. A native Unity 6.3 build and iPhone 14 performance/visual check are required before promoting any asset to canon-approved runtime catalog.

QA: inspect both units in World Five Mission 1 where available; confirm Vaskel never makes grounded limb motions and Tervan maintains distinct staggered contacts during move, attack and defeat; verify all other playable units still render and Olyra's protective morph remains intact.
