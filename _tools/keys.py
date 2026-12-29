"""python keys.py seconds "script" : plays in real time with key and mouse events sent through Unity's own devices (muted)"""
import sys,time,subprocess
H='C:/Users/addu3/Desktop/wizworld/_tools/'
def u(*c,wait='30'): return subprocess.run([sys.executable,H+'u.py','--wait',wait,*c],capture_output=True,text=True,encoding='utf-8',errors='replace').stdout.strip()
sec=float(sys.argv[1])
if 'playing=False' in u('ping'):
    u('logs|1|clear'); u('play'); t=time.time()
    while time.time()-t<40 and 'playing=True' not in u('ping'): time.sleep(.3)
print(u('call|Academy.EditorTools.PlayTest.Keys|'+sys.argv[2])); t=time.time()
while time.time()-t<sec:
    time.sleep(.8)
    r=u('call|Academy.EditorTools.PlayTest.KeysReport')
    if 'done' in r: break
print(r); print(u('call|Academy.EditorTools.PlayTest.State')); print(u('logs|10')); print(u('stop'))
