#!/usr/bin/env python3
"""PR210 source contract for shared visual finish and budgeted studio lights.

This is an integration check, not a substitute for Unity/URP art inspection.
"""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
def read(path):return (root/path).read_text(encoding="utf-8")
finish=read("Assets/Ninefold/Runtime/Presentation/WorldFiveMaterialFinish210.cs")
bonds=read("Assets/Ninefold/Runtime/Presentation/PlayableBondBattleArt.cs")
battle=read("Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs")
organics=read("Assets/Ninefold/Runtime/Presentation/WorldFiveBattleOrganics.cs")
studio=read("Assets/Ninefold/Runtime/Presentation/WorldFiveRosterPreviewSource.cs")
def check(ok,message):
    if not ok:raise AssertionError(message)
check("internal static void Bond(" in finish and
      "internal static void Organic(" in finish,
      "Shared material finish must serve both source models and battle creatures")
for term in ("membrane","mineral","fabric","tissue","hide","ceramic","frame"):
    check(term in finish,"Missing source-based physical material classification "+term)
check("WorldFiveMaterialFinish210.Bond(" in bonds and
      "WorldFiveMaterialFinish210.Organic(" in battle,
      "Real battle and Collection source surfaces must use shared material finish")
check('material.SetShaderPassEnabled("ShadowCaster",!transparent);' in bonds,
      "Source translucent membranes may never cast opaque shadows")
check('material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT")' in bonds,
      "Source RGBA opacity must remain in transparent URP materials")
check("foragerFabric" in battle and "avarinGear" in battle and
      "sillrunner" in battle and "seamstalker" in battle,
      "Material pass must include all enemy/wildlife shared visual categories")
check("CreateSurfaceTexture(113)" in battle and "CreateSurfaceTexture(197)" in battle,
      "Wildlife species should not share identical hide pattern")
check("const int size=128;" in organics and
      "float pores=" in organics and "float grain=" in organics,
      "Deterministic bounded micrograin must not increase texture resolution")
check("StudioLight(" in studio and
      'Roster studio warm fill' in studio and
      'Roster studio cool silhouette rim' in studio,
      "Collection must have true isolated fill and rim")
check("light.cullingMask=1<<PreviewLayer" in studio and
      "light.shadows=LightShadows.None" in studio,
      "Extra studio lights must be isolated and shadow-free")
check("1f / 12f" in studio and
      "LastRenderedAt = unscaledTime" in studio,
      "Collection model refresh budget from PR209 must be retained")
check("battlefieldKey.shadows = LightShadows.None" in battle and
      "battlefieldKey.color =" in battle,
      "Battlefield light must be a single shadow-free directional source")
check("owned.Add(mesh)" in read("Assets/Ninefold/Runtime/Presentation/WorldFiveBattleOrganics.cs"),
      "Visual geometry retains explicit ownership")
print("PASS World Five source-linked materials, creature texture uniqueness and studio light isolation")
print("NOTE native Unity shaders, device timings and subjective realism are not certified")
