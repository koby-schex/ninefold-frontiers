# Ninefold: Frontiers — PR #199 — Combat Presentation & Phone-Scale Clarity

## Delivered in this PR
- Reused the actual, committed Core before/after combat snapshots during each action animation rather than rebuilding a LINQ-filtered roster and scanning after-state for each visible actor on each frame.
- Cache the resolved movement route once per action; motion heading for the wildlife and playable bonded units uses the same path for consistent movement direction, with unchanged authored Core geometry.
- Reuse renderer handles for impact sphere and eight effect shards. Replace temporary two-point path arrays with direct LineRenderer positions.
- Distinguish a committed healing effect with a pooled ground-plane recovery ring and suppress the damaging shard fan during recovery; do not infer healing from a name or grant any extra shield/HP. Status effects still use existing effect visuals.
- Reset pooled temporary effects at action end and when hiding battle. Preserve reduced-motion durations and preexisting animation cues.
- New CI source regression `BuildTools/validate_combat_presentation.py` runs in the repository structure job to prevent inadvertent reintroduction of per-frame movement route allocations or removal of effect cleanup.

## Lore and compatibility
- No new species, canon artwork, location, faction or character claims.
- The existing World Five 100-mission campaign, Horde encounters, Pathweave decisions and World Collision progression remain Core-authoritative.
- No modification to save format, enemy rules, unit stats, rewards, UI navigation or selection semantics.

## Remaining work
Actual authored high-quality 3D character models, finalized animation clips, more distinctive game-mode scenery and battle UI still require substantial art production. Check Unity compilation, physical iPhone 14 FPS and effects appearance before treating this as a visual release milestone. Automated source checks and .NET Core tests do **not** validate device rendering.
