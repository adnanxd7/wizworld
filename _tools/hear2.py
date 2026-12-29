"""python hear2.py seconds "plan" name : plays in real time, muted; reports loudness second by second, how even the pictures came, and what the pilot did"""
import sys,time,subprocess
H='C:/Users/addu3/Desktop/wizworld/_tools/'
def u(*c,wait='40'): return subprocess.run([sys.executable,H+'u.py','--wait',wait,*c],capture_output=True,text=True,encoding='utf-8',errors='replace').stdout.strip()
sec=float(sys.argv[1]); plan=sys.argv[2]; name=sys.argv[3]; o=open(H+'out/'+name+'.txt','w',encoding='utf8')
if 'playing=False' in u('ping'):
    u('logs|1|clear'); u('play'); t=time.time()
    while time.time()-t<40 and 'playing=True' not in u('ping'): time.sleep(.3)
print(u('call|Academy.EditorTools.PlayTest.Live|'+plan),u('call|Academy.EditorTools.PlayTest.Hear|%g'%sec),file=o,flush=True); time.sleep(sec+.6)
for c in ('call|Academy.EditorTools.PlayTest.Heard|'+H+'out/'+name+'.wav','call|Academy.EditorTools.PlayTest.PilotReport','logs|12','stop'): print(u(c),file=o,flush=True)
