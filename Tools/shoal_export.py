"""Run with Blender -b --factory-startup --python Tools/cliff_export.py"""
import bpy, numpy as np, struct
from pathlib import Path
root=Path(__file__).resolve().parents[1]
res=root/'Assets/_OceanRush/Runtime/Resources'
for path in sorted((root/'Library/Coastal').glob('coast_rocks_*_2k.blend')):
    bpy.ops.wm.open_mainfile(filepath=str(path))
    o=next(o for o in bpy.context.scene.objects if o.name.endswith('LOD3'))
    o.hide_viewport=False
    o.hide_set(False)
    mod=o.modifiers.new('Mobile','DECIMATE')
    mod.ratio=3600/len(o.data.polygons)
    mesh=o.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
    mesh.calc_loop_triangles()
    xyz=np.array([o.matrix_world@v.co for v in mesh.vertices])
    uv=mesh.uv_layers.active.data
    coords=(xyz-xyz.min(0))/np.ptp(xyz,axis=0)
    points={}
    ids=[]
    for tri in mesh.loop_triangles:
        for l in tri.loops:
            x,y,z=coords[mesh.loops[l].vertex_index]
            ids.append(points.setdefault((x-.5,z,y-.5,*uv[l].uv),len(points)))
    print(path.name,len(points),len(ids)//3)
    assert len(points)<65536 and len(ids)<24000
    with (res/('Shoal'+path.stem[-5:-3]+'.bytes')).open('wb') as f:
        f.write(struct.pack('<ii',len(points),len(ids)))
        f.write(np.asarray(list(points),'<f4').tobytes())
        f.write(np.asarray(ids,'<u2').tobytes())