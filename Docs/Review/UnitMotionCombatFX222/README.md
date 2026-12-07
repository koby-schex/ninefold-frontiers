# PR #222 — Living Combatants and Action Effects

## Player-visible intent
After the menu and environment passes, the next bottleneck is character motion. This PR begins a genuine visual polish pass by improving the **actual in-battle 3D models and real committed actions**, without inventing new abilities or changing canon anatomy.

### 1. Approved 3D model movement
`FrontiersBattleModelMotion` now uses the pre-existing **Tactical model normalization** transform for lightweight, bounded motion. This is a cosmetic-only pivot already nested under the Core-owned unit root; no new skeleton, replacement mesh, extra legs, collider, combat movement, or animator controller is introduced.

- Idle: asynchronous breath and subtle searching/tilt instead of rigid T-poses.
- Moving: a small rhythmically varying lift and rock, laid over the authoritative route.
- Acting: source silhouette braces/winds up and eases into the committed hit.
- Target: quick impact recoil or a gentler recovery lift if healed.
- Defeat: a restrained reaction on **new** knockouts only, never on every action afterward.
- Approved authored Animator clips still run through the existing optional `Moving` and `Attack/Hit/Heal/Defeat` parameters, with root motion disabled.

Native World Five bonded meshes and Ashbound/wildlife source rigs retain their distinct existing animation paths. Canon leg counts, partner attachments, material identity and the existing model-selection precedence are unchanged.

### 2. Reusable, legible action FX
- One ground-level **windup halo** around the real source of an already committed attack.
- One **impact shockwave** at the real target when the effect is not healing; heals continue to use the existing recovery ring.
- Existing eight-shard damage bursts, status pulse, lighting and floating health changes remain event-driven and visually distinct.
- Both rings are **pooled** when battle presentation is constructed: no effect GameObjects are created per hit, and everything is disabled on cancel, completion and screen exit.

### 3. Guardrails
Core still owns movement, targeting, health, damage, abilities, statuses, goals, victory, rewards and persistence. The visual presentation reacts to events **after** the result was committed. We do not expand targeting colliders, change camera ranges or invent new species-specific powers.

## Unity acceptance / manual playtest
1. Launch a World Five encounter on the latest `main`, confirm the Editor opens without compilation errors.
2. Observe a squad member while waiting for an input; approved prefabs should show subtle periodic motion. Compare with the existing bonded/native rig variants.
3. Move an approved unit. Movement should look more alive but end on exactly the Core-selected destination.
4. Attack, heal and apply a status in separate encounters. Check the gold source halo, target shockwave for attack, and cyan recovery ring for healing. No misleading healing/damage crossover.
5. Interrupt an action with app background/focus loss and resume. All visual effects should disappear and the saved battle must remain authoritative.
6. Defeat an enemy and take another turn. The defeated actor must not be animated as newly defeated again.
7. Inspect animation timing at battle-camera scale on iPhone 14, note clipping and art-dependent rigs.
8. Track frame rate and memory; manually assess whether the new motion is sufficient or whether source-authored skeletal clips are still needed.

## Validation
Windows/Ubuntu Core suites, existing art/runtime source guards, four previously observed Unity compilation regression checks, and the new `validate_unit_motion_combat_fx222.py` run in CI. GitHub's available CI **does not compile the entire Unity Presentation assembly**; a Unity 6.3 Editor compile and actual playtest remain mandatory.

## Next
Additional model-authored animation clips and uniquely Ninefold VFX require visual review of captured gameplay and canonical model references. This PR creates an immediate, safe visual improvement without claiming animation is final-quality.
