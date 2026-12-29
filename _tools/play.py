"""python play.py out.jpg seconds count "plan" [--w 640 --h 360 --cols 4 --wait 0 --stay --scene path]  plays by itself and saves a contact sheet"""
import sys,os,time,subprocess
a=sys.argv[1:]
def opt(n,d):
    if n in a: i=a.index(n); v=a[i+1]; del a[i:i+2]; return v
    return d
w=opt('--w','640'); h=opt('--h','360'); cols=opt('--cols','4'); wait=opt('--wait','0.6'); scene=opt('--scene',None); limit=float(opt('--limit','150')); stay='--stay' in a
if stay: a.remove('--stay')
out,sec,cnt,plan=a[0],a[1],a[2],a[3]; H='C:/Users/addu3/Desktop/wizworld/_tools/'; f=H+'out/'+out
def u(*c,wait='60'): return subprocess.run([sys.executable,H+'u.py','--wait',wait,*c],capture_output=True,text=True,encoding='utf-8',errors='replace').stdout.strip()
if os.path.exists(f): os.remove(f)
p=u('ping')
if 'playing=False' in p:
    if scene: print(u('call|Academy.EditorTools.Shot.Open|'+scene))
    u('logs|1|clear'); u('play'); t0=time.time()
    while time.time()-t0<60:
        time.sleep(.5); p=u('ping')
        if 'playing=True' in p: break
    time.sleep(1)
print(u('call|Academy.EditorTools.PlayTest.Run|%s|%s|%s|%s|%s|%s|%s|%s'%(plan,f,sec,cnt,w,h,cols,wait))); t0=time.time()
while time.time()-t0<limit and not os.path.exists(f): time.sleep(.4)
time.sleep(.3); print('%.0fs'%(time.time()-t0), 'saved' if os.path.exists(f) else 'NO PICTURE'); print(u('call|Academy.EditorTools.PlayTest.State')); print('\n'.join(l for l in u('logs|40|clear').split('\n') if 'UAL00' not in l)[:3500])
if not stay: u('stop')
