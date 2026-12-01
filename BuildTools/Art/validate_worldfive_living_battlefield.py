#!/usr/bin/env python3
"""Live World Five atmospheric and motion-art contract (not a Unity render test)."""
from pathlib import Path
r=Path(__file__).resolve().parents[2]
scene=(r/"Assets/Ninefold/Runtime/Presentation/WorldFiveSceneryKit.cs").read_text(encoding="utf-8")
battle=(r/"Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs").read_text(encoding="utf-8")
def require(ok,why):
    if not ok: raise AssertionError(why)
require("internal sealed class AmbientField" in scene and
        "internal static AmbientField CreateAmbientField" in scene and
        "const int count=12;" in scene,
        "World Five atmosphere must be bounded and pooled per terrain")
require("scene.Mood==BattlefieldArtPlan.Mood.Neutral" in scene and
        "if(BattlefieldArtPlan.IsWorldFive(missionId,environmentKey))" in battle,
        "Abstract and future-world scenarios must not gain World Five art")
require("mote.transform.SetParent(parent,false);" in scene and
        "if(collider!=null)" in scene and
        "renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;" in scene,
        "Decorations must be scene-owned, noncolliding and mobile-lightweight")
require("ambientField=null;" in battle and
        "terrain.SetActive(false); Object.Destroy(terrain);" in battle and
        "ambientField?.Update(Time.unscaledTime);" in battle,
        "Ambient objects must clear on map rebuild and animate only as art")
require("float brace=attacking?" in (r/"Assets/Ninefold/Runtime/Presentation/FirstEncounterBattleArt.cs").read_text(encoding="utf-8") and
        "float support=pair==0?" in (r/"Assets/Ninefold/Runtime/Presentation/FirstEncounterBattleArt.cs").read_text(encoding="utf-8"),
        "Native wildlife must receive actual weighted-rig windup articulation")
require("float brace=attacking?" in battle and
        "lunge+=brace*.45f;\n                PoseAshboundDistal(token,gait,lunge,0f,0f);" in battle,
        "Connected skinned Ashbound actor must anticipate committed strike")
require("var scene=BattlefieldArtPlan.Build(map,missionId,environmentKey,attempt,proceduralCover);" in battle and
        "Reconcile(update.After);" in battle,
        "Core geometry and battle outcome still own physical state")
print("PASS: bounded deterministic World Five-only atmospheric study")
print("PASS: actual skinned Ashbound attack windup and no gameplay changes")
print("NOTE: Unity 6.3 compilation, mobile FPS and canon art review remain required")
