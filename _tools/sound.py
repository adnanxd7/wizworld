"""Makes the game's own sounds (bells, drips, grass steps, rumble ...) and copies the free recordings that Unity then trims and levels."""
import numpy as np, os, shutil
from scipy import signal
from scipy.io import wavfile
H='C:/Users/addu3/Desktop/wizworld/'; O=H+'WizWorld/Assets/Academy/Art/Sound/'; R=H+'WizWorld/Assets/Academy/Art/SoundRaw/'; S=H+'_downloads/sfx/'; sr=44100; rng=np.random.default_rng(7)
def T(d): return np.arange(int(d*sr))/sr
def bp(x,lo,hi,o=2): return signal.sosfilt(signal.butter(o,[lo/(sr/2),min(hi,sr*.49)/(sr/2)],'band',output='sos'),x,axis=0)
def lp(x,f,o=2): return signal.sosfilt(signal.butter(o,f/(sr/2),output='sos'),x,axis=0)
def hp(x,f,o=2): return signal.sosfilt(signal.butter(o,f/(sr/2),'high',output='sos'),x,axis=0)
def noise(d,st=False): return rng.standard_normal((int(d*sr),2) if st else int(d*sr))
def room(x,t60,mix=.3,bright=5000,stereo=False,pre=.012):
    n=int(t60*1.1*sr); ir=noise(t60*1.1+.001,True)[:n]*np.exp(-6.9*np.arange(n)/sr/t60)[:,None]; ir=lp(ir,bright); ir=np.concatenate([np.zeros((int(pre*sr),2)),ir]); ir/=np.sqrt((ir**2).sum(0,keepdims=True))
    x2=x if x.ndim==2 else np.stack([x,x],1); w=np.stack([signal.fftconvolve(x2[:,c],ir[:,c]) for c in (0,1)],1); d=np.zeros_like(w); d[:len(x2)]=x2; y=d*(1-mix)+w*mix*2.2; return y if stereo else y.mean(1)
def save(name,x,peak=.80,fade=.01):
    x=np.asarray(x,float); n=int(fade*sr)
    if n: e=np.linspace(1,0,n); x[-n:]*=(e if x.ndim==1 else e[:,None])
    x=x/np.abs(x).max()*peak; wavfile.write(O+name+'.wav',sr,(x*32767).astype(np.int16)); print('%-18s %.2fs rms %.3f'%(name,len(x)/sr,np.sqrt((x**2).mean())))
def bell(f,d,t60,bright=1.0):
    t=T(d); y=0
    for k,a,q in ((1,1,1),(2.0,.42*bright,.62),(2.76,.30*bright,.45),(4.07,.16*bright,.30),(5.4,.10*bright,.22),(6.8,.05*bright,.16)): y=y+a*np.sin(2*np.pi*f*k*t+rng.uniform(0,6))*np.exp(-6.9*t/(t60*q))
    return y*np.minimum(t/.003,1)
def put(buf,x,at,g=1.0):
    i=int(at*sr); n=min(len(x),len(buf)-i)
    if n>0: buf[i:i+n]+=x[:n]*g
def whoosh(d,f0,f1,q=1.2,shape=(.35,2.2)):
    x=noise(d); n=len(x); f,t,Z=signal.stft(x,sr,nperseg=1024,noverlap=768); c=f0*(f1/f0)**np.linspace(0,1,Z.shape[1]); Z*=np.exp(-((np.log2(np.maximum(f,20))[:,None]-np.log2(c)[None])**2)*q*2); _,y=signal.istft(Z,sr,nperseg=1024,noverlap=768); y=np.resize(y,n); u=np.linspace(0,1,n); return y/np.abs(y).max()*(np.clip(u/shape[0],0,1)**1.5)*(1-u)**shape[1]
# ---- drops of water falling into a still pool
for i in range(6):
    b=np.zeros(int(1.5*sr))
    for k in range(rng.integers(1,3)):
        t=T(.16); f=rng.uniform(620,1500); y=np.sin(2*np.pi*np.cumsum(f*(1+1.1*(t/.16)**1.4))/sr)*np.exp(-t/rng.uniform(.012,.028))*np.minimum(t/.0012,1); put(b,y,.02+k*rng.uniform(.07,.16),1-.45*k)
    put(b,hp(noise(.02),2500)*np.linspace(1,0,int(.02*sr))**3,.018,.05); save('drip_%d'%(i+1),room(b,1.2,.35,4200),.7)
# ---- feet in grass: many tiny dry rustles
for i in range(8):
    b=np.zeros(int(.42*sr))
    for k in range(46):
        d=rng.uniform(.004,.018); g=bp(noise(d+.01),rng.uniform(1300,3000),rng.uniform(4500,9500))[:int(d*sr)]*np.hanning(int(d*sr)); at=abs(rng.normal(0,.055))+(.10 if rng.random()<.35 else 0)+.01; put(b,g,at,rng.uniform(.2,1)*np.exp(-at/.12))
    t=T(.12); put(b,lp(noise(.12),190)*np.exp(-t/.03),.006,2.0); save('step_grass_%d'%(i+1),b,.6)
# ---- spells: made of the same bells, so that they belong together
D=293.66
b=np.zeros(int(3.2*sr))
for k,(n,a) in enumerate(((0,.0),(7,.09),(12,.18),(16,.27),(19,.37),(24,.48))): put(b,bell(D*2**(n/12)*2,2.4,1.9,.7),a,.55+.05*k)
put(b,whoosh(1.3,300,3400,1.0,(.55,1.6)),0,.55); t=T(.7); put(b,np.sin(2*np.pi*np.cumsum(70+50*np.exp(-t/.08))/sr)*np.exp(-t/.16),.0,.5); save('restora_cast',room(b,1.8,.28),.8,.4)
b=np.zeros(int(2.4*sr))
for k,(n,a) in enumerate(((12,.0),(19,.05),(24,.11))): put(b,bell(D*2**(n/12)*2,1.8,1.2,1.2),a,.6)
put(b,whoosh(.8,900,5200,1.1,(.18,2.0)),0,.8); save('aperis_cast',room(b,1.3,.22),.8,.3)
for i in range(3): save('bolt_fly_%d'%(i+1),whoosh(.7,700+200*i,2600+400*i,1.0,(.12,1.7))+.18*whoosh(.7,3000,6000,1.4,(.10,2.6)),.6)
for i in range(3):
    b=np.zeros(int(1.8*sr)); t=T(.5); put(b,np.sin(2*np.pi*np.cumsum(52+110*np.exp(-t/.035))/sr)*np.exp(-t/.11),0,1.0); put(b,bp(noise(.25),500,5000)*np.exp(-T(.25)/.045),0,.35)
    for k in range(7): put(b,bell(D*2*2**(rng.choice([12,14,19,21,24,26,31])/12),1.0,.55,.8),rng.uniform(.01,.32),.13)
    save('spell_hit_%d'%(i+1),room(b,1.1,.22),.85,.2)
b=np.zeros(int(1.0*sr)); put(b,whoosh(.6,2600,380,1.3,(.06,1.8)),0,1); t=T(.35); put(b,np.sin(2*np.pi*np.cumsum(420*np.exp(-t/.22))/sr)*np.exp(-t/.07),.02,.35); save('fizzle',b,.55)
# ---- stones moving: deep grinding under everything
d=7.6; n=noise(d); t=T(d); env=np.clip(t/1.0,0,1)*np.clip((d-t)/1.4,0,1); rough=.55+.45*lp(np.abs(noise(d)),7)*4; rough=np.clip(rough/rough.max(),0,1)
g=lp(n,150,3)*3.2+bp(noise(d),160,900)*.30*rough**3+bp(noise(d),900,2600)*.05*rough**4; save('mend_rumble',g/np.abs(g).max()*env*rough,.85,.3)
# ---- light inside the crystals, a seamless loop: every wave fits a whole number of times
d=10.0; t=T(d); y=np.zeros((len(t),2))
for f,a in ((146.8,.9),(220.0,.7),(293.7,.55),(440.0,.32),(587.3,.20),(880.0,.10),(1174.7,.06)):
    for c in (0,1):
        for s in (-1,0,1): k=round((f+s*rng.uniform(.25,.8))*d); m=rng.integers(1,4); y[:,c]+=a*np.sin(2*np.pi*k/d*t+rng.uniform(0,6))*(.65+.35*np.sin(2*np.pi*m/d*t+rng.uniform(0,6)))
save('crystal_hum',y,.5,0)
# ---- lantern
b=np.zeros(int(.7*sr)); put(b,lp(noise(.5),700)*np.clip(T(.5)/.05,0,1)*np.exp(-T(.5)/.13),.05,3); put(b,bp(noise(.5),1500,4200)*np.clip(T(.5)/.03,0,1)*np.exp(-T(.5)/.07),.05,.35); put(b,bell(2350,.25,.12,1.5),.0,.35); save('lantern_on',b,.6)
b=np.zeros(int(.5*sr)); put(b,lp(noise(.3),900)*np.exp(-T(.3)/.05),.05,2); put(b,bell(1900,.2,.10,1.5),.0,.4); save('lantern_off',b,.5)
b=np.zeros(int(1.6*sr)); put(b,bell(D*4,1.4,.8,.5),0,.5); put(b,bell(D*6,1.4,.7,.5),.07,.4); save('ui_spell',room(b,.9,.2),.4,.2)
# ---- free recordings (all CC0), handed to Unity to trim, level and mix down
P={'step_stone':['x_Fantozzi-footsteps/**/Fantozzi-Stone%s.ogg'%k for k in ('L1','L2','L3','R1','R2','R3')],'step_gravel':['x_Fantozzi-footsteps/**/Fantozzi-Sand%s.ogg'%k for k in ('L1','L2','L3','R1','R2','R3')],
'cloth_step':['x_RPGsounds_Kenney/**/cloth%d.ogg'%k for k in (1,2,3,4)],'cloth_roll':['x_rpg_sound_pack/**/cloth-heavy.wav','x_rpg_sound_pack/**/cloth.wav'],'land':['x_RPGsounds_Kenney/**/dropLeather.ogg','x_RPGsounds_Kenney/**/bookPlace1.ogg'],
'wand_swish':['x_rpg_sound_pack/**/swing.wav','x_rpg_sound_pack/**/swing2.wav','x_rpg_sound_pack/**/swing3.wav'],'pickup':['x_RPGsounds_Kenney/**/metalPot1.ogg','x_RPGsounds_Kenney/**/metalPot3.ogg'],
'stone_set':['x_80-CC0-RPG-SFX_0/**/item_stone_0%d.ogg'%k for k in (1,2,3,4)]+['x_80-CC0-RPG-SFX_0/**/stones_0%d.ogg'%k for k in (1,2,3,4)]+['x_sfx_breaking_and_falling/**/bfh1_rock_hit_01.ogg'],'stone_fall':['x_sfx_breaking_and_falling/**/bfh1_rock_falling_0%d.ogg'%k for k in (1,3,5,7,9)],
'step_water':['x_water-splash-slime-sfx/**/splash_0%d.ogg'%k for k in (1,3,5,7,9)],'loop_lake':['x_water-splash-slime-sfx/**/loop_water_01.ogg','x_water-splash-slime-sfx/**/loop_water_02.ogg','x_water-splash-slime-sfx/**/loop_water_03.ogg','x_sfx_loops/**/water_flowing.ogg'],
'loop_cave':['dark_cavern_ambient_001.ogg','dark_cavern_ambient_002.ogg'],'loop_passage':['dungeon_ambient_1_0.ogg'],'loop_garden':['Forest_Ambience.mp3'],'loop_wind':['wind woosh loop.ogg','wind1.wav','wind3.wav']}
import glob
for k,fs in P.items():
    for i,f in enumerate(fs):
        g=[x for x in glob.glob(S+f,recursive=True) if '._' not in x]
        if not g: print('MISSING',f); continue
        shutil.copyfile(g[0],R+'%s_%d%s'%(k,i+1,os.path.splitext(g[0])[1]))
print(len(os.listdir(R)),'recordings copied')
