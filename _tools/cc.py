"""python cc.py   checks that our scripts compile, without Unity. Prints errors only."""
import subprocess,glob,os,re,sys,tempfile
R='C:/Users/addu3/Desktop/wizworld/WizWorld/'; D='C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data/DotNetSdk/'; CSC=glob.glob(D+'sdk/*/Roslyn/bincore/csc.dll')[0]; DOT=D+'dotnet.exe'
O=(tempfile.gettempdir()+'/wizcc/').replace('\\','/'); os.makedirs(O,exist_ok=True)
A=glob.glob(R+'Library/Bee/artifacts/*.dag/Academy.rsp')[0].replace('\\','/'); G=os.path.dirname(A)+'/'
def srcs(root,skip=()):
    o=[]
    for d,_,fs in os.walk(R+root):
        d=d.replace('\\','/')
        if any(('/'+s+'/') in d+'/' for s in skip): continue
        o+=[d+'/'+f for f in fs if f.endswith('.cs')]
    N=R+'../_tools/new/'; new={f for f in (os.listdir(N) if os.path.isdir(N) else []) if f.endswith('.cs')}; have={os.path.basename(x) for x in o}; ed='Editor' in root      # changed files that wait in _tools/new
    return [N+os.path.basename(x) if os.path.basename(x) in new else x for x in o]+[N+f for f in new if f not in have and (f.endswith('Build.cs') or f=='Chapter.cs')==ed]
def one(rsp,out,files,swap={}):
    L=[]
    for l in open(rsp,encoding='utf-8-sig').read().split('\n'):
        l=l.strip()
        if not l: continue
        q=l.strip('"')
        if q.endswith('.cs') and not l.startswith('-') and not l.startswith('/'): continue
        if re.match(r'[-/](out|refout|pdb)[:]',l): continue
        for a,b in swap.items():
            if l.startswith('-r:') and l.rstrip('"').endswith(a): l='-r:"'+b+'"'
        L.append(l)
    L+=['-out:"%s"'%(O+out)]+['"%s"'%f for f in files]; f=O+out+'.rsp'; open(f,'w',encoding='utf-8').write('\n'.join(L))
    p=subprocess.run([DOT,'exec',CSC,'/nostdlib','/noconfig','/shared-' if False else '/nologo','@'+f],cwd=R,capture_output=True,text=True,encoding='utf-8',errors='replace'); e=[x for x in (p.stdout+p.stderr).split('\n') if 'error' in x]; w=[x for x in (p.stdout+p.stderr).split('\n') if 'warning CS' in x and 'Academy' in x]
    print(out,'ok' if p.returncode==0 else 'FAILED','(%d warnings)'%len(w)); [print('  ',x.replace(R,'')) for x in dict.fromkeys(e[:40])]
    return p.returncode==0
ok=one(A,'Academy.dll',srcs('Assets/Academy/Scripts'))
if ok: ok=one(G+'Academy.Editor.rsp','Academy.Editor.dll',srcs('Assets/Academy/Editor',('Bridge',)),{'Academy.ref.dll':O+'Academy.dll','Academy.dll':O+'Academy.dll'})
sys.exit(0 if ok else 1)
