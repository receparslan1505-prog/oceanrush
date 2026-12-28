"""Editable Maya surf rig and mobile mesh. Blender 5.3 -b -P Tools/maya_blender.py
Run maya_atlas.py first. Dimensions in metres, X forward, Y up, Z across the board.
"""
import bpy
import bmesh
from mathutils import Vector, Quaternion
from math import cos, sin, exp, pi, sqrt, copysign
from pathlib import Path
import struct

root = Path(__file__).resolve().parents[1]
res = root / 'Assets/_OceanRush/Runtime/Resources'
bpy.ops.wm.read_factory_settings(use_empty=True)
V = Vector
tau = 2*pi
points, faces, coords, weights = [], [], [], []
skeleton = [('Pelvis',(0,0,0),(0,.1,0),None),
            ('Spine',(0,0,0),(0,.465,0),0),
            ('Neck',(0,.465,0),(0,.555,0),1),
            ('Head',(0,.555,0),(0,.73,0),2)]
for j,s in enumerate((-1,1)):
    suffix = '.L' if s>0 else '.R'
    k = len(skeleton)
    for label, a, b, parent in (
            ('Thigh',(0,0,s*.095),(0,-.38,s*.095),0),
            ('Shin',(0,-.38,s*.095),(0,-.76,s*.095),k),
            ('Foot',(0,-.76,s*.095),(.156,-.819,s*.095),k+1),
            ('Shoulder',(0,.38,s*.17),(0,.38,s*.43),1),
            ('Forearm',(0,.38,s*.43),(0,.38,s*.69),k+3),
            ('Hand',(0,.38,s*.69),(0,.38,s*.80),k+4),
            ('Fingers',(0,.38,s*.78),(0,.369,s*.85),k+5)):
        skeleton.append((label+suffix,a,b,parent))


def blender(p):
    x,y,z = p
    return z,-x,y


def ease(a,b,x):
    x = min(1,max(0,(x-a)/(b-a)))
    return x*x*(3-2*x)


def bell(x,r):
    return exp(-(x/r)**2)


def vert(p,a,b=0,t=0):
    points.append(blender(p))
    weights.append((a,b,t))
    return len(points)-1


islands = dict(face=(0,0,512,384),hair=(512,0,512,224),body=(0,384,512,384),
               arm=(512,224,256,576),leg=(768,224,256,768),foot=(0,768,256,256),
               neck=(256,768,256,256))


def uv(tex,u,v):
    if isinstance(tex,int):
        return (544+tex%4*64)/1024, 1-(836+tex//4*72)/1024
    x,y,w,h = islands[tex]
    return (x+8+(w-16)*u)/1024, 1-(y+8+(h-16)*v)/1024


def strip(row,other,tex,t0,t1,skip=(),us=None):
    n = len(row)
    assert n==len(other)
    for i in range(n):
        if i in skip:
            continue
        j = (i+1)%n
        u,v = (us[i],us[i+1]) if us else (i/n,(i+1)/n)
        faces.append((row[i],row[j],other[j],other[i]))
        coords.append([uv(tex,u,t0),uv(tex,v,t0),uv(tex,v,t1),uv(tex,u,t1)])


def close(row,tex,t=.5):
    faces.append(tuple(row))
    coords.append([uv(tex,.5+.08*cos(tau*i/len(row)),t+.012*sin(tau*i/len(row))) for i in range(len(row))])


def sweep(path,radii,tex,bone,n=8,aspect=1,axis=(1,0,0),vmin=.02,vmax=.98):
    """Transport a section along a strand or digit without flipping its texture."""
    path = list(map(V,path))
    prev = None
    side = V(axis)
    for i,(p,r) in enumerate(zip(path,radii)):
        along = (path[min(len(path)-1,i+1)]-path[max(0,i-1)]).normalized()
        side = (side-along*side.dot(along)).normalized()
        across = along.cross(side)
        row = [vert(p+r*(side*cos(tau*j/n)+aspect*across*sin(tau*j/n)),
                    *(bone(i) if callable(bone) else (bone,))) for j in range(n)]
        t = vmin+(vmax-vmin)*i/(len(path)-1)
        if prev:
            strip(prev,row,tex,last,t)
        else:
            close(row,tex,t)
        prev,last = row,t
    close(row,tex,t)


# Torso with shared armhole boundaries. Each half of the lower edge continues
# into the corresponding short leg, with one common saddle under the pelvis.
body = []
sections = [
    (-.028,.188,.122,-.018),(.012,.182,.127,-.017),(.055,.166,.114,-.009),
    (.061,.167,.114,-.008),(.096,.153,.105,-.003),(.101,.155,.109,-.003),
    (.122,.144,.102,-.003),(.146,.139,.1,-.003),(.17,.137,.099,-.003),
    (.222,.148,.108,.002),(.26,.161,.119,.007),(.302,.177,.128,.014),
    (.342,.185,.123,.012),(.381,.193,.108,.003),(.419,.194,.093,0),
    (.442,.173,.08,0),(.454,.116,.072,0),(.465,.071,.066,0),
    (.475,.068,.064,0),(.478,.062,.059,0),(.484,.059,.056,0),
    (.514,.054,.052,0),(.55,.057,.056,0),(.578,.063,.071,.002)]
for j,(h,w,d,dx) in enumerate(sections):
    row = []
    for i in range(32):
        a = tau*i/32-pi
        z = w*sin(a)
        x = dx+d*cos(a)
        x += bell(h-.314,.051)*bell(abs(a)-.48,.39)*.014
        x -= bell(h-.005,.064)*bell(abs(a)-2.6,.43)*.013
        y = h-.017*bell(h-.438,.035)*sin(a)**2
        y -= .013*bell(h-.458,.026)*max(0,cos(a))
        if j==0:
            y -= .032*(1-abs(sin(a)))
        if h<.058:
            wgt = (0,4 if z<0 else 11,ease(.071,-.211,y)*ease(.025,.14,abs(z)))
        elif h<.3:
            wgt = (0,1,ease(.04,.21,h))
        elif h<.455:
            wgt = (1,7 if z<0 else 14,ease(.105,.22,abs(z))*.58)
        elif h<.514:
            wgt = (1,2,ease(.455,.512,h))
        else:
            wgt = (2,3,ease(.516,.57,h))
        row.append(vert((x,y,z),*wgt))
    if body:
        opening = set(range(5,11))|set(range(21,27)) if 12<=j<=15 else ()
        if j<=19:
            strip(body[-1],row,'body',(.49-sections[j-1][0])/.58,(.49-h)/.58,opening)
        else:
            strip(body[-1],row,'neck',(j-20)/4,(j-19)/4)
    body.append(row)
close(row,'neck')
saddle = [vert((-.018-.122*cos(pi*j/8),-.06-.044*sin(pi*j/8),0),0) for j in range(1,8)]

for k,s in ((4,-1),(11,1)):
    # Hip, tapered tailored leg, patella, calf, ankle, heel and forefoot.
    row = [body[0][(16+s*i)%32] for i in range(17)]+saddle
    prev = .04
    for h,w,d,dx,dz in [
        (-.087,.097,.115,-.009,.098),(-.133,.094,.106,-.002,.099),
        (-.178,.09,.098,.002,.098),(-.206,.09,.096,.002,.097),
        (-.217,.091,.096,.002,.097),(-.221,.084,.089,.002,.097),
        (-.238,.081,.086,.002,.096),(-.278,.075,.078,.005,.095),
        (-.322,.065,.068,.004,.095),(-.36,.062,.065,.005,.095),
        (-.382,.061,.064,.006,.095),(-.405,.059,.061,.003,.095),
        (-.433,.059,.06,-.001,.095),(-.476,.065,.067,-.009,.095),
        (-.513,.066,.071,-.012,.095),(-.558,.062,.067,-.011,.095),
        (-.603,.053,.058,-.01,.095),(-.665,.042,.045,-.007,.095),
        (-.713,.033,.036,-.003,.095),(-.739,.035,.035,-.002,.095),
        (-.758,.038,.041,.003,.095),(-.777,.039,.056,.016,.095),
        (-.794,.042,.091,.048,.095),(-.803,.045,.111,.065,.095),
        (-.818,.047,.116,.068,.095),(-.833,.045,.115,.068,.095),
        (-.842,.041,.108,.068,.095)]:
        new = []
        for i in range(24):
            a = pi*i/16 if i<=16 else pi+pi*(i-16)/8
            x = dx+d*cos(a)
            z = dz+w*sin(a)
            y = h
            if h>-.23:
                y += .024*bell(a-pi/2,.48)*bell(h+.209,.048)
            if h<-.777:
                z += .011*sin(a)*cos(a)+.004*cos(a)
                y += .01*bell(x-.047,.042)*max(0,-sin(a))*ease(-.8,-.84,h)
            if h>-.2:
                wt = (0,k,ease(.068,-.211,h+.037*(1-sin(a))))
            elif h>-.65:
                wt = (k,k+1,ease(-.311,-.45,h))
            else:
                wt = (k+1,k+2,ease(-.696,-.785,h))
            new.append(vert((x,y,z*s),*wt))
        if h>=-.758:
            t = -h/.86
            # Begin this island at the back of the leg.
            strip(row[16:]+row[:16],new[16:]+new[:16],'leg',prev,t,us=[j/16 if j<8 else .5+(j-8)/32 for j in range(25)])
        else:
            t = .88+(.758+h)*8
            strip(row,new,'foot',.88 if h==-.777 else prev,t)
        row,prev = new,t
    close(row,'foot',.1)
    for i in range(5):
        r = (.015,.012,.011,.01,.009)[i]
        z = .065+.020*i
        tip = .211-.005*i-.0012*i*i
        sweep([(.144,-.821,s*z),(.169,-.824,s*z),(tip-.009,-.826,s*z),
               (tip,-.828,s*z),(tip+.002,-.828,s*z)],
              [r*.86,r,r*.93,r*.62,r*.19],'foot',k+2,8,.88,(0,1,0),.41,.77)

    # Shoulder perimeter runs through the underarm, across the deltoid and back.
    c = 16+s*8
    row = ([body[j][c+3*s] for j in (13,12)]
           +[body[11][c+i*s] for i in range(3,-3,-1)]
           +[body[j][c-3*s] for j in range(11,15)]
           +[body[15][c+i*s] for i in range(-3,3)]
           +[body[j][c+3*s] for j in (15,14)])
    last = 0
    for z,d,r,dy in [
            (.191,.074,.071,-.002),(.213,.074,.072,0),(.243,.068,.069,0),
            (.278,.062,.064,0),(.308,.058,.06,-.002),(.334,.058,.058,-.002),
            (.341,.057,.058,-.002),(.344,.051,.051,-.002),(.368,.048,.05,-.001),
            (.407,.044,.045,0),(.43,.044,.044,0),(.454,.045,.046,0),
            (.49,.051,.05,.001),(.525,.05,.048,.001),(.572,.043,.041,.002),
            (.62,.035,.034,.001),(.67,.031,.026,0),(.69,.03,.024,0),
            (.708,.036,.023,0),(.733,.041,.021,0),(.765,.043,.017,-.003),
            (.783,.04,.014,-.004),(.79,.032,.009,-.006)]:
        new = []
        for i in range(20):
            a = tau*i/20-pi
            if z<.3:
                wt = (1,k+3,ease(.134,.243,z-.038*min(0,sin(a))))
            elif z<.58:
                wt = (k+3,k+4,ease(.376,.484,z))
            else:
                wt = (k+4,k+5,ease(.652,.713,z))
            new.append(vert((d*cos(a),.38+dy+r*sin(a),z*s),*wt))
        t = (z-.15)/.74
        strip(row,new,'arm',last,t)
        row,last = new,t
    close(row,'arm',last)
    # Relaxed finger cascade and opposable thumb.
    for i in range(4):
        x = .031-.0207*i
        r = .0107-.00048*i
        length = [.073,.081,.075,.058][i]
        sweep([(x+.003*(1.4-i)*f,.376-.012*f-.023*f*f-.003*i*f,s*(.772+length*f))
               for f in (0,.24,.55,.8,.94,1)], [r*1.1,r,r*.92,r*.8,r*.64,r*.23],
              'arm',lambda j:(k+5,k+6,ease(0,2,j)),8,1,(1,0,0),.84,.95)
    sweep([(.022,.377,.714*s),(.039,.372,.731*s),(.053,.364,.749*s),
           (.061,.355,.768*s),(.063,.35,.778*s),(.062,.349,.781*s)],
          [.016,.016,.013,.012,.009,.004],'arm',k+5,9,1,(0,1,0),.77,.89)
    for z1,z2,r,color in ([(.641,.675,.038,2),(.638,.644,.039,3)] if s<0 else
                          [(.644,.655,.038,0),(.658,.666,.036,3)]):
        sweep([(0,.38,z1*s),(0,.38,z2*s)],[r,r],color,k+4,16,.91)
    if s<0:
        sweep([(0,.404,-.657),(0,.418,-.657),(0,.42,-.657)],[.025,.023,.021],2,k+4,12)
        sweep([(0,.42,-.657),(0,.422,-.657)],[.016,.016],3,k+4,12)


# The portrait is a single sculpted surface. Extra loops around the eyes, nose
# and smile keep the painted features in register in three-quarter views.
H = .625
angles = [i*.09375 if abs(i)<=16 else copysign(1.5+(abs(i)-16)*(pi-1.5)/8,i)
          for i in range(-24,25)]
us = [.5+copysign(min(abs(a),1.5)/3.75+max(0,abs(a)-1.5)*.1/(pi-1.5),a) for a in angles]
prev = None
for h,w,d,dx in [
        (-.14,.021,.022,.067),(-.135,.038,.043,.051),(-.124,.055,.069,.03),
        (-.109,.073,.087,.015),(-.097,.084,.098,.005),(-.088,.09,.104,.001),
        (-.078,.096,.107,0),(-.066,.102,.109,-.001),(-.054,.107,.11,-.002),
        (-.046,.111,.112,-.003),(-.04,.113,.113,-.004),(-.033,.115,.113,-.004),
        (-.025,.117,.114,-.004),(-.012,.118,.114,-.005),(.003,.119,.116,-.005),
        (.016,.119,.118,-.005),(.032,.119,.12,-.006),(.051,.117,.119,-.007),
        (.076,.111,.113,-.008),(.102,.097,.1,-.008),(.124,.074,.078,-.008),
        (.137,.043,.045,-.008),(.142,.016,.018,-.008)]:
    row = []
    for a in angles[:-1]:
        b = abs(a)
        x = dx+d*cos(a)
        if b<pi/2:
            x += .009*bell(b-.68,.33)*bell(h+.038,.03)
            x -= .004*bell(b-.45,.24)*bell(h+.003,.016)
            x += .006*bell(b-.43,.36)*bell(h-.024,.016)
            x += .005*bell(b,.31)*bell(h+.078,.014)
            x += .014*bell(b,.12)*bell(h+.015,.035)
            x += .019*bell(b,.14)*bell(h+.035,.009)
            x += .008*bell(b-.115,.076)*bell(h+.043,.006)
        row.append(vert((x,H+h,w*sin(a)),3))
    t = (.15-h)/.295
    if prev:
        strip(prev,row,'face',last,t,us=us)
    else:
        close(row,'face',t)
    prev,last = row,t
close(row,'face',t)

for s in (-1,1):
    sweep([(-.006,H+y,s*z) for y,z in [(-.066,.11),(-.055,.113),(-.034,.117),(-.012,.118),(.002,.114),(.004,.112)]],
          [.005,.014,.02,.019,.012,.005],'foot',3,12,.68)
    sweep([(-.002,H+y,.129*s) for y in (-.049,-.032,-.016,-.009)],
          [.003,.009,.008,.002],7,3,8,.4)
    sweep([(.001,H+y,.125*s) for y in (-.063,-.059,-.053,-.049)],
          [.004,.009,.009,.003],0,3,8)

# Crown sweeps up from the nape. Twist the fluted ridges into the scrunchie.
def crown(a,f,extra=0):
    angle = (1-f)*(1.61-.64*cos(a)+.055*cos(3*a+.75))+.31*f
    theta = a-.37*f+.13*sin(pi*f)
    r = 1.008+.035*sin(pi*f)+.018*cos(14*a+3*f)+extra
    return (-.012-.072*f**3+.142*r*sin(angle)*cos(theta),
            H+.004+.169*r*cos(angle), .138*r*sin(angle)*sin(theta))


prev = None
for i in range(12):
    t = i/11
    row = [vert(crown(tau*j/48,t,-.126 if i==0 else 0),3) for j in range(48)]
    if prev:
        strip(prev,row,'hair',last,t)
    else:
        close(row,'hair',t)
    prev,last = row,t
close(row,'hair',t)

# Fine flyaways frame the temples, with a gold band tucked under the bun.
for s in (-1,1):
    sweep([(.055,H+.092,.092*s),(.064,H+.067,.104*s),(.069,H+.045,.101*s),
           (.065,H+.025,.105*s),(.051,H+.004,.114*s),(.042,H-.018,.113*s),
           (.047,H-.037,.107*s),(.056,H-.045,.102*s)],
          [.013,.017,.014,.012,.01,.007,.004,.001],'hair',3,8,.65,(0,0,1))
    sweep([(.022,H+.066,.123*s),(.015,H+.023,.126*s),(.019,H-.003,.12*s),
           (.027,H-.022,.116*s),(.022,H-.032,.113*s)],
          [.014,.013,.009,.005,.001],'hair',3,7,.58)

path = []
for i in range(-17,18):
    a = i*.139
    r = .115+.021*ease(.14,1.54,abs(a))-.017*ease(1.77,2.35,abs(a))
    path.append((r*cos(a)-.008,H+.073-.042*(1-cos(a))+.006*sin(a),r*sin(a)))
sweep(path,[.010]*len(path),0,3,8,1.03,(0,1,0))

axis = V((-.52,.854,0)).normalized()
base = V((-.081,H+.124,.004))
for offset,r,color in [(-.011,.069,2),(.001,.073,0),(.013,.071,4)]:
    sweep([base+axis*(offset+q) for q in (-.009,-.005,.005,.009)],
          [r-.004,r,r,r-.004],color,3,24,1.02)

prev = None
for i in range(13):
    t = i/12
    row = []
    for j in range(36):
        a = j*tau/36
        b = a+1.64*t
        r = .09*(.18+.82*sin(pi*t)**.67)*(1+.061*sin(9*a)+.043*cos(5*a+2*t))
        centre = base+axis*(.136*t-.005)+V((.013*t,0,.009*sin(pi*t)))
        row.append(vert(centre+r*V((.854*cos(b),.52*cos(b),sin(b))),3))
    if prev:
        strip(prev,row,'hair',last,t)
    else:
        close(row,'hair',t)
    prev,last = row,t
close(row,'hair',t)

# Tie ends sit on the fitted waist.
for s in (-1,1):
    sweep([(.11,.071,0),(.116,.078,.021*s),(.113,.066,.034*s),
           (.115,.048,.028*s),(.114,.025,.016*s),(.112,.012,.022*s)],
          [.004]*6,1,0,6)

mesh = bpy.data.meshes.new('Maya • Sunset')
mesh.from_pydata(points,[],faces)
atlas = mesh.uv_layers.new(name='Sunset')
for face,uvs in zip(mesh.polygons,coords):
    for i,co in zip(face.loop_indices,uvs):
        atlas.data[i].uv = co

obj = bpy.data.objects.new('Maya',mesh)
bpy.context.collection.objects.link(obj)
arm = bpy.data.armatures.new('Maya joints')
rig = bpy.data.objects.new('Maya surf skeleton',arm)
bpy.context.collection.objects.link(rig)
rig.show_in_front = True
arm.display_type = 'STICK'
bpy.context.view_layer.objects.active = rig
rig.select_set(True)
bpy.ops.object.mode_set(mode='EDIT')
bones = []
for name,a,b,parent in skeleton:
    bone = arm.edit_bones.new(name)
    bone.head,bone.tail = blender(a),blender(b)
    if parent is not None:
        bone.parent = bones[parent]
    bones.append(bone)
    obj.vertex_groups.new(name=name)
bpy.ops.object.mode_set(mode='OBJECT')
for i,(a,b,t) in enumerate(weights):
    if t<1:
        obj.vertex_groups[a].add([i],1-t,'REPLACE')
    if t>0:
        obj.vertex_groups[b].add([i],t,'REPLACE')
obj.parent = rig
obj.modifiers.new('Surf','ARMATURE').object = rig
bm = bmesh.new()
bm.from_mesh(mesh)
bmesh.ops.delete(bm,geom=[v for v in bm.verts if not v.link_faces],context='VERTS')
bmesh.ops.triangulate(bm,faces=list(bm.faces))
bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
print('Manifold check:',sum(not e.is_manifold for e in bm.edges),'bad edges')
assert all(e.is_manifold for e in bm.edges)
bm.to_mesh(mesh)
bm.free()
mesh.update()
for f in mesh.polygons:
    f.use_smooth = True
material = bpy.data.materials.new('Sunset')
material.use_nodes = True
nodes = material.node_tree.nodes
texture = nodes.new('ShaderNodeTexImage')
texture.image = bpy.data.images.load(str(res/'MayaSunset.png'))
texture.image.pack()
texture.location = (-380,320)
material.node_tree.links.new(texture.outputs[0],nodes['Principled BSDF'].inputs['Base Color'])
obj.data.materials.append(material)
bpy.ops.object.select_all(action='DESELECT')
bpy.context.view_layer.objects.active = obj
obj.select_set(True)
rig.hide_set(True)
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        space = area.spaces.active
        space.shading.color_type = 'TEXTURE'
        space.region_3d.view_distance = 2.75
        space.region_3d.view_rotation = Quaternion((1,0,0),pi/2)
        space.region_3d.view_perspective = 'ORTHO'
bpy.context.preferences.filepaths.save_version = 0
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Art/Maya.blend'),compress=True)

# Keep Blender normals across UV seams. Reverse winding for the X-forward,
# Y-up coordinate swap. Bones are exported in bind order with their actual origins.
records,indices = {},[]
atlas = mesh.uv_layers.active
for tri in mesh.polygons:
    for i in reversed(tri.loop_indices):
        v = mesh.vertices[mesh.loops[i].vertex_index]
        x,y,z = v.co
        nx,ny,nz = v.normal
        a = v.groups[0]
        b = v.groups[1] if len(v.groups)>1 else None
        record = struct.pack('<8fBBf',-y,z,x,-ny,nz,nx,*atlas.data[i].uv,
                             a.group,b.group if b else 0,b.weight if b else 0)
        indices.append(records.setdefault(record,len(records)))
print('Mobile mesh:',len(records),'vertices',len(indices)//3,'triangles')
assert 8000<=len(indices)//3<=15000 and len(records)<65536
with (res/'MayaBody.bytes').open('wb') as out:
    out.write(struct.pack('<ii',len(records),len(indices)))
    for _,a,_,_ in skeleton:
        out.write(struct.pack('<3f',*a))
    out.writelines(records)
    out.write(struct.pack('<%dH'%len(indices),*indices))
