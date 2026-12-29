"""people.py : the student and the professor as chunky cartoon figures; face -Y, origin at the neck"""
from lib import *
def look():
    return dict(skinA=paint('skinA',(.80,.43,.27),.42,sss=.25,under=(.62,.24,.15)),skinB=paint('skinB',(.74,.38,.25),.45,sss=.25,under=(.55,.22,.15)),lipA=paint('lipA',(.62,.20,.15),.4,sss=.2),lipB=paint('lipB',(.52,.20,.15),.45,sss=.2),hairA=paint('hairA',(.030,.020,.022),.34,top=(.075,.05,.055),coat=.3),hairB=paint('hairB',(.42,.43,.46),.5,top=(.68,.69,.72)),
        jacket=paint('jacket',(.24,.105,.035),.75,bump=.25,bscale=40,sheen=.3),tweed=paint('tweed',(.17,.165,.17),.85,bump=.6,bscale=55,spots=26,sheen=.3),shirt=paint('shirt',(.86,.84,.78),.7),tie=striped('tie',(.02,.13,.08),(.55,.62,.55),7,.75),scarf=paint('scarf',(.012,.17,.085),.8,bump=.55,bscale=34,sheen=.5),strap=paint('strap',(.15,.045,.018),.45,coat=.2),
        mouth=paint('mouth',(.10,.008,.010),.5),tooth=paint('tooth',(.95,.93,.86),.2,coat=.5),tongue=paint('tongue',(.70,.13,.13),.35,sss=.2),brass=paint('brass',(.85,.48,.12),.25,metal=1),wood=paint('wandwood',(.20,.08,.03),.4,coat=.3),eyeA=eyepaint('eyeA',(.20,.42,.10)),eyeB=eyepaint('eyeB',(.10,.30,.55)))
def hand(par,skin,fist=1,mir=1):
    h=empty('hand',par); blob((.135,.10,.14),skin,h,n=2.8)
    for i in range(4):
        x=-.092+.062*i; 
        if fist: tube(bez((x,-.03,.10),(x,-.15,.13),(x,-.19,.02),(x,-.10,-.03),8),.042,skin,h,10)
        else: tube(bez((x,0,.10),(x*1.2,-.02,.20),(x*1.35,-.05,.26),(x*1.5,-.08,.31),8),[.044,.044,.043,.042,.041,.04,.038,.036],skin,h,10)
    tube(bez((.10*mir,-.03,-.04),(.17*mir,-.08,-.01),(.16*mir,-.15,.05),(.07*mir,-.19,.06),8) if fist else bez((.10*mir,0,-.02),(.18*mir,-.02,.02),(.22*mir,-.03,.08),(.25*mir,-.05,.14),8),.046,skin,h,10); return h
def person(M,who):
    A=who=='A'; skin=M['skinA' if A else 'skinB']; root=empty('person'+who); body=empty('body',root); hd=empty('head',root,(0,0,.06)); R={'root':root,'body':body,'head':hd}
    # head: a soft box, wide jaw
    def face(v):
        z=v.z; w=1+(.06 if A else .10)*(1-sm(-.7,.2,z))-(.05*sm(.3,1,z)); v.x*=w; v.y*=1+.05*sm(.1,.8,z); v.y-=.10*(1-sm(-.9,-.45,z))*(v.y<0)*(1 if not A else .5); return v
    H=(.47,.44,.52) if A else (.47,.44,.55); blob(H,skin,hd,(0,0,.52),n=2.7,f=face,k=5,name='skull'); tube([(0,.02,-.12),(0,.02,.16)],.19 if A else .24,skin,root,20)
    nose=empty('nose',hd,(0,-.45,.50 if A else .49)); blob((.075,.085,.065) if A else (.105,.13,.09),skin,nose,(0,-.03,0),n=2.1); tube([(0,.03,.17),(0,-.015,.02)],[.035,.055] if A else [.05,.08],skin,nose,12)
    if not A: [blob((.05,.055,.045),skin,nose,(s*.08,.0,-.015),n=2) for s in(-1,1)]
    for s in(-1,1):
        e=blob((.055,.09,.125),skin,hd,(s*(.50 if A else .52),.03,.50),(0,s*.18,s*.35),n=2.3); blob((.03,.05,.075),M['lipA' if A else 'lipB'],hd,(s*(.535 if A else .555),-.01,.50),(0,s*.18,s*.35),n=2.2)
    # eyes with lids
    er=.150 if A else .125; ez=.63 if A else .62; ex=.185; R['eyes']=[]; R['lids']=[]; R['low']=[]; R['brows']=[]
    for s in(-1,1):
        g=empty('eye',hd,(s*ex,-.335,ez)); blob((er,er,er*1.06),M['eyeA' if A else 'eyeB'],e:=empty('ball',g),n=2,k=5); R['eyes'].append(e)
        def shell(sign):
            vs=[];fs=[];N,K=28,12;r=er*1.09
            for i in range(K+1):
                th=pi*.5*i/K*1.0
                for j in range(N): a=2*pi*j/N; vs.append((r*math.sin(th)*math.cos(a),r*math.sin(th)*math.sin(a),sign*r*1.04*math.cos(th)))
            for i in range(K):
                for j in range(N): fs.append((i*N+j,(i+1)*N+j,(i+1)*N+(j+1)%N,i*N+(j+1)%N))
            o=mesh('lid',vs,fs,skin,g); o.modifiers.new('t','SOLIDIFY').thickness=.014; return o
        R['lids'].append(shell(1)); R['low'].append(shell(-1))
        b=empty('brow',hd,(s*ex,-.47,ez+.215)); k=1 if A else 1.45; tube([(-.15,.045,-.025),(-.07,.0,.012),(.02,-.008,.02),(.10,.012,.008),(.155,.05,-.03)],[x*k for x in(.026,.040,.042,.034,.018)] if s>0 else [x*k for x in(.018,.034,.042,.040,.026)],M['hairA' if A else 'hairB'],b,12,flat=1.0); R['brows'].append(b)
    # mouth
    mz=.245 if A else .235; mo=empty('mouth',hd,(0,-.435 if A else -.462,mz)); R['mouth']=mo
    def bend(q): q.y+=1.9*(q.x*.17)**2/.05*.35; return q
    blob((.17,.05,.12),M['mouth'],mo,(0,.012,0),n=2.3,f=bend); torus(1,.13,M['lipA' if A else 'lipB'],mo,f=lambda p,a,b:V((p.x*.172,p.z*.17-.012+.35*1.9*(p.x*.17)**2/.05,p.y*.122)))
    blob((.135,.03,.034),M['tooth'],mo,(0,-.030,.070),n=3.2,f=bend); blob((.105,.03,.040),M['tongue'],mo,(0,-.028,-.066),n=2.2,f=bend)
    R['smile']=[]
    for o in mo.children:   # corners of the mouth can go up or down
        o.shape_key_add(name='mid'); k=o.shape_key_add(name='smile'); k.slider_min=-1
        for q in k.data: x=q.co.x/.17; q.co.z+=.10*x*x-.03; q.co.x*=1.10
        R['smile'].append(k)
    random.seed(5 if A else 9)
    if A:   # messy locks
        def cap(v): v.z=max(v.z,-.45+.95*sm(.25,-.55,v.y)); return v
        blob((.488,.455,.50),M['hairA'],hd,(0,.030,.57),n=2.5,f=cap,k=4)
        for i in range(74):
            u=random.random()*2*pi; w=random.uniform(.05,1.18); d=V((math.sin(w)*math.cos(u),math.sin(w)*math.sin(u),math.cos(w)))
            if d.y<-.30 and d.z<.62: continue
            p=V((d.x*.47,d.y*.44+.04,d.z*.47+.62)); side=V((-d.y,d.x,0))*random.uniform(-.6,.6); g=(d+side+V((0,-.55 if d.y<.2 else .2,.12))).normalized(); L=random.uniform(.17,.30); e=p+g*L+V((0,0,-.10*(1-d.z))); r=random.uniform(.065,.10)
            tube(bez(p-d*.05,p+d*.09,p+d*.07+g*L*.6,e,9),[r*.8,r,r*1.03,r*.98,r*.86,r*.68,r*.46,r*.25,r*.06],M['hairA'],hd,10,flat=.62)
        for s in(-1,1):
            for y,l in((-.30,.30),(-.20,.36),(-.08,.34),(.05,.30)): tube(bez((s*.44,y,.90),(s*.55,y-.03,.84),(s*.53,y-.06,.72),(s*.50,y-.09,.90-l),8),[.07,.08,.08,.072,.06,.044,.024,.006],M['hairA'],hd,10,flat=.6)
        for x,l in((-.36,.24),(-.24,.20),(-.10,.25),(.05,.22),(.18,.24),(.29,.17)): tube(bez((x*.8,-.30,.98),(x*.9,-.50,1.00),(x*1.1,-.56,.92),(x*1.25+.03,-.50,.98-l),9),[.07,.085,.09,.085,.075,.06,.042,.024,.006],M['hairA'],hd,10,flat=.6)
    else:   # short, grey, neat
        def cap(v): v.z=max(v.z,-.40+.86*sm(.10,-.55,v.y)); return v
        blob((.492,.458,.555),M['hairB'],hd,(0,.022,.535),n=2.65,f=cap,k=5)
        for row,(y0,z0,n_) in enumerate(((-.43,.93,9),(-.30,1.04,8),(-.12,1.09,7))):   # combed back in broad locks
            for i in range(n_): x=(-.36+.72*i/(n_-1))*(1-.08*row); r=random.uniform(.075,.10); q=random.uniform(-.03,.05); tube(bez((x,y0,z0-abs(x)*.16),(x+q,y0+.0,z0+.12-abs(x)*.12),(x*1.02+q,y0+.20,z0+.17-abs(x)*.2),(x*1.05+q*2,y0+.40,z0+.07-abs(x)*.25),9),[r*.35,r*.75,r,r*1.05,r,r*.9,r*.7,r*.45,r*.12],M['hairB'],hd,10,flat=.6)
        for s in(-1,1): blob((.05,.12,.17),M['hairB'],hd,(s*.475,-.06,.50),n=2.6)   # sideboards
        for s in(-1,1): tube(bez((s*.17,-.485,.40),(s*.23,-.475,.36),(s*.255,-.46,.28),(s*.24,-.44,.20),8),[.006,.012,.013,.013,.013,.012,.010,.004],M['lipB'],hd,8)
    # body
    coat=M['jacket' if A else 'tweed']
    def chest(v): v.x*=lerp(.86,1.08,sm(-1,.55,v.z))*lerp(1,.80,sm(.55,1,v.z)); return v
    W=(.50,.33,.52) if A else (.60,.39,.56); blob(W,coat,body,(0,.03,-.54),n=2.8,f=chest,k=5)
    if A:
        def bib(v): v.x*=lerp(.12,1,sm(-1,.9,v.z)); return v
        blob((.20,.06,.34),M['shirt'],body,(0,-.268,-.36),(-.10,0,0),n=3.4,f=bib); blob((.060,.03,.31),M['tie'],body,(0,-.338,-.42),(-.10,0,0),n=3,f=lambda v:V((v.x*lerp(1.25,.62,sm(-.9,.9,v.z)),v.y,v.z))); blob((.062,.045,.05),M['tie'],body,(0,-.318,-.105),n=2.8)
        for s in(-1,1):
            blob((.115,.045,.075),M['shirt'],body,(s*.115,-.225,-.075),(.5,s*.5,s*.55),n=3); tube(bez((s*.20,-.16,-.06),(s*.25,-.33,-.22),(s*.17,-.40,-.45),(s*.03,-.38,-.72),10),[.05,.065,.075,.08,.08,.075,.066,.055,.045,.03],coat,body,12,flat=.45)
        tube(bez((-.36,-.05,-.06),(-.28,-.42,-.18),(.05,-.52,-.55),(.42,-.32,-.90),14),.052,M['strap'],body,12,flat=.4)
    else:
        for s in(-1,1): tube(bez((s*.24,-.16,-.10),(s*.30,-.38,-.28),(s*.20,-.47,-.55),(s*.03,-.44,-.85),10),[.06,.08,.09,.095,.095,.09,.08,.066,.055,.04],coat,body,12,flat=.45)
        def wrap(p,a,b): k=1+.10*math.sin(a*3+.6); return V((p.x*k,p.y*.92*k,p.z*1.05+.05*math.sin(a+1)-.05*math.cos(2*a)))
        torus(.32,.150,M['scarf'],body,(0,-.01,-.02),(.10,0,0),f=wrap,seg=64); torus(.30,.135,M['scarf'],body,(0,-.01,.14),(-.12,.14,0),f=wrap,seg=64)
        tube(bez((.12,-.36,-.05),(.16,-.54,-.18),(.17,-.52,-.45),(.13,-.50,-.80),12),[.10,.12,.125,.125,.125,.125,.125,.125,.128,.13,.13,.12],M['scarf'],body,16,flat=.42)
        for i in range(6): tube([(.03+.042*i,-.50,-.82),(.025+.044*i,-.50,-.93)],.017,M['scarf'],body,8)
    R['M']=M; R['coat']=coat; R['skin']=skin; R['A']=A; R['arms']={}; return R
def arm(R,side,elbow,wrist,turn=(0,0,0),fist=1,wand=0,key=None,point=None):
    """a bent sleeve with a cuff and a hand; positions from the neck"""
    b=R['body']; A=R['A']; x=(.50 if A else .60)*side; g=empty('arm',b); sh=V((x*.93,.02,-.22)); el=V(elbow); wr=V(wrist); n=[sh,sh.lerp(el,.5),el*.96+(sh+wr)*.02,el.lerp(wr,.5),wr]; pts=bez(n[0],sh.lerp(el,.75),el.lerp(wr,.25),wr,12); r=.135 if A else .16
    tube(pts,[r*1.18,r*1.12,r*1.05,r,r*.98,r*.96,r*.95,r*.95,r*.96,r*.98,r*1.02,r*1.06],R['coat'],g,18); d=(pts[-1]-pts[-2]).normalized(); tube([wr-d*.005,wr+d*.05],r*.86,R['M']['shirt'],g,18)
    h=hand(g,R['skin'],fist,-side); h.location=wr+d*.15; h.rotation_mode='QUATERNION'; h.rotation_quaternion=d.to_track_quat('Z','Y')@Euler(turn).to_quaternion()
    if point: X=-V(point).normalized(); Y=d.cross(X).normalized(); Z=X.cross(Y); h.rotation_quaternion=Matrix((X,Y,Z)).transposed().to_quaternion()
    h.scale=(1.12,)*3 if A else (1.25,)*3
    if wand: w=tube([(.24,-.10,.035),(-.10,-.10,.035),(-.62,-.10,.035)],[.034,.027,.011],R['M']['wood'],h,12); blob((.03,.03,.03),R['M']['brass'],h,(.02,-.10,.035)); R['tip']=empty('tip',h,(-.64,-.10,.035))
    R['arms'][key or side]=g; return h
def feel(R,open=.1,wide=1,lid=.15,low=.05,look=(0,0),brow=0,tilt=0,smile=0):
    """open 0..1.6, lid 0 wide..1 shut, brow height, tilt >0 angry <0 afraid"""
    m=R['mouth']; m.scale=(wide*lerp(1,.86,min(open,1)),1,max(.10,open)); m.location.z=(.245 if R['A'] else .235)-.03*max(0,open-.5)
    for k in R['smile']: k.value=smile
    for i,s in enumerate((-1,1)):
        R['eyes'][i].rotation_euler=(-look[1],0,look[0]); R['lids'][i].rotation_euler=(lerp(-.62,.95,lid),0,0); R['low'][i].rotation_euler=(lerp(.62,-.35,low),0,0); b=R['brows'][i]; b.location.z=(.845 if R['A'] else .815)+brow; b.rotation_euler=(0,-s*tilt,0)
