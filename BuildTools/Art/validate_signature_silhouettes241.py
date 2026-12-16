#!/usr/bin/env python3
"""PR241: native-rest export, original signature profiles and measurement audit."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
read=lambda path:(root/path).read_text(encoding="utf-8")
gear=read("Assets/Ninefold/Runtime/Core/Content/AshboundWearablePlan.cs")
tests=read("Tests/Ninefold.Core.Tests/FirstEncounterSculptsTests.cs")
audit=read("BuildTools/Art/audit_ashbound_silhouettes239.py")
battle=read("Assets/Ninefold/Runtime/Presentation/WorldFiveBattleOrganics.cs")
export=read("BuildTools/Art/FirstEncounterMeshExport/Program.cs")
workflow=read(".github/workflows/repository-checks.yml")
review=read(".github/workflows/first-encounter-model-review.yml")
def require(ok,why):
    if not ok:raise AssertionError(why)
for name in ("Striker blunt contact ridge","Wrecker right anchor contact-pad"):
    require('part.Name=="'+name+'"' in gear,
            "Existing role-specific source geometry not changed: "+name)
require("return new Vector3(.071f*weight,0f,-.022f*weight);" in gear and
        "return new Vector3(-.064f*weight,0f,.036f*weight);" in gear and
        "return 1f+.085f*weight;" in gear and
        "return 1f+.110f*weight;" in gear and
        "float weight=MathF.Sin(t*MathF.PI);" in gear,
        "Distinct heavy-role profiles must taper into original caps")
require("AshboundWearablePlan.Geometry(piece)" in battle and
        "AshboundWearablePlan.Geometry(piece)" in export and
        "RosterHeavyEquipment241" in tests and
        "if(offset.Length()>1e-5f||Math.Abs(width-1f)>1e-5f)" in tests,
        "Both real runtime and export must use bounded original sculpt and Core tests")
for name in ("signature_front_pixels","signature_side_pixels","signature_vertices",
             "signature_bounds","nearest_signature_overlap","nearest_signature_role"):
    require('"'+name+'"' in audit,
            "Audit must report actual signature-piece data separately: "+name)
require("if name.endswith(signature)" in audit and
        "signature_front=projection(signature_points,(0,1))" in audit and
        "signature_side=projection(signature_points,(2,1))" in audit,
        "Review must use original named 3D meshes, not inferred pixel decorations")
require("audit_ashbound_silhouettes239.py FirstEncounterReview/FullAshboundRoster" in review and
        "validate_signature_silhouettes241.py" in workflow and
        "validate_ashbound_signature_sculpt240.py" in workflow,
        "Full old and new model validation must remain active")
print("PASS PR241 live heavy-role model geometry and signature-specific audit measurements")
print("NOTE actual Unity/iPhone art quality and overlap changes require native visual review")
