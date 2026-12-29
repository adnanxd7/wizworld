"""maczip.py : packs Build/Mac/WizWorld.app so that a Mac may run it (Windows loses the 'executable' marks), with the opening steps, then checks the ZIP"""
import zipfile,os,struct
B='C:/Users/addu3/Desktop/wizworld/Build/'; R=B+'Mac/'; Z=B+'WizWorld_Mac.zip'; T=B+'WizWorld_Mac_new.zip'; marked=[]
def kind(p):
    h=open(p,'rb').read(8)
    if h[:4]==b'\xcf\xfa\xed\xfe': return {0x0100000c:'Apple chip',0x01000007:'Intel'}.get(struct.unpack('<I',h[4:8])[0],'?')
    if h[:4]==b'\xca\xfe\xba\xbe' and struct.unpack('>I',h[4:8])[0]<20: return 'both'
    return '#!' if h[:2]==b'#!' else ''
def add(z,p,name):
    k=kind(p) if os.path.isfile(p) else ''; run=bool(k) or '/Contents/MacOS/' in name; i=zipfile.ZipInfo.from_file(p,name); i.create_system=3; i.external_attr=((0o100755 if run else 0o100644)<<16); i.compress_type=zipfile.ZIP_DEFLATED
    if run: marked.append((name,k))
    with open(p,'rb') as f,z.open(i,'w') as o:
        while c:=f.read(1<<20): o.write(c)
with zipfile.ZipFile(T,'w',zipfile.ZIP_DEFLATED,compresslevel=1,strict_timestamps=False) as z:
    for d,ds,fs in os.walk(R+'WizWorld.app'):
        i=zipfile.ZipInfo(os.path.relpath(d,R).replace(os.sep,'/')+'/'); i.create_system=3; i.external_attr=(0o040755<<16)|0x10; z.writestr(i,b'')
        for f in fs: add(z,os.path.join(d,f),os.path.relpath(os.path.join(d,f),R).replace(os.sep,'/'))
    if os.path.exists(R+'How to open.txt'): add(z,R+'How to open.txt','How to open.txt')
with zipfile.ZipFile(T) as z: bad=z.testzip(); n=len(z.namelist())
for m in marked: print('runs:',*m)
print(n,'entries, damaged:',bad,round(os.path.getsize(T)/1e6),'MB')
if not bad and any(k in('Apple chip','both') and '/Contents/MacOS/' in a for a,k in marked): os.replace(T,Z); print('ready',Z)
else: print('NOT READY')
