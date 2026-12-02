"""Compare exact shared runtime source geometry and software-posed instances."""
import argparse
import math
from pathlib import Path
import json
import numpy as np
from PIL import Image, ImageDraw
from mesh_depth_raster import draw_mesh_with_depth

MODELS=["GreatStrider","LivingVeil","Riftwalker","Burdenbeast"]
LABELS=["Great Strider / Ilyth + Avarin","Living Veil / Olyra + Avarin",
        "Riftwalker / legless Vaskel + Avarin","Burdenbeast / Tervan + Avarin"]

def palette(root,kind):
    folder=root/kind
    data={}
    material=None
    for line in (folder/(kind+".mtl.bytes")).read_text().splitlines():
        t=line.split()
        if not t:continue
        if t[0]=="newmtl":
            material=t[1]; data[material]={"color":np.ones(3),"alpha":1.}
        elif t[0]=="Kd":data[material]["color"]=np.asarray([float(v) for v in t[1:4]])
        elif t[0]=="d":data[material]["alpha"]=float(t[1])
        elif t[0]=="map_Kd":
            with Image.open(folder/(t[1]+".bytes")) as im:
                data[material]["texture"]=np.asarray(im.convert("RGBA"))/255.
    return data

def load(path,pal):
    vertices,normals,uvs,faces,mats=[],[],[],[],[]
    mat=None
    for line in path.read_text().splitlines():
        t=line.split()
        if not t:continue
        if t[0]=="v":vertices.append([float(x) for x in t[1:4]])
        elif t[0]=="vn":normals.append([float(x) for x in t[1:4]])
        elif t[0]=="vt":uvs.append([float(x) for x in t[1:3]])
        elif t[0]=="usemtl":mat=t[1]
        elif t[0]=="f":
            faces.append([int(i.split("/")[0])-1 for i in t[1:]])
            mats.append(mat)
    v=np.asarray(vertices);n=np.asarray(normals);f=np.asarray(faces,dtype=np.int32)
    if len(v)!=len(n) or len(v)!=len(uvs) or f.shape[1]!=3 or len(f)<50000:
        raise ValueError("Incomplete actual source geometry")
    if not np.isfinite(v).all() or not np.isfinite(n).all():raise ValueError("Non-finite geometry")
    coords=np.asarray(uvs)[f].mean(axis=1)
    mat=np.asarray(mats);rgb=np.zeros((len(f),3));alpha=np.ones(len(f))
    for name,data in pal.items():
        mask=mat==name
        if not mask.any():continue
        rgb[mask]=data["color"];alpha[mask]=data["alpha"]
        if "texture" in data:
            tex=data["texture"]
            x=(coords[mask,0]%1*tex.shape[1]).astype(int)
            y=((1-coords[mask,1])%1*tex.shape[0]).astype(int)
            rgba=tex[y,x]
            rgb[mask]*=rgba[:,:3]
            # Only the Olyra RGBA tile overrides the alpha scalar.
            if name=="olyra_membrane":alpha[mask]=rgba[:,3]
    n=n[f].mean(axis=1)
    n/=np.maximum(np.linalg.norm(n,axis=1,keepdims=True),1e-9)
    light=np.asarray([-.45,.86,.52]);light/=np.linalg.norm(light)
    shade=.40+.60*np.maximum(0,n@light)
    color=(np.clip(rgb*shade[:,None]+.025,0,1)**.75*255).astype(np.uint8)
    return v,f,color,alpha

def frame(m,angle,tilt,w,h,extent,title):
    v,f,rgb,alpha=m
    y=v[:,1]-.58
    yaw,pitch=map(math.radians,(angle,tilt))
    x=v[:,0]*math.cos(yaw)-v[:,2]*math.sin(yaw)
    z=v[:,0]*math.sin(yaw)+v[:,2]*math.cos(yaw)
    vert=y*math.cos(pitch)-z*math.sin(pitch)
    depth=y*math.sin(pitch)+z*math.cos(pitch)
    scale=h/extent
    xy=np.column_stack((w*.5+x*scale,h*.54-vert*scale))
    # The reference inspection uses exact UV centroid colors and the nearest
    # translucent surface approximation. Explicitly not native URP shading.
    opaque=alpha>=.999
    bg=Image.new("RGB",(w,h),(25,30,39))
    base,zbase=draw_mesh_with_depth(bg,xy,depth,f[opaque],rgb[opaque],return_depth=True)
    glass,zglass=draw_mesh_with_depth(Image.new("RGB",(w,h)),xy,depth,
        f[~opaque],rgb[~opaque],return_depth=True)
    a=(np.clip(alpha[~opaque],0,1)*255).astype(np.uint8)
    amap=draw_mesh_with_depth(Image.new("RGB",(w,h)),xy,depth,
        f[~opaque],np.repeat(a[:,None],3,axis=1))
    blend=np.asarray(amap,dtype=float)[:,:,0]/255
    blend*=zglass>zbase
    img=Image.fromarray((np.asarray(base)*(1-blend[:,:,None])+
        np.asarray(glass)*blend[:,:,None]).astype(np.uint8))
    draw=ImageDraw.Draw(img)
    draw.rectangle((0,0,w,38),fill=(15,19,26))
    draw.text((10,8),title,fill=(232,225,210))
    draw.text((10,23),"EXACT PACKED GEOMETRY - SOFTWARE REVIEW",fill=(150,166,182))
    return img

def main():
    p=argparse.ArgumentParser()
    p.add_argument("source",type=Path);p.add_argument("output",type=Path)
    args=p.parse_args()
    w,h=430,450
    sheet=Image.new("RGB",(3*w,4*h),(25,30,39))
    tactical=Image.new("RGB",(2*390,4*600),(25,30,39))
    for row,(kind,label) in enumerate(zip(MODELS,LABELS)):
        pal=palette(args.source,kind)
        rest=load(args.output/(kind+"-rest.obj"),pal)
        motion=load(args.output/(kind+"-motion.obj"),pal)
        state=load(args.output/(kind+"-protective.obj"),pal) if kind=="LivingVeil" else motion
        for col,(m,angle,label2) in enumerate([(rest,35,"REST"),(rest,145,"BACK"),(state,35,
                 "PROTECTIVE" if kind=="LivingVeil" else "MOVEMENT")]):
            sheet.paste(frame(m,angle,13,w,h,1.95,label+" / "+label2),(col*w,row*h))
        tactical.paste(frame(rest,35,58,390,600,4.7,label+" / REST"),(0,row*600))
        tactical.paste(frame(state,35,58,390,600,4.7,label+" / "+("PROTECTIVE" if kind=="LivingVeil" else "MOTION")),(390,row*600))
    # Dedicated true-source pose sheet at the real 58-degree battlefield tilt:
    # Vaskel must remain legless in motion/attack/reaction; Tervan's eight
    # contacts must remain readable. Rendering is an independent software
    # projection, not a native Unity/iPhone screenshot.
    focus=Image.new("RGB",(4*390,2*600),(25,30,39))
    for row,kind in enumerate(("Riftwalker","Burdenbeast")):
        pal=palette(args.source,kind)
        for col,state in enumerate(("rest","motion","attack","impact")):
            mesh=load(args.output/(kind+"-"+state+".obj"),pal)
            focus.paste(frame(mesh,35,58,390,600,4.7,
                kind+" / "+state.upper()),(col*390,row*600))
    focus.save(args.output/"Riftwalker-Burdenbeast-Tactical-Poses.png")
    # Actual source geometry vs non-destructive sculpt at the game's 58-degree
    # camera angle. Not a fabricated art render or approved canon master.
    sculpt_comparison=Image.new("RGB",(2*390,2*600),(25,30,39))
    for row,kind in enumerate(("Riftwalker","Burdenbeast")):
        pal=palette(args.source,kind)
        original=load(args.output/(kind+"-original.obj"),pal)
        finished=load(args.output/(kind+"-rest.obj"),pal)
        sculpt_comparison.paste(frame(original,35,58,390,600,4.7,
            kind+" / ORIGINAL SOURCE"),(0,row*600))
        sculpt_comparison.paste(frame(finished,35,58,390,600,4.7,
            kind+" / SCULPT FINISH"),(390,row*600))
    sculpt_comparison.save(args.output/"Vaskel-Tervan-Source-Sculpt-Comparison.png")
    # Exact authored source geometry vs newly sculpt-finished shared runtime
    # for all four bonded slots; preserves the earlier focused studies.
    full_comparison=Image.new("RGB",(2*390,4*600),(25,30,39))
    for row,kind in enumerate(MODELS):
        pal=palette(args.source,kind)
        original=load(args.output/(kind+"-original.obj"),pal)
        finished=load(args.output/(kind+"-rest.obj"),pal)
        full_comparison.paste(frame(original,35,58,390,600,4.7,
            kind+" / SOURCE"),(0,row*600))
        full_comparison.paste(frame(finished,35,58,390,600,4.7,
            kind+" / REFINED"),(390,row*600))
    full_comparison.save(args.output/"World-Five-Four-Bonds-Geometry-208.png")
    # PR211: a single four-species evidence sheet showing actual refined
    # mesh quality from both sides, followed by attack/reaction at the
    # portrait tactical camera tilt. These are depth-raster software review
    # images from the SAME exported source, not new canon artwork.
    quality=Image.new("RGB",(4*390,4*540),(25,30,39))
    for row,kind in enumerate(MODELS):
        pal=palette(args.source,kind)
        for col,(state,angle,title) in enumerate((
                ("rest",35,"FRONT 35°"),("rest",155,"REAR 155°"),
                ("attack",35,"ATTACK 35°"),("impact",155,"IMPACT 155°"))):
            mesh=load(args.output/(kind+"-"+state+".obj"),pal)
            quality.paste(frame(mesh,angle,58,390,540,4.7,
                kind+" / "+title),(col*390,row*540))
    quality.save(args.output/"World-Five-Source-Quality-211.png")
    # The measured part-by-part source anatomy report is generated by the
    # authoritative C# model exporter, not inferred from the 2D pixels.
    report=json.loads((args.output/"worldfive-source-quality-audit211.json").read_text())
    assert len(report)==4 and all(v["realSourceVertices"]>0 for v in report)
    sheet.save(args.output/"Playable-Bond-Roster-Detail.png")
    tactical.save(args.output/"Playable-Bond-Roster-Tactical.png")
    print((args.output/"playable-bond-metrics.json").read_text())
if __name__=="__main__":main()
