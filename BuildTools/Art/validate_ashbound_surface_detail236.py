#!/usr/bin/env python3
"""PR236 source regression for distinct actual Ashbound skin/mantle/gear normal detail."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
kit=(root/"Assets/Ninefold/Runtime/Presentation/WorldFiveBattleOrganics.cs").read_text(encoding="utf-8")
battle=(root/"Assets/Ninefold/Runtime/Presentation/PlaytestBattlefield.cs").read_text(encoding="utf-8")
finish=(root/"Assets/Ninefold/Runtime/Presentation/WorldFiveMaterialFinish210.cs").read_text(encoding="utf-8")
workflow=(root/".github/workflows/repository-checks.yml").read_text(encoding="utf-8")
def check(ok,reason):
    if not ok: raise AssertionError(reason)

check("internal static Texture2D CreateAshboundDetailNormal(int variant)" in kit and
      "if(variant<0||variant>3)" in kit and
      "const int size=128;" in kit and
      "TextureFormat.RGBA32,true,true" in kit and
      "texture.Apply(true,true);" in kit,
      "Ashbound normals must be tiny, deterministic and free CPU copies")
check("if(variant==0)" in kit and
      "if(variant==1)" in kit and "if(variant==3)" in kit and
      "return .55f+.040f*Mathf.Sin(u*23f+v*4f)" in kit and
      "2f*Mathf.PI*x/size" in kit and
      "2f*Mathf.PI*y/size" in kit and
      "new Color32(255,Encode(normal.y),255,Encode(normal.x))" in kit,
      "Skin, mantle and salvaged gear require unique tile-periodic tangent normals")
for v in range(4):
    check(f"WorldFiveBattleOrganics.CreateAshboundDetailNormal({v})" in battle,
          f"Missing pooled normal map {v}")
for binding in (
    "SurfaceNormal(avarinSkin,avarinDetail,.24f,.32f);",
    "SurfaceNormal(foragerSkin,avarinDetail,.24f,.32f);",
    "SurfaceNormal(avarinMantle,mantleDetail,.22f,.27f);",
    "SurfaceNormal(avarinFabric,clothDetail,.13f,.23f);",
    "SurfaceNormal(foragerFabric,clothDetail,.13f,.23f);",
    "SurfaceNormal(avarinGear,salvageDetail,.30f,.28f);",
    "SurfaceNormal(avarinWake,salvageDetail,.33f,.22f);",
):
    check(binding in battle, "Normal detail not wired to actual existing material: "+binding)
check("organicTextures.Add(avarinDetail);" in battle and
      "organicTextures.Add(mantleDetail);" in battle and
      "organicTextures.Add(salvageDetail);" in battle and
      "organicTextures.Add(clothDetail);" in battle and
      "foreach(var organicTexture in organicTextures) Object.Destroy(organicTexture);" in battle,
      "All additional textures must be owned and disposed by the battle")
check("WorldFiveMaterialFinish210.Organic(m,false,false,false,false);" in battle and
      "if(material.GetTexture" not in kit and
      "Float(material,\"_Metallic\",equipment?.32f:0f);" in finish and
      "Reconcile(update.After);" in battle,
      "Shared source finish and core-owned combat must remain in place")
check("validate_ashbound_surface_detail236.py" in workflow and
      "validate_role_performance235.py" in workflow,
      "New actual-material checks must run alongside the full existing validation set")
print("PASS PR236 real Avarin-specific cached skin/mantle/equipment normals and resource ownership")
print("NOTE pixel appearance, Unity native compilation and iPhone 14 GPU require manual QA")
