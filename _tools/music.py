"""Plays the game's quiet music from the free VSCO instrument recordings: cave (sparse, D minor), garden (warm, F major), mend (the gateway coming together). python music.py cave|garden|mend"""
import numpy as np, glob, re, sys, wave, os
from scipy import signal
from scipy.io import wavfile
from scipy.ndimage import map_coordinates
H='C:/Users/addu3/Desktop/wizworld/'; V=H+'_downloads/vsco/'; O=H+'WizWorld/Assets/Academy/Art/Sound/'; sr=44100; rng=np.random.default_rng(5)
N={'C':0,'Cs':1,'D':2,'Ds':3,'E':4,'F':5,'Fs':6,'G':7,'Gs':8,'A':9,'As':10,'Bb':10,'B':11,'Eb':3}
def midi(n): m=re.match(r'([A-G][sb]?)(-?\d)$',n); return N[m[1]]+12*(int(m[2])+1)
def hz(m): return 440*2**((m-69)/12)
def load(p):
    w=wave.open(p); n=w.getnframes(); c=w.getnchannels(); s=w.getsampwidth(); b=np.frombuffer(w.readframes(n),np.uint8)
    if s==3: b=b.reshape(-1,3); x=(b[:,0].astype(np.int32)|(b[:,1].astype(np.int32)<<8)|(b[:,2].astype(np.int32)<<16)); x=np.where(x>=1<<23,x-(1<<24),x)/float(1<<23)
    else: x=np.frombuffer(b.tobytes(),np.int16)/32768.
    x=x.reshape(-1,c); x=x if c==2 else np.repeat(x,2,1); assert w.getframerate()==sr; return x
def f0(x,guess,ks):
    m=x.mean(1); a=int(.6*sr); seg=m[a:a+int(.5*sr)] if len(m)>a+int(.5*sr) else m[int(.1*sr):int(.6*sr)]; seg=seg-seg.mean(); F=np.fft.rfft(seg*np.hanning(len(seg)),1<<17); ac=np.fft.irfft(np.abs(F)**2); best=None
    for k in ks:
        g=guess*2.0**k
        if g<24 or g>4500: continue
        lo,hi=int(sr/(g*1.045)),int(np.ceil(sr/(g/1.045)))+1; i=lo+int(np.argmax(ac[lo:hi])); s=ac[i]/ac[0]
        E=np.abs(F); fi=lambda f:int(round(f/sr*(1<<17))); own=E[max(fi(g*.96),1):fi(g*1.04)+2].max()/E.max()      # the true octave has its own strong line
        if 0<i<len(ac)-1: d=(ac[i-1]-ac[i+1])/(2*(ac[i-1]-2*ac[i]+ac[i+1])+1e-12); per=i+np.clip(d,-1,1)
        else: per=i
        q=s*(.25+own)
        if best is None or q>best[0]*1.15: best=(q,sr/per,k)
    return best[1],best[2]
class Inst:
    def __init__(s,pat,rx,gain=1.0,oct=1):
        s.n=[]; 
        for p in sorted(glob.glob(V+pat)):
            m=re.search(rx,os.path.basename(p))
            if not m: continue
            x=load(p); on=np.argmax(np.abs(x).max(1)>np.abs(x).max()*.02); x=x[max(on-60,0):]; g=hz(midi(m[1])); f,k=f0(x,g,(oct,)); e=np.sqrt((x[int(.3*sr):int(3*sr)]**2).mean())+1e-5; s.n.append((f,x/e*.1*gain,m[1],k))
        s.n.sort(key=lambda a:a[0])
    def info(s): return ' '.join('%s%+d=%.0f'%(a[2],a[3],a[0]) for a in s.n)
    def note(s,m,d,att=.01,rel=.3,start=0.0):
        f=hz(m); b=min(s.n,key=lambda a:abs(np.log2(f/a[0]))); r=f/b[0]; x=b[1]; n=int(d*sr); out=np.zeros((n,2)); L=int((len(x)-1)/r)-int(start*sr); i=0; lap=int(1.6*sr)
        while i<n:      # long notes: the same recording again, faded over itself
            q=min(L,n-i+ (lap if i+L<n else 0)); q=min(q,n-i); pos=(np.arange(q)+start*sr)*r; y=np.stack([map_coordinates(x[:,c],[pos],order=2,mode='constant') for c in (0,1)],1)
            if i>0: u=min(lap,q); y[:u]*=np.sqrt(np.linspace(0,1,u))[:,None]
            if i+q<n: y[-lap:]*=np.sqrt(np.linspace(1,0,lap))[:,None]
            out[i:i+q]+=y
            if i+q>=n: break
            i+=q-lap
        e=np.minimum(np.arange(n)/max(att*sr,1),1); e=np.sin(e*np.pi/2)**2; z=np.minimum((n-np.arange(n))/max(rel*sr,1),1); return out*(e*np.sin(z*np.pi/2)**2)[:,None]
class Score:
    def __init__(s,L,tail=9): s.L=L; s.dry=np.zeros((int((L+tail)*sr),2)); s.wet=np.zeros_like(s.dry)
    def add(s,x,at,g=1.0,pan=0.0,send=.5):
        i=int(at*sr)
        if i<0: x=x[-i:]; i=0
        n=min(len(x),len(s.dry)-i); 
        if n<=0: return
        y=x[:n]*g*np.array([np.cos((pan+1)*np.pi/4),np.sin((pan+1)*np.pi/4)])*1.414; s.dry[i:i+n]+=y; s.wet[i:i+n]+=y*send
    def mix(s,t60=3.2,bright=4200,wet=1.0,loop=True,rms=.075,low=40):
        n=int(t60*1.15*sr); ir=rng.standard_normal((n,2))*np.exp(-6.9*np.arange(n)/sr/t60)[:,None]; so=signal.butter(1,bright/(sr/2),output='sos'); ir=signal.sosfilt(so,ir,axis=0); ir[:int(.02*sr)]*=np.linspace(0,1,int(.02*sr))[:,None]; ir/=np.sqrt((ir**2).sum(0))
        w=np.stack([signal.fftconvolve(s.wet[:,c],ir[:,c])[:len(s.wet)] for c in (0,1)],1); y=s.dry+w*wet; y=signal.sosfilt(signal.butter(2,low/(sr/2),'high',output='sos'),y,axis=0)
        if loop: L=int(s.L*sr); z=y[:L].copy(); t=y[L:]; z[:len(t)]+=t; y=z
        y*=rms/np.sqrt((y**2).mean()); pk=np.abs(y).max(); y=np.tanh(y/.8)*.8 if pk>.6 else y; return y
def out(name,y): wavfile.write(O+name+'.wav',sr,(np.clip(y,-1,1)*32767).astype(np.int16)); print(name,'%.1fs rms %.3f peak %.2f'%(len(y)/sr,np.sqrt((y**2).mean()),np.abs(y).max()))
what=sys.argv[1] if len(sys.argv)>1 else 'cave'
harp=Inst('Strings/Harp/*.wav',r'KSHarp_([A-G]s?\d)_',oct=0); cello=Inst('Strings/Cello Section/susvib/*v1*.wav',r'susvib_([A-G]s?\d)_v1'); viola=Inst('Strings/Viola Section/susvib/*v1*.wav',r'susvib_([A-G]s?\d)_v1'); vln=Inst('Strings/Violin Section/susVib/*v1*.wav',r'susVib_([A-G]s?\d)_v1'); bass=Inst('Strings/Solo Contrabass/SusVib/*.wav',r'SusVib_([A-G]s?\d)_v3'); fl=Inst('Woodwinds/Flute/susvib/*.wav',r'susvib_([A-G]s?\d)_v1'); glo=Inst('Percussion/Glock/*.wav',r'medium_([A-G]s?\d)'); horn=Inst('Brass/F Horn/sus/*v1*.wav',r'sus_([A-G]s?\d)_v1')
if what=='info':
    for n,i in (('harp',harp),('cello',cello),('viola',viola),('violin',vln),('bass',bass),('flute',fl),('glock',glo),('horn',horn)): print(n,i.info())
def pad(sc,ins,n,at,d,g,pan,send=.7,att=2.2,rel=2.6,start=.1): sc.add(ins.note(midi(n),d+rel*.8,att,rel,start),at-att*.35,g,pan,send)
if what=='cave':
    bar=8.0; ch=[('D2','A2','F3','E4'),('C2','A2','F3','D4'),('Bb1','F2','D3','A3'),('G1','D3','Bb3','F3'),('D2','A2','D3','F3'),('F2','C3','A3','E4'),('C2','G2','E3','D4'),('A1','E2','D3','A3'),('Bb1','F2','D3','F4'),('G1','D3','G3','Bb3'),('A1','E2','Cs3','E4'),('D2','A2','D3','A3')]; sc=Score(bar*len(ch),10)
    for i,c in enumerate(ch):
        t=i*bar; pad(sc,bass,c[0][:-1]+str(int(c[0][-1])),t,bar,.55,0,.4); pad(sc,cello,c[1],t+.2,bar,.62,-.35); pad(sc,viola,c[2],t+.5,bar,.42,.30); pad(sc,vln,c[3],t+1.1,bar-.8,.20+.10*(i%4==2),.12,.95,3.0,3.0)
    H_=[(0,2.0,'D4 F4 A4 E5'),(1,3.2,'D5 C5 A4'),(2,1.6,'F4 A4 D5'),(3,2.4,'Bb4 A4 G4 D4'),(4,3.0,'A4 D5 F5'),(5,1.8,'E5 C5 A4 F4'),(6,2.8,'G4 E5'),(7,2.0,'D5 Cs5 A4'),(8,1.6,'F4 Bb4 D5 F5'),(9,2.6,'D5 Bb4 G4'),(10,2.2,'E4 A4 Cs5 E5'),(11,2.4,'D5 A4 F4 D4')]
    for b,o,ns in H_:
        t=b*bar+o
        for k,n in enumerate(ns.split()): sc.add(harp.note(midi(n),7,.002,2.5),t+k*.92+rng.uniform(-.03,.03),.34*(1-.08*k)*rng.uniform(.85,1.05),.25-.12*k,.9)
    for t,n in ((5.6,'A5'),(14.2,'D6'),(23.1,'F5'),(31.0,'A5'),(38.7,'E6'),(47.5,'C6'),(54.3,'D6'),(62.4,'A5'),(71.9,'F6'),(79.6,'D6'),(87.4,'A5')): sc.add(glo.note(midi(n),6,.001,2),t,.10,rng.uniform(-.8,.8),1.4)
    for t,n,d in ((41.0,'A4',3.4),(44.2,'G4',1.9),(46.0,'E4',4.0),(66.2,'D5',3.2),(69.2,'C5',1.7),(70.8,'Bb4',4.0),(82.0,'A4',2.8),(84.6,'E4',3.8)): sc.add(fl.note(midi(n),d+.7,.35,.8),t,.20,-.15,1.2)
    out('music_cave',sc.mix(4.6,3600,1.05,True,.070))
if what=='garden':
    beat=60/72; bar=beat*4; ch=[('F2','C3','A3','F4'),('E2','C3','G3','E4'),('D2','A2','F3','C4'),('Bb1','F3','D4','A3'),('A2','C3','F3','C4'),('G2','D3','Bb3','F4'),('Bb1','D3','F3','Bb3'),('C2','G2','E3','G3'),('D2','A2','F3','D4'),('A1','E3','C4','A3'),('Bb1','D3','F3','D4'),('F2','C3','A3','C4'),('G2','Bb2','D3','Bb3'),('A2','C3','F3','A3'),('Bb1','D3','G3','Bb3'),('F2','C3','F3','A3')]; sc=Score(bar*len(ch),8)
    for i,c in enumerate(ch):
        t=i*bar; pad(sc,bass,c[0],t,bar,.34,0,.4,.5,1.0); pad(sc,cello,c[1],t,bar,.46,-.35,.7,.7,1.2); pad(sc,viola,c[2],t,bar,.36,.3,.7,.8,1.2); r=[midi(c[0])+12,midi(c[1])+12,midi(c[2])+12,midi(c[3])+12]; pat=[0,1,2,3,2,1,2,1]
        for k,q in enumerate(pat):
            m=r[q]; m=m+12 if m<53 else m; sc.add(harp.note(m,4.5,.002,1.6),t+k*beat/2+rng.uniform(-.012,.012),(.30 if k==0 else .21)*rng.uniform(.85,1.1),.35-.1*q,.7)
    mel=['A4 2 C5 2','G4 3 E4 1','F4 2 A4 2','D5 3 C5 1','C5 2 A4 2','Bb4 2 D5 2','D5 1 C5 1 Bb4 2','G4 4','A4 2 D5 2','C5 4','D5 2 F5 2','C5 4','Bb4 2 D5 2','C5 2 A4 2','G4 2 Bb4 2','A4 4']
    for i,l in enumerate(mel):
        w=l.split(); t=i*bar
        for n,d in zip(w[::2],w[1::2]):
            d=float(d)*beat; sc.add(vln.note(midi(n),d+.9,.35,1.0,.08),t-.08,.40,-.1,.85)
            if i>=8: sc.add(fl.note(midi(n)+12 if midi(n)<72 else midi(n),d+.5,.18,.6),t,.13,.3,1.0)
            t+=d
    for i,n in enumerate(('C6','A5','F6','D6','C6','F6','A5','C6')): sc.add(glo.note(midi(n),4,.001,1.5),(i*2+1)*bar+beat*1.5,.06,(-1)**i*.6,1.2)
    out('music_garden',sc.mix(2.8,5200,.9,True,.075))
if what=='mend':
    sc=Score(13.5,0); up=np.linspace(0,1,40)
    for k,n in enumerate('D3 A3 D4 E4 Fs4 A4 B4 D5 E5 Fs5 A5 B5 D6 E6 Fs6'.split()): sc.add(harp.note(midi(n),5,.002,2),.5+5.6*(k/14)**.8,.16+.018*k,-.5+k/14,.8)
    for ins,n,g,p in ((bass,'D1',.5,0),(cello,'D2',.5,-.4),(cello,'A2',.45,-.2),(viola,'Fs3',.42,.3),(viola,'A3',.36,.2),(vln,'D4',.34,-.1),(vln,'A4',.30,.1)): x=ins.note(midi(n),11.5,5.4,4.2,.05); sc.add(x,.4,g,p,.8)
    for ins,n,g,p in ((horn,'D3',.30,.4),(horn,'A3',.24,.3),(vln,'Fs5' if False else 'D5',.26,0)): sc.add(ins.note(midi(n),6.0,.9,3.2,.02),6.0,g,p,.9)
    for k,n in enumerate(('D6','A5','Fs6','D6')): sc.add(glo.note(midi(n),5,.001,2),6.6+.16*k,.14,-.4+.25*k,1.2)
    y=sc.mix(3.4,4800,.9,False,.085); n=len(y); y*=np.minimum((n-np.arange(n))/(2.0*sr),1)[:,None]; out('music_mend',y)
