"""Reproducible source-level anatomy finishing for World Five model candidates.

This works on the *generated OBJ source*, not a runtime visual effect. It
retains every source object, vertex index, face, material and UV assignment;
no creature limbs or other parts are created. Body forms remain provisional
pending locked-reference art approval.
"""
import math
from decimal import Decimal, ROUND_HALF_UP

def precise_four(value):
    """Match JavaScript Number.toFixed(4) on the original binary float.

    Python's built-in round uses half-even ties, while the existing Git
    OBJ was exported with JS toFixed's half-away tie convention.
    Decimal.from_float preserves the binary input for exact tie handling.
    """
    result=Decimal.from_float(float(value)).quantize(Decimal(".0001"),rounding=ROUND_HALF_UP)
    if result==0:return "0"
    return format(result,"f").rstrip("0").rstrip(".")


def smooth(value):
    t=max(0.,min(1.,value))
    return t*t*(3.-2.*t)

def taper(value,start,end,margin):
    return smooth((value-start)/margin)*smooth((end-value)/margin)

def sculpt(part,point):
    x,y,z=point
    if part=="Vaskel_CrescentTorso":
        t=taper(y,.53,1.70,.20)
        cx=-.06+.12*smooth((y-.55)/1.12)
        return (cx+(x-cx)*(1.+.13*t),y,z+(z-.01)*.045*t)
    if part=="Vaskel_Counterweight":
        t=taper(y,.53,1.04,.11)
        return (-.30+(x+.30)*(1.+.10*t),y,-.03+(z+.03)*(1.+.075*t))
    if part=="Tervan_Torso":
        t=taper(z,-2.65,2.32,.72)
        return (x*(1.+.075*t),y+.026*t*max(0.,1.-abs(x)/1.5),z)
    if part.startswith("Tervan_Limb_") and len(part)==14 and part[-2] in "LR" and part[-1] in "0123":
        t=taper(y,.20,1.42,.24)
        side=-1 if part[-2]=="L" else 1
        zcenter=(-1.92,-.67,.58,1.65)[int(part[-1])]
        return (x+side*.034*t,y,z+(z-zcenter)*.035*t)
    if part.startswith("Tervan_SupportRidge_") and part[-2] in "LR" and part[-1] in "0123":
        t=taper(y,1.02,1.85,.18)
        return (x*(1.+.018*t),y+.018*t,z)
    return point

def rewrite_obj(source,model):
    """Re-shape existing source OBJ coordinates without altering topology.

    Burdenbeast stores coordinates at 0.1-mm precision in the source candidate
    to keep the large asset portable through GitHub's git-object API. Source
    and packaged runtime copies must remain byte-identical.
    """
    if model not in ("Riftwalker","Burdenbeast"):
        raise ValueError("Unexpected creature model: "+model)
    part=""
    changed=0
    highest=0.
    out=[]
    for line in source.splitlines():
        if line.startswith("o "):
            part=line[2:]
        if line.startswith("v "):
            point=tuple(float(x) for x in line[2:].split())
            finished=sculpt(part,point)
            distance=math.dist(point,finished)
            if distance>1e-5:
                changed+=1
                highest=max(highest,distance)
            if model=="Burdenbeast" and not part.startswith("Avarin_Eye_"):
                out.append("v "+" ".join(precise_four(x) for x in finished))
            else:
                # Small original Avarin eye faces need their native 1-micron
                # coordinate precision; 4-decimal rounding collapses real
                # microtriangles and fails the exact mesh parser.
                out.append("v "+" ".join(f"{x:.6f}" for x in finished))
        elif line.startswith("vt ") and model=="Burdenbeast":
            out.append("vt "+" ".join(precise_four(float(x)) for x in line[3:].split()))
        else:
            out.append(line)
    minimum=500 if model=="Riftwalker" else 2600
    ceiling=.060 if model=="Riftwalker" else .110
    if changed<minimum or highest>ceiling:
        raise ValueError(f"{model}: unsafe source sculpt count={changed}, displacement={highest:.6f}")
    return "\n".join(out)+"\n"
