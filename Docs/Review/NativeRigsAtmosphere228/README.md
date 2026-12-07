# PR #228 — Native Creature Rig & World Five Atmosphere Fidelity

## Intended improvement
With the revised menu, battlefield materials and approved 3D-model animation bridge in place, this pass improves **the existing native wildlife skeletons**, which were not affected by the generic prefab animation improvements. It also makes the already-present atmospheric scenery respond to the World Five scene's authored visual mood.

### Sillrunner / Seamstalker
- Both creature rigs keep their original six-contact alternating-tripod locomotion, existing continuous meshes, original head and counterbalance structures.
- In idle, the actual skeleton performs quieter distinct species-specific sensing, head scanning, torso settling, balancing-tail/fan lag and very small weight shifts in existing contacts.
- Movement and committed action poses still respect the existing anticipation, follow-through, recovery and footfall phases, with no change to attack timing, damage or selection.
- All effects are derived from the existing animation phase; no per-frame meshes, new bones, procedural extra legs or dynamic body/collision state.

### World Five atmosphere
- The existing **22 bounded motes and two exterior mineral shelves** now animate with different speeds and amplitudes based on the scene's existing Core-authored Mood.
- Deep Fracture is more unsettled; Mineral Basin has a quieter drift; Violet Shelves varies more vertically. These differences only affect rendering outside the playable battlefield.
- Neutral fixtures remain excluded. The same scenery meshes and materials are reused and destroyed on battle rebuild. No extra particles, shaders, lights, colliders, camera shake or core geometry.

### Canon and QA guardrails
- Riftwalker / Vaskel remains **legless**. Its independent bespoke bonded source rig is not changed by the wildlife skeleton pass.
- No playable model mesh, approved anatomy, saved profile, objective or combat rule is modified.
- Repository CI includes `BuildTools/Art/validate_native_rigs_atmosphere228.py` along with the prior Unity-source regressions and Windows/Ubuntu Core tests.
- GitHub checks are **not** a substitute for a native Unity 6.3 Editor compile or performance test.

## Manual visual acceptance
1. Open the latest PR branch in Unity 6.3 LTS, confirm there are no compilation errors / Safe Mode.
2. Watch a Sillrunner and Seamstalker idle side by side for 15–20 seconds. The stalker's head/scanning and counterbalance should feel distinct from the runner's calmer fan movement.
3. Watch each creature traverse the map and attack. Verify no floating foot contacts, spikes, detached geometry or abrupt pose pops.
4. Compare a Deep Fracture, Mineral Basin and Violet Shelves battlefield while idle. Motion should vary without obscuring selection or objective rings.
5. Repeat the same encounter, reload a saved battle and switch environments. Confirm effects reset and no extra scene objects accumulate.
6. Confirm iPhone 14 portrait battle readability, memory footprint and stable frame rate before declaring this art ready.
7. Verify the legless Riftwalker rig and all previously approved models are unchanged.

This is **not** an assertion of production-final authored motion clips or fully realistic environment art. It is a bounded integration pass on the actual already-rendered rigs and scene mood.
