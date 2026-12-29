"""python u.py "cmd" ["cmd2" ...]   talks to the open Unity editor through Temp/bridge. --wait N seconds. --compile waits for a script compile."""
import sys,os,time,glob
R='C:/Users/addu3/Desktop/wizworld/WizWorld/Temp/bridge'
a=sys.argv[1:]; wait=120; comp=False
if '--wait' in a: i=a.index('--wait'); wait=float(a[i+1]); del a[i:i+2]
if '--compile' in a: comp=True; a.remove('--compile')
def send(cmds,wait):
    i=str(int(time.time()*1000)); t=R+'/cmd.tmp'
    open(t,'w',encoding='utf-8').write('\n'.join([i]+cmds)); 
    for _ in range(200):
        try: os.replace(t,R+'/cmd.txt'); break
        except OSError: time.sleep(.05)
    o=R+'/out_%s.txt'%i; t0=time.time()
    while time.time()-t0<wait:
        if os.path.exists(o):
            time.sleep(.03); s=open(o,encoding='utf-8',errors='replace').read(); os.remove(o); return s
        time.sleep(.05)
    return 'TIMEOUT after %ss'%wait
if comp:
    al=R+'/alive.txt'; m0=os.path.getmtime(al) if os.path.exists(al) else 0
    cf=R+'/compile.txt'; c0=os.path.getmtime(cf) if os.path.exists(cf) else 0
    print(send(['refresh'],wait).strip())
    t0=time.time(); started=False
    while time.time()-t0<wait:
        time.sleep(.3)
        if os.path.exists(cf) and os.path.getmtime(cf)>c0: started=True
        if os.path.exists(al) and os.path.getmtime(al)>m0: print('reloaded in %.0fs'%(time.time()-t0)); break
        if started and os.path.getsize(cf)>0:
            time.sleep(1.5); print('COMPILE ERRORS\n'+open(cf,encoding='utf-8',errors='replace').read()[:6000]); sys.exit(1)
        if not started and time.time()-t0>12:
            print('no compile needed?'); break
if a: print(send(a,wait).rstrip())
