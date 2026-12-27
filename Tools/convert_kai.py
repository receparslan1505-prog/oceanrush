"""Rebuild KaiBody.bytes from the original untextured Meshy FBX. Requires NumPy."""
import struct
import sys
import zlib
from pathlib import Path
import numpy as np

d=Path(sys.argv[1]).read_bytes()
# This reader deliberately accepts only the original binary, triangulated export.
import hashlib
if hashlib.sha256(d).hexdigest() != "2257a72a5c5727e8146f2017cbd1c7f15f7697f5ff41f7bcbc9fd6d7715cae96":
    raise ValueError("Expected Meshy_AI_Man_T_Pose_Model_20261227_generate.fbx")

def arr(name):
    i=d.index(name)+len(name)
    count,encoding,length=struct.unpack_from("<III",d,i+1)
    data=np.frombuffer(zlib.decompress(d[i+13:i+13+length]),dtype=chr(d[i]))
    assert encoding==1 and len(data)==count
    return data

v=arr(b"Vertices").reshape(-1,3)
f=arr(b"PolygonVertexIndex")
x,y,z=v.T
tri=np.where(f<0,~f,f).reshape(-1,3)
out=Path(sys.argv[2])
if out.name.lower()=="kaibody.bytes":
    raise ValueError("Legacy 0.6.1 format. Use kai_blender.py to build the skinned KaiBody.bytes.")
# partition fused feet and calves along symmetry plane, duplicate boundary points
side=(x[tri].mean(1)>-.002).astype(int)
labels=tri+len(v)*(side[:,None]*(z[tri]<-.11))
ids,inv=np.unique(labels,return_inverse=True)
p=v[ids%len(v)].copy()
p[:,0]+=.002
below=p[:,2]<-.11
s=np.where(ids>=len(v),1,-1)
p[below,0]=s[below]*np.maximum(.001,p[below,0]*s[below])
# spatial welding, preserve head and hand resolution
cell=np.where((p[:,2]>.68)|(abs(p[:,0])>.66),.004,.011)
keys=np.column_stack([np.round(p/cell[:,None]),cell,np.where(below,s,0)])
_,m=np.unique(keys,axis=0,return_inverse=True);m=m.flatten()
p=np.stack([np.bincount(m,q)/np.bincount(m) for q in p.T],axis=1)
faces=m[inv].reshape(-1,3)
faces=faces[(np.diff(np.sort(faces),axis=1)>0).all(1)]
# close cut boundaries on inside of each leg
edges=np.concatenate([faces[:,[i,(i+1)%3]] for i in range(3)])
_,idx,cnt=np.unique(np.sort(edges),axis=0,return_index=True,return_counts=True)
bd=edges[idx[cnt==1]]
for sign in [-1,1]:
 for lo,hi in [(-1,-.8),(-.8,-.4),(-.4,-.08)]:
  pts=p[bd].mean(1)
  es=bd[(pts[:,2]>=lo)&(pts[:,2]<hi)&(pts[:,0]*sign>0)&(abs(pts[:,0])<.025)]
  if len(es):
   center=p[es].mean((0,1));center[0]=sign*.001
   faces=np.vstack([faces,np.column_stack([es[:,::-1],np.full(len(es),len(p))])])
   p=np.vstack([p,center])
assert not np.any((p[faces,2].max(1)<-.15)&(p[faces,0].min(1)<0)&(p[faces,0].max(1)>0))
print(p.shape,faces.shape)
with out.open('wb') as fp:
 fp.write(struct.pack('<ii',len(p),faces.size))
 fp.write(np.stack([-p[:,1],p[:,2],p[:,0]],1).astype('<f4').tobytes())
 fp.write(faces.astype('<u2').tobytes())

