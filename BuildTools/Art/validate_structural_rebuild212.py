#!/usr/bin/env python3
"""PR212 integration and replacement-preflight unit smoke tests."""
import importlib.util
import math
import tempfile
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
read=lambda p:(ROOT/p).read_text(encoding="utf-8")
def require(ok,reason):
    if not ok:raise AssertionError(reason)

sculpt=read("Assets/Ninefold/Runtime/Core/Content/PlayableBondSculptFinish.cs")
unity=read("Assets/Ninefold/Runtime/Presentation/PlayableBondBattleArt.cs")
exporter=read("BuildTools/Art/PlayableBondMeshExport/Program.cs")
tests=read("Tests/Ninefold.Core.Tests/PlayableBondVisualTests.cs")
for fragment in (
    "float medial=MathF.Exp(-(", "float lateral=MathF.Exp(-(",
    "float counterMass=MathF.Exp(-(", "float load=MathF.Cos(p.Z*2.3f)*",
    "float mid=MathF.Exp(-("):
    require(fragment in sculpt, "Missing structural source form: "+fragment)
require('if(Starts(part,"Vaskel_CrescentTorso"))' in sculpt and
        'if(Starts(part,"Tervan_Limb_"))' in sculpt,
        "Only approved existing source anatomy may receive reconstruction")
require("SculptFinish.RefinePosition" in unity and
        "SculptFinish.RefinePosition" in exporter,
        "Runtime and audit exporter must share actual source deformation")
require("PlayableStructural212" in tests and
        "PlayableSculptAttachmentTapers" in tests,
        "Explicit canon and anatomical contact regression tests required")
require("S.ValidateCorrespondence(model,protective)" in exporter,
        "Olyra source-to-protective topology linkage must remain intact")

module_path=ROOT/"BuildTools/Art/validate_bond_replacement212.py"
spec=importlib.util.spec_from_file_location("replacement212",module_path)
module=importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)

# Create a tiny but closed semantic fixture. The geometry deliberately
# contains no protected source creature; we're testing the candidate
# quarantine gate, NOT asserting that a four-triangle object is playable.
def obj(part="Vaskel_CrescentTorso",scale=1,material="tissue",
        duplicate=False,unsupported=False):
    return "\n".join([
        "o "+part, "usemtl "+material,
        "v 0 0 0","v "+str(scale)+" 0 0","v 0 "+str(scale)+" 0",
        "v 0 0 "+str(scale),
        "f 1 2 3","f 1 4 2","f 1 3 4","f 2 4 3",
        "o "+part if duplicate else "",
        "g unexpected" if unsupported else ""
    ])
with tempfile.TemporaryDirectory() as temp:
    original=Path(temp)/"source.obj"
    candidate=Path(temp)/"candidate.obj"
    original.write_text(obj())
    candidate.write_text(obj())
    a=module.parse(original)
    require(a["triangles"]==4 and a["parts"]=={"Vaskel_CrescentTorso":4},
            "Native-positive OBJ inspection broken")
    candidate.write_text(obj(part="Vaskel_Leg"))
    failed=module.check("Riftwalker",original,candidate)
    require(not failed["accepted_for_manual_review"] and
            any("Part names" in s for s in failed["errors"]),
            "Legless Vaskel candidate must be blocked")
    candidate.write_text(obj(scale=2))
    failed=module.check("Riftwalker",original,candidate)
    require(any("envelope" in s for s in failed["errors"]),
            "Scale drift should be quarantined")
    for bad in (obj(duplicate=True),obj(unsupported=True)):
        candidate.write_text(bad)
        try:module.parse(candidate)
        except ValueError:pass
        else:raise AssertionError("Unsafe unsupported/duplicate OBJ accepted")
print("PASS 212 runtime-source refinement, quarantined candidate OBJ contract, and provenance checks")
print("NOTE candidate authoring and production asset approval are separate decisions")
