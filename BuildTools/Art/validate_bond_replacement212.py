#!/usr/bin/env python3
"""Strict preflight for prospective hand-authored World Five OBJ replacements.

No candidate is imported, activated, or promoted into canon. The actual
runtime source reader accepts only named 'o' parts, positive v[/vt] indices,
triangles and existing MTL symbols. This tool mirrors those hard requirements
before a modeler exports an FBX/GLB-to-OBJ candidate for a separate review.
"""
import argparse
import json
import math
from collections import Counter, defaultdict
from pathlib import Path


def parse(path):
    vertices, uvs = [], []
    parts = Counter()
    materials = Counter()
    part_materials = defaultdict(set)
    part = material = None
    triangles = 0
    extent = [[float("inf")]*3, [float("-inf")]*3]
    for number, raw in enumerate(path.read_text(encoding="utf-8").splitlines(), 1):
        words = raw.split("#", 1)[0].split()
        if not words:
            continue
        tag, *args = words
        if tag in ("v", "vt"):
            expected = 3 if tag == "v" else 2
            if len(args) != expected:
                raise ValueError(f"{path}:{number}: {tag} expects {expected} values")
            coords = [float(v) for v in args]
            if not all(math.isfinite(v) for v in coords):
                raise ValueError(f"{path}:{number}: non-finite vertex or UV")
            if tag == "v":
                vertices.append(coords)
                for axis in range(3):
                    extent[0][axis] = min(extent[0][axis], coords[axis])
                    extent[1][axis] = max(extent[1][axis], coords[axis])
            else:
                uvs.append(coords)
        elif tag == "o":
            if len(args) != 1 or args[0] in parts:
                raise ValueError(f"{path}:{number}: missing/duplicate source part")
            part = args[0]
            parts[part] = 0
        elif tag == "usemtl":
            if len(args) != 1:
                raise ValueError(f"{path}:{number}: invalid material declaration")
            material = args[0]
            materials[material] += 0
        elif tag == "f":
            if len(args) != 3 or not part or not material:
                raise ValueError(f"{path}:{number}: unnamed or nontriangle face")
            face = []
            for corner in args:
                refs = corner.split("/")
                if len(refs) not in (1, 2):
                    raise ValueError(f"{path}:{number}: unsupported face index")
                v = int(refs[0])
                if v <= 0 or v > len(vertices):
                    raise ValueError(f"{path}:{number}: invalid vertex index")
                if len(refs) == 2:
                    vt = int(refs[1])
                    if vt <= 0 or vt > len(uvs):
                        raise ValueError(f"{path}:{number}: invalid UV index")
                face.append(vertices[v-1])
            a, b, c = face
            cross = (
                (b[1]-a[1])*(c[2]-a[2])-(b[2]-a[2])*(c[1]-a[1]),
                (b[2]-a[2])*(c[0]-a[0])-(b[0]-a[0])*(c[2]-a[2]),
                (b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0])
            )
            if sum(x*x for x in cross) < 1e-16:
                raise ValueError(f"{path}:{number}: degenerate triangle")
            parts[part] += 1
            materials[material] += 1
            part_materials[part].add(material)
            triangles += 1
        elif tag not in ("s", "mtllib"):
            raise ValueError(f"{path}:{number}: unsupported source statement {tag}")
    if not vertices or not parts or triangles < 1:
        raise ValueError(f"{path}: empty source geometry")
    if any(v == 0 for v in parts.values()):
        raise ValueError(f"{path}: empty named source part")
    return dict(vertices=len(vertices), uvs=len(uvs), triangles=triangles,
                parts=dict(parts), materials=dict(materials),
                part_materials={k:sorted(v) for k,v in part_materials.items()},
                minimum=extent[0], maximum=extent[1])


def check(bond, original, candidate):
    errors = []
    def required(ok, problem):
        if not ok:
            errors.append(problem)
    a, b = parse(original), parse(candidate)
    required(set(a["parts"]) == set(b["parts"]),
             "Part names must match locked source: missing="+
             repr(sorted(set(a["parts"])-set(b["parts"])))+
             " extra="+repr(sorted(set(b["parts"])-set(a["parts"]))))
    required(set(a["materials"]) == set(b["materials"]),
             "Material names must match existing MTL palette")
    for name in set(a["part_materials"]) & set(b["part_materials"]):
        required(a["part_materials"][name] == b["part_materials"][name],
                 "Source-part material assignment changed: "+name)
    required(b["triangles"] <= 1000000 and b["vertices"] <= 800000,
             "Candidate exceeds review budget, not ready for mobile LOD work")
    required(b["triangles"] >= max(1000, a["triangles"]//3),
             "Insufficient candidate detail compared to existing source")
    for axis, label in enumerate("xyz"):
        extent=max(1e-5, a["maximum"][axis]-a["minimum"][axis])
        required(b["minimum"][axis] >= a["minimum"][axis]-.1*extent and
                 b["maximum"][axis] <= a["maximum"][axis]+.1*extent,
                 "Candidate exceeds protected scale envelope: "+label)
    if bond == "Riftwalker":
        required(all(not any(word in p.lower() for word in
                     ("leg", "foot", "hoof", "paw", "knee", "ankle"))
                     for p in b["parts"] if p.startswith("Vaskel_")),
                 "Vaskel is legless; candidate introduced forbidden limb names")
    if bond == "LivingVeil":
        required(a["vertices"] == b["vertices"] and
                 a["triangles"] == b["triangles"],
                 "Olyra's protective blend shape needs exact topology correspondence")
    return dict(bond=bond, source=a, candidate=b,
                accepted_for_manual_review=not errors,
                errors=errors,
                note="Preflight only; no canon approval, Unity import or runtime activation")


def main():
    parser=argparse.ArgumentParser()
    parser.add_argument("--bond",required=True,choices=(
        "GreatStrider","LivingVeil","Riftwalker","Burdenbeast"))
    parser.add_argument("--original",required=True,type=Path)
    parser.add_argument("--candidate",required=True,type=Path)
    parser.add_argument("--report",type=Path)
    args=parser.parse_args()
    try:
        report=check(args.bond,args.original,args.candidate)
    except (ValueError, OSError) as exc:
        report=dict(bond=args.bond,accepted_for_manual_review=False,
                    errors=[str(exc)])
    message=json.dumps(report,indent=2)
    if args.report:
        args.report.parent.mkdir(parents=True,exist_ok=True)
        args.report.write_text(message+"\n",encoding="utf-8")
    print(message)
    if not report["accepted_for_manual_review"]:
        raise SystemExit(1)


if __name__=="__main__":
    main()
