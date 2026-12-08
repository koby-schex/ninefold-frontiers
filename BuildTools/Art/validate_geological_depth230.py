#!/usr/bin/env python3
"""PR230: grounded visual-only geological depth contracts.

Source integration guard. Native Unity 6.3 compile, actual mobile shadows,
material visibility and camera framing require manual verification.
"""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
def source(p):return (root/p).read_text(encoding="utf-8")
kit=source("Assets/Ninefold/Runtime/Presentation/WorldFiveSceneryKit.cs")
terrain=source("Assets/Ninefold/Runtime/Presentation/BattlefieldScenery.cs")
battle=source("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
plan=source("Assets/Ninefold/Runtime/Core/Content/BattlefieldArtPlan.cs")
def check(v,why):
    if not v:raise AssertionError(why)

check('int pieces=band==0?11:15;' in kit and
      'new System.Collections.Generic.List<Vector3>(160)' in kit and
      'new System.Collections.Generic.List<int>(320)' in kit and
      'int[] tris={0,1,4' in kit and
      'foreach(int t in tris)indices.Add(start+t);' in kit,
      "Existing two batched exterior strata must contain true faceted depth")
check('bool needle=scene.Mood==BattlefieldArtPlan.Mood.DeepFracture;' in kit and
      'bool terrace=scene.Mood==BattlefieldArtPlan.Mood.BrokenTerrace;' in kit and
      'bool basin=scene.Mood==BattlefieldArtPlan.Mood.MineralBasin;' in kit and
      'bool violet=scene.Mood==BattlefieldArtPlan.Mood.VioletShelves;' in kit,
      "World Five geological silhouettes must differ by authoritative mood")
check('float x=side==0?arenaMin.x-margin:' in kit and
      'side==1?arenaMax.x+margin:' in kit and
      'float z=side==2?arenaMin.z-margin:' in kit and
      'side==3?arenaMax.z+margin:' in kit and
      'Vector3 outward=side==0?Vector3.left' in kit and
      'origin+outward*(width*.62f)' in kit,
      "All scenic facets must be erected outward of the legal rectangular arena")
check('if(scene.Mood==BattlefieldArtPlan.Mood.Neutral)' in kit and
      'new Transform[2]' in kit and
      'new Mesh[2]' in kit and
      'mesh.UploadMeshData(true);' in kit and
      'renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;' in kit and
      'renderer.receiveShadows=false;' in kit,
      "Scene-owned detail must remain bounded, shadowless and absent on neutral fixtures")
check('float normalStrength=variant==1?' in terrain and
      'float grainScale=variant==1?' in terrain and
      ('surface.mainTextureScale=new Vector2(grainScale,grainScale);' in terrain or
       ('float detailScale=grainScale*(distant?.88f:coverStone?1.20f:crown?1.10f:1f);' in terrain and
        'surface.mainTextureScale=new Vector2(detailScale,detailScale);' in terrain)) and
      'surface.SetFloat("_BumpScale",normalStrength);' in terrain and
      'surface.EnableKeyword("_NORMALMAP");' in terrain,
      "Mood-dependent material relief must be used on actual shared terrain material instances")
check('floorSurface.mainTextureScale=new Vector2(grainScale,grainScale);' in terrain and
      'coverSurface.mainTextureScale=new Vector2(grainScale,grainScale);' in terrain and
      'floorSurface.SetFloat("_BumpScale",normalStrength);' in terrain and
      'coverSurface.SetFloat("_BumpScale",normalStrength);' in terrain,
      "Real floors and obstacle cover need matched material tiling and relief")
check('Object.Destroy(fractureMineral);Object.Destroy(fractureNormal);' in terrain and
      'Object.Destroy(basinMineral);Object.Destroy(basinNormal);' in terrain and
      'foreach(var mesh in shelfMeshes)' in kit and
      'ambientField?.Dispose();' in battle,
      "Texture/geometry ownership and battle-reload cleanup must remain explicit")
check('var scene=BattlefieldArtPlan.Build(map,missionId,environmentKey,attempt,proceduralCover);' in battle and
      'Reconcile(update.After);' in battle and
      'new Plane(Vector3.up, Vector3.zero).Raycast' in battle and
      'public enum Mood' in plan and
      'public static bool IsWorldFive(' in plan,
      "Game rules, movement, hit testing and world identity must remain Core-authoritative")
print("PASS PR230 mood-specific faceted exterior geology, paired normal/UV depth, bounded mobile scene cost and Core geometry safety")
print("NOTE Native Unity compilation, shader appearance, camera visibility and iPhone performance are not verified")
