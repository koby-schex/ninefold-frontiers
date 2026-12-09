# PR239 — Objective six-role silhouette audit on real assembled World Five models

The First Encounter Model Review already exports eight real live-source enemy meshes and six full Ashbound assemblies, then renders its review sheets. PR239 adds a **machine-readable silhouette audit** of those exact completed OBJ exports.

## What changes
- Read the actual role-specific fully assembled rest geometry from `FirstEncounterMeshExport`. No decorative mockups and no independent replacement models.
- Measure each role's true front and side convex silhouette coverage on shared fixed orthographic framing, plus total body/gear vertex count and 3D bounds.
- Measure each existing equipment assembly separately and report which other Ashbound role has the closest 2D equipment silhouette. Detect an exactly identical equipment footprint.
- Require every role's named signature equipment piece, finite vertex values and complete assembled mesh. No lore-derived guessing from procedural unit IDs.
- Upload `silhouette-audit239.json` with the **same first-encounter GitHub Actions model-review artifact** so every change can be compared across PRs.
- Run the geometry-audit self-test in general Repository checks, and run the full six-model audit in the first-encounter art workflow.

## Interpretation
Measurements can show whether a silhouette collapsed, whether the same geometry was accidentally cloned, or whether model resources unexpectedly grew. **Convex hull is not artistic approval:** a complex model can still look poor while satisfying these checks. The report describes exported rest meshes, not skinned combat poses or native Unity URP renders.

## Acceptance
1. Both Windows and Ubuntu Core rules, Repository structure, full First Encounter Model Review and any other required art review jobs must complete green on PR's final commit.
2. Open the `full-ashbound-assembled-runtime-roster` Actions artifact and review the newly included `silhouette-audit239.json` alongside existing contact sheets.
3. Check all six roles at portrait battle-camera scale in Unity 6.3, at rest and moving. Look for face obstruction, unbalanced equipment silhouette, obvious mesh intersection, and material incoherence.
4. Confirm no additional units, geometry, shaders, art assets, colliders, gameplay logic or resource allocations are introduced.
5. Check physical iPhone 14 model fidelity, GPU memory and frame pacing; software-projected silhouettes do not replace native-device QA.

This PR improves the **review process**, rather than pretending another few percent of procedural sculpt relief equals professional character remodeling. The next production branch can use quantified results to prioritize real model rebuilds.
