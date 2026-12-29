"""Music for the opening flight, written to its clock: a wide theme, a sudden silence, the dragon, the chase, the fall, and the theme's first call again under the title."""
import sys
OUT_=sys.argv[1].rstrip('/')+'/' if len(sys.argv)>1 else ''
sys.argv=['music.py','none']; src=open('C:/Users/addu3/Desktop/wizworld/_tools/music.py',encoding='utf8').read(); exec(src[:src.index("what=sys.argv[1]")]); rng=np.random.default_rng(77)
cello=Inst('Strings/Cello Section/susvib/*v1*.wav',r'susvib_([A-G]s?\d)_v1'); viola=Inst('Strings/Viola Section/susvib/*v1*.wav',r'susvib_([A-G]s?\d)_v1'); vln=Inst('Strings/Violin Section/susVib/*v1*.wav',r'susVib_([A-G]s?\d)_v1'); bass=Inst('Strings/Solo Contrabass/SusVib/*.wav',r'SusVib_([A-G]s?\d)_v3'); fl=Inst('Woodwinds/Flute/susvib/*.wav',r'susvib_([A-G]s?\d)_v1'); glo=Inst('Percussion/Glock/*.wav',r'medium_([A-G]s?\d)'); horn=Inst('Brass/F Horn/sus/*v1*.wav',r'sus_([A-G]s?\d)_v1'); hornf=Inst('Brass/F Horn/sus/*v2*.wav',r'sus_([A-G]s?\d)_v2'); harp=Inst('Strings/Harp/*.wav',r'KSHarp_([A-G]s?\d)_',oct=0)
tuba=Inst('Brass/Tuba/sus/*v3*.wav',r'sus_([A-G]s?\d)_v3'); bone=Inst('Brass/Tenor Trombone/sus/*v3*.wav',r'sus_([A-G]s?\d)_v3'); ctrem=Inst('Strings/Cello Section/trem/*.wav',r'trem_([A-G]s?\d)_v2'); vtrem=Inst('Strings/Violin Section/Trem/*.wav',r'Trem_([A-G]s?\d)_v2')
class Mute:      # nothing plucked, nothing that rings
    def note(s,m,d,*a,**k): return np.zeros((64,2))
harp=glo=fl=Mute()
if len(sys.argv)>1 and OUT_: O=OUT_
print('tuba',tuba.info()); print('trombone',bone.info()); print('cello trem',ctrem.info()); print('violin trem',vtrem.info())
class Short:
    """Short bowed notes: louder or softer, two takes in turn."""
    def __init__(s,pat,rx,oct=1):
        s.n={}; s.k=0
        for p in sorted(glob.glob(V+pat)):
            m=re.search(rx,os.path.basename(p))
            if not m: continue
            x=load(p); pk=np.abs(x).max(); on=np.argmax(np.abs(x).max(1)>pk*.05); x=x[max(on-40,0):][:int(.9*sr)]; s.n.setdefault(midi(m[1])+12*oct,[]).append(x/pk)
    def note(s,m,g=1.0):
        b=min(s.n,key=lambda a:abs(a-m)); t=s.n[b]; s.k+=1; x=t[s.k%len(t)]; r=2**((m-b)/12); n=int((len(x)-1)/r); pos=np.arange(n)*r; y=np.stack([map_coordinates(x[:,c],[pos],order=2,mode='constant') for c in (0,1)],1); y[-int(.05*sr):]*=np.linspace(1,0,int(.05*sr))[:,None]; return y*g
cs=Short('Strings/Cello Section/spic/*v2*.wav',r'spic_([A-G]s?\d)_v2'); vs=Short('Strings/Violin Section/Spic/*v2*.wav',r'Spic_([A-G]s?\d)_v2'); vas=Short('Strings/Viola Section/spic/*v2*.wav',r'spic_([A-G]s?\d)_v2')
for nm,q in (('cello short',cs),('violin short',vs),('viola short',vas)):
    o=[]
    for m,t in sorted(q.n.items()):
        x=t[0].mean(1)[int(.02*sr):int(.30*sr)]; F=np.fft.rfft(x*np.hanning(len(x)),1<<17); ac=np.fft.irfft(np.abs(F)**2); g=hz(m); lo,hi=int(sr/(g*1.06)),int(sr/(g/1.06))+1; i=lo+int(np.argmax(ac[lo:hi])); o.append('%d:%+.0fc/%.2f'%(m,1200*np.log2(sr/i/g),ac[i]/ac[0]))
    print(nm,' '.join(o))
sc=Score(98,2)
B2=9.3/22; IN1,IN2=36*B2,8*B2; M=lambda t:t+(IN1 if t>=50.2 else 0)+(IN2 if t>=52.0 else 0); warp=[True]; add0=sc.add
def add1(x,t,*a,**k): return add0(x,M(t+.3)-.3 if warp[0] else t,*a,**k)
sc.add=add1
def shot(path,at,g,pan=0,send=.5,peak=False,cut=None):
    x=load(V+'Percussion/'+path); x=x/np.abs(x).max(); e=np.convolve(np.abs(x).max(1),np.ones(2048)/2048,'same'); on=np.argmax(e>e.max()*.05)/sr; t=at-(np.argmax(e)/sr if peak else on)
    if cut is not None: n=int((cut-t)*sr); n+=int((M(cut)-M(t+.3)-(cut-t)+0)*sr) if warp[0] else 0; x=x[:max(n,1)].copy(); k=min(int(.12*sr),len(x)); x[-k:]*=np.linspace(1,0,k)[:,None]
    sc.add(x,t,g,pan,send)
def swell(x,pts): t=np.linspace(0,1,len(x)); return x*np.interp(t,[p[0] for p in pts],[p[1] for p in pts])[:,None]
def hold(ins,n,at,d,g,pan,send=.7,att=1.0,rel=1.2,pts=None):
    x=ins.note(midi(n),d+rel*.6,att,rel,.05 if att>.3 else 0.0)
    if pts: x=swell(x,pts)
    sc.add(x,at-att*.25,g,pan,send)
# ---------------------------------------------------------------- 0 to 33: above the clouds
bar=3.3; be=bar/4
ch=[('D1','D2','A2','Fs3','A3'),('Cs1','A1','E2','E3','A3'),('B0','Fs2','D3','Fs3','B3'),('G0','G1','D2','B2','D3'),('Fs1','D2','A2','D3','A3'),('G0','D2','B2','D3','G3'),('E1','B1','G2','B2','E3'),('A0','E2','A2','D3','E3'),('G0','D2','B2','Fs3','A3'),('A0','E2','Cs3','E3','B3')]
up=lambda n:n[:-1]+str(int(n[-1])+1)
for i,c in enumerate(ch):
    t=i*bar; f=(.75,.8,.85,1,1.08,1.05,.95,.9,.62,.62)[i]; c=[up(n) for n in c]
    hold(bass,c[0],t,bar,.44*f,0,.45,.5,1.0); hold(cello,c[1],t,bar,.50*f,-.35,.7,.7,1.2); hold(viola,c[2],t,bar,.40*f,.30,.7,.8,1.2); hold(vln,c[3],t,bar,.24*f,-.10,.8,.9,1.2); hold(vln,c[4],t,bar,.20*f,.12,.8,1.0,1.2)
    notes=[midi(q) for q in c[1:]]; pat=[0,1,2,3,3,2,1,2]
    for k,q in enumerate(pat): sc.add(harp.note(notes[q]+(12 if q>0 else 0),4.0,.002,1.5),t+k*be/2+rng.uniform(-.01,.01),(.30 if k==0 else .20)*(.8+.3*f)*rng.uniform(.9,1.08),.35-.12*q,.7)
mel=['D4 2.5 A4 1.5','A4 1 G4 1 Fs4 1 E4 1','Fs4 2.5 D4 1.5','B3 1 D4 1 G4 2','A4 3 D5 1','B4 2 A4 1 G4 1','G4 1.5 Fs4 .5 E4 2','A4 4','D5 3 Cs5 1','B4 1 A4 1 E5 2']
for i,l in enumerate(mel):
    w=l.split(); t=i*bar
    for n,d in zip(w[::2],w[1::2]):
        d=float(d)*be; d=min(d,33.0-t)
        if i<8: sc.add(horn.note(midi(n),d+.35,.10,.45,.0),t,.36+.05*(i>2),.32,.8)
        if i>=3: sc.add(vln.note(midi(n)+(12 if i in (4,5) else 0),d+.6,.30,.7,.08),t-.06,.34 if i<8 else .40,-.15,.85)
        if i>=5: sc.add(fl.note(midi(n)+12 if midi(n)<74 else midi(n),d+.4,.16,.5),t,.12 if i<8 else .17,.25,1.0)
        t+=d
for t,n in ((26.6,'D6'),(27.5,'A5'),(28.3,'Fs6'),(29.9,'E6'),(30.8,'Cs6'),(31.6,'B5')): sc.add(glo.note(midi(n),4,.001,1.5),t,.09,rng.uniform(-.6,.6),1.3)
shot('susCymb1-cresc-Median_v1.wav',13.2,.10,.2,.6,True)
# ---------------------------------------------------------------- 33 to 43.4: something follows
shot('BDrumNewhit_v3_rr1_Sum.wav',33.0,.55,0,.8); shot('gongscrape_pp.wav',33.2,.10,-.4,1.0); shot('bassdrum_rub2_v1.wav',34.0,.16,.3,1.0)
hold(ctrem,'D3',33.1,8.0,.26,-.3,.7,2.5,.3,[(0,.25),(.6,.5),(1,1.3)]); hold(ctrem,'Eb3',34.6,6.5,.20,.2,.7,2.5,.3,[(0,.1),(.5,.5),(1,1.3)]); hold(bass,'D2',33.1,8.0,.42,0,.5,1.5,.3,[(0,.5),(.7,.7),(1,1.2)]); hold(vtrem,'A5',37.0,4.2,.10,.1,.9,2.0,.2,[(0,.1),(.5,.4),(1,1.6)]); hold(vtrem,'Bb5',38.6,2.6,.10,-.2,.9,1.4,.2,[(0,.1),(1,1.6)])
for t,g in ((34.6,.30),(35.8,.32),(37.0,.35),(38.2,.40),(39.4,.46),(40.3,.5)): shot('Timpani/Timpani1_Hit_v3_rr1_Sum.wav',t,g*.6,0,.7); shot('BDrumNewhit_v1_rr1_Sum.wav',t,g*.6,0,.6)
shot('susCymb1-cresc-Short_v1.wav',41.15,.30,.2,.6,True)
def blow(t,g,ns,d):
    shot('BDrumNewhit_v7_rr1_Sum.wav',t,.75*g,0,.6); shot('Timpani/Timpani2_Hit_v4_rr1_Sum.wav',t,.55*g,.1,.6)
    for ins,n,a,p in ns: sc.add(swell(ins.note(midi(n),d,.03,.35,.0),[(0,1.25),(.18,.8),(1,.75)]),t,a*g,p,.7)
blow(41.2,1.55,((tuba,'D2',.55,0),(bone,'D3',.42,-.2),(bone,'A3',.36,-.1),(hornf,'F4',.34,.35),(hornf,'D4',.30,.25),(cello,'D2',.5,-.3),(bass,'D1',.5,0)),2.3); shot('gongHit_mf.wav',41.2,.30,-.3,.7,False,52.5)
# ---------------------------------------------------------------- 43.4 to 52.7: the chase
b2=9.3/22; e2=b2/2; rows=[('D2','D2','F2','D2','Gs2','A2','D2','F2'),('D2','D2','F2','D2','Bb2','A2','D2','F2'),('D2','D2','G2','D2','Bb2','A2','G2','D2'),('Cs2','Cs2','E2','Cs2','A2','G2','E2','Cs2'),('D2','D2','F2','D2','Gs2','A2','D3','A2'),('A1','A1','Cs2','E2','A2','Cs3','E3','A3')]
stab=[('D4','F4'),('D4','Bb4'),('D4','G4'),('Cs4','A4'),('F4','A4'),('E4','A4')]
warp[0]=False; up=lambda r,k:tuple(n for n in r)
rows=rows[:4]+[('D2','D2','F2','D2','Gs2','A2','D3','A2'),('F2','F2','A2','F2','C3','A2','F2','A2'),('Bb1','Bb1','D2','F2','Bb2','A2','F2','D2'),('G1','G1','Bb1','D2','G2','F2','D2','Bb1'),('A1','A1','Cs2','E2','A2','G2','E2','Cs2'),('D2','D2','F2','D2','Bb2','A2','D2','F2'),('Eb2','Eb2','G2','Eb2','Bb2','G2','Eb2','G2'),('E2','E2','G2','Bb2','Cs3','Bb2','G2','E2'),('F2','F2','A2','D3','F3','D3','A2','F2'),('A1','A1','Cs2','E2','A2','Cs3','E3','A3')]+rows[4:]+[('D2','D2','F2','D2','Gs2','A2','D3','A2')]
stab=stab[:4]+[('F4','A4'),('F4','C5'),('F4','Bb4'),('D4','Bb4'),('E4','A4'),('F4','Bb4'),('G4','Bb4'),('G4','Cs5'),('A4','D5'),('G4','Cs5')]+stab[4:]+[('F4','A4')]
END=52.6+IN1+IN2
for i,r in enumerate(rows):
    t=43.4+i*4*b2; grow=.80+.03*i
    for k,n in enumerate(r):
        at=t+k*e2
        if at>END: break
        a=1.0 if k%4==0 else .72; sc.add(cs.note(midi(n)+(12 if midi(n)<36 else 0),.62*a*grow*rng.uniform(.9,1.05)),at+rng.uniform(-.004,.004),1,-.35,.35); sc.add(cs.note(midi(n)+12,.36*a*grow),at+rng.uniform(-.004,.004),1,-.15,.35)
        if k%2==1:
            for q,n2 in enumerate(stab[i]): sc.add(vas.note(midi(n2),.28*grow),at,1,.30,.45); sc.add(vs.note(midi(n2)+12,.18*grow),at,1,.05,.5)
        if k in (0,3,6): shot('Timpani/Timpani1_Hit_v3_rr1_Sum.wav' if k else 'Timpani/Timpani3_Hit_v3_rr1_Sum.wav',at,(.36 if k==0 else .22)*grow,.1,.5,False,at+1.1)
    if t<END: shot('BDrumNewhit_v5_rr1_Sum.wav',t,.50*grow,0,.4)
t=43.4
for n,d in (('D4',2),('F4',2),('F4',1),('E4',1),('D4',2),('G4',2),('Bb4',2),('A4',4),('D5',3),('C5',1),('A4',2),('F4',2),('Bb4',3),('A4',1),('F4',4),('E4',2),('A4',2),('Cs5',4),('D5',2),('F5',2),('Eb5',3),('D5',1),('Bb4',4),('Cs5',4),('D5',4),('A4',4),('D5',2),('Cs5',2),('E5',2)):
    L=d*b2; sc.add(hornf.note(midi(n),L+.12,.03,.2,.0),t,.48,.32,.7); sc.add(bone.note(midi(n)-12,L+.10,.03,.2,.0),t,.34,-.15,.6); t+=L
for k,n in enumerate('A3 Cs4 E4 A4 Cs5 E5 A5 Cs6 E6 A6'.split()): sc.add(harp.note(midi(n),3,.002,1.2),50.62+.045*k,.055,-.5+k*.1,.9)      # the shield opens
sc.add(glo.note(midi('A6'),4,.001,1.5),51.08,.045,.3,1.3)
for t0,g in ((50.2+1.5,1.0),(50.2+4.9,.9),(50.2+8.2,1.1),(50.2+11.6,1.2),(52+IN1+.4,1.1)):      # each breath of fire
    blow(t0,g,((tuba,'D2',.45,0),(bone,'D3',.34,-.2),(bone,'Eb3',.26,-.1),(hornf,'A3',.28,.3)),1.3); shot('susCymb1-cresc-Short_v1.wav',t0,.22*g,.2,.6,True)
warp[0]=True
# ---------------------------------------------------------------- 52.7: the first blow, 55.8: the second
blow(52.7,1.5,((tuba,'D2',.50,0),(bone,'D3',.36,-.2),(bone,'Eb3',.30,-.1),(hornf,'A3',.32,.3)),1.5)
for k,n in enumerate(('A4','Bb4','B4','C5','Cs5')): hold(vtrem,n,53.3+.5*k,.62,.24+.04*k,-.1,.7,.10,.12); hold(ctrem,'D3',53.3+.5*k,.6,.24,.2,.6,.1,.12)
shot('susCymb1-cresc-Short_v1.wav',55.75,.34,.2,.6,True)
blow(55.8,1.9,((tuba,'D2',.60,0),(bone,'D3',.44,-.2),(bone,'Gs3',.38,-.1),(hornf,'D4',.36,.35),(hornf,'F4',.32,.25),(cello,'D2',.5,-.3)),1.7); shot('gongHit_mf.wav',55.8,.38,-.3,.7,False,63.9); shot('cymbal-crash1_mf_rr1.wav',55.8,.20,.3,.5,False,60)
for k in range(12): sc.add(vs.note(midi('D6')-2*k,.16*(1-.03*k)),56.25+.085*k,1,.2-.03*k,.5)
# ---------------------------------------------------------------- 57.3 to 63.9: falling
low=['D3','Cs3','C3','B2','Bb2','A2','Gs2','G2','Fs2']; st=.19; t=57.3; k=0
while t<63.7:
    n=low[min(k//4,8)]; a=(1.0 if k%4==0 else .7)*(1+.05*(k//4)); sc.add(cs.note(midi(n),.66*a),t,1,-.3,.35); sc.add(vas.note(midi(n)+12,.36*a),t,1,.3,.4)
    if k%4==0: shot('Timpani/Timpani1_Hit_v3_rr1_Sum.wav',t,.22,0,.5,False,t+.8); hold(bone,n,t,st*4-.04,.42,-.2,.6,.03,.1); hold(tuba,n,t,st*4-.04,.46,0,.6,.03,.1)
    t+=st; k+=1
for n,g,p in (('F4',.16,-.3),('Gs4',.15,-.1),('B4',.15,.1),('D5',.15,.3)): hold(vtrem,n,60.4,3.5,g*2.2,p,.6,.8,.06,[(0,.25),(.6,.7),(1,1.5)])
for n,g,p in (('D4',.30,.2),('F4',.28,.35)): hold(hornf,n,60.5,3.4,g*1.5,p,.6,.6,.06,[(0,.3),(.6,.7),(1,1.4)])
shot('Timpani/Rolls/Timpani2_Roll_v5_rr1_Sum.wav',60.3,.0001,0,.1,False,60.5); x=load(V+'Percussion/Timpani/Rolls/Timpani2_Roll_v5_rr1_Sum.wav'); x=x/np.abs(x).max(); on=int(np.argmax(np.abs(x).max(1)>.05)); x=swell(x[on:on+int(3.6*sr)],[(0,.12),(.6,.5),(.985,1),(1,0)]); sc.add(x,60.3,.34,0,.4)
shot('susCymb1-cresc-Median_v1.wav',63.85,.42,.2,.35,True,63.95)
# everything is cut off when the picture turns black
cutn=int(M(63.93)*sr); tail=int(.10*sr)
for a in (sc.dry,sc.wet): a[cutn-tail:cutn]*=np.linspace(1,0,tail)[:,None]; a[cutn:]=0
# ---------------------------------------------------------------- 71: the title: the theme's first call, far away
for n,ins,g,p in (('D2',bass,.40,0),('D3',cello,.34,-.3),('A3',cello,.28,-.1),('Fs4',viola,.16,.3)): hold(ins,n,71.2,5.6,g,p,.9,1.8,2.2)
sc.add(horn.note(midi('D4'),2.6,.12,.6),71.5,.34,.25,1.2); sc.add(horn.note(midi('A4'),3.9,.14,1.6),73.7,.34,.25,1.2); sc.add(glo.note(midi('D6'),4,.001,1.5),73.7,.07,-.4,1.4)
y=sc.mix(3.0,5000,.85,False,.092); n=len(y); e=np.minimum((n-np.arange(n))/(1.6*sr),1)[:,None]; y=y*e; s0=int(.25*sr); y[:s0]*=np.linspace(0,1,s0)[:,None]
q=y[int(M(63.95)*sr):int(M(66.5)*sr)]; q*=np.linspace(1,.0,len(q))[:,None]**2
out('music_flight',y); r=lambda a,b:20*np.log10(np.sqrt((y[int(a*sr):int(b*sr)]**2).mean())+1e-9); print(' '.join('%d:%.0f'%(i,r(i,i+1)) for i in range(0,98)))
