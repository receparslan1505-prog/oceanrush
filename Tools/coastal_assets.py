"""Build mobile textures and bind TRELLIS UVs to Kai. Run after kai_blender.py."""
from pathlib import Path
import json, struct, io, zipfile
import numpy as np
from PIL import Image
root=Path(__file__).resolve().parents[1]
res=root/'Assets/_OceanRush/Runtime/Resources'
kai=root/'Art/KaiSource'
kai.mkdir(exist_ok=True)
src=Path.home()/'Downloads'
cache=root/'Library/Coastal'
cache.mkdir(parents=True,exist_ok=True)
def texture(im,name,w=1024):
    im.convert('RGB').resize((w,round(im.height*w/im.width)),Image.Resampling.LANCZOS).save((kai if name=='KaiAlbedo' else res)/(name+'.jpg'),quality=92,subsampling=0)
for name in ['coastal_cliff_01','coastal_cliff_02','coast_sand_01','seaside_rock','coast_land_rocks_01']:
    with zipfile.ZipFile(src/(name+'_2k.blend.zip')) as z:
        texture(Image.open(io.BytesIO(z.read('textures/'+name+'_diff_2k.jpg'))),name,1024 if 'cliff' in name else 512)
        if 'cliff' in name:
            z.extract(name+'_2k.blend',cache)
with zipfile.ZipFile(src/'Foam001_1K-PNG.zip') as z:
    def channel(s):
        return Image.open(io.BytesIO(z.read('Foam001_1K-PNG_'+s+'.png'))).convert('L')
    mask=channel('Opacity')
    print('foam',np.percentile(mask,[0,10,50,90,100]))
    # Periodic directional wave spectrum, stored with the whitewater mask.
    rng=np.random.default_rng(72)
    x,y=np.meshgrid(np.fft.fftfreq(1024)*1024,np.fft.fftfreq(1024)*1024)
    k=np.hypot(x,y)
    noise=np.fft.fft2(rng.normal(size=x.shape))*np.exp(-((k-21)/37)**2)*(abs(y)+.28*abs(x))/(1+k)**2.4
    def slope(d):
        v=np.fft.ifft2(noise*1j*d).real
        return Image.fromarray(np.clip(128+38*v/v.std(),0,255).astype('uint8'))
    Image.merge('RGB',(slope(x),slope(y),mask)).save(res/'SeaDetail.png')
with (src/'trellis2-textured-1798378910255.glb').open('rb') as f:
    f.seek(12)
    n=struct.unpack('<I',f.read(4))[0]
    f.read(4)
    g=json.loads(f.read(n));f.read(8);data=f.read()
def view(i):
    v=g['bufferViews'][i];start=v.get('byteOffset',0)
    return data[start:start+v['byteLength']]
def arr(i,n=1):
    return np.frombuffer(view(g['accessors'][i]['bufferView']),'<f4' if i else '<u4').reshape(-1,n)
pos=arr(1,3)[:,[2,1,0]]
uv=arr(2,2).copy();uv[:,1]=1-uv[:,1]
idx=arr(0,3)
im=Image.open(io.BytesIO(view(g['images'][0]['bufferView'])))
print(im.size,im.mode)
texture(im,'KaiAlbedo',2048)
body=(res/'KaiBody.bytes').read_bytes()
nv,ni=struct.unpack_from('<ii',body)
orig=np.frombuffer(body,'3f4,u1,u1,f4',nv,8)['f0']
print(orig.min(0),orig.max(0),pos.min(0),pos.max(0))
lookup={tuple(p):i for i,p in enumerate(orig)}
keys,first,inverse=np.unique(np.c_[pos,uv],axis=0,return_index=True,return_inverse=True)
print('unique',len(first))
assert len(first)<110000
order=orig[:,0].argsort()
sorted_x=orig[order,0]
def match(p):
    if tuple(p) in lookup: return lookup[tuple(p)]
    lo,hi=sorted_x.searchsorted([p[0]-.00001,p[0]+.00001])
    candidates=order[lo:hi]
    return candidates[np.linalg.norm(orig[candidates]-p,axis=1).argmin()]
unique,rev=np.unique(pos[first],axis=0,return_inverse=True)
mapping=np.array([match(p) for p in unique])[rev.reshape(-1)]
print(len(set(mapping)),np.abs(orig[mapping]-pos[first]).max())
assert np.abs(orig[mapping]-pos[first]).max()<1e-5
assert ni==idx.size and len(set(mapping))==nv
with (kai/'KaiUV.bytes').open('wb') as file:
    file.write(struct.pack('<i',len(first)))
    for i,j in zip(first,mapping):
        file.write(struct.pack('<Hff',j,*uv[i]))
    file.write(inverse.reshape(-1)[idx].astype('<u4').tobytes())