# PR233 — World Five combat silhouette and impact-weight refinement

## Scope
Upgrade the **visual-only fallback** for approved unit prefabs in the existing model normalization pivot. This adds bounded, deterministic per-model counterbalance for ability anticipation and hit response. It does **not** remodel units or create new appendages. Approved source geometry, animations and lore remain authoritative.

- A stable fingerprint from the existing model identity assigns a small left/right stance asymmetry and response amplitude. No random number generator or Unity instance IDs.
- New guard, settle and counterbalance curves vanish at playback endpoints and are layered onto existing move/attack/hit animation posing. Healing is excluded from the hit recoil.
- Authored Animator rigs retain their existing lower fallback weight, root motion stays disabled, and the Core actor root remains fixed.
- Combat impact still occurs at the original t=.55 Core event; no change to attack selection, damage, unit stats, objective logic, AI, save data or faction identity.
- No new object, shader, light, mesh, limb, material or animation controller.

## Merge and manual QA
All existing Repository checks and art review workflows **must pass on the PR's final commit**. The new source regression is `BuildTools/Art/validate_combat_silhouette233.py`.

In Unity 6.3 and a physical iPhone 14, inspect the following before visual sign-off:
1. Compare multiple different model instances: the subtle counterbalance should keep units from acting in perfectly matched lockstep, without introducing unapproved anatomical motion.
2. Attack, hit, healing, defeat, movement, cancellation and next battle: model pivots must return to their precise rest transforms without jitter or accumulated drift.
3. Check an approved Animator-controlled unit and a fallback-only unit; authored animation must remain dominant.
4. Confirm normal double-tap attacks, target selection, .55 hit timing, damage, rescue objectives and ability results remain identical.
5. At portrait camera distance check motion readability, frame pacing and texture/model fidelity. Code-level checks do not prove Unity compilation or visual quality.
