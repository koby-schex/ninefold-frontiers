# Ninefold: Frontiers — PR #200: Committed Combat Animation Timing

## Changes
- Author-approved Animator attack trigger begins at 16% of playback duration (the anticipatory wind-up) rather than simultaneously with the 55% impact frame; the existing authored Core combat and Hit/Heal/Defeat cues remain fully visual-only.
- Damage, recovery and status cues fire at 55% playback. A newly defeated target receives a single Defeat cue instead of also receiving a competing Hit trigger.
- Detect knockout as a transition from the authoritative before-state to the authoritative after-state. Existing defeated units must not replay defeat, shrink or rotate simply because another actor attacks.
- Apply the same transition restriction to procedural unit collapse and bonded-creature defeat pose. Do not invent anatomy, abilities or new lore.
- Skip per-frame transforms/material updates for the eight damaging mineral shards while the authored healing ring is visible. Effects remain pooled and cleaned up on exit.
- Add a source-structure regression gate in the existing Repository checks workflow.

## Scope and safeguards
No changes to underlying Core rules, actual health, movement, damage, save format, mission content, Pathweave decisions, Horde wave persistence, World Collision gates, or unit unlocks. Retains reduced-motion behavior: zero-duration playback skips animation entirely and immediately reconciles Core result.

## Still needed
Native Unity 6.3 LTS compilation; actual portrait iPhone review, attack/defeat animation clips, physical iPhone 14 device performance profiling, and canon-reviewed character model refinement. The existing placeholders and prototypes are not final art.
