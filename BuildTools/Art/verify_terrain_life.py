"""Round trip the decorative scatter and tiling ground. No collider or layout test."""
from pathlib import Path
import bpy, math, sys
root=Path(sys.argv[sys.argv.index('--')+1])
def unpack(name):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(root/(name+".fbx")))
    obj,=[o for o in bpy.context.scene.objects if o.type=="MESH"]
    m=obj.data;m.calc_loop_triangles()
    assert len(m.uv_layers)==1 and len(m.materials)==1
    assert all(math.isfinite(x) and 0<=x<=1 for l in m.uv_layers.active.data for x in l.uv)
    points=[obj.matrix_world@v.co for v in m.vertices]
    return m,points
m,p=unpack("MF_GroundOutwash_Crafted")
assert len(m.loop_triangles)==1152
assert all(abs(max(q[k] for q in p)-3)<1e-5 and abs(min(q[k] for q in p)+3)<1e-5 for k in (0,1))
ring=[q for q in p if max(abs(q.x),abs(q.y))>2.749]
assert len(ring)==184 and max(abs(q.z) for q in ring)<1e-5
assert max(abs(q.z) for q in p)<.03
for l in m.loops:
    q=p[l.vertex_index];uv=m.uv_layers.active.data[l.index].uv
    assert abs(uv.x-(q.x+3)/6)<1e-5 and abs(uv.y-(q.y+3)/6)<1e-5
print("Outwash: 1152 triangles; 6×6 footprint; 184 planar edge/ring points; repeating planar UV.")
def bounds(verts):
    return [f(v[i] for v in verts) for i in range(3) for f in (min,max)]
_,old=unpack("MF_FractureScatter")
m,new=unpack("MF_FractureScatter_Crafted")
err=max(abs(x-y) for x,y in zip(bounds(old),bounds(new)))
assert len(m.loop_triangles)==7276 and err<1e-4
assert max(v.z for v in new)<.20
print(f"Scatter: 7276 triangles; maximum height <20cm at authored scale; bound delta {err:.8g} m.")
