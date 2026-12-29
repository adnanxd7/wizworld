"""music_stages.py title|passage|hall|cavern OUTFOLDER : our own orchestral music for each stage, played with the free VSCO recordings.
One theme (D A Bb A F G E) returns in every place: proud on the title page, broken in the passage, warm in the hall, dark in the cavern."""
import sys; what_=sys.argv[1]; out_=sys.argv[2].replace('\\','/').rstrip('/')+'/'; sys.argv=['music.py','none']
src=open('C:/Users/addu3/Desktop/wizworld/_tools/music.py',encoding='utf8').read(); exec(src[:src.index("if what=='info'")]); O=out_; rng=np.random.default_rng(77)
def pad(sc,ins,n,at,d,g,pan,send=.7,att=2.2,rel=2.6,start=.1): sc.add(ins.note(midi(n),d+rel*.8,att,rel,start),at-att*.35,g,pan,send)
def tune(sc,ins,t,beat,notes,g,pan,send=1.0,att=.28,rel=.9):
    for n,b in notes:
        if n!='-': sc.add(ins.note(midi(n),b*beat+rel*.7,att,rel,.08),t-att*.3,g,pan,send)
        t+=b*beat
def drum(sc,t,g,length=3.2):
    x=load(V+'Percussion/Timpani/Rolls/Timpani2_Roll_v5_rr1_Sum.wav'); x=x/np.abs(x).max(); n=int(length*sr); x=x[:n].copy(); x*=(np.linspace(0,1,len(x))**2)[:,None]; k=int(.25*sr); x[-k:]*=np.linspace(1,0,k)[:,None]; sc.add(x,t-length,g,0,.9)
def chords(sc,ch,bar,low=.6,mid=.42,high=.22,att=2.6):
    for i,c in enumerate(ch):
        t=i*bar; pad(sc,bass,c[0],t,bar,low,0,.45,att,3.0); pad(sc,cello,c[1],t+.2,bar,low*.9,-.35,.8,att,3.0); pad(sc,viola,c[2],t+.5,bar-.3,mid,.3,.9,att,3.2)
        if len(c)>3 and high: pad(sc,vln,c[3],t+.9,bar-.7,high,-.15,1.0,att+.4,3.2)
if what_=='title':          # 64 s, wide and proud, horns carry the theme, strings answer
    bar=4.0; q=1.0
    ch=[('D2','A2','F3','A4'),('Bb1','F2','D3','Bb4'),('G1','D2','Bb3','G4'),('A1','E2','Cs4','A4'),('D2','A2','F3','D5'),('Bb1','F2','D4','D5'),('C2','G2','E4','C5'),('F2','C3','A3','C5'),
        ('Bb1','F2','D4','F5'),('C2','G2','E4','E5'),('D2','A2','F4','D5'),('A1','E2','Cs4','E5'),('Bb1','F2','D4','D5'),('G1','D2','Bb3','Bb4'),('A1','E2','Cs4','A4'),('D2','A2','Fs3','A4')]
    sc=Score(bar*len(ch),9); chords(sc,ch,bar,.62,.42,.16,1.2)
    A=[('D4',1.5),('A4',1.5),('Bb4',1),('A4',2),('F4',1),('G4',1),('E4',2),('F4',1),('D4',1),('Cs4',4)]
    B=[('D5',1.5),('C5',.5),('Bb4',2),('C5',1.5),('Bb4',.5),('G4',2),('A4',3),('F4',1),('E4',4)]
    C=[('D4',1.5),('A4',1.5),('Bb4',1),('A4',1),('G4',1),('Bb4',2),('A4',2),('G4',1),('E4',1),('D4',4)]
    tune(sc,horn,0,q,A,.42,.35); tune(sc,vln,16,q,[('D5',1.5),('A5',1.5),('Bb5',1),('A5',2),('F5',1),('G5',1),('E5',2),('G5',2),('F5',4)],.30,-.3); tune(sc,cello,16,q,[('D3',4),('F3',4),('G3',4),('A3',4)],.26,.2)
    tune(sc,horn,32,q,B,.46,.35); tune(sc,vln,32,q,B,.26,-.3); tune(sc,horn,48,q,C,.40,.35); tune(sc,fl,48,q,[('-',8),('F5',2),('E5',2),('D5',4)],.18,-.1,1.3)
    drum(sc,32,.30); drum(sc,48,.20); y=sc.mix(3.6,4600,.85,True,.085)
elif what_=='passage':      # 72 s, careful: low strings, the theme only in pieces, much silence
    bar=8.0; ch=[('D2','A2','F3'),('D2','Bb2','F3'),('G1','D2','Bb3'),('A1','E2','D4'),('Bb1','F2','D3'),('C2','G2','Eb3'),('D2','A2','E3'),('A1','E2','Cs4'),('D2','A2','F3')]
    sc=Score(bar*len(ch),10); chords(sc,ch,bar,.58,.30,0,3.0)
    for t,ns in ((10,[('D4',1.5),('A4',2.5)]),(26,[('A4',1),('F4',1),('G4',1),('E4',3)]),(43,[('Bb4',1.5),('A4',3)]),(60,[('F4',1),('E4',1),('D4',4)])): tune(sc,fl,t,1.15,ns,.16,-.2,1.5,.4,1.3)
    for t,n,d in ((19,'D3',4),(35,'F3',4),(52,'Eb3',5)): pad(sc,horn,n,t,d,.18,.4,1.4,1.6,2.6)
    y=sc.mix(5.0,2900,1.1,True,.060)
elif what_=='hall':         # 80 s, wonder: warm chords in F, slow theme high in the violins
    bar=5.0; ch=[('F2','C3','A3','F4'),('D2','A2','F3','A4'),('Bb1','F2','D4','F4'),('C2','G2','E4','G4'),('A1','E2','C4','A4'),('Bb1','F2','D4','Bb4'),('G1','D2','Bb3','G4'),('C2','G2','E4','C5'),
        ('F2','C3','A3','C5'),('Bb1','F2','D4','D5'),('G1','D2','Bb3','Bb4'),('A1','E2','Cs4','A4'),('D2','A2','F4','A4'),('Bb1','F2','D4','F4'),('C2','G2','E4','E4'),('F2','C3','A3','F4')]
    sc=Score(bar*len(ch),10); chords(sc,ch,bar,.52,.42,.16,2.0)
    tune(sc,vln,20,1.25,[('A4',2),('C5',2),('D5',3),('C5',1),('Bb4',2),('A4',2),('G4',4)],.24,-.25,1.1,.5,1.2); tune(sc,horn,40,1.25,[('F4',2),('C5',2),('D5',3),('C5',1),('Bb4',3),('G4',1),('A4',4)],.30,.35,1.2,.4,1.2); tune(sc,fl,60,1.25,[('A5',2),('F5',2),('D5',3),('F5',1),('E5',4),('F5',4)],.16,-.1,1.4,.4,1.2)
    y=sc.mix(4.4,3900,1.0,True,.066)
else:                       # cavern, 80 s, dark and heavy: the theme deep in the cellos
    bar=8.0; ch=[('D2','A2','D3'),('Eb2','Bb2','G3'),('D2','A2','F3'),('Bb1','F2','D3'),('G1','D2','Bb2'),('A1','E2','Cs3'),('D2','A2','F3'),('Eb2','Bb2','G3'),('A1','E2','G3'),('D2','A2','D3')]
    sc=Score(bar*len(ch),10); chords(sc,ch,bar,.66,.34,0,3.0)
    tune(sc,cello,16,1.6,[('D3',1.5),('A3',1.5),('Bb3',1),('A3',2),('F3',1),('G3',1),('E3',2)],.34,-.2,1.1,.5,1.3); tune(sc,horn,48,1.6,[('D3',1.5),('A3',1.5),('Bb3',1),('A3',2),('G3',1),('Eb3',1),('D3',2)],.26,.4,1.4,.5,1.4)
    drum(sc,40,.16,4.0); drum(sc,72,.14,4.0); y=sc.mix(5.4,2500,1.1,True,.062)
out('music_'+what_,y)
