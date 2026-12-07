#!/usr/bin/env python3
"""PR224 tactical HUD clarity / preserved actual battle controls.

Source-regression checks only. Does not compile Unity or certify iPhone layout.
"""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
ui=(root/"Assets/Ninefold/Runtime/Presentation/FrontiersPlaytest.cs").read_text(encoding="utf-8")
style=(root/"Assets/Ninefold/Resources/Home/TacticalHUD224.uss").read_text(encoding="utf-8")
meta=(root/"Assets/Ninefold/Resources/Home/TacticalHUD224.uss.meta").read_text(encoding="utf-8")
def check(ok,reason):
    if not ok: raise AssertionError(reason)
check('Resources.Load<StyleSheet>("Home/TacticalHUD224")' in ui and
      "guid:" in meta and ".root.visual-hud-mode" in style,
      "Battle styling must use an importable, battle-only stylesheet")
check('var unavailable = new List<string>();' in ui and
      'unavailable.Add(title + " · " + readiness);' in ui and
      'string.Join("    /    ", unavailable)' in ui and
      'mobile-ability-availability-224' in style,
      "Ability blocked reasons should be consolidated in one screen-reader-friendly line")
check('threat.Readout,"detail"' in ui and
      'Text(selected, "THREAT · " + threat.Role' in ui and
      'Text(selected,threat.Readout' not in ui,
      "Enemy threat detail should live in inspection instead of crowding the fixed HUD")
check('ACTION READY' in ui and 'ACTION SPENT' in ui and
      'var end = Button(line, "END TURN' in ui,
      "Readiness and end-turn controls must remain present")
check('Handle(input.EndTurn(turnId))' in ui and
      'Handle(input.Confirm(pending.Id))' in ui and
      'Handle(input.Cancel())' in ui and
      'Handle(input.SelectAbility(slot))' in ui and
      'input.TapUnit(id)' in ui,
      "Input handling must stay on Core-authoritative command paths")
check('AttackDoubleTapWindow' in ui and
      'if (doubleTap && canAttack)' in ui and
      'SelectAbility(AbilitySlot.NormalAttack)' in ui,
      "Normal attacks must still use double-tap and Core permission")
check('b.RescueCarrierId != null' in ui and
      'ObjectiveKind.RescueAndExtract' in ui and
      'GUIDE CARRIER TO EXIT' in ui,
      "Mission rescue carrier and objective guidance must remain intact")
check(".mobile-inspected-unit" in style and ".battle-details" in style and
      ".mobile-confirm" in style and ".mobile-cancel" in style,
      "Tactical inspection and pending-action styles must be fully scoped")
print("PASS PR224 compact battle UI, Core command gates and rescue flow preserved")
print("NOTE Native Unity compile, actual touch layout and FPS remain unverified")
