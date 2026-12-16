# Frontiers main menu and navigation

The existing World Five profile now opens to Home in selection, with its
current mission, saved battle, or reward shown as the next action. The four
primary tabs stay Home, Campaigns, Missions (the extra modes), and Units.
The Home gear still opens Settings; How to play is a separate guide.

| Starting point | Back behavior |
| --- | --- |
| Home → next mission → Squad | Squad → briefing → Home |
| Campaign path → briefing | Return to the same ten-mission segment and scroll position |
| Missions → mode briefing | Keep Missions highlighted and return to that list and scroll position |
| Units → profile → unconfirmed change | Cancel the offer first, then return to the same roster position |
| Settings → How to play | Guide → Settings → Home |
| Home → How to play | Guide → Home |

No save schema, combat behavior, roster unlocks, scene asset, supported device,
or game mode changed. Locked modes and saved encounter restrictions remain
authoritative. Developer profiles and diagnostics stay behind their disclosure.

Automated coverage: the Core executable tests routing, drill-down ownership,
and same-tab behavior. Repository checks cover wiring to the Unity shell,
profile preservation, distinct tab labels, and compact/safe-area style hooks.
This is a menu-only change; no user playtest is required to review the PR.
The automated checks do not certify visual layout on a physical iPhone.
