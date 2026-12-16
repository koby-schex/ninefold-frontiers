#!/usr/bin/env python3
"""PR240 verifies real runtime and exported geometry use silhouette improvements.

Actual C# tests and whole-roster art export are mandatory CI gates; this is
only a source integration contract, not proof of native Unity art quality.
"""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
read=lambda f:(root/f).read_text(encoding="utf-8")
gear=read("Assets/Ninefold/Runtime/Core/Content/AshboundWearablePlan.cs")
battle=read("Assets/Ninefold/Runtime/Presentation/WorldFiveBattleOrganics.cs")
export=read("BuildTools/Art/FirstEncounterMeshExport/Program.cs")
tests=read("Tests/Ninefold.Core.Tests/FirstEncounterSculptsTests.cs")
workflow=read(".github/workflows/repository-checks.yml")
review=read(".github/workflows/first-encounter-model-review.yml")
audit=read("BuildTools/Art/audit_ashbound_silhouettes239.py")
def require(yes,msg):
    if not yes:raise AssertionError(msg)
require("public static Vector3 SignatureCenterOffset(Piece part,int ring)" in gear and
        "public static float SignatureWidthScale(Piece part,int ring)" in gear and
        "float silhouette=SignatureWidthScale(part,lo);" in gear and
        "var offset=SignatureCenterOffset(part,lo);" in gear and
        "Vector3.Lerp(offset,SignatureCenterOffset(part,hi),step)" in gear and
        "*(ripple*contour*silhouette*machining)" in gear,
        "Changes must deform actual existing closed loft rings, not separate review-only geometry")
for role in ("Castigator right forearm cage","Witness right camp registry satchel",
             "Forager hooked route reader","Seer offset Wake capture cassette"):
    require(f'part.Name=="{role}"' in gear,
            "Original signature equipment shape absent: "+role)
require('float weight=MathF.Sin(t*MathF.PI);' in gear and
        'weight*=weight;' in gear and
        'return Vector3.Zero;' in gear and
        'return 1f;' in gear,
        "Contour bends must vanish at original caps and on unrelated anatomy")
require("AshboundWearablePlan.Geometry(piece)" in battle and
        "AshboundWearablePlan.Geometry(piece)" in export and
        "RosterSignatureSculpt240" in tests and
        "if(first.Length()>1e-5f||last.Length()>1e-5f)" in tests and
        "mesh.Vertices.Count!=AshboundWearablePlan.DetailedRingCount(piece)*piece.Sides+2" in tests and
        "if(distinct.Count!=4)" in tests,
        "Native shared geometry, attachment preservation and Core tests required")
require("silhouette-audit239.json" in audit and
        "audit_ashbound_silhouettes239.py FirstEncounterReview/FullAshboundRoster" in review and
        "validate_ashbound_signature_sculpt240.py" in workflow and
        "validate_roster_silhouette238.py" in workflow,
        "Actual metric and all preexisting art checks must run with PR240")
print("PASS PR240 four data-targeted original equipment sculpt signatures and runtime/export integration")
print("NOTE visual fidelity, actual silhouette overlap improvement and Unity/iPhone review rely on model-review outputs")
