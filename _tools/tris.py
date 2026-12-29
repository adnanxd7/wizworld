"""python tris.py [name ...]   triangle and vertex counts of .amesh files"""
import struct,sys,glob,os
R='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Models/'
def read(p):
    f=open(p,'rb'); assert f.read(4)==b'AMS2'; i=lambda: struct.unpack('<i',f.read(4))[0]; s=lambda: f.read(i()).decode()
    o=[]
    for _ in range(i()):
        n=s(); nv=i(); fl=i(); f.seek(nv*12,1)
        if fl&1: f.seek(nv*12,1)
        if fl&2: f.seek(nv*4,1)
        if fl&4: f.seek(nv*8,1)
        if fl&8: f.seek(nv*16,1)
        if fl&16:
            nb=i()
            for _ in range(nb): s(); f.seek(4+64,1)
            f.seek(nv*32,1)
        t=0; sl=[]
        for _ in range(i()): k=s(); c=i(); f.seek(c*4,1); t+=c//3; sl.append(k)
        o.append((n,nv,t,sl))
    return o
full='-v' in sys.argv; names=[a for a in sys.argv[1:] if a!='-v'] or [os.path.basename(p)[:-6] for p in sorted(glob.glob(R+'*.amesh'))]
for n in names:
    q=read(R+n+'.amesh'); hi=sum(t for a,_,t,_ in q if '@' not in a); lo=sum(t for a,_,t,_ in q if '@' in a)
    print('%-28s %3d pieces  near %9d  far %8d  %5.1f MB'%(n,len(q),hi,lo,os.path.getsize(R+n+'.amesh')/1e6), sorted({k for a in q for k in a[3]}) if full else '')
    if full: [print('     %-34s %8d tris'%(a,t)) for a,_,t,_ in q]
