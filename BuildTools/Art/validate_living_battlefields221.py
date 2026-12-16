#!/usr/bin/env python3
"""PR221 live, safe World Five battlefield art integrations.

This source check does not claim to compile Unity Presentation or validate
frames on iPhone. It verifies actual renderer wiring and preservation of the
Core-authoritative collision, battle, save and enemy model boundaries.
"""
from pathlib import Path

root=Path(__file__).resolve().parents[2]
def src(path):return (root/path).read_text(encoding="utf-8")
kit=src("Assets/Ninefold/Runtime/Presentation/WorldFiveSceneryKit.cs")
field=src("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
terrain=src("Assets/Ninefold/Runtime/Presentation/BattlefieldScenery.cs")
plan=src("Assets/Ninefold/Runtime/Core/Content/BattlefieldArtPlan.cs")
staging=src("Assets/Ninefold/Runtime/Core/Content/WorldFiveBattleReadability.cs")
def require(ok,msg):
    if not ok:raise AssertionError(msg)

require("const int count=22;" in kit and "new Transform[2]" in kit and
        "new Mesh[2]" in kit and "int pieces=band==0?11:15;" in kit,
        "Atmosphere must remain bounded to 22 motes and two batched strata")
require("scene.Mood==BattlefieldArtPlan.Mood.Neutral" in kit and
        "if(BattlefieldArtPlan.IsWorldFive(missionId,environmentKey))" in field,
        "Only World Five may receive these non-canon environmental studies")
require("ExteriorStratum(parent,scene,arenaMin,arenaMax," in kit and
        "new GameObject(\"World Five / drifting exterior mineral shelf \"+band)" in kit and
        "float x=side==0?arenaMin.x-margin:" in kit and
        "float z=side==2?arenaMin.z-margin:" in kit and
        "side==1?arenaMax.x+margin:" in kit and
        "side==3?arenaMax.z+margin:" in kit,
        "Horizon silhouettes and motes must use an exterior rectangular perimeter")
require("renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;" in kit and
        "renderer.receiveShadows=false;" in kit and
        "if(collider!=null)" in kit and
        "UnityEngine.Object.Destroy(collider)" in kit,
        "Ambient world geometry may neither obstruct movement nor incur extra shadows")
require("internal void Dispose()" in kit and
        "foreach(var mesh in shelfMeshes)" in kit and
        "ambientField?.Dispose();" in field and
        "ambientField?.Update(Time.unscaledTime);" in field,
        "Per-encounter mesh memory and idle animation must have explicit lifecycle")
require("scenery.ExteriorShelfMaterial,scenery.ExteriorHazeMaterial" in field and
        "ExteriorShelfMaterial=>palette[(int)Plan.Surface.FarShelf]" in terrain and
        "ExteriorHazeMaterial=>palette[(int)Plan.Surface.FarHaze]" in terrain,
        "New horizon materials must reuse pooled existing art palette")
require("palette[(int)Plan.Surface.Threads].color=Color.Lerp(" in terrain and
        "palette[(int)Plan.Surface.SlowEdge].color=Color.Lerp(" in terrain and
        "palette[(int)Plan.Surface.OuterRidge].color=Color.Lerp(" in terrain,
        "Mineral highlights must animate in independently timed channels")
require("WorldFiveBattleReadability.ForMood(scene.Mood)" in field and
        "battlefieldKey.intensity=stage.Key;" in field and
        "A.Mood.DeepFracture => new Stage(.38f,1.28f" in staging and
        "A.Mood.MineralBasin => new Stage(.31f,1.16f" in staging and
        "RenderSettings." not in field,
        "Lighting must vary by scene mood without global render setting changes")
require("BattlefieldArtPlan.Build(map,missionId,environmentKey,attempt,proceduralCover)" in field and
        "new Plane(Vector3.up, Vector3.zero).Raycast" in field and
        "Reconcile(update.After);" in field and
        "public static Scene Build(" in plan,
        "Gameplay collision, committed actions and scene geometry must remain Core-driven")
print("PASS PR221 exterior-only strata, pooled atmosphere, differentiated terrain lighting, resource cleanup and no gameplay geometry changes")
print("NOTE Unity 6.3 import, playtest visibility, actual phone FPS and lore visual review remain separate gates")
