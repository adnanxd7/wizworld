"""Reads .amesh files back into numpy (for measuring)."""
import struct
import numpy as np
def read(path,full=False):
    b=open(path,'rb').read(); o=4; n,=struct.unpack_from('<i',b,o); o+=4; out={}
    def st():
        nonlocal o
        l,=struct.unpack_from('<i',b,o); o+=4; s=b[o:o+l].decode(); o+=l; return s
    for _ in range(n):
        nm=st(); nv,fl=struct.unpack_from('<ii',b,o); o+=8
        def arr(c,t=np.float32):
            nonlocal o
            a=np.frombuffer(b,t,nv*c,o).reshape(nv,c); o+=a.nbytes; return a
        V=arr(3); N=arr(3) if fl&1 else None; C=arr(4,np.uint8) if fl&2 else None; uv=arr(2) if fl&4 else None; r=arr(4) if fl&8 else None
        if fl&16: raise SystemExit('skinned')
        k,=struct.unpack_from('<i',b,o); o+=4; T={}
        for _ in range(k): m=st(); c,=struct.unpack_from('<i',b,o); o+=4; T[m]=np.frombuffer(b,np.int32,c,o).reshape(-1,3); o+=c*4
        out[nm]=(V,N,C,uv,T) if not full else (V,N,C,uv,T,r)
    return out
if __name__=='__main__':
    import sys
    P='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Models/'
    for f in sys.argv[1:]:
        for n,(V,N,C,uv,T) in read(P+f+'.amesh').items(): print(f,n,len(V),'verts',sum(len(t) for t in T.values()),'tris',V.min(0).round(2),V.max(0).round(2))
