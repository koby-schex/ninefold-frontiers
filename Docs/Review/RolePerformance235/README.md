# PR235 — World Five role-specific combat performance

## Goal
Stop making every unit's action feel like the same procedural motion at the portrait battle camera. This changes the actual presentation envelopes already used by runtime rigs, not the authoritative combat engine.

## Playable bonded creatures
- Great Strider: measured, weighty recovery.
- Burdenbeast: slower braced return that emphasizes its existing eight-limb mass.
- Riftwalker: smooth shorter settling profile; **no legs**, no new locomotor joints or invented canon features.
- Living Veil: restrained, floating recovery using the existing living form.

## Ashbound
The existing six Ashbound roles each get an individually tuned anticipation, release, and settling envelope using their original native joints. Forager is quick; Striker is deliberate; Castigator's weapon movement is constrained; Wrecker anchors; Seer gestures; Witness releases later.

No new pose bones or meshes, no gameplay collision changes, no random timing, and no change to the fixed .55 committed impact. Combat Core still decides damage, healing, statuses, initiative, targeting and objectives.

## Automated checks
- Existing Windows and Ubuntu Core test runs exercise all four bonds and all six Ashbound roles, assert distinct attack and recovery sampling, full-timeline bounds, idle-neutral behavior and preserved anatomy.
- Existing source validations remain in place; PR235 adds `BuildTools/Art/validate_role_performance235.py` to Repository checks.
- The validation workflow executes all validators even if one fails, exposing the complete list. **Do not merge until every required check on the latest commit passes.**

## Native QA
1. Unity 6.3 portrait battles: compare all six Ashbound archetypes and all four playable creatures using the same attack scenario.
2. Examine the anticipation, fixed impact, follow-through, recovery and next-turn rest. No new body parts, exaggerated rubber movement or persistent offsets.
3. Verify the legless Riftwalker and the mantle-based Living Veil still move canonically.
4. Verify simultaneous hit/healing and mission reload are stable; the target and source remain bound to the Core action.
5. Check actual iPhone 14 frame time and visibility at tactical camera scale. Source tests do not substitute for Unity compilation or hardware review.
