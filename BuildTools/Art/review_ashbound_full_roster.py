"""Inspect all SIX actual assembled runtime rest assets, including every wearable.

The exporter invokes the same pure C# geometry and attachment definitions as
the Unity runtime. This software raster is not a native animated/PBR render.
"""
import argparse
import json
import math
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw
from mesh_depth_raster import draw_mesh_with_depth

ROSTER = {
    "RiftForager":"Route reader",
    "PartedStriker":"Right contact housing",
    "SeamCastigator":"Reflector and cage",
    "AnchorWrecker":"Load braces and contact pad",
    "AfterechoSeer":"External capture assembly",
    "CampWitness":"Registry and left relay",
}
REQUIRED_ROLES = {"skin", "mantle", "fabric", "gear", "wake", "dark"}

def palette_from_mtl(path):
    palette = {}
    name = None
    for line in path.read_text(encoding="utf-8").splitlines():
        words = line.split()
        if not words:
            continue
        if words[0] == "newmtl":
            name = words[1]
        elif words[0] == "Kd":
            palette[name] = tuple(float(x) for x in words[1:4])
    if set(palette) != REQUIRED_ROLES or any(
        len(c) != 3 or not all(math.isfinite(x) and 0 <= x <= 1 for x in c)
        for c in palette.values()
    ):
        raise ValueError("Missing or out-of-range runtime material colors")
    return palette

TEXTURE_ROLES = {"skin": "Hide", "mantle": "Mantle", "fabric": "Cloth",
                 "gear": "Salvage", "wake": "Salvage", "dark": None}
TILE_NAMES = [None, "Hide", "Mantle", "Cloth", "Salvage"]

def tiles_from_export(directory, required=False):
    paths = [directory / ("Ashbound-" + name + "-Albedo.pgm") for name in TILE_NAMES[1:]]
    present = [path.is_file() for path in paths]
    if not any(present) and not required:
        return None  # Optional when comparing to a pre-detail export.
    if not all(present):
        raise ValueError("Missing exported Ashbound albedo tiles")
    tiles = [np.full((128, 128), 255, dtype=np.uint8)]
    for path in paths:
        with Image.open(path) as image:
            tile = np.asarray(image.convert("L"))
        if tile.shape != (128, 128) or tile.min() < 190 or np.ptp(tile) == 0:
            raise ValueError("Invalid Ashbound tile: " + str(path))
        tiles.append(tile)
    return np.asarray(tiles)

def load(path, palette=None, albedo_tiles=None):
    if palette is None:
        palette = palette_from_mtl(path.parent / "AshboundRuntime.mtl")
    v,n,vt,f,roles,objects=[],[],[],[],[],[]
    material=None
    for row in path.read_text(encoding="utf-8").splitlines():
        t=row.split()
        if not t:continue
        if t[0]=="v":v.append([float(s) for s in t[1:4]])
        elif t[0]=="vn":n.append([float(s) for s in t[1:4]])
        elif t[0]=="vt":vt.append([float(s) for s in t[1:3]])
        elif t[0]=="usemtl":material=t[1]
        elif t[0]=="o":objects.append(t[1])
        elif t[0]=="f":
            f.append([int(s.split("/")[0])-1 for s in t[1:]])
            roles.append(material)
    v=np.asarray(v);n=np.asarray(n);f=np.asarray(f,dtype=np.int32)
    if len(v)!=len(n) or len(v)!=len(vt) or len(f)<18000 or len(objects)<30 or f.shape[1]!=3:
        raise ValueError("Incomplete assembled runtime geometry: "+str(path))
    if set(roles)!=REQUIRED_ROLES or not np.isfinite(v).all() or not np.isfinite(n).all():
        raise ValueError("Missing real material/vertex data: "+str(path))
    if not any(s.startswith("Living_crescent_") for s in objects):
        raise ValueError("Missing natural crescent")
    color=np.asarray([palette[m] for m in roles])
    # Shade actual exported vertex normals instead of a constant color per
    # triangle. This preserves fine bevels without fake triangle striping.
    light=np.asarray([-.42,.82,.56]);light/=np.linalg.norm(light)
    norm=n/np.maximum(1e-8,np.linalg.norm(n,axis=1))[:,None]
    shade=np.clip(.48+.59*np.maximum(0,norm@light),.38,1)
    rgb=(np.clip(color[:,None,:]*shade[f,None],0,1)*255).astype(np.uint8)
    tiles=albedo_tiles if albedo_tiles is not None else tiles_from_export(path.parent)
    indices=np.asarray([TILE_NAMES.index(TEXTURE_ROLES[m]) for m in roles],dtype=np.int32)
    return v,f,rgb,objects,roles,np.asarray(vt),indices,tiles

def frame(model,kind,degrees,pitch_degrees,width,height,meters,focus=None):
    v,f,rgb,_,_,uv,indices,tiles=model
    if focus is not None:
        v=v-np.asarray(focus)
    yaw,pitch=math.radians(degrees),math.radians(pitch_degrees)
    c,s=math.cos(yaw),math.sin(yaw)
    x=v[:,0]*c-v[:,2]*s;z=v[:,0]*s+v[:,2]*c
    y=v[:,1]*math.cos(pitch)-z*math.sin(pitch)
    depth=v[:,1]*math.sin(pitch)+z*math.cos(pitch)
    scale=height/(2*meters)
    xy=np.column_stack((width*.5+x*scale,height*.54-y*scale))
    textures={} if tiles is None else dict(texcoords=uv,tile_indices=indices,albedo_tiles=tiles)
    img=draw_mesh_with_depth(Image.new("RGB",(width,height),(22,27,35)),xy,depth,f,rgb,**textures)
    d=ImageDraw.Draw(img)
    d.rectangle((0,0,width,41),fill=(14,18,24))
    d.text((9,7),kind+" | "+str(degrees)+"°",fill=(232,222,202))
    d.text((9,25),ROSTER[kind],fill=(157,173,187))
    d.rectangle((0,height-22,width,height),fill=(14,18,24))
    d.text((9,height-16),"ACTUAL ASSEMBLED REST GEOMETRY",fill=(196,173,146))
    return img

def main():
    p=argparse.ArgumentParser();p.add_argument("directory",type=Path)
    out=p.parse_args().directory
    tiles=tiles_from_export(out,required=True)
    models={k:load(out/(k+"-CompleteRuntime.obj"),albedo_tiles=tiles) for k in ROSTER}
    # Six rows, three matched angles, allowing a single comprehensive art
    # review rather than six isolated PRs. Retain separately scaled tactical.
    metrics={"status":"Actual body, cloth, natural mantle, face, equipment, and source albedo grain; no Unity motion/PBR or mobile validation",
             "models":{}}
    for kind,(v,f,rgb,objects,roles,_,_,_) in models.items():
        metrics["models"][kind]={"vertices":len(v),"triangles":len(f),
            "actual_parts":len(objects),"bounds":[v.min(axis=0).tolist(),v.max(axis=0).tolist()]}
    for title,angles,pitch,w,h,zoom in [
        ("Detail",(0,45,180),12,390,480,1.14),
        ("Tactical",(45,135),58,390,844,4.0)]:
        sheet=Image.new("RGB",(len(angles)*w,len(models)*h))
        for row,(kind,m) in enumerate(models.items()):
            for col,a in enumerate(angles):
                sheet.paste(frame(m,kind,a,pitch,w,h,zoom),(col*w,row*h))
        sheet.save(out/("Ashbound-Full-Roster-"+title+".png"))
    (out/"full-roster-model-metrics.json").write_text(json.dumps(metrics,indent=2)+"\n",encoding="utf-8")
    print(json.dumps(metrics,indent=2))

if __name__=="__main__":
    main()
