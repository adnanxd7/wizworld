"""Writes .amesh files (read by AMeshImporter in Unity). Input coordinates: Unity (x right, y up, z forward) unless blender=True."""
import struct
import numpy as np
class Piece:
    def __init__(s,name,V,tris,N=None,C=None,uv=None,rest=None,skin=None):
        s.name=name; s.V=np.asarray(V,np.float32); s.tris=tris if isinstance(tris,dict) else {'Stone':tris}; s.N=N; s.C=C; s.uv=uv; s.rest=rest; s.skin=skin
def vnormals(V,F):
    V=np.asarray(V,np.float64); F=np.asarray(F); n=np.cross(V[F[:,1]]-V[F[:,0]],V[F[:,2]]-V[F[:,0]]); N=np.zeros_like(V)
    for k in range(3): 
        for c in range(3): N[:,c]+=np.bincount(F[:,k],n[:,c],len(V))
    return (N/np.maximum(np.linalg.norm(N,axis=1,keepdims=True),1e-12)).astype(np.float32)
def write(path,pieces,blender=False):
    with open(path,'wb') as f:
        f.write(b'AMS2'); f.write(struct.pack('<i',len(pieces)))
        def st(s): b=s.encode(); f.write(struct.pack('<i',len(b))); f.write(b)
        for p in pieces:
            V=np.asarray(p.V,np.float32); N=p.N
            if blender: V=V[:,[0,2,1]]; N=None if N is None else np.asarray(N)[:,[0,2,1]]
            fl=(1 if N is not None else 0)|(2 if p.C is not None else 0)|(4 if p.uv is not None else 0)|(8 if p.rest is not None else 0)|(16 if p.skin else 0)
            st(p.name); f.write(struct.pack('<ii',len(V),fl)); f.write(V.tobytes())
            if N is not None: f.write(np.asarray(N,np.float32).tobytes())
            if p.C is not None:
                c=np.asarray(p.C); c=np.clip(c*255+.5,0,255) if c.dtype.kind=='f' else c; f.write(c.astype(np.uint8).tobytes())
            if p.uv is not None: f.write(np.asarray(p.uv,np.float32).tobytes())
            if p.rest is not None:
                r=np.asarray(p.rest,np.float32); r=r if r.shape[1]==4 else np.c_[r,np.zeros(len(r),np.float32)]; f.write(r.astype(np.float32).tobytes())
            if p.skin:
                names,parents,rest,w,idx=p.skin; f.write(struct.pack('<i',len(names)))
                for n,q,m in zip(names,parents,rest): st(n); f.write(struct.pack('<i',q)); f.write(np.asarray(m,np.float32).tobytes())
                f.write(np.asarray(w,np.float32).tobytes()); f.write(np.asarray(idx,np.int32).tobytes())
            f.write(struct.pack('<i',len(p.tris)))
            for k,t in p.tris.items():
                t=np.asarray(t,np.int32).reshape(-1,3); t=t[:,[0,2,1]] if blender else t; st(k); f.write(struct.pack('<i',t.size)); f.write(t.astype(np.int32).tobytes())
