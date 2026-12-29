"""python check.py : checks that new/*.cs compiles with the game. Only reads the game, writes to out/. Unity is not needed."""
import glob, os, re, subprocess
H = os.path.dirname(os.path.abspath("../../check.py")).replace('\\', '/'); R = H + '/../WizWorld/'
D = 'C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data/DotNetSdk/'; csc = glob.glob(D + 'sdk/*/Roslyn/bincore/csc.dll')[0]
rsp = glob.glob(R + 'Library/Bee/artifacts/*.dag/Academy.rsp')[0]
new = glob.glob(H + '/new/*.cs'); names = {os.path.basename(f) for f in new}; extra = [H + '/for_reading/SpellList.cs'] if 'SpellList.cs' not in names else []
files = [f for f in glob.glob(R + 'Assets/Academy/Scripts/**/*.cs', recursive=True) if os.path.basename(f) not in names | {'SpellList.cs'}] + new + extra
keep = []
for l in open(rsp, encoding='utf-8-sig').read().split('\n'):
    l = l.strip()
    if not l or (l.strip('"').endswith('.cs') and l[0] not in '-/') or re.match(r'[-/](out|refout|pdb):', l): continue
    keep.append(l)
os.makedirs(H + '/new/.spell-check/out', exist_ok=True); r = H + '/new/.spell-check/out/check.rsp'
open(r, 'w', encoding='utf-8').write('\n'.join(keep + ['-out:"%s/new/.spell-check/out/check.dll"' % H] + ['"%s"' % f.replace('\\', '/') for f in files]))
p = subprocess.run([D + 'dotnet.exe', 'exec', csc, '/nostdlib', '/noconfig', '/nologo', '@' + r], cwd=R, capture_output=True, text=True, encoding='utf-8', errors='replace')
bad = [x for x in (p.stdout + p.stderr).split('\n') if 'error' in x]; print('OK, it compiles' if p.returncode == 0 else 'FAILED'); print('\n'.join(dict.fromkeys(bad[:30])))

