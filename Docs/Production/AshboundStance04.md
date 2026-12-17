# Private Ashbound stance checkpoint

Three additional standalone FBXs and their etched-detail base color, tangent normal and metallic/smoothness atlases are staged as candidates. The original roster entries, controllers, battlefield, material registrations and game mechanics remain untouched. These are not six-clip runtime replacements.

| Candidate | Role-specific visual | Verified imported clip | Triangles |
| --- | --- | --- | --- |
| Parted Striker | Short vented cloak, swept shoulder plates, tapered existing forearm housing and fitted wrist/elbow flex gaps | `BraceTurn`, ~0.306 m right-hand arc at authored scale | 30,264 |
| Camp Witness | Stable broad stance, long field cloak, established satchel and closed paired support | `Attentive`, ~33° head rotation and a checked loop seam | 32,416 |
| Afterecho Seer | Upright, slender shape and long indigo drape, with the established cassette and non-emissive inset panes | `StrainLoop`, ~26° head motion and ~0.251 m right-hand motion | 32,242 |

All three exchange files re-import as one skinned mesh, one material, one UV set and 17 weighted joints. Authored foot anchors remained fixed within 1 mm in each sampled clip. Art-only gear stays within each archetype's existing equipment language. These are render/pose variants, not new gear functions or gameplay changes.

## Multi-angle acceptance signal

The offline silhouette comparison uses a 58° orthographic pitch, yaw −55/−27/0/+27/+55, 160px masks and standardized height. It compares the older candidates' first Idle frame to each revised candidate's first authored review frame: the measured difference is the combined visible result of their outfits, proportions, animations and stance, not a controlled isolation of any one of those changes. Mean pairwise overlap moved 0.704 → 0.410 (Striker/Witness), 0.822 → 0.433 (Witness/Seer) and 0.711 → 0.424 (Striker/Seer). Lower overlap is a review cue, not proof of player recognition or a passing result for every battle pose.

`blender -b -t 2 --python-exit-code 1 --python BuildTools/Art/verify_ashbound_stance04.py -- Assets/Ninefold/ArtProduction/VisualRefresh01`

Assign the BaseColor map as sRGB, use the Normal as tangent-space normal texture, and import URPFinish as linear metallic R / smoothness A with alpha preserved. Inspect native mesh clearance, silhouette recognition during real movement, and iPhone profiling before implementation. Complete rig/animation sets and gameplay contact/interrupt transitions remain open.
