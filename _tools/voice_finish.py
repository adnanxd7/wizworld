"""voice_finish.py accent [ids] : level + mouth shapes for every newly recorded line -> voice_new/ready_<accent>/<id>.wav .txt .tsv"""
import sys,os,subprocess,numpy as np,scipy.io.wavfile as w,concurrent.futures as cf; from scipy.signal import butter,sosfiltfilt
import record_all as r
k=sys.argv[1]; ids=sys.argv[2:]; O='voice_new/ready_%s/'%k; os.makedirs(O,exist_ok=True); X='../_downloads/rhubarb/app/Rhubarb-Lip-Sync-1.14.0-Windows/rhubarb.exe'
def one(q):
    i,t=q; sr,a=w.read(r.O+i+'.wav'); a=sosfiltfilt(butter(2,70,'hp',fs=sr,output='sos'),a/32768); e=np.convolve(a*a,np.ones(480)/480,'same'); on=np.where(e>2e-5)[0]
    a=a[max(0,on[0]-1200):on[-1]+4000].copy(); g=a[np.convolve(a*a,np.ones(1200)/1200,'same')>1e-4]; a*=10**(-19/20)/np.sqrt((g*g).mean()); c=.85; a=np.where(abs(a)>.6,np.sign(a)*(.6+(c-.6)*np.tanh((abs(a)-.6)/(c-.6))),a); a[-600:]*=np.linspace(1,0,600)
    f=O+i; w.write(f+'.wav',sr,(a*32767).astype(np.int16)); open(f+'.txt','w').write(t); p=subprocess.run([X,'-q','-f','tsv','--extendedShapes','GHX','-d',f+'.txt','-o',f+'.tsv',f+'.wav'],capture_output=True,text=True); return i,len(a)/sr,p.returncode,p.stderr[:100],len(t.split())
if __name__=='__main__':
    Q=[q for q in r.L if (not ids or q[0] in ids) and (ids or not os.path.exists(O+q[0]+'.tsv'))]
    with cf.ThreadPoolExecutor(5) as ex: R=list(ex.map(one,Q))
    print(len(R),'done, failed',[x for x in R if x[2]]); print('odd speed',[(x[0],round(x[1],1),x[4]) for x in R if x[1]>1.6+x[4]*.62 or x[1]<x[4]*.2])
