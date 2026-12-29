"""music_dark.py cave|garden OUT : the background music of the chapter, low strings and distant horns only; nothing plucked, nothing that rings"""
import sys; what_=sys.argv[1]; out_=sys.argv[2].rstrip('/')+'/'; sys.argv=['music.py','none']; src=open('C:/Users/addu3/Desktop/wizworld/_tools/music.py',encoding='utf8').read(); exec(src[:src.index("if what=='info'")]); O=out_; rng=np.random.default_rng(61)
ctrem=Inst('Strings/Cello Section/trem/*.wav',r'trem_([A-G]s?\d)_v2')
def pad(sc,ins,n,at,d,g,pan,send=.7,att=2.2,rel=2.6,start=.1): sc.add(ins.note(midi(n),d+rel*.8,att,rel,start),at-att*.35,g,pan,send)
if what_=='cave':
    bar=9.0; ch=[('D2','A2','D3','F3'),('D2','Bb2','D3','F3'),('C2','G2','Eb3','G3'),('D2','A2','D3','E3'),('Bb1','F2','D3','F3'),('G1','D2','Bb2','D3'),('A1','E2','G2','Cs3'),('D2','A2','D3','F3'),('Eb2','Bb2','G3','Bb3'),('D2','A2','F3','A3')]; sc=Score(bar*len(ch),10)
    for i,c in enumerate(ch):
        t=i*bar; pad(sc,bass,c[0],t,bar,.66,0,.45,3.0,3.2); pad(sc,cello,c[1],t+.3,bar,.60,-.35,.8,3.0,3.2); pad(sc,cello,c[2],t+.8,bar-.5,.40,.25,.9,3.4,3.4); pad(sc,viola,c[3],t+1.6,bar-1.4,.26,.35,1.0,3.6,3.6)
    for t,n,d,g in ((15,'D3',5,.24),(33,'A2',5,.22),(42,'F3',4,.20),(47,'E3',5,.20),(66,'D3',4,.22),(71,'C3',5,.22)): pad(sc,horn,n,t,d,g,.4,1.4,1.6,2.8)
    for t,n in ((24,'D3'),(56,'Cs3'),(76,'Eb3')): pad(sc,ctrem,n,t,6,.12,-.3,1.0,2.6,2.6)
    out('music_cave',sc.mix(5.0,2600,1.05,True,.062))
else:
    bar=7.0; ch=[('D2','A2','F3','D4'),('Bb1','F2','D3','Bb3'),('G1','D2','Bb2','G3'),('A1','E2','C3','A3'),('D2','A2','F3','C4'),('F2','C3','A3','C4'),('C2','G2','E3','G3'),('D2','A2','D3','A3'),('Bb1','F2','D3','F3'),('G1','D2','Bb2','D3'),('A1','E2','Cs3','E3'),('D2','A2','D3','F3')]; sc=Score(bar*len(ch),9)
    for i,c in enumerate(ch): t=i*bar; pad(sc,bass,c[0],t,bar,.50,0,.45,1.8,2.4); pad(sc,cello,c[1],t+.1,bar,.52,-.35,.8,2.0,2.6); pad(sc,viola,c[2],t+.4,bar,.38,.3,.9,2.4,2.8); pad(sc,vln,c[3],t+1.0,bar-.8,.15,.05,1.1,3.0,3.0)
    for t,n,d,g in ((14,'D3',3,.28),(17.2,'F3',3.4,.28),(21,'E3',5,.26),(42,'G3',3,.28),(45.2,'E3',3.4,.26),(49,'D3',5.5,.28),(63,'D3',3,.26),(66.2,'G3',3.4,.26),(70,'E3',5.5,.26)): pad(sc,horn,n,t,d,g,.35,1.3,.9,2.2)
    out('music_garden',sc.mix(3.8,3600,1.0,True,.064))
