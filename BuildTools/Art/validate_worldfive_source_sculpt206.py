#!/usr/bin/env python3
"""Source-model integrity for committed Vaskel/Tervan anatomy revision 206.

Tests the actual large OBJ and packaged Unity TextAsset copies, not the
smaller procedural art layer or a substitute render.
"""
from pathlib import Path
import hashlib
import json
import math

ROOT=Path(__file__).resolve().parents[2]
source_build=(ROOT/"BuildTools/Art/build_worldfive_roster.py").read_text(encoding="utf-8")
source_sculpt=(ROOT/"BuildTools/Art/worldfive_source_sculpt.py").read_text(encoding="utf-8")
assert "from worldfive_source_sculpt import rewrite_obj" in source_build
assert "write_text(rewrite_obj(" in source_build
for marker in ("Vaskel_CrescentTorso","Vaskel_Counterweight","Tervan_Torso",
               "Tervan_Limb_","Tervan_SupportRidge_"):
    assert marker in source_sculpt, marker

for model in ("Riftwalker","Burdenbeast"):
    parent=ROOT/"SourceArt"/model
    original=parent/(model+".obj")
    packed=ROOT/"Assets/Ninefold/Resources/WorldFiveBondModels"/model/(model+".obj.bytes")
    assert original.is_file() and packed.is_file()
    assert hashlib.sha256(original.read_bytes()).digest()==hashlib.sha256(packed.read_bytes()).digest(),model+" runtime mismatch"
    manifest=json.loads((parent/"manifest.json").read_text())
    parts={}
    vertices=0
    triangles=0
    active=None
    min_x=float("inf")
    max_x=-float("inf")
    for line in original.open(encoding="utf-8"):
        if line.startswith("o "):
            active=line[2:].strip()
            assert active and active not in parts,model+" duplicate source part"
            parts[active]=0
        elif line.startswith("v "):
            point=[float(s) for s in line[2:].split()]
            assert len(point)==3 and all(math.isfinite(x) for x in point)
            vertices+=1
            assert active in parts
            parts[active]+=1
            min_x=min(min_x,point[0])
            max_x=max(max_x,point[0])
        elif line.startswith("f "):
            assert len(line.split())==4,model+" nontriangle source"
            triangles+=1
    assert len(parts)==manifest["parts"],model+" number of original named parts changed"
    assert vertices==manifest["vertices"],model+" vertex count changed"
    assert triangles==manifest["triangles"],model+" topology/face count changed"
    assert min_x<-.4 and max_x>.3,model+" source silhouette unexpectedly collapsed"
    if model=="Riftwalker":
        creature=[p for p in parts if p.startswith("Vaskel_")]
        assert "Vaskel_CrescentTorso" in creature and "Vaskel_Counterweight" in creature
        assert all(not any(x in p for x in
                       ("Limb","Leg","Foot","Contact","Ankle","WaistWeb")) for p in creature), "Legless Vaskel anatomy regressed"
    else:
        contacts=[p for p in parts if p.startswith("Tervan_Contact_")]
        limbs=[p for p in parts if p.startswith("Tervan_Limb_")]
        assert len(contacts)==8 and len(limbs)==8, "Tervan must retain eight contacts/limbs"
        assert len([p for p in parts if p.startswith("Tervan_SupportRidge_")])==8
    print(f"PASS {model}: {len(parts)} original parts, {vertices} vertices, {triangles} triangles, source/runtime hash equal")
print("PASS source generator registration, Vaskel legless rule and Tervan 8-limb identity")
print("NOTE exact topology integrity does not certify 3D art quality, UV seams, Unity build or iPhone performance")
