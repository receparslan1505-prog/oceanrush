"""Run in Blender background after coastal_assets. Bake the existing corner UVs onto contiguous islands."""
import bpy
from pathlib import Path
import numpy as np,struct
root=Path(__file__).resolve().parents[1]/"Assets/_OceanRush/Runtime/Resources"
source=Path(__file__).resolve().parents[1]/'Art/KaiSource'
b=(root/"KaiBody.bytes").read_bytes()
nv,ni=struct.unpack_from('<ii',b)
data=np.frombuffer(b,'3f4,u1,u1,f4',nv,8)
p=data["f0"]
u=(source/"KaiUV.bytes").read_bytes()
n=struct.unpack_from('<i',u)[0]
rows=np.frombuffer(u,"<u2,2f4",n,4)
idx=np.frombuffer(u,'<u4',ni,4+n*10)

bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.render.engine='CYCLES'
scene.cycles.samples=1
mesh=bpy.data.meshes.new("Kai")
src=rows['f0'][idx]
mesh.from_pydata(p.tolist(),[],src.reshape(-1,3).tolist())
mesh.update()
obj=bpy.data.objects.new('Rider',mesh)
scene.collection.objects.link(obj)
obj.select_set(True)
bpy.context.view_layer.objects.active=obj
original=mesh.uv_layers.new(name="Source")
original.data.foreach_set("uv",rows['f1'][idx].flatten())
atlas=mesh.uv_layers.new(name="Mobile")
mesh.uv_layers.active_index=1
atlas.active_render=True
bpy.ops.object.mode_set(mode='EDIT')
bpy.ops.mesh.select_all(action='SELECT')
bpy.ops.uv.smart_project(angle_limit=1.32,island_margin=.0025,area_weight=.6)
bpy.ops.object.mode_set(mode='OBJECT')
uv=np.empty(ni*2,dtype='f4')
mesh.uv_layers['Mobile'].data.foreach_get("uv",uv)
uv=uv.reshape(-1,2)
verts,first,remap=np.unique(np.column_stack([src,uv]),axis=0,return_index=True,return_inverse=True)
print('Mobile vertices',len(first),flush=True)
assert nv<=len(first)<65535 and np.isfinite(uv).all()
mat=bpy.data.materials.new("Bake")
mat.use_nodes=True
mesh.materials.append(mat)
nodes=mat.node_tree.nodes
link=mat.node_tree.links.new
coords=nodes.new('ShaderNodeUVMap')
coords.uv_map="Source"
tex=nodes.new('ShaderNodeTexImage')
tex.image=bpy.data.images.load(str(source/'KaiAlbedo.jpg'))
link(coords.outputs[0],tex.inputs[0])
emit=nodes.new("ShaderNodeEmission")
link(tex.outputs[0],emit.inputs[0])
link(emit.outputs[0],nodes.get('Material Output').inputs[0])
dest=nodes.new('ShaderNodeTexImage')
dest.image=bpy.data.images.new('Mobile',2048,2048,alpha=False)
nodes.active=dest
bpy.ops.object.bake(type='EMIT',margin=8,margin_type='EXTEND',use_clear=True)
dest.image.filepath_raw=str(root/'KaiMobile.png')
dest.image.file_format='PNG'
dest.image.save()
with (root/'KaiMap.bytes').open('wb') as f:
    f.write(struct.pack('<i',len(first)))
    for i in first:f.write(struct.pack('<Hff',src[i],*uv[i]))
    f.write(remap.flatten().astype('<u2').tobytes())
print("Atlas ready")