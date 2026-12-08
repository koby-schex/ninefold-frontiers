# PR234 — Committed combat impact language

This is a source-only presentation refinement, not a new damage system.

## Changes
- Only committed Core `AbilityEffect` health/status outcomes drive target reaction strength.
- Healing receives gentle upward expansion without the hostile Ashbound flinch.
- Status-only effects use restrained movement so they do not appear to inflict physical damage.
- Actual health loss receives the stronger existing battle-camera lift/scale response.
- Reuse existing visual meshes, rigs, materials and per-frame playback. No new geometry, camera motion, gameplay inputs, status effects or hit events.
- Existing World Five creatures, including legless Riftwalker, and approved animations remain authoritative.

## Acceptance in Unity 6.3 and iPhone 14
1. At standard portrait-camera scale, compare one committed damaging ability, one healing ability and one status-only ability. Damage should look weighty, healing calm, status understated.
2. Healing an Ashbound must not trigger a hostile hit flinch; damage must still react as before.
3. Inspect source and target positions after playback, including cancel, defeat and mission transition. No accumulated offset may survive.
4. Confirm fixed .55 hit timing, damage, healing amounts, ability cooldowns, rescue and objective mechanics remain unchanged.
5. Check for no visual clipping, no additional GC allocations and stable mobile frame pacing.

Automated `validate_committed_impact234.py` is a source-contract gate in Repository checks. Real Unity compilation and iPhone device testing are separate sign-offs. Merge only after all required checks complete successfully on the PR head.
