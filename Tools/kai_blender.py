"""Build the editable, weighted Kai model from the original Meshy export in Blender."""
from pathlib import Path
import bpy, bmesh, struct, sys, math, numpy as np
from mathutils import Vector
root=Path(__file__).resolve().parents[1]
res=root/'Assets/_OceanRush/Runtime/Resources'
source=Path(sys.argv[sys.argv.index('--')+1]).resolve()
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.wm.fbx_import(filepath=str(source))
obj=next(o for o in bpy.context.scene.objects if o.type=='MESH')
obj.name='Kai'
bpy.context.view_layer.objects.active=obj
obj.select_set(True)
obj.parent=None
obj.matrix_world=__import__('mathutils').Matrix.Identity(4)
mesh=obj.data
coords=np.array([v.co[:] for v in mesh.vertices])
print("Input",coords.shape,coords.min(0),coords.max(0))
assert len(coords)==34239 and abs(coords[:,2].max()-.947)<.01
def smooth(a,b,t):
    u=max(0,min(1,(t-a)/(b-a)))
    return u*u*(3-2*u)
def bell(t,c,r):
    return math.exp(-((t-c)/r)**2)
bm=bmesh.new()
bm.from_mesh(mesh)
for v in bm.verts: v.co.x+=.002
# Divide the fused calves, feet and short legs exactly on the centre plane.
cut=bmesh.ops.bisect_plane(bm,geom=list(bm.verts)+list(bm.edges)+list(bm.faces),
    plane_co=(0,0,0),plane_no=(1,0,0),dist=.000001)
edges=[e for e in cut['geom_cut'] if isinstance(e,bmesh.types.BMEdge) and max(v.co.z for v in e.verts)<-.135]
bmesh.ops.split_edges(bm,edges=edges)
for v in bm.verts:
    x,y,h=v.co
    if h<-.135 and abs(x)<.00001:
        x=.0001 if sum(q.other_vert(v).co.x for q in v.link_edges)>0 else -.0001
    side=1 if x>0 else -1
    # Redistribute volume through the obliques, waistband and pelvis, taper to ribs.
    width=1+.135*bell(h,.209,.148)+.079*bell(h,.004,.144)
    depth=1+.086*bell(h,.22,.16)+.12*bell(h,-.02,.143)
    if h>-.31:
        x*=width
        y=.02+(y-.02)*depth
    if h<-.135:
        split=smooth(-.135,-.31,h)
        x+=side*split*(.027+.048*smooth(-.41,-.88,h))
        y+=.018*bell(h,-.59,.115)
        if h<-.89: h=max(h,-.947)
    v.co=(x,y,h)
bound=[e for e in bm.edges if e.is_boundary]
bmesh.ops.holes_fill(bm,edges=bound,sides=0)
bmesh.ops.triangulate(bm,faces=list(bm.faces))
bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
print('Boundary',len(bound),'remaining',sum(not e.is_manifold for e in bm.edges))
bm.to_mesh(mesh)
bm.free()
mesh.update()
for kind in ('SMOOTH','DECIMATE'):
    mod=obj.modifiers.new(kind,kind)
    if kind=='SMOOTH':
        mod.factor=.42
        mod.iterations=3
    else:
        mod.ratio=.49
        mod.use_collapse_triangulate=True
    bpy.ops.object.modifier_apply(modifier=mod.name)
for p in mesh.polygons:p.use_smooth=True
print("Converted",len(mesh.vertices),len(mesh.polygons))
# UV atlas for painting in Blender. Runtime uses an additional rest-space lookup.
bpy.ops.object.mode_set(mode='EDIT')
bpy.ops.mesh.select_all(action='SELECT')
bpy.ops.uv.smart_project(angle_limit=math.radians(64),island_margin=.002)
bpy.ops.object.mode_set(mode='OBJECT')
arm=bpy.data.armatures.new('Kai joints')
rig=bpy.data.objects.new('Kai surf skeleton',arm)
bpy.context.collection.objects.link(rig)
rig.show_in_front=True
arm.display_type='STICK'
bpy.context.view_layer.objects.active=rig
rig.select_set(True)
bpy.ops.object.mode_set(mode='EDIT')
bones=[]
def joint(name,a,b,parent=None):
    bone=arm.edit_bones.new(name)
    bone.head=a
    bone.tail=b
    if parent is not None:bone.parent=bones[parent]
    bones.append(bone)
    obj.vertex_groups.new(name=name)
joint('pelvis',(0,.03,0),(0,.03,.15))
joint('spine',(0,.03,0),(0,.048,.61),0)
joint('head',(0,.048,.61),(0,.025,.9),1)
for i,s in enumerate([-1,1]):
    k=3+5*i
    side='.L' if i else '.R'
    hip=(.094*s,.03,0)
    knee=(.109*s,.029,-.425)
    ankle=(.122*s,.063,-.866)
    shoulder=(.196*s,.047,.558)
    elbow=(.445*s,.043,.535)
    joint('foot'+side,ankle,(.122*s,-.115,-.926))
    joint('shin'+side,knee,ankle)
    joint('thigh'+side,hip,knee,0)
    bones[k].parent=bones[k+1]
    bones[k+1].parent=bones[k+2]
    joint('upper_arm'+side,shoulder,elbow,1)
    joint('forearm'+side,elbow,(.713*s,.031,.509),k+3)
bpy.ops.object.mode_set(mode='OBJECT')
obj.parent=rig
mod=obj.modifiers.new('Surf','ARMATURE')
mod.object=rig
mod.use_deform_preserve_volume=True
def weights(x,y,h):
    k=8 if x>0 else 3
    w=abs(x)
    if h<.025:
        if h<-.65:return k,k+1,smooth(-.885,-.80,h)
        if h<-.28:return k+1,k+2,smooth(-.505,-.345,h)
        # Hold the centre of the shorts to the pelvis and blend at the hip crease.
        return k+2,0,smooth(-.204,-.015,h+.065*(1-smooth(.025,.114,w)))
    if h>.405 and w>.14:
        if w>.32:return k+3,k+4,smooth(.375,.515,w)
        return 1,k+3,smooth(.155,.268,w)*smooth(.405,.48,h)
    if h>.53:return 1,2,smooth(.622,.711,h)
    return 0,1,smooth(.055,.31,h)
for v in mesh.vertices:
    i,j,t=weights(*v.co)
    obj.vertex_groups[i].add([v.index],1-t,'REPLACE')
    obj.vertex_groups[j].add([v.index],t,'REPLACE')
mesh.materials.clear()
for name,colour in [('Skin',(.55,.23,.11)),('Navy',(.019,.035,.09)),('Reef',(.015,.34,.38)),('Trim',(.02,.02,.025)),('Hair',(.04,.017,.01))]:
    mat=bpy.data.materials.new(name)
    mat.diffuse_color=(*colour,1)
    mesh.materials.append(mat)
for face in mesh.polygons:
    x,y,h=face.center
    face.material_index=4 if h>.88 or h>.727 and y>.03 else 1 if .12<h<.655 and abs(x)<.37 else 3 if -.06<h<=.12 else 2 if -.31<h<=-.06 else 0
bpy.ops.object.select_all(action='DESELECT')
bpy.context.view_layer.objects.active=obj
obj.select_set(True)
rig.hide_set(True)
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        space=area.spaces.active
        space.shading.color_type='MATERIAL'
        space.region_3d.view_distance=3.1
        space.region_3d.view_rotation=__import__('mathutils').Quaternion((1,0,0),math.pi/2)
        space.region_3d.view_perspective='ORTHO'
mesh.calc_loop_triangles()
v=np.array([q.co[:] for q in mesh.vertices])
tri=np.array([f.vertices[:] for f in mesh.loop_triangles])
assert len(v)<65536 and not np.any((v[tri,2].max(1)<-.22)&(v[tri,0].min(1)<0)&(v[tri,0].max(1)>0))
print('Widths',[(h,np.round(np.ptp(v[np.abs(v[:,2]-h)<.012,0]),4)) for h in (.22,0,.43)])
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Art/Kai.blend'),compress=True)
with (res/'KaiBody.bytes').open('wb') as fp:
    fp.write(struct.pack('<ii',len(v),tri.size))
    for q in mesh.vertices:
        x,y,h=q.co
        a,b=q.groups
        fp.write(struct.pack('<fffBBf',-y,h,x,a.group,b.group,b.weight))
    fp.write(tri.astype('<u2').tobytes())
