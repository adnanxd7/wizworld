# new lines -> _tools/voice_new/game/<id>.wav .txt .tsv (volume, mouth shapes); students' ids start with s_, Mr. Pell's with p_
import os,sys,subprocess,numpy as np,scipy.io.wavfile as w,concurrent.futures as cf; from scipy.signal import butter,sosfiltfilt
import opening_script as o
R='C:/Users/addu3/Desktop/wizworld/'; O=R+'_tools/voice_new/game/'; os.makedirs(O,exist_ok=True); X=R+'_downloads/rhubarb/app/Rhubarb-Lip-Sync-1.14.0-Windows/rhubarb.exe'; P={'Student':'s_','Pell':'p_','Professor':''}
def one(q):
    n,i,who,text=q; id=P[who]+'n_%s_%d'%(n,i); sr,a=w.read(R+'_tools/voice_new/lines/%s_%d.wav'%(n,i)); a=a/32768; a=sosfiltfilt(butter(2,70,'hp',fs=sr,output='sos'),a)
    g=a[np.convolve(a*a,np.ones(1200)/1200,'same')>1e-4]; a*=10**(-19/20)/np.sqrt((g*g).mean()); k=.85; a=np.where(abs(a)>.6,np.sign(a)*(.6+(k-.6)*np.tanh((abs(a)-.6)/(k-.6))),a); a[-600:]*=np.linspace(1,0,600)
    w.write(O+id+'.wav',sr,(a*32767).astype(np.int16)); text=text.replace('[quietly] ',''); open(O+id+'.txt','w').write(text)
    r=subprocess.run([X,'-q','-f','tsv','--extendedShapes','GHX','-d',O+id+'.txt','-o',O+id+'.tsv',O+id+'.wav'],capture_output=True,text=True); return id,round(len(a)/sr,2),r.returncode,r.stderr[:100]
if __name__=='__main__':
    Q=[(n,i,l[0],l[1]) for n,(h,L) in o.T.items() for i,l in enumerate(L)]
    with cf.ThreadPoolExecutor(4) as ex: R=list(ex.map(one,Q))
    print(len(R),'lines,',sum(1 for r in R if r[2]),'failed'); print(' '.join('%s=%.2f'%(r[0],r[1]) for r in R)); [print(r) for r in R if r[2]]
