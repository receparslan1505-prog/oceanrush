import bpy,numpy as np,struct,json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
res=root/'Assets/_OceanRush/Runtime/Resources'
files=['dolphin_animated','dolphin_-_animated_-_marine_mammals_series','shark','sea_turtle','humpback_whale_swimming','seagull','stylized_fish','shiny_fish_1','low_poly_coconut_palm_tree_3d_model_free','coconut_tree_low_poly']
for i,name in enumerate(files):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    path=Path.home()/'Downloads'/(name+'.glb')
    bpy.ops.import_scene.gltf(filepath=str(path))
    scene=bpy.context.scene
    scene.frame_set(1)
    obs=[o for o in scene.objects if o.type=='MESH']
    if i==6:
        for o in obs:o.modifiers.clear()
    if i==7:
        bpy.ops.object.select_all(action='DESELECT')
        for o in obs:o.select_set(True)
        bpy.context.view_layer.objects.active=obs[0]
        bpy.ops.object.join()
        bpy.ops.object.mode_set(mode='EDIT')
        bpy.ops.mesh.select_all(action='SELECT')
        bpy.ops.mesh.remove_doubles(threshold=.00001)
        bpy.ops.object.mode_set(mode='OBJECT')
        obs=[bpy.context.view_layer.objects.active]
    pts=[];ids=[];lookup={}
    for o in obs:
        if not o.data.materials or len(o.data.polygons)<5:continue
        mat=o.data.materials[0]
        limit=[1100,900,6500,4600,4300,1800,1200,2550,3800,1500][i]
        if len(o.data.polygons)>limit*1.05:
            mod=o.modifiers.new('Phone','DECIMATE')
            mod.ratio=limit/len(o.data.polygons)
        mesh=o.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
        mesh.calc_loop_triangles()
        xyz=np.array([o.matrix_world@v.co if i!=6 else v.co for v in mesh.vertices])
        if i==6:
            xyz=np.array([tuple(v.co) for v in o.data.vertices])
            print("RAW",np.ptp(xyz,axis=0))
        if i in [0,2,4,5]:
            xyz=xyz[:,[1,2,0]]
            if i!=0:xyz[:,2]*=-1
        else:
            xyz=xyz[:,[0,2,1]]
            if i in [1,3]:xyz[:,2]*=-1
        if i==0:xyz[:,0]*=-1
        if i in [1,3]:xyz[:,0]*=-1
        col={'body':(74,126,159),'white':(213,237,237),'mouth':(87,37,47),'material':(8,17,24)}.get(mat.name,(255,255,255))
        if i:
            tex=next(v.image for v in mat.node_tree.nodes if v.type=='TEX_IMAGE' and v.image and v.image.colorspace_settings.name=='sRGB')
            if max(tex.size)>1024 or (i in [1,5,6,7] and max(tex.size)>512):
                size=512 if i in [1,5,6,7] else 1024
                tex.scale(size,size)
            slot=i+(1 if i==9 and 'leaf' in mat.name else 0)
            tex.filepath_raw=str(res/f'ReefSkin{slot}.png')
            tex.file_format='PNG'
            tex.save()
            if slot==10:col=(255,255,254)
        uv=mesh.uv_layers.active
        for tri in mesh.loop_triangles:
            for l in tri.loops:
                key=(*xyz[mesh.loops[l].vertex_index],*(uv.data[l].uv if uv else (0,0)),*col)
                ids.append(lookup.setdefault(key,len(lookup)))
    coords=np.array(list(lookup))
    if i==6:
        raw=path.read_bytes()
        length=struct.unpack_from('<I',raw,12)[0]
        doc=json.loads(raw[20:20+length])
        pr=doc['meshes'][0]['primitives'][0]
        def read(a,dtype,n):
            data=doc['accessors'][a]
            buf=doc['bufferViews'][data['bufferView']]
            offset=28+length+buf.get('byteOffset',0)+data.get('byteOffset',0)
            return np.ndarray((data['count'],n),dtype,raw,offset,(buf.get('byteStride',n*np.dtype(dtype).itemsize),np.dtype(dtype).itemsize)).copy()
        xyz=read(pr['attributes']['POSITION'],'<f4',3)
        uv=read(pr['attributes']['TEXCOORD_0'],'<f4',2)
        uv[:,1]=1-uv[:,1]
        ids=read(pr['indices'],'<u2',1).flatten()
        assert max(ids)<len(xyz)
        coords=np.column_stack((xyz,uv,np.full((len(xyz),3),255)))
    pos=coords[:,:3]
    span=np.ptp(pos,axis=0)
    pos-=(pos.max(0)+pos.min(0))*.5
    if i>=8:pos[:,1]+=span[1]*.5
    pos/=span[1 if i>=8 else 2]
    print('OUTPUT',i,len(pos),len(ids)//3,np.ptp(pos,axis=0),flush=True)
    assert len(pos)<65535 and np.isfinite(coords).all()
    with (res/f'ReefMesh{i}.bytes').open('wb') as out:
        out.write(struct.pack('<ii',len(pos),len(ids)))
        for p in coords:out.write(struct.pack('<5f3B',*p[:5],*map(int,p[5:])))
        out.write(np.array(ids,'<u2').tobytes())
