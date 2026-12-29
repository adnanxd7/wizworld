"""python speed.py [w h] : real frame times while playing, at the main places of the level. Extra words before play: --set "call|..." """
import os,sys,time,subprocess
H='C:/Users/addu3/Desktop/wizworld/_tools/'; a=sys.argv[1:]; SPX=None
if '--at' in a: i=a.index('--at'); SPX=a[i+1]; del a[i:i+2]
W,Hh=a[0:2] if len(a)>=2 else ('1920','1080')
SP='-4.6,0.1,-14.2,22;0,0.1,4,70;-1.2,0.1,20.5,9;-0.9,0.1,33,0;-2.4,0.1,50,10;-0.8,0.6,67.4,0;-0.7,3.4,82.5,5;0.3,3.4,90,20;0,3.4,99,185'
if SPX: SP=SPX
def u(*c,wait='50'): return subprocess.run([sys.executable,H+'u.py','--wait',wait,*c],capture_output=True,text=True,encoding='utf-8',errors='replace').stdout.strip()
if 'playing=False' in u('ping'):
    u('logs|1|clear'); u('play'); t=time.time()
    while time.time()-t<40 and 'playing=True' not in u('ping'): time.sleep(.4)
    time.sleep(.8)
print(u('call|Academy.EditorTools.PlayTest.Speed|%s|%s|%s|%s'%(SP.replace(';',',stp=1+scale=%s;'%os.environ.get('SC','.82'),1),W,Hh,'1.5')))
time.sleep(.5); print(u('call|Academy.Level.OpenGate'))
t=time.time()
while time.time()-t<45:
    time.sleep(1.2); r=u('call|Academy.EditorTools.PlayTest.SpeedReport')
    if 'done' in r: break
print(r); print(u('stop'))
