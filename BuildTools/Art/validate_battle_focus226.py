#!/usr/bin/env python3
"""PR226 battle-camera selection and objective visual cues, no rule changes."""
from pathlib import Path

root=Path(__file__).resolve().parents[2]
battle=(root/"Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs").read_text(encoding="utf-8")
ui=(root/"Assets/Ninefold/Runtime/Presentation/FrontiersPlaytest.cs").read_text(encoding="utf-8")

def verify(ok,msg):
    if not ok:raise AssertionError(msg)

verify('activeEcho = MarkerRing(' in battle and
       'inspectedEcho = MarkerRing(' in battle and
       'objectiveBeacon = MarkerRing(' in battle and
       'activeEcho.SetActive(actor != null);' in battle and
       'inspectedEcho.SetActive(inspected != null && inspected.Id != actor?.Id);' in battle,
       "Active and inspected units must retain separate pooled visuals")
verify('available?.CanInteract==true' in battle and
       'state.Status==ObjectiveStatus.Active' in battle and
       'highlightedObjectiveId==null && objectiveBeaconAvailable[pair.Key]' in battle and
       'objectiveBeacon.SetActive(highlightedObjectiveId!=null);' in battle,
       "Objective beacon must only show a Core-confirmed interactable objective")
verify('objectivePositions.TryGetValue(highlightedObjectiveId,out var beaconPoint)' in battle and
       'new Vector3(beaconPoint.x,.075f,beaconPoint.z)' in battle,
       "Beacon must track the actual objective and remain at ground level")
verify('if(activeEcho.activeSelf)' in battle and
       'if(inspectedEcho.activeSelf)' in battle and
       'if(objectiveBeacon.activeSelf)' in battle and
       'activeEcho.transform.Rotate(' in battle,
       "Rims should use low-cost animation without extra geometry each frame")
verify(battle.count('activeEcho.SetActive(false);')>=3 and
       battle.count('objectiveBeacon.SetActive(false);')>=3 and
       'highlightedObjectiveId=null;' in battle and
       'objectiveBeaconAvailable.Clear();' in battle,
       "Playback, hide and mission transitions must clear temporary cues")
verify('Reconcile(update.After);' in battle and
       'new Plane(Vector3.up, Vector3.zero).Raycast' in battle and
       'BattlefieldArtPlan.Build(map,missionId,environmentKey,attempt,proceduralCover)' in battle and
       'SelectAbility(AbilitySlot.NormalAttack)' in ui and
       'Handle(input.EndTurn(turnId))' in ui,
       "Only presentation may change; authoritative combat and input must remain intact")
print("PASS PR226 scene-owned tactical focus cues, live objective authority, cleanup and combat safety")
print("NOTE native Unity compilation, layout and physical-device visuals are not covered")
