"""mix.py OUT.wav : the film's sound from our own files"""
import sys,wave,numpy as np
R=48000; A='WizWorld/Assets/Academy/Art/'; LEN={1:92,2:50,3:58,4:36,5:52,6:50,7:46,8:22,9:108}; S={}; t=0
for k,v in LEN.items(): S[k]=t; t+=v/24
T=t; out=np.zeros((int((T+.1)*R),2)); bed=np.zeros_like(out); vox=np.zeros_like(out)
def load(n):
    w=wave.open(A+n+'.wav'); x=np.frombuffer(w.readframes(w.getnframes()),'<i2').astype(float).reshape(-1,w.getnchannels())/32768; r=w.getframerate(); m=int(len(x)*R/r); i=np.arange(m)*r/R; return np.stack([np.interp(i,np.arange(len(x)),x[:,min(c,x.shape[1]-1)]) for c in(0,1)],1)
def lead(x): p=np.abs(x).max(1); k=np.argmax(p>.12*p.max()); return max(0,k-int(.01*R))
def put(b,n,at,peak=.5,cut=None,fi=.005,fo=.08,pan=0,trim=True,rate=1,off=0):
    x=load(n)
    if rate!=1: i=np.arange(int(len(x)/rate))*rate; x=np.stack([np.interp(i,np.arange(len(x)),x[:,c]) for c in(0,1)],1)
    if trim: x=x[lead(x):]
    x=x[int(off*R):]
    if cut: x=x[:int(cut*R)]
    k=int(at*R); x=x[:len(b)-k].copy(); x*=peak/np.abs(x).max(); n1,n2=min(len(x),int(fi*R)),min(len(x),int(fo*R)); x[:n1]*=np.linspace(0,1,n1)[:,None]; x[-n2:]*=np.linspace(1,0,n2)[:,None]; x[:,0]*=min(1,1-pan); x[:,1]*=min(1,1+pan); b[k:k+len(x)]+=x
crash=S[8]
put(bed,'Sound/loop_flight',0,.20,cut=S[7]+.3,fi=.3,fo=.4,trim=False); put(bed,'Sound/loop_coach',0,.13,cut=S[7],fi=.3,trim=False)
put(bed,'Sound/music_flight',0,.26,cut=S[2]+1.0,fi=.4,fo=.5,trim=False)
put(bed,'Sound/loop_garden_1',S[9]+.3,.10,fi=1.5,fo=.8,trim=False)
put(out,'Sound/dragon_roar_1',S[2]+.85,.85,cut=S[3]+.6-S[2]-.85,fo=.7,pan=.15)
for i in range(9): put(out,f'Sound/dragon_wing_{i%3+1}',S[2]+.5+i*.57*2,.22,cut=.9,fo=.4) if S[2]+.5+i*1.14<S[6] else 0
put(out,'Sound/dragon_fire_1',S[3]+.52,.75,cut=1.9,fo=.7,pan=-.25)
put(out,'Sound/wand_swish_1',S[4]+.36,.40); put(out,'Sound/shield_up',S[4]+.66,.50,cut=2.0,fo=.8)
put(out,'Sound/shield_hit_1',S[5]+.55,.70,cut=1.6,fo=.8); put(out,'Sound/shield_crack_1',S[5]+.62,.5,cut=1.0); put(out,'Sound/shield_break',S[5]+1.02,.75,cut=2.6,fo=1); put(out,'Sound/coach_break',S[5]+1.05,.75,cut=2.5,fo=1); put(out,'Sound/dragon_roar_2',S[5]+.05,.50,cut=1.9,fo=.6)
# falling: wind and a whistle that sinks
n=int((crash-S[6])*R); q=np.linspace(0,1,n); rng=np.random.default_rng(1); w=np.cumsum(rng.normal(0,1,(n,2)),0); w-=np.stack([np.convolve(w[:,c],np.ones(400)/400,'same') for c in(0,1)],1); w/=np.abs(w).max(); bed[int(S[6]*R):int(S[6]*R)+n]+=w*(.05+.30*q[:,None]**2)*np.minimum(1,(1-q)*60)[:,None]
n=int((crash-S[7])*R); q=np.linspace(0,1,n); f=1500*(1-.68*q**1.2)*(1+.012*np.sin(q*70)); x=np.sin(np.cumsum(f)*2*np.pi/R)*.085*np.minimum(1,q*8)*np.minimum(1,(1-q)*40); out[int(S[7]*R):int(S[7]*R)+n]+=x[:,None]
put(out,'Sound/dragon_far',S[7]+.2,.25,cut=1.6,fo=.6)
put(out,'Sound/crash',crash,.98,cut=5.0,fo=2.5); put(out,'Sound/wreck_settle',crash+1.0,.30,cut=5,fo=1.5)
put(out,'Sound/stone_fall_1',S[9]+.72,.25); put(out,'Sound/coach_break',S[9]+1.75,.18,cut=.8,fo=.4,rate=.8)
for i in range(4): put(out,f'Sound/stone_fall_{i+2}',S[9]+2.2+i*.11*(1-.12*i),.20*(1-.2*i),pan=.4)
V=[('s_see',S[1]+.75,.62),('s_fire',S[3]+.10,.95),('headdown',S[4]+.12,.75),('holdon',S[5]+1.15,1.0),('s_scream',S[6]+.05,.95),('s_okay',S[9]+1.85,.65)]
for v,a,p in V: put(vox,'Voice/'+v,a,p,trim=False,fo=.02)
e=np.abs(vox).max(1); k=int(.08*R); e=np.convolve(e,np.ones(k)/k,'same'); g=1-.74*np.clip(e/.09,0,1); k=int(.12*R); g=np.convolve(g,np.ones(k)/k,'same'); m=(bed+out)*g[:,None]+vox
m[:int(.05*R)]*=np.linspace(0,1,int(.05*R))[:,None]; n=int(.35*R); m[-n:]*=np.linspace(1,0,n)[:,None]; m=np.tanh(m*1.15)/np.tanh(1.15); m*=.94/np.abs(m).max()
w=wave.open(sys.argv[1],'wb'); w.setnchannels(2); w.setsampwidth(2); w.setframerate(R); w.writeframes((m*32767).astype('<i2').tobytes()); w.close()
print('length',round(T,2),{k:round(v,2) for k,v in S.items()}); 
for a in np.arange(0,T,1.0): z=m[int(a*R):int((a+1)*R)]; print(f'{a:4.0f}s {20*np.log10(np.sqrt((z**2).mean())+1e-9):6.1f} dB',end='  ')
print(); [print(v,'voice over rest dB',round(20*np.log10(np.sqrt((vox[int(a*R):int((a+1)*R)]**2).mean())/np.sqrt((((bed+out)*g[:,None])[int(a*R):int((a+1)*R)]**2).mean())),1)) for v,a,p in V]
