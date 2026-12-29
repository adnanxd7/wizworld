"""macsign.py APP : checks the signature inside a Mac app without a Mac: every page of every program, Info.plist, and the list of sealed files"""
import sys,os,struct,hashlib,plistlib
A=sys.argv[1].rstrip('/'); C=A+'/Contents'; bad=[]; n=0
def rel(p): return os.path.relpath(p,C).replace(os.sep,'/')
def arches(b):
    if b[:4]==b'\xca\xfe\xba\xbe': return [struct.unpack('>5I',b[8+20*i:28+20*i])[2:4] for i in range(struct.unpack('>I',b[4:8])[0])]
    return [(0,len(b))]
def check(p,main):
    global n; whole=open(p,'rb').read(); out=[]
    for off,size in arches(whole):
        b=whole[off:off+size]; cpu,ncmds=struct.unpack('<I',b[4:8])[0],struct.unpack('<I',b[16:20])[0]; q=32; sig=None
        for _ in range(ncmds):
            c,s=struct.unpack('<2I',b[q:q+8]); 
            if c==0x1d: sig=struct.unpack('<2I',b[q+8:q+16])
            q+=s
        name={0x0100000c:'arm64',0x01000007:'x64'}.get(cpu,hex(cpu))
        if not sig: bad.append(rel(p)+' '+name+' has no signature'); continue
        sb=b[sig[0]:sig[0]+sig[1]]; assert sb[:4]==b'\xfa\xde\x0c\xc0'; got=''
        for i in range(struct.unpack('>I',sb[8:12])[0]):
            t,o=struct.unpack('>2I',sb[12+8*i:20+8*i]); d=sb[o:]
            if d[:4]!=b'\xfa\xde\x0c\x02': continue
            ln,ver,fl,ho,io,ns,nc,lim=struct.unpack('>8I',d[4:36]); hs,ht,pl,pg=d[36:40]; H={1:hashlib.sha1,2:hashlib.sha256}.get(ht)
            if not H: continue
            page=1<<pg; wrong=sum(H(b[k*page:min((k+1)*page,lim)]).digest()[:hs]!=d[ho+k*hs:ho+(k+1)*hs] for k in range(nc)); n+=nc
            if wrong: bad.append(f'{rel(p)} {name}: {wrong} of {nc} pages differ')
            slot=lambda k: d[ho-k*hs:ho-(k-1)*hs] if ns>=k else None
            if main and not T:
                for k,f in((1,C+'/Info.plist'),(3,C+'/_CodeSignature/CodeResources')):
                    v=slot(k)
                    if v is None: bad.append(f'{name}: {rel(f)} is not sealed')
                    elif v!=H(open(f,'rb').read()).digest()[:hs]: bad.append(f'{name}: {rel(f)} differs from its seal')
            ident=d[io:d.index(b'\0',io)].decode(); got=f'{name} {ident} flags {fl:#x}'
        out.append(got)
    return out
T='--template' in sys.argv; info={} if T else plistlib.load(open(C+'/Info.plist','rb')); print({k:info.get(k) for k in('CFBundleIdentifier','CFBundleExecutable','CFBundleShortVersionString','LSMinimumSystemVersion')})
mach=[]
for d,_,fs in os.walk(C):
    for f in fs:
        p=os.path.join(d,f); h=open(p,'rb').read(8)
        if h[:4]==b'\xcf\xfa\xed\xfe' or (h[:4]==b'\xca\xfe\xba\xbe' and struct.unpack('>I',h[4:8])[0]<20): mach.append(p)
for p in mach: print(rel(p),check(p,rel(p).startswith('MacOS/')))
seal=C+'/_CodeSignature/CodeResources'
if os.path.exists(seal):
    f2=plistlib.load(open(seal,'rb')).get('files2',{}); miss=[k for k in f2 if not os.path.exists(C+'/'+k)]; diff=[]
    for k,v in f2.items():
        if k in miss or not isinstance(v,dict): continue
        if 'hash2' in v and hashlib.sha256(open(C+'/'+k,'rb').read()).digest()!=v['hash2']: diff.append(k)
    have={rel(os.path.join(d,f)) for d,_,fs in os.walk(C) for f in fs}; extra=[k for k in have if k not in f2 and k!='Info.plist' and k!='PkgInfo' and not k.startswith(('_CodeSignature/','MacOS/'))]
    print(len(f2),'sealed files, missing',len(miss),'changed',len(diff),'not sealed',len(extra),(miss+diff+extra)[:6]); bad+=miss+diff+extra
else: bad.append('no seal at all')
print(n,'pages checked;','SIGNATURE GOOD' if not bad else 'PROBLEMS: '+'; '.join(bad[:8]))
