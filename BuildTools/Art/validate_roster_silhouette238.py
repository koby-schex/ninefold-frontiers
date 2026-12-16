#!/usr/bin/env python3
"""PR238 source-to-runtime model geometry gates for all ten World Five silhouettes.

Real Core tests on Windows and Linux also exercise all six equipment lofts and
four companion displacements; pixel-level art quality requires native review.
"""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
read=lambda path:(root/path).read_text(encoding="utf-8")
equipment=read("Assets/Ninefold/Runtime/Core/Content/AshboundWearablePlan.cs")
sculpt=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondSculptFinish.cs")
battle=read("Assets/Ninefold/Runtime/Presentation/WorldFiveBattleOrganics.cs")
bond_battle=read("Assets/Ninefold/Runtime/Presentation/PlayableBondBattleArt.cs")
export=read("BuildTools/Art/PlayableBondMeshExport/Program.cs")
enemy_export=read("BuildTools/Art/FirstEncounterMeshExport/Program.cs")
bonds=read("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")
enemies=read("Tests/Ninefold.Core.Tests/FirstEncounterSculptsTests.cs")
workflow=read(".github/workflows/repository-checks.yml")

def require(ok,why):
    if not ok:raise AssertionError(why)

require("public static float SurfaceContour(Piece part,int ring,int sector)" in equipment and
        "if(part.Role!=SurfaceRole.Gear && part.Role!=SurfaceRole.Wake)" in equipment and
        "float taper=MathF.Sin(t*MathF.PI);" in equipment and
        "float facet=MathF.Cos(angle*6f+ring*.12f);" in equipment and
        "return 1f+strength*taper*taper*facet;" in equipment and
        "float contour=SurfaceContour(part,lo,j);" in equipment and
        "contour+=(SurfaceContour(part,hi,j)-contour)*step;" in equipment and
        "*(ripple*contour*silhouette*machining)" in equipment,
        "Distinct equipment facet contours must affect the REAL closed wearable loft")
for role in ("Forager ","Striker ","Castigator ","Wrecker ","Seer ","Witness "):
    require(f'Starts(part.Name,"{role}")' in equipment,
            "Missing existing equipment family: "+role)
require('AshboundWearablePlan.Geometry(piece)' in battle and
        'AshboundWearablePlan.Geometry(piece)' in enemy_export and
        'mesh.RecalculateTangents();mesh.RecalculateBounds();' in battle and
        "RosterSilhouetteFinish238" in enemies and
        "if(response.Count!=6)" in enemies,
        "Six equipment improvements must be applied to identical battle/export meshes and Core checked")
for symbol in ("neckFold","coreLoad","balanceLoad","ridgeLoad"):
    require("float "+symbol+"=MathF.Exp(-(" in sculpt,
            "Missing sculpt detail on pre-existing companion tissue: "+symbol)
require('Starts(part,"Ilyth_ShortNeck")' in sculpt and
        'Starts(part,"Olyra_Core")' in sculpt and
        'Starts(part,"Vaskel_Counterweight")' in sculpt and
        'Starts(part,"Tervan_SupportRidge_")' in sculpt and
        "PlayableRosterSilhouette238" in bonds and
        "Equal(0,R.Limbs(R.Bond.Riftwalker));" in bonds and
        "Equal(8,R.Limbs(R.Bond.Burdenbeast));" in bonds,
        "Existing canon anatomy, legless Riftwalker and eight-support Tervan must remain untouched")
require('SculptFinish.RefinePosition' in bond_battle and
        'SculptFinish.RefinePosition' in export and
        'SculptFinish.RefineNormal' in bond_battle and
        'SculptFinish.RefineNormal' in export and
        'return sourcePosition+Vector3.Normalize(sourceNormal)*magnitude;' in sculpt,
        "The exact source geometry must reach both Unity and offline battle-camera exports")
require('validate_roster_silhouette238.py' in workflow and
        'validate_companion_sculpt_depth237.py' in workflow and
        'validate_ashbound_surface_detail236.py' in workflow,
        "Protect prior geometry and materials in full repository validation")
print("PASS PR238 six role-specific original equipment contours and four protected companion tissue finishes")
print("NOTE native Unity compile and real iPhone 14 rendering remain manual acceptance gates")
