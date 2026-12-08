#!/usr/bin/env python3
"""PR227 real model motion and World Five geological material integration.

This is a source-contract regression, not a Unity editor C# compile, visual
certification or hardware performance benchmark.
"""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
def read(path):return (root/path).read_text(encoding="utf-8")
motion=read("Assets/Ninefold/Runtime/Presentation/FrontiersBattleModelMotion.cs")
terrain=read("Assets/Ninefold/Runtime/Presentation/BattlefieldScenery.cs")
battle=read("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
plan=read("Assets/Ninefold/Runtime/Core/Content/BattlefieldArtPlan.cs")
def require(test,description):
    if not test:raise AssertionError(description)

require('modelRoot.transform.Find("Tactical model normalization")' in motion and
        'animator.applyRootMotion = false;' in motion and
        "visualPivot.localPosition=restPosition" in motion and
        "visualPivot.localRotation=restRotation" in motion,
        "Art motion may not change Core movement, prefab anatomy or authored root motion")
require("fingerprint=(fingerprint^ch)*16777619u;" in motion and
        "rhythmOffset=(fingerprint%997u)*.006f;" in motion and
        "Time." not in motion and "Random" not in motion,
        "Idle motion must vary deterministically per model and never add random state")
require("hasAuthoredController=drivers.Length>0;" in motion and
        "hasAuthoredController ? .42f : 1f;" in motion and
        "hasAuthoredController ? .56f : 1f;" in motion,
        "Finished animator rigs must receive reduced fallback motion")
require("float acceleration=travel*travel*(3f-2f*travel);" in motion and
        "float footfall=moving?" in motion and
        "float brace=acting?" in motion and
        "float release=acting?" in motion and
        "float recoil=target?" in motion and
        "float relief=healing?" in motion and
        "float defeat=defeated?" in motion,
        "Procedural motion must have real footfall, anticipation, release, recoil, heal and defeat stages")
require("token.ModelMotion.PosePlayback(moveTime,strike," in battle and
        "pair.Value.ModelMotion.Tick(Time.unscaledTime);" in battle and
        "token.ModelMotion?.ResetPresentation();" in battle,
        "Model motion must be wired to battle ticks and reset after actions")
require("fractureMineral=CreateMineralMap(false,1);" in terrain and
        "fractureNormal=CreateMineralMap(true,1);" in terrain and
        "basinMineral=CreateMineralMap(false,2);" in terrain and
        "basinNormal=CreateMineralMap(true,2);" in terrain and
        "mineral=CreateMineralMap(false,0);normal=CreateMineralMap(true,0);" in terrain,
        "All three bounded mood albedo maps must have paired tangent normals")
require("private static float Height(int x,int y,int size,int variety)" in terrain and
        "TileNoise(x,y,size,7,19u+offset)" in terrain and
        "float fracture=variety==1?" in terrain and
        "float basin=variety==2?" in terrain,
        "Region textures must actually differ in microstructure, not just color")
require("float tilt=variety==1 ? 2f : 1f;" in terrain and
        "v*67f-u*(variety==1 ? 20f : 41f)" in terrain,
        "Repeated mineral maps must retain integer-periodic UV frequencies")
require("scene.Mood==Plan.Mood.DeepFracture" in terrain and
        "scene.Mood==Plan.Mood.MineralBasin" in terrain and
        "if(!IsWorldFive(mission,environment))return Mood.Neutral;" in plan and
        "surface.mainTexture=chosenAlbedo;" in terrain and
        "surface.SetTexture(\"_BumpMap\",chosenNormal);" in terrain and
        "floorSurface.mainTexture=chosenAlbedo;" in terrain and
        "coverSurface.mainTexture=chosenAlbedo;" in terrain,
        "Authoritative scene mood should choose paired textures for both terrain and cover")
require("Object.Destroy(fractureMineral);Object.Destroy(fractureNormal);" in terrain and
        "Object.Destroy(basinMineral);Object.Destroy(basinNormal);" in terrain and
        "mesh.UploadMeshData(true)" in terrain,
        "Textures must be cached and disposed with batched terrain; no per-frame allocation")
require("BattlefieldArtPlan.Build(map,missionId,environmentKey,attempt,proceduralCover)" in battle and
        "Reconcile(update.After);" in battle and
        "new Plane(Vector3.up, Vector3.zero).Raycast" in battle,
        "No gameplay geometry, ability result, target picking or Core authority may change")
print("PASS PR227 deterministic model motion, authored rig attenuation, three geological texture families and Core preservation")
print("NOTE native Unity C# compile, shader appearance, visual lore QA and iPhone memory/FPS unverified")
