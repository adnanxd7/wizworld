# cuts each take into its lines at the quietest moment near the heard times -> voice_new/lines/NAME_0.wav
import json,wave,os,numpy as np,opening_script as o
# cuts set by hand after listening back (seconds)
FIX={'town2':(5.6,9.0,13.3),'ride1':(2.6,),'ride2':(3.1,8.8,18.2,21.5,26.6),'light':(3.7,5.6,10.7),'pell':(3.7,),'glass':(2.2,8.5,10.0),'hidden':(3.7,8.1,13.8),'hall':(2.6,5.2)}
os.makedirs('voice_new/lines',exist_ok=True)
for n,(h,L) in o.T.items():
    w=wave.open('voice_new/%s.wav'%n); a=np.frombuffer(w.readframes(w.getnframes()),np.int16).astype(float); R=json.load(open('voice_new/%s.json'%n)); H=240; k=len(a)//H; r=np.sqrt((a[:k*H].reshape(k,H)**2).mean(1)); s=np.convolve(r,np.ones(15)/15,'same')
    st=[q['start'] for q in R]
    if n=='pell': i=[q['speaker'] for q in R].index('Professor'); st=[0,st[i]]
    cut=[0]
    for t,p in zip(st[1:],st[:-1]):
        i0,i1=int(max(t-.75,p+.3)*100),int(min(t+.55,len(a)/24000-.2)*100); g=s[i0:i1]; cut.append((i0+int(np.argmin(g)))*H)
    if n in FIX: cut=[0]+[int(t*24000) for t in FIX[n]]
    cut.append(len(a)); inf=[]
    for i,(b,e) in enumerate(zip(cut,cut[1:])):
        q=a[b:e]; j=np.nonzero(np.abs(q)>120)[0]; q=q[max(j[0]-1200,0):j[-1]+3600].copy(); f=min(480,len(q)//4); q[:f]*=np.linspace(0,1,f); q[-f:]*=np.linspace(1,0,f); v=wave.open('voice_new/lines/%s_%d.wav'%(n,i),'wb'); v.setnchannels(1); v.setsampwidth(2); v.setframerate(24000); v.writeframes(q.astype(np.int16).tobytes()); v.close(); inf.append('%.1f(%.0f/min)'%(len(q)/24000,len(L[i][1].split())/len(q)*24000*60))
    print(n,'quiet at cuts',[int(s[c//H]) for c in cut[1:-1]],inf)
