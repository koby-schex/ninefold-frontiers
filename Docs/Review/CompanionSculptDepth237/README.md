# PR237 — Existing companion sculpt depth and silhouette refinement

This PR changes **actual source-backed vertices**, not merely shader settings or a shared animation curve. The additions apply only to already modeled body tissue, and flow through the same Core sculpt function used by the Unity skinned-mesh renderer and the offline complete-model exporter.

## Sculpt refinements
- Great Strider (Ilyth): paired thorax load planes in its existing four-legged torso.
- Riftwalker (Vaskel): broader load definition across its existing suspended crescent torso; it remains **legless** and cannot gain ground-contact limbs.
- Burdenbeast (Tervan): subtle shoulder-to-body load planes on the established elongated torso, and tapered mid-shaft fullness on its existing eight supports.
- Living Veil (Olyra) remains unchanged; its protected five lobes and morph correspondence are untouched.

All relief uses smooth local masks to avoid seam steps at original attachment boundaries. There are no new parts, bones, companions, markings, gameplay colliders or movement data. The Avarin partner and all protected equipment remain byte-for-byte sourced from their prior geometry.

## Gates
- The existing Windows/Ubuntu Core tests check exact body-source displacements, rigs, bounds, and protected parts; PR237 adds a dedicated local-load-plane test.
- `python BuildTools/Art/validate_companion_sculpt_depth237.py` checks source authoring, runtime/export agreement, anatomy boundaries and test registration.
- The repository runs the entire validation suite (including older art contracts) rather than stopping after one failure.
- **Do not merge before all required GitHub checks pass on the latest commit.**

## Native acceptance
1. Unity 6.3: view Great Strider, Riftwalker, Burdenbeast at the normal portrait battle-camera size, from front, side and rear. Sculpt changes should read as modest organic volume rather than mechanical plates or protrusions.
2. Compare against current Living Veil and Avarin partner anatomy. There must be no new appendage or changed partner mesh.
3. Observe attacks, rests, movement and defeat; confirm no skin stretching, mesh clipping or visible seams where sculpture fades into protected joints.
4. Confirm offline model review and in-game meshes use identical refinements.
5. Inspect on a physical iPhone 14 for mesh fidelity, stable frame pacing and smooth transitions.

Automated source and Core tests cannot independently certify native Unity compilation, lighting quality, frame time or final visual-art approval.
