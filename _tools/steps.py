"""python steps.py "x,y,z,yaw[,toggles]" ["..."] : what each drawing step costs on the graphics card while playing"""
import sys,time,subprocess
H='C:/Users/addu3/Desktop/wizworld/_tools/'
def u(*c,wait='50'): return subprocess.run([sys.executable,H+'u.py','--wait',wait,*c],capture_output=True,text=True,encoding='utf-8',errors='replace').stdout.strip()
if 'playing=False' in u('ping'):
    u('logs|1|clear'); u('play'); t=time.time()
    while time.time()-t<40 and 'playing=True' not in u('ping'): time.sleep(.4)
    time.sleep(.8)
for i,p in enumerate(sys.argv[1:]):
    r=u('call|Academy.EditorTools.PlayTest.Steps|'+p)
    if i==0: time.sleep(.3); u('call|Academy.Level.OpenGate')
    t=time.time()
    while time.time()-t<30:
        time.sleep(.8); r=u('call|Academy.EditorTools.PlayTest.StepReport')
        if 'done' in r: break
    print('=====',p); print(r)
print(u('stop'))
