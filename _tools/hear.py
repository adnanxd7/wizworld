"""python hear.py seconds "plan" : plays in real time, muted, and reports how loud everything is"""
import sys,time,subprocess
H='C:/Users/addu3/Desktop/wizworld/_tools/'
def u(*c,wait='30'): return subprocess.run([sys.executable,H+'u.py','--wait',wait,*c],capture_output=True,text=True,encoding='utf-8',errors='replace').stdout.strip()
sec=float(sys.argv[1]); plan=sys.argv[2]
if 'playing=False' in u('ping'):
    u('logs|1|clear'); u('play'); t=time.time()
    while time.time()-t<40 and 'playing=True' not in u('ping'): time.sleep(.3)
    time.sleep(.5)
print(u('call|Academy.EditorTools.PlayTest.Live|'+plan)); print(u('call|Academy.EditorTools.PlayTest.Hear|%g'%sec)); time.sleep(sec+.6)
print(u('call|Academy.EditorTools.PlayTest.Heard|'+H+'out/mix.wav')); print(u('logs|12')); print(u('stop'))
