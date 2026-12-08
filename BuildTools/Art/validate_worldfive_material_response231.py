#!/usr/bin/env python3
"""PR231 cached, mood-specific World Five geological material presentation checks.

Checks source wiring, not the resulting Unity shader appearance or iPhone FPS.
"""
from pathlib import Path

root=Path(__file__).resolve().parents[2]
terrain=(root/"Assets/Ninefold/Runtime/Presentation/BattlefieldScenery.cs").read_text(encoding="utf-8")
plan=(root/"Assets/Ninefold/Runtime/Core/Content/BattlefieldArtPlan.cs").read_text(encoding="utf-8")
workflow=(root/".github/workflows/repository-checks.yml").read_text(encoding="utf-8")

def require(test, explanation):
    if not test:
        raise AssertionError(explanation)

require('bool fractured=scene.Mood==Plan.Mood.DeepFracture ||' in terrain and
        'scene.Mood==Plan.Mood.BrokenTerrace;' in terrain and
        'bool settled=scene.Mood==Plan.Mood.MineralBasin;' in terrain,
        "Material differentiation must derive from established Core mood")
require('bool crown=name.EndsWith("CoverCrown",StringComparison.Ordinal);' in terrain and
        'bool distant=name.EndsWith("FarShelf",StringComparison.Ordinal) ||' in terrain and
        'bool coverStone=name.EndsWith("Cover",StringComparison.Ordinal) ||' in terrain,
        "Only existing terrain surface categories may be used")
require('surface.SetFloat("_Smoothness",sheen);' in terrain and
        'float detailScale=grainScale*(distant?.88f:coverStone?1.20f:crown?1.10f:1f);' in terrain and
        'surface.mainTextureScale=new Vector2(detailScale,detailScale);' in terrain,
        "Geological highlight and grain differences must reach the render materials")
require('float sheen=crown?(fractured?.29f:settled?.21f:.25f):' in terrain and
        'fractured?.115f:settled?.09f:.13f;' in terrain and
        'if(surface.HasProperty("_Smoothness"))' in terrain,
        "Smoothness must remain bounded and explicitly reset between scenes")
require('Texture2D chosenAlbedo=variant==1?fractureMineral:' in terrain and
        'Texture2D chosenNormal=variant==1?fractureNormal:' in terrain and
        'surface.SetTexture("_BumpMap",chosenNormal);' in terrain and
        'floorSurface.mainTexture=chosenAlbedo;' in terrain and
        'coverSurface.mainTexture=chosenAlbedo;' in terrain,
        "Established cached paired geological textures must remain active")
require('ClearMeshes();' in terrain and
        'Object.Destroy(fractureMineral);Object.Destroy(fractureNormal);' in terrain and
        'Object.Destroy(basinMineral);Object.Destroy(basinNormal);' in terrain and
        'mesh.UploadMeshData(true);' in terrain,
        "Existing geometry and texture resource lifetime must remain bounded")
require('public enum Mood' in plan and
        'if(!IsWorldFive(mission,environment))return Mood.Neutral;' in plan and
        'validate_worldfive_material_response231.py' in workflow,
        "Material changes must respect established World Five/neutral separation and CI")
print("PASS PR231 mood-specific cached geology finish, neutral reset and no new render allocations")
print("NOTE physical iPhone frame rate, shader appearance, Unity 6.3 compilation require native QA")
