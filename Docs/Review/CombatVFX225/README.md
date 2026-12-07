# PR #225 — Committed Ability VFX, Depth & Distinct Combat Readability

## Objective
Advance Ninefold: Frontiers past generic straight-line attacks without changing any damage, targeting, progression, model anatomy or scene collision.

### Battle appearance
- Every real targeted ability now draws a **six-point curved energy ribbon** and a smaller offset echo from the committed caster to the authoritative target during the strike phase. Two reusable LineRenderers replace the old effect-only straight path line; the movement-preview LineRenderer remains separate and is not overloaded by VFX.
- Palette derives exclusively from the actual Core `AbilityEffect`: **mineral gold** for attacks, **cool cyan** for healing and **violet** for status-only effects. No presentation-driven bonus damage or invented Arcana ability is added.
- Both trails change width and slight curvature through the committed playback window, complementing the existing unit windup, impact burst, shockwave, healing ring, status pulse and local impact light.
- Two line renderers and three color materials are allocated once when the battle renderer is created. Materials are included in its normal disposal list.
- Untargeted ability events, end-of-playback, interruption, and screen exit explicitly clear the trails.

### Rules and canon
- Only a real `BattleEventKind.AbilityUsed` produces the visual; it cannot alter attack range, movement, objective state, hit chance or save content.
- World Five 3D model meshes, partner-creature anatomy (including legless Riftwalker), authored animation and all core interactions are untouched.
- Visual work is incremental and needs review at the portrait tactical camera, not a declaration of finished character animation.

## Acceptance testing
1. Open the project in Unity 6.3 LTS without Safe Mode or red C# errors.
2. In a World Five battle, perform a normal attack and watch for a curved gold energy trail and the existing impact cues.
3. Use a healing ability: cyan trail and healing ring, without damage shards.
4. Use a status-only ability: violet trail and existing status pulse.
5. Confirm previewing a target or moving a unit never creates an energy attack trail.
6. Interrupt mid-attack (app background / return) and ensure no ribbon survives a cancelled or reloaded playback.
7. Repeat attacks through multiple missions and check GPU frame rate and draw calls on an iPhone 14. No per-attack material or GameObject allocations should occur.
8. Confirm zero behavior changes in mission rescue, Horde, Pathweave, World Collision and rewards.

## Validation
Repository Checks runs Windows/Ubuntu Core tests and the new source integration guard `BuildTools/Art/validate_combat_vfx225.py`. The old combat presentation guard is updated to expect the new pooled curved ribbon rather than the retired straight attack line. **Native Unity Editor compilation and actual visual quality still require a manual Unity playtest.**

GitHub Actions began scheduling jobs again on December 7, 2026 following earlier absent runs. Do not merge on mergeability status alone: require successful checks on PR #225 itself.
