#!/usr/bin/env python3
"""PR232: bounded visual-only battlefield floor/cover/rim separation.

Source checks guard a presentation enhancement, not rendered pixel contrast.
"""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
terrain=(root/"Assets/Ninefold/Runtime/Presentation/BattlefieldScenery.cs").read_text(encoding="utf-8")
plan=(root/"Assets/Ninefold/Runtime/Core/Content/BattlefieldArtPlan.cs").read_text(encoding="utf-8")
workflow=(root/".github/workflows/repository-checks.yml").read_text(encoding="utf-8")

def require(ok, reason):
    if not ok:
        raise AssertionError(reason)

require('floorSurface.color=ColorOf(scene.Palette[(int)Plan.Surface.Floor]);' in terrain and
        'coverSurface.color=ColorOf(scene.Palette[(int)Plan.Surface.Cover]);' in terrain and
        'if(scene.Mood!=Plan.Mood.Neutral)' in terrain,
        "Authoritative floor/cover palette and neutral isolation must remain intact")
require('float floorLuma=floorColor.r*.2126f+floorColor.g*.7152f+floorColor.b*.0722f;' in terrain and
        'float coverLuma=coverColor.r*.2126f+coverColor.g*.7152f+coverColor.b*.0722f;' in terrain and
        'Mathf.Clamp01(.11f-Mathf.Abs(floorLuma-coverLuma))*.55f' in terrain,
        "Contrast should be bounded and activate only when authored surfaces are similar")
require('floorSurface.color=Color.Lerp(floorColor,Color.black,separation*.45f);' in terrain and
        'coverSurface.color=Color.Lerp(coverColor,Color.white,separation*.52f);' in terrain and
        'coverBand.color=Color.Lerp(coverBand.color,coverSurface.color,.10f);' in terrain and
        'coverCrown.color=Color.Lerp(coverCrown.color,ColorOf(scene.Fill),.075f);' in terrain and
        'rim.color=Color.Lerp(rim.color,ColorOf(scene.Fill),.085f);' in terrain,
        "Existing ground, cover and rim surfaces must receive the contrast treatment")
require('floorSurface.mainTexture=chosenAlbedo;' in terrain and
        'coverSurface.mainTexture=chosenAlbedo;' in terrain and
        'surface.SetTexture("_BumpMap",chosenNormal);' in terrain and
        'ClearMeshes();' in terrain and
        'Object.Destroy(basinMineral);Object.Destroy(basinNormal);' in terrain,
        "Keep existing geological textures, shared materials and cleanup")
require('public enum Mood' in plan and
        'if(!IsWorldFive(mission,environment))return Mood.Neutral;' in plan and
        'validate_battlefield_readability232.py' in workflow,
        "Core-authored environments and full CI regression must remain authoritative")
print("PASS PR232 bounded World Five terrain/cover/rim separation, neutral isolation, no new resources")
print("NOTE native Unity compile, portrait-camera visual quality and iPhone 14 GPU remain manual QA")
