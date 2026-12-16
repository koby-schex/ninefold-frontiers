#!/usr/bin/env python3
"""Measured Ashbound 2D silhouettes from EXACT assembled runtime OBJ exports.

This audits full assembled meshes in the same C# export used for rendered art
reviews. It is NOT a Unity screenshot or an automatic aesthetic approval.
"""
import argparse
import json
import math
from pathlib import Path
from PIL import Image, ImageDraw

ROLES=("RiftForager","PartedStriker","SeamCastigator",
       "AnchorWrecker","AfterechoSeer","CampWitness")
SIGNATURES=(
    "Forager_hooked_route_reader",
    "Striker_blunt_contact_ridge",
    "Castigator_right_forearm_cage",
    "Wrecker_right_anchor_contact-pad",
    "Seer_offset_Wake_capture_cassette",
    "Witness_right_camp_registry_satchel",
)

def vertices_by_object(path):
    """Group actual OBJ vertex records by o statement, not names guessed from images."""
    parts={}
    name=None
    with path.open(encoding="utf-8") as src:
        for line in src:
            if line.startswith("o "):
                name=line[2:].strip()
                if name in parts:
                    raise AssertionError(f"Duplicate OBJ object: {name} in {path}")
                parts[name]=[]
            elif line.startswith("v "):
                if name is None:
                    raise AssertionError(f"Vertex without OBJ object: {path}")
                xyz=tuple(float(v) for v in line[2:].split())
                if len(xyz)!=3 or not all(math.isfinite(v) for v in xyz):
                    raise AssertionError(f"Invalid 3D vertex: {path}:{name}")
                parts[name].append(xyz)
    if not parts or any(not values for values in parts.values()):
        raise AssertionError(f"Empty OBJ part in {path}")
    return parts

def hull(points):
    """Convex outline, deterministic monotone chain; avoids external native deps."""
    ordered=sorted(set(points))
    if len(ordered)<3:
        return ordered
    def cross(o,a,b):
        return (a[0]-o[0])*(b[1]-o[1])-(a[1]-o[1])*(b[0]-o[0])
    lower=[]
    for p in ordered:
        while len(lower)>1 and cross(lower[-2],lower[-1],p)<=0:
            lower.pop()
        lower.append(p)
    upper=[]
    for p in reversed(ordered):
        while len(upper)>1 and cross(upper[-2],upper[-1],p)<=0:
            upper.pop()
        upper.append(p)
    return lower[:-1]+upper[:-1]

def projection(points,axes,canvas=256):
    """Fixed camera-space axes for EVERY role; never normalize away size."""
    # These are conservative review-camera limits around the original
    # connected Avarin tactical model. Out-of-frame geometry is a failure.
    limits={0:(-1.8,1.8),1:(-1.2,1.5),2:(-1.8,1.8)}
    projected=[]
    for p in points:
        xy=[]
        for a in axes:
            low,high=limits[a]
            if p[a]<low or p[a]>high:
                raise AssertionError(f"Model escaped review-frame axis {a}: {p}")
            xy.append((p[a]-low)/(high-low)*(canvas-1))
        projected.append((round(xy[0],3),round((canvas-1)-xy[1],3)))
    shape=hull(projected)
    if len(shape)<3:
        raise AssertionError("Collapsed mesh silhouette")
    img=Image.new("1",(canvas,canvas),0)
    ImageDraw.Draw(img).polygon(shape,fill=1)
    return img

def area(img):
    return sum(bool(v) for v in img.getdata())

def similarity(a,b):
    av=list(a.getdata());bv=list(b.getdata())
    intersection=sum(bool(x) and bool(y) for x,y in zip(av,bv))
    union=sum(bool(x) or bool(y) for x,y in zip(av,bv))
    return round(intersection/union,6) if union else 1.0

def report(folder):
    entries=[]
    masks=[]
    for role,signature in zip(ROLES,SIGNATURES):
        path=folder/(role+"-CompleteRuntime.obj")
        if not path.is_file():
            raise AssertionError(f"Missing real exported assembled model {path}")
        objects=vertices_by_object(path)
        if not any(name.endswith(signature) for name in objects):
            raise AssertionError(f"{role} lost its existing equipment signature {signature}")
        allpoints=[p for part in objects.values() for p in part]
        gear=[p for name,part in objects.items()
              if not (name.endswith("_Body") or name.endswith("_Cloth"))
              for p in part]
        # Isolate the true named signature geometry from dozens of
        # common pieces. Whole-gear convex hulls can hide localized sculpt.
        signature_parts=[part for name,part in objects.items()
                         if name.endswith(signature)]
        if len(signature_parts)!=1:
            raise AssertionError(f"{role} signature is not uniquely exported")
        signature_points=signature_parts[0]
        if len(signature_points)<30:
            raise AssertionError(f"{role} signature source geometry incomplete")
        if len(allpoints)<1000 or len(gear)<100:
            raise AssertionError(f"{role} has incomplete assembled geometry")
        front=projection(allpoints,(0,1))
        side=projection(allpoints,(2,1))
        equipment=projection(gear,(0,1))
        signature_front=projection(signature_points,(0,1))
        signature_side=projection(signature_points,(2,1))
        measures={
            "role":role,
            "vertices":len(allpoints),
            "objects":len(objects),
            "gear_vertices":len(gear),
            "front_pixels":area(front),
            "side_pixels":area(side),
            "equipment_pixels":area(equipment),
            "signature_vertices":len(signature_points),
            "signature_front_pixels":area(signature_front),
            "signature_side_pixels":area(signature_side),
            "signature_bounds":{
                "min":[round(min(p[i] for p in signature_points),5) for i in range(3)],
                "max":[round(max(p[i] for p in signature_points),5) for i in range(3)]
            },
            "bounds":{
                "min":[round(min(p[i] for p in allpoints),5) for i in range(3)],
                "max":[round(max(p[i] for p in allpoints),5) for i in range(3)]
            }
        }
        entries.append(measures)
        masks.append((front,side,equipment,signature_front,signature_side))
    for i,item in enumerate(entries):
        item["nearest_equipment_role"]=None
        item["nearest_equipment_overlap"]=0
        for j,other in enumerate(entries):
            if i==j:
                continue
            overlap=similarity(masks[i][2],masks[j][2])
            if overlap>=item["nearest_equipment_overlap"]:
                item["nearest_equipment_role"]=other["role"]
                item["nearest_equipment_overlap"]=overlap
        if item["nearest_equipment_overlap"]>=1:
            raise AssertionError("Two Ashbound equipment silhouettes are identical")
        nearest=(-1,None)
        for j,other in enumerate(entries):
            if i==j:
                continue
            score=similarity(masks[i][3],masks[j][3])
            if score>nearest[0]:
                nearest=(score,other["role"])
        item["nearest_signature_role"]=nearest[1]
        item["nearest_signature_overlap"]=nearest[0]
    return entries

def self_test():
    assert hull([(0,0),(2,0),(2,2),(0,2),(1,1)])==[
        (0,0),(2,0),(2,2),(0,2)]
    a=Image.new("1",(4,4),0);b=Image.new("1",(4,4),0)
    a.putpixel((1,1),1);b.putpixel((1,1),1)
    assert area(a)==1 and similarity(a,b)==1
    b.putpixel((2,2),1)
    assert similarity(a,b)==.5
    try:
        projection([(5,0,0),(0,1,0),(0,0,0)],(0,1))
        raise AssertionError("Frame escape was accepted")
    except AssertionError as exc:
        if "Frame escape" in str(exc):
            raise
    print("PASS model silhouette audit geometry primitives")

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument("folder",type=Path,nargs="?")
    parser.add_argument("--self-test",action="store_true")
    args=parser.parse_args()
    if args.self_test:
        self_test()
        return
    if args.folder is None:
        parser.error("assembled export folder required")
    entries=report(args.folder)
    output=args.folder/"silhouette-audit239.json"
    output.write_text(json.dumps(entries,indent=2)+"\n",encoding="utf-8")
    for item in entries:
        print(item["role"],"vertices",item["vertices"],
              "front",item["front_pixels"],"side",item["side_pixels"],
              "nearest equipment",item["nearest_equipment_role"],
              item["nearest_equipment_overlap"],
              "signature front",item["signature_front_pixels"],
              "signature side",item["signature_side_pixels"],
              "nearest signature",item["nearest_signature_role"],
              item["nearest_signature_overlap"])
    print("PASS six true assembled Ashbound silhouettes measured:",output)

if __name__=="__main__":
    main()
