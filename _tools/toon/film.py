"""film.py SHOT MODE [from to] : one shot of the crash film. MODE rough (small, every 6th picture) or full. Everything is worked out from the time alone, so a shot can be rendered in parts."""
import sys,time; sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools/toon')
from people import *; import beast,coach as CO,sky
FPS=24; LEN={1:92,2:50,3:58,4:36,5:52,6:50,7:46,8:22,9:108}
A=sys.argv[sys.argv.index('--')+1:]; SH=int(A[0]); MODE=A[1]; N=LEN[SH]; ART='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Voice/'
def nz(t,s=0): return noise.noise(V((t,s*7.7,s*3.3)))
def talk(name,start):
    L=[l.split('\t') for l in open(ART+name+'.tsv').read().split('\n') if '\t' in l]; T=[(float(a)+start,b.strip()) for a,b in L]; S=dict(A=(.10,1),B=(.30,1.05),C=(.62,1),D=(1.15,.98),E=(.78,.78),F=(.38,.58),G=(.24,1),H=(.55,.95),X=(.10,1))
    def f(t):
        v=[0,0]; w=0
        for i,(a,b) in enumerate(T):
            e=T[i+1][0] if i+1<len(T) else a+.1; o=max(0,min(e,t+.055)-max(a,t-.055)); v[0]+=S.get(b,(.1,1))[0]*o; v[1]+=S.get(b,(.1,1))[1]*o; w+=o
        return (v[0]/w,v[1]/w) if w>1e-6 else (.10,1)
    return f
wipe(); M=look(); s=setup(1280,720,40); H=SH>=8 or SH==7
if SH==9: world((.16,.28,.62),(.62,.62,.80),(1,.62,.36),1.0); sun((.75,.62,-.42),(1,.66,.34),6.0,.03); sun((-.6,.5,-.35),(.45,.50,1),1.3)
else: world((.045,.20,.66),(.28,.56,.95),(1,.70,.45),1.05); sun((.62,.62,-.52),(1,.80,.52),6.2,.03); sun((-.8,-.6,-.10),(.55,.50,1),1.8)
C=CO.coach(); st=person(M,'A'); pr=person(M,'B'); cr=C['root']
for r,x in((st,.70),(pr,-.70)): r['root'].parent=cr; r['root'].location=(x,.20,.52); r['root'].scale=(.98,)*3
lamp((0,-1.2,1.55),(1,.74,.45),26,.5,cr); lamp((0,-3.0,1.2),(1,.86,.70),85,1.2,cr)
if SH in(6,): arm(st,-1,(-.92,-.2,-.35),(-.88,-.55,.10),fist=0,turn=(0,0,.3)); arm(st,1,(.92,-.2,-.35),(.88,-.55,.10),fist=0,turn=(0,0,-.3))
elif SH==9: arm(st,-1,(-.80,-.3,-.55),(-.42,-.92,-.22)); arm(st,1,(.92,-.2,-.30),(.62,-.42,.28),fist=0)
else: arm(st,-1,(-.80,-.3,-.62),(-.35,-.98,-.36)); arm(st,1,(.80,-.3,-.62),(.35,-.98,-.36))
if SH==4: ph=arm(pr,-1,(-1.0,-.40,-.50),(-.72,-.95,-.05),wand=1,point=(-.22,-.40,.9)); arm(pr,1,(.78,-.2,-.70),(.45,-.90,-.46))
else: ph=arm(pr,-1,(-.95,-.2,-.55),(-.62,-.90,-.10),wand=1,turn=(0,0,.75)); arm(pr,1,(.78,-.2,-.70),(.45,-.90,-.46))
DR=beast.dragon() if SH in(2,3,5,7) else None
if DR: DR['root'].scale=(1.5,)*3
G=V((0,0,0)); GR=None
if SH in(1,2,3,4,5,6): sky.stage(SH)
CAM=camera(); cam=CAM.data; cam.dof.use_dof=True; pool=[]
def objcol(m,strength=0,soft=0):
    """paint or light whose colour comes from the object, so every puff can cool down by itself"""
    n=m.node_tree.nodes; l=m.node_tree.links; o=n.new('ShaderNodeObjectInfo')
    if strength:
        for q in n:
            if q.type=='EMISSION': l.new(o.outputs['Color'],q.inputs[0]); q.inputs[1].default_value=strength
    else: l.new(o.outputs['Color'],n['Principled BSDF'].inputs['Base Color'])
    return m
def ball(seed): random.seed(seed); return lambda v: v*(1+.30*noise.noise(v*1.7+V((seed*3.1,0,0)))+.10*noise.noise(v*4+V((0,seed,0))))
def puffs(k,mat,name):
    B=[blob((1,1,1),mat,n=2,f=ball(i),k=3,name=name) for i in range(4)]; L=[]
    for i in range(k): o=link(D.objects.new(name,B[i%4].data)); o.location=(0,0,-900); L.append(o); pool.append(o)
    for b in B: D.objects.remove(b)
    return L
def flamepaint():
    """hot yellow in the middle, the puff's own colour outside, soft see-through edge"""
    m=D.materials.new('flame'); m.use_nodes=True; n=m.node_tree.nodes; l=m.node_tree.links; n.clear(); o=n.new('ShaderNodeOutputMaterial'); e=n.new('ShaderNodeEmission'); i=n.new('ShaderNodeObjectInfo'); w=n.new('ShaderNodeLayerWeight'); w.inputs[0].default_value=.5; c=n.new('ShaderNodeMix'); c.data_type='RGBA'; hot=n.new('ShaderNodeVectorMath'); hot.operation='MULTIPLY'; hot.inputs[1].default_value=(1.25,2.0,1.6); l.new(i.outputs['Color'],hot.inputs[0]); l.new(hot.outputs[0],c.inputs[6]); l.new(i.outputs['Color'],c.inputs[7]); f=n.new('ShaderNodeMapRange'); f.inputs[1].default_value=0; f.inputs[2].default_value=.55; l.new(w.outputs['Facing'],f.inputs[0]); l.new(f.outputs[0],c.inputs[0]); l.new(c.outputs[2],e.inputs[0]); e.inputs[1].default_value=1.9
    r=n.new('ShaderNodeMapRange'); r.interpolation_type='SMOOTHSTEP'; r.inputs[1].default_value=.30; r.inputs[2].default_value=.98; r.inputs[3].default_value=.92; r.inputs[4].default_value=0; l.new(w.outputs['Facing'],r.inputs[0]); t=n.new('ShaderNodeBsdfTransparent'); x=n.new('ShaderNodeMixShader'); l.new(r.outputs[0],x.inputs[0]); l.new(t.outputs[0],x.inputs[1]); l.new(e.outputs[0],x.inputs[2]); l.new(x.outputs[0],o.inputs[0]); return m
FL=puffs(210,flamepaint(),'flame') if SH==3 else []
SM=puffs({3:40,7:110,8:170,9:70,5:26}.get(SH,0),objcol(paint('smoke',(.5,.5,.5),.95,sss=.3)),'smoke') if SH in(3,5,7,8,9) else []
for m in [D.materials.get('smoke')]:   # soft edges, so it is dust and not stone
    if not m: continue
    n=m.node_tree.nodes; l=m.node_tree.links; o=[q for q in n if q.type=='OUTPUT_MATERIAL'][0]; w=n.new('ShaderNodeLayerWeight'); w.inputs[0].default_value=.5; r=n.new('ShaderNodeMapRange'); r.interpolation_type='SMOOTHSTEP'; r.inputs[1].default_value=0; r.inputs[2].default_value=.92; r.inputs[3].default_value=.62; r.inputs[4].default_value=0; l.new(w.outputs['Facing'],r.inputs[0]); t_=n.new('ShaderNodeBsdfTransparent'); x_=n.new('ShaderNodeMixShader'); l.new(r.outputs[0],x_.inputs[0]); l.new(t_.outputs[0],x_.inputs[1]); l.new(n['Principled BSDF'].outputs[0],x_.inputs[2]); l.new(x_.outputs[0],o.inputs[0]); s.cycles.transparent_max_bounces=8; oi=[q for q in n if q.type=='OBJECT_INFO'][0]; l.new(oi.outputs['Color'],n['Principled BSDF'].inputs['Emission Color']); n['Principled BSDF'].inputs['Emission Strength'].default_value=.38
def _r(): pass
def ramp(L,x):
    x=max(L[0][0],min(L[-1][0],x))
    for (a,p),(b,q) in zip(L,L[1:]):
        if x<=b: k=(x-a)/(b-a) if b>a else 0; return tuple(lerp(u,v,k) for u,v in zip(p,q))
    return L[-1][1]
HOT=[(0,(1,.62,.14)),(.2,(1,.40,.04)),(.5,(1,.16,.008)),(.8,(.62,.045,.004)),(1,(.16,.015,.008))]
# ---- the shield
SHD=None
if SH in(4,5):
    m=glow('shield',(.05,.35,1),2.6,(.45,.9,1),alpha=True); n=m.node_tree.nodes; l=m.node_tree.links; em=[q for q in n if q.type=='EMISSION'][0]; mx=[q for q in n if q.type=='MIX_SHADER'][0]; tc=n.new('ShaderNodeTexCoord'); vo=n.new('ShaderNodeTexVoronoi'); vo.feature='DISTANCE_TO_EDGE'; vo.inputs['Scale'].default_value=3.4; l.new(tc.outputs['Object'],vo.inputs['Vector']); lt=n.new('ShaderNodeMath'); lt.operation='LESS_THAN'; lt.inputs[1].default_value=0; l.new(vo.outputs[0],lt.inputs[0]); mxx=n.new('ShaderNodeMath'); mxx.operation='MAXIMUM'
    old=mx.inputs[0].links[0].from_socket; ed=n.new('ShaderNodeMapRange'); ed.inputs[3].default_value=.035 if SH==4 else .09; ed.inputs[4].default_value=.92; l.new(old,ed.inputs[0]); l.new(ed.outputs[0],mxx.inputs[0]); l.new(lt.outputs[0],mxx.inputs[1])
    e2=n.new('ShaderNodeEmission'); e2.inputs[0].default_value=(.75,.97,1,1); e2.inputs[1].default_value=7; m2=n.new('ShaderNodeMixShader'); l.new(lt.outputs[0],m2.inputs[0]); l.new(em.outputs[0],m2.inputs[1]); l.new(e2.outputs[0],m2.inputs[2]); tr=[q for q in n if q.type=='BSDF_TRANSPARENT'][0]
    for i in(1,2): 
        for k in list(mx.inputs[i].links): l.remove(k)
    l.new(mxx.outputs[0],mx.inputs[0]); l.new(tr.outputs[0],mx.inputs[1]); l.new(m2.outputs[0],mx.inputs[2]); CRK=lt.inputs[1]
    SHD=blob((1,1,1),m,cr,(0,0,.35),n=2,k=5); SHD.visible_shadow=False
SHARD=[]
if SH==5:
    random.seed(3); g=glow('shard',(.12,.5,1),4,(.7,.97,1))
    for i in range(80):
        d=V((random.gauss(0,1),random.gauss(0,1),random.gauss(0,1))).normalized(); o=mesh('shard',[(random.uniform(.6,1.3)*math.cos(a)*.30,random.uniform(.6,1.3)*math.sin(a)*.30,z) for z in(-.02,.02) for a in(0,2.1,4.2)],[(0,1,2),(5,4,3),(0,3,4,1),(1,4,5,2),(2,5,3,0)],g,smooth=False); SHARD.append((o,d,V((random.uniform(-9,9),random.uniform(-9,9),random.uniform(-9,9))),random.uniform(.7,1.5))); pool.append(o)
CHIP=[]
if SH in(5,7,8):
    random.seed(4)
    for i in range(46): o=box((random.uniform(.10,.22),random.uniform(.4,1.0),random.uniform(.05,.10)),C['M']['red' if i%3 else 'dark'] if i%5 else C['M']['gold'],bevel=.02); CHIP.append((o,V((random.gauss(0,1),random.gauss(0,1),random.gauss(.5,.8))),V((random.uniform(-8,8),random.uniform(-8,8),random.uniform(-8,8))))); pool.append(o)
# ---- the ruins
def ground(x,y): r=math.hypot(x,y); return .9*nz(x*.06,1+y*.05)+.35*noise.noise(V((x*.2,y*.2,4)))+(r*r*.0016 if r<60 else 5.8+(r-60)*.15)-1.35*math.exp(-(r/3.6)**2)*(1 if SH==9 else 0)+(.55*math.exp(-((r-4.6)/1.3)**2) if SH==9 else 0)
def ruins():
    gm=paint('grass',(.13,.24,.035),.85,top=(.24,.36,.06),under=(.05,.11,.03),bump=.5,bscale=1.2,spots=.35); K=170; S=1.0; vs=[]
    for i in range(K):
        for j in range(K): x,y=(i-K/2)*S,(j-K/2)*S; vs.append((x,y,ground(x,y)))
    mesh('land',vs,[(i*K+j,(i+1)*K+j,(i+1)*K+j+1,i*K+j+1) for i in range(K-1) for j in range(K-1)],gm)
    sm_=paint('stone',(.40,.35,.33),.8,top=(.66,.58,.48),under=(.20,.16,.20),bump=.35,bscale=3,spots=1.5); random.seed(12)
    def stone(p,sz,rz=0,rx=0): o=blob((sz[0]/2,sz[1]/2,sz[2]/2),sm_,n=5.5,k=3,f=lambda v:v*(1+.05*noise.noise(v*2+V((p[0],p[1],p[2]))))); o.location=p; o.rotation_euler=(rx,random.uniform(-.04,.04),rz+random.uniform(-.07,.07)); return o
    def pillar(x,y,h,w=1.9):
        z=ground(x,y)-.3; stone((x,y,z+.35),(w*1.35,w*1.35,.9)); z+=.8
        while z<h: q=random.uniform(.75,1.05); stone((x+random.uniform(-.06,.06),y,z+q/2),(w*random.uniform(.92,1.06),w,q)); z+=q
        return z
    ay=16; a=pillar(-4.2,ay,7.2); b=pillar(4.2,ay,7.2); stone((-4.2,ay,a+.3),(2.5,2.3,.6)); stone((4.2,ay,b+.3),(2.5,2.3,.6))
    for i in range(11):
        th=pi*(i+.5)/11
        if i in(3,4): continue
        o=stone((math.cos(th)*4.2,ay,8.3+math.sin(th)*4.4),(1.5,1.9,1.22)); o.rotation_euler=(0,-th,0)
    for x,y,h in((-10.5,18,5.0),(-15.5,20,3.2),(10.5,18.5,6.0),(15.5,21,2.4),(-19,14,1.6),(12.5,10,1.9)): pillar(x,y,h,1.7)
    for x0,x1,y,h in((-15,-6,18.6,2.6),(6,15,19.0,3.2)):
        for r in range(int(h/.8)):
            x=x0+(r%2)*.6
            while x<x1-(r*.9): w=random.uniform(1.1,1.7); stone((x+w/2,y,ground(x,y)+.4+r*.8),(w,1.2,.82)); x+=w
    for i in range(30):
        a=random.random()*6.28; r=random.uniform(7,24); x,y=math.cos(a)*r,math.sin(a)*r+3; q=random.uniform(.35,1.1)
        if y>-14 and not(abs(x)<6 and y<-3): stone((x,y,ground(x,y)+q*.25),(q*1.5,q*1.1,q),random.random()*3,random.uniform(-.4,.4))
    tm=paint('trunk',(.16,.075,.04),.8,bump=.4,bscale=4); lf=paint('leaf',(.80,.30,.03),.7,sss=.3,top=(1,.52,.08),under=(.42,.09,.02),bump=.6,bscale=2.2)
    for x,y,k in((-13,11,1.25),(17,13,1.5),(-22,24,1.8),(24,27,1.9),(0,34,1.7),(-9,29,1.4)):
        z=ground(x,y); tube(bez((x,y,z-.3),(x+.3*k,y,z+1.5*k),(x-.4*k,y,z+2.6*k),(x+.1,y,z+4*k),8),[.5*k,.4*k,.34*k,.3*k,.27*k,.24*k,.2*k,.14*k],tm,seg=12)
        for i in range(9): a=i*2.4; r=.5+1.3*(i/9); s_=random.uniform(1.0,1.5)*k; blob((s_,s_,s_*.85),lf,loc=(x+math.cos(a)*r*k,y+math.sin(a)*r*k,z+(4.3+1.5*(1-i/9))*k),n=2.1,f=ball(i+int(k*10)),k=4)
    tuft=[]
    for i in range(3):
        L=[tube(bez((0,0,-.05),(math.cos(a)*.05,math.sin(a)*.05,.2),(math.cos(a)*.14,math.sin(a)*.14,.34),(math.cos(a)*.27,math.sin(a)*.27,.38+.1*random.random()),5),[.045,.042,.034,.022,.005],None,seg=6) for a in[k*.9+i for k in range(7)]]; bpy.context.view_layer.update(); b=bmesh.new()
        for o in L: b.from_mesh(o.data)
        m=D.meshes.new('tuft'); b.to_mesh(m); b.free(); m.materials.append(gm); m.polygons.foreach_set('use_smooth',[True]*len(m.polygons)); tuft.append(m); [D.objects.remove(o) for o in L]
    for i in range(2600):
        a=random.random()*6.28; r=2+30*random.random()**.75; x,y=math.cos(a)*r,math.sin(a)*r-2
        if SH==9 and math.hypot(x,y)<5.6: continue
        o=link(D.objects.new('tuft',random.choice(tuft))); o.location=(x,y,ground(x,y)); o.rotation_euler=(0,0,random.random()*6); o.scale=(random.uniform(.8,1.7),)*3
    cl=[sky.cloudmesh(i) for i in range(3)]; ms=[sky.mountain(i) for i in range(2)]
    for q in cl+ms: q.location=(0,0,-900)
    for i,(x,y,k,h) in enumerate(((-70,150,60,55),(60,190,75,75),(-10,240,90,85),(130,130,55,50),(-140,110,60,60))): sky.copy(ms[i%2],(x,y,-6),(k,k,h),i*1.3)
    for i in range(12): sky.copy(cl[i%3],(random.uniform(-110,110),random.uniform(125,200),random.uniform(26,62)),random.uniform(6,13),random.random()*6)
if SH in(7,8,9): ruins()
# ---- how things move
V0=15
def fins(t,k=1,w=9):
    for i,(g,s_) in enumerate(C['fins']): g.rotation_euler=(0,-s_*(.10+.26*k*math.sin(t*w+i*.5)),0)
def ride(t,base,v=V0,sway=1,roll=0,pitch=0,yaw=0,jolt=0,dx=0,dz=0):
    p=V(base)+V((dx+.25*sway*math.sin(t*1.7),-v*t,dz+.22*sway*math.sin(t*2.6+1)))+V((nz(t*17,1),nz(t*17,2),nz(t*17,3)))*jolt
    cr.location=p; cr.rotation_euler=(pitch+.05*sway*math.sin(t*2.6+.3)+nz(t*15,4)*jolt*.5,roll+.07*sway*math.sin(t*1.7+.5)+nz(t*15,5)*jolt*.5,yaw+nz(t*13,6)*jolt*.3)
    C['lantern'].rotation_euler=(.35*math.sin(t*4),.45*math.sin(t*3.3+1)*max(sway,jolt*2),0); fins(t)
    for i,(g,sp) in enumerate(C['wheels']): sp.rotation_euler=(-t*5,0,0)
    for r,k in((st,1),(pr,.6)): r['root'].location.z=.52+.035*k*math.sin(t*5.2+k)+abs(nz(t*12,8+k))*jolt*.4; r['body'].rotation_euler=(.03*math.sin(t*2.3+k),-.10*roll-.06*math.sin(t*1.7+k),0)
    return p
def heads(sr,pr_): st['head'].rotation_euler=sr; pr['head'].rotation_euler=pr_
def blink(t,L): return max([1-min(1,abs(t-x)/.09) for x in L]+[0])
def flap(t,w=5.5): return .85*math.sin(t*w)
def look_from(p,at,to,lens,focus=None,roll=0,stop=2.8,shake=0,t=0):
    at=V(at)+V((nz(t*9,20),nz(t*9,21),nz(t*9,22)))*shake; to=V(to)+V((nz(t*11,23),nz(t*11,24),nz(t*11,25)))*shake; aim(CAM,p+at,p+to,roll); cam.lens=lens; cam.dof.focus_distance=focus or (V(at)-V(to)).length; cam.dof.aperture_fstop=stop
def putd(p,rot,**k): DR['root'].location=p; DR['root'].rotation_euler=rot; beast.fly(DR,**k); bpy.context.view_layer.update()
def smoke_at(o,p,sz,col,seed): o.location=p; o.scale=(max(.001,sz),)*3; o.rotation_euler=(seed*1.3,seed*2.1+sz*.4,seed); o.color=(*col,1)
T1=talk('s_see',.75-(LEN[1]/24 if SH==2 else 0)); T3=talk('s_fire',.10); T4=talk('headdown',.12); T6=talk('s_scream',.05); T5=talk('holdon',1.15); T9=talk('s_okay',1.85)
def pose(t):
    u=t/(N/FPS)
    if SH==1:
        p=ride(t,(0,60,3.0),12,1,roll=.10*math.sin(t*.8)); o,w=T1(t); heads((-.10,.08*math.sin(t*1.2),lerp(-.60,.10,sm(1.6,2.6,t))),(.03,-.04,.42*sm(.4,1.1,t)*(1-.4*sm(2.8,3.4,t))))
        feel(st,max(o,.34 if t<.7 or t>3.55 else .16),w*1.05,.0+.95*blink(t,(1.1,2.9)),.16,(.25*math.sin(t*1.4),.08),.06,-.06,smile=.85); feel(pr,.13,1.05,.24+.7*blink(t,(1.9,)),.34,(.3,0),.0,-.04,smile=.7)
        q=sm(0,.72,u); a=V((-8.5,-10.5,3.2)).lerp(V((-1.0,-6.6,1.35)),q); look_from(p,a,V((0,0,.6)).lerp(V((.28,0,.95)),q),lerp(30,40,q),t=t,shake=.03,stop=lerp(8,2.8,q))
    if SH==2:
        j=.25*sm(.75,1.1,t); p=ride(t,(0,90,3),14,1-.5*u,jolt=j); k=sm(.75,1.15,t); heads((lerp(-.05,.10,k),.05,lerp(.1,-.25,k)),(lerp(.02,-.05,k),0,lerp(.2,.30,k))); o,w=T1(t); feel(st,lerp(o,1.25,k),lerp(w,1,k),lerp(.12,0,k),0,(lerp(0,.35,k),.12*k),.05*k,lerp(-.1,-.38,k)); feel(pr,lerp(.12,.55,k),.95,lerp(.28,.0,k),lerp(.3,.05,k),(lerp(0,-.35,k),.1*k),.03*k,.22*k)
        z=lerp(-13,2.2,sm(.15,1.15,t)); putd(p+V((3.4+.5*math.sin(t),lerp(15,9.5,sm(.3,1.9,t)),z-.6)),(lerp(-.9,-.02,sm(.3,1.2,t)),.12*math.sin(t*2),.0),flap=flap(t,6),neck=(lerp(.5,-.15,sm(.6,1.3,t)),.1*math.sin(t*3)),tail=(.3,.4*math.sin(t*2)),jaw=.12+.78*sm(.85,1.15,t),claws=.4,head=(.55*sm(.6,1.2,t),0,-.25+.12*math.sin(t*14)*sm(1,1.2,t)))
        look_from(p,(1.2,lerp(-6.2,-7.4,u),lerp(.75,.35,u)),(.9*sm(.5,1.3,t),0,lerp(1.0,1.9,sm(.5,1.3,t))),lerp(36,27,u),focus=lerp(6.6,7.6,u),shake=.02+j*.35,t=t,stop=4)
    if SH==3:
        dod=sm(.55,1.05,t)*(1-sm(1.85,2.4,t)); p=ride(t,(0,130,4),17,.6,roll=-.62*dod+.12*math.sin(t*5)*(1-dod),dx=3.1*dod,dz=-.7*dod,jolt=.12+.2*dod); o,w=T3(t); g=sm(1.15,1.4,t); heads((0,.10,lerp(-.35,0,g)),(0,0,.2)); feel(st,max(o,1.2*g),w,.0,.0,(0,.05),.05,-.36); feel(pr,.4+.4*g,.9,.05,.05,(0,0),-.02,.30)
        dp=p+V((-1.6-2.2*dod,11.5,2.7)); putd(dp,(.06,.10*math.sin(t*3),0),flap=flap(t,6),neck=(-.55,.15-.2*dod),tail=(.3,.4*math.sin(t*2)),jaw=.12+.70*sm(.45,.62,t)*(1-sm(1.65,1.9,t)),claws=.3,head=(.86,0,-.06))
        look_from(p,(-2.6-1.2*dod,-8.6,1.1),(.2+.4*dod-1.2,0,2.1),25,focus=9,shake=.05+.10*dod,t=t,stop=5.6,roll=.10*dod); return
    if SH==4:
        p=ride(t,(0,170,4),15,.5,jolt=.16); o,w=T4(t); up=sm(.30,.62,t); heads((.10,0,.10+.15*up),(lerp(.10,-.10,up),.03,-.12)); feel(pr,max(o,.0),w*.95,lerp(.22,.04,up),.12,(-.12,-.05),-.045,.36); feel(st,.7,.95,.02,.02,(-.4,0),.05,-.36)
        g=pr['arms'][-1]; sh_=V((-.56,.02,-.22)); R_=Euler((lerp(.85,0,up)-.12*math.exp(-((t-.72)/.08)**2),0,0)).to_matrix().to_4x4(); m=Matrix.Translation(sh_)@R_@Matrix.Translation(-sh_); g.location=m.to_translation(); g.rotation_euler=m.to_euler()
        k=sm(.62,1.0,t); SHD.scale=[max(.001,k*q) for q in(4.2,5.6,3.6)]; GLW.data.energy=500*math.exp(-((t-.72)/.10)**2)+120*k; bpy.context.view_layer.update(); SPK.scale=(max(.001,(.04+.05*math.exp(-((t-.72)/.09)**2))*sm(.35,.6,t)),)*3
        look_from(p,(-1.65,lerp(-4.5,-4.0,u),1.05),(-.62,0,lerp(.86,1.05,u)),44,focus=4.0,shake=.05,t=t,stop=2.8)
    if SH==5:
        hit=.55; brk=1.02; a=math.exp(-max(0,t-hit)*5)*(t>hit); b=math.exp(-max(0,t-brk)*3)*(t>brk); p=ride(t,(0,215,5),15,.4,jolt=.10+.5*a+1.0*b,roll=.12*a-.62*sm(brk,brk+.9,t),pitch=.18*a+.35*sm(brk,brk+.9,t),dz=-.5*a-3.2*sm(brk+.05,brk+1.15,t)); o,w=T5(t); heads((.1,0,-.2),(.05,0,.15)); feel(st,1.2,1,0,0,(0,.2),.05,-.38); feel(pr,max(o,.5),w,.05,.05,(0,.1),-.03,.34)
        e=sm(.10,hit,t); gone=sm(brk+.25,brk+1.2,t); putd(p+V((1.0,lerp(11,6.1,e)+.5*a-1.1*sm(brk-.12,brk,t)+7*gone,lerp(6.5,3.7,e)-.5*sm(brk-.12,brk,t)+4.5*gone)),(lerp(-.1,-.42,e)+.25*sm(brk-.12,brk,t)-.2*gone,0,.10),flap=lerp(.9,-.5,e)+.4*math.sin(t*8)*(t>hit),neck=(-.25,0),tail=(.2,.4*math.sin(t*3)),jaw=.25+.5*sm(.3,.6,t),claws=lerp(.2,1.0,e)-.55*sm(brk-.12,brk+.05,t),head=(.95,0,0))
        on=t<brk; SHD.scale=(3.5,3.9,3.1) if on else (.001,)*3; CRK.default_value=.0 if t<hit else lerp(.008,.030,sm(hit,brk,t)); GLW.data.energy=1400*math.exp(-((t-hit)/.05)**2)+3000*math.exp(-((t-brk)/.06)**2)
        for o_,d,sp,v in SHARD:
            q=t-brk
            if q<0: o_.location=(0,0,-900); continue
            o_.location=P0(brk)+V((d.x*3.4,d.y*3.8,d.z*3.0+.35))+d*(9*v*q)*(1-.25*q)+V((0,-V0*q*.75,-3*q*q)); o_.rotation_euler=sp*q; o_.scale=(max(.001,1.25*(1-sm(.5,1.0,q))),)*3
        for i,(o_,d,sp) in enumerate(CHIP):
            q=t-brk-.03
            if q<0: o_.location=(0,0,-900); continue
            o_.location=P0(brk)+V((-.8,.6,.5))+V((d.x*3.4-1,d.y*3-V0*q*0,d.z*3.6))*q+V((0,-V0*q*.80,-5*q*q)); o_.rotation_euler=sp*q
        q=t-brk
        g,sp=C['wheels'][2]
        if q>0: g.location=(-1.86-3.6*q,.98+3.4*q,-.90+3.2*q-5.5*q*q); g.rotation_euler=(q*5,q*7,q*3); C['canopy'].rotation_euler=(-.10*b,.16*sm(0,.2,q),.05); f=C['fins'][1][0]; f.location=(-1.62-2.6*q,1.15+4.4*q,-.15+2.5*q-4*q*q); f.rotation_euler=(q*4,q*6,0)
        look_from(p*1,(-10.2,-5.4+1.0*u,1.5),(.1,2.0,2.75-1.2*sm(brk,brk+1,t)),25,shake=.05+.8*a+1.1*b,t=t,stop=8)
    if SH==6:
        p=ride(t,(0,250,8),16,0,jolt=.42,roll=.55*math.sin(t*3.1)+.3,pitch=.35,dz=-4*t); o,w=T6(t); heads((-.16-.10*min(1,o),.12*math.sin(t*9),.38+.06*nz(t*8,40)),(.16,-.06,-.30)); feel(st,o*1.42+.05,w*1.05,0,0,(-.30,.05),.07,-.44,smile=-.35); feel(pr,.45,.95,.10,.2,(.25,0),-.03,.24)
        q=cr.matrix_basis if 0 else Matrix.Translation(cr.location)@cr.rotation_euler.to_matrix().to_4x4(); a=q@V((lerp(.62,.70,u)+.3,lerp(-3.5,-2.75,u),1.12)); b_=q@V((.60,.1,1.10)); aim(CAM,a+V((nz(t*12,50),0,nz(t*12,51)))*.10,b_,-.35*math.sin(t*3.1)-.2); cam.lens=38; cam.dof.focus_distance=(a-b_).length-.35; cam.dof.aperture_fstop=2.4
        for i,(g,sp) in enumerate(C['wheels'][2:3]): g.location=(0,0,-800)
        C['fins'][1][0].location=(0,0,-800)
    if SH==7:
        k=t/(N/FPS); land=V((0,2,0)); start=V((-31,33,30)); e=min(1,max(0,k)); p=start.lerp(land,e); p.z=lerp(start.z,.6,e**1.55); cr.location=p; cr.rotation_euler=(.55+.35*math.sin(t*2),t*3.3,-.45+t*.5); fins(t,1.4,15); heads((0,.1,0),(0,0,0)); feel(st,1.4,1,0,0,(0,0),.06,-.4); feel(pr,.8,.95,0,.05,(0,0),.02,.2); C['wheels'][2][0].location=(0,0,-800); C['fins'][1][0].location=(0,0,-800); C['canopy'].rotation_euler=(-.1,.16,.05)
        putd(start+V((9+7*t,14+3*t,2+4*t)),(-.4,-.3,-.9),flap=flap(t,5),neck=(-.4,-.3),tail=(.3,.3),jaw=.5)
        for i,o_ in enumerate(SM):
            b=i/len(SM)*(N/FPS); q=t-b
            if q<0: o_.location=(0,0,-900); continue
            e_=min(1,b/(N/FPS)); c0=start.lerp(land,e_); c0.z=lerp(start.z,.6,e_**1.55); smoke_at(o_,c0+V((nz(i,60)*.9,nz(i,61)*.9,.6+1.3*q)),.35+1.15*q**.6,ramp([(0,(.9,.35,.08)),(.12,(.16,.13,.14)),(1.5,(.36,.33,.38))],q),i)
        for i,(o_,d,sp) in enumerate(CHIP):
            b=.1+i*.035; q=t-b
            if q<0 or i>34: o_.location=(0,0,-900); continue
            e_=min(1,b/(N/FPS)); c0=start.lerp(land,e_); c0.z=lerp(start.z,.6,e_**1.55); o_.location=c0+d*1.6*q+V((3*q,-5*q,-4*q*q)); o_.rotation_euler=sp*q
        a=V((6.2,-13.5,2.1)); aim(CAM,a+V((nz(t*9,70),0,nz(t*9,71)))*.05*(1+4*k**4),p.lerp(V((0,3,3.0)),.35+.45*k**2)+V((0,0,.4)),.03); cam.lens=lerp(30,33,k); cam.dof.focus_distance=(a-p).length; cam.dof.aperture_fstop=5.6
    if SH==8:
        cr.location=(0,2,-.2-1.2*sm(0,.12,t)); cr.rotation_euler=(.5,.35,-.2); C['wheels'][2][0].location=(0,0,-800); FLA.data.energy=26000*math.exp(-max(0,t-.02)*14)
        for i,o_ in enumerate(SM):
            a=i*2.399; r=random.Random(i); q=max(0,t+.07); hh=r.random(); v=r.uniform(.6,1.15); R=(1-math.exp(-q*4.2))*10.5*v*(1-.45*hh); z=ground(math.cos(a)*R,math.sin(a)*R+2)+(1-math.exp(-q*4.5))*7.5*hh**1.6+.3; smoke_at(o_,(math.cos(a)*R,math.sin(a)*R+2,z),lerp(.4,1.75,1-math.exp(-q*6))*r.uniform(.6,1.3),ramp([(0,(1,.62,.25)),(.12,(.86,.62,.42)),(.8,(.74,.60,.48))],q),i)
        for i,(o_,d,sp) in enumerate(CHIP): q=max(0,t); o_.location=V((0,2,.5))+V((d.x*7,d.y*7-3,abs(d.z)*10+3))*q+V((0,0,-11*q*q)); o_.rotation_euler=sp*q*1.4
        k=math.exp(-t*2.6); a=V((6.2,-13.5,2.1)); aim(CAM,a+V((nz(t*22,80),nz(t*22,82),nz(t*22,81)))*.9*k,V((0,3,2.8))+V((nz(t*20,83),0,nz(t*20,84)))*1.3*k,.03+.06*k*nz(t*20,85)); cam.lens=33; cam.dof.focus_distance=15; cam.dof.aperture_fstop=5.6
    if SH==9:
        cr.location=(0,.3,.12); cr.rotation_euler=(.10,.20,.10); C['canopy'].location=(-3.0,1.7,-1.35); C['canopy'].rotation_euler=(.25,-.85,.5); fins(0,0); C['lantern'].rotation_euler=(0,.35*math.exp(-t*.9)*math.sin(t*5),0)
        C['wheels'][0][0].location=(0,0,-800); C['fins'][1][0].location=(0,0,-800); C['fins'][0][0].rotation_euler=(.2,.75,0)
        up=sm(.75,1.15,t); ov=.10*math.exp(-max(0,t-1.1)*5)*math.sin(max(0,t-1.1)*18); st['root'].location=(.55,.10,.52-1.75*(1-up)+ov); o,w=T9(t); sw=math.exp(-max(0,t-1.1)*.8); heads((.05+.10*math.sin(t*4.2)*sw,.24*math.sin(t*3.4)*sw,.18*math.sin(t*2.1)),(0,0,0)); feel(st,max(o,.12),w,.34+.6*blink(t,(1.45,2.0,3.3))+.10*sw,.18,(.42*math.cos(t*7)*sw,.30*math.sin(t*7)*sw),.02,-.14)
        pu=sm(2.35,2.75,t); pr['root'].location=(-.74,.30,.52-1.95*(1-pu)); pr['head'].rotation_euler=(.10,-.08,-.30*sm(2.9,3.3,t)); feel(pr,.14,1,.36+.6*blink(t,(2.95,)),.25,(-.3*sm(2.9,3.2,t),0),-.02,.10)
        g,sp=C['wheels'][2]; WR=t; x=lerp(9.5,2.75,sm(0,1,min(1,WR/1.75))) ; fal=sm(1.55,2.25,t); wob=.0 if t<2.25 else .10*math.exp(-(t-2.25)*4)*math.sin((t-2.25)*26); wy=-2.3; loc=V((x,wy,ground(x,wy)+.70*math.cos(fal*1.45)+.12)); WH.location=loc; WH.rotation_euler=(fal*1.45+wob,0,pi/2); WH.children[0].rotation_euler=((9.5-x)/.70,0,0); g.location=(0,0,-800)
        for i,o_ in enumerate(SM):
            r=random.Random(i+7); a=r.random()*6.28; R=r.uniform(3.0,9.0); q=t; x_=math.cos(a)*R; y_=math.sin(a)*R+2.5; k_=max(0,1-t/(1.3+1.6*r.random()))
            if i>=44: b=(i-44)*.131; qq=(t+1.5-b)%3.4; smoke_at(o_,(-.9+nz(i,90)*.3+.35*qq,1.4,.9+1.5*qq),(.12+.34*qq**.7)*(1-sm(2.4,3.4,qq)),(.30,.27,.30),i); continue
            smoke_at(o_,(x_*(1+.10*t),y_,ground(x_,y_)+.5+.35*t+r.random()*1.2),r.uniform(.8,1.5)*k_**.6,(.74,.60,.48),i)
        q=sm(0,1,u); a=V((3.4,-10.6,1.9)).lerp(V((1.9,-7.4,1.75)),q); aim(CAM,a+V((nz(t,95),0,nz(t,96)))*.05,V((.25,1.2,1.35)),0); cam.lens=34; cam.dof.focus_distance=(a-V((.4,0,1))).length; cam.dof.aperture_fstop=4
def P0(t0): return V((0,215,5))+V((0,-V0*t0,0))
GLW=lamp((0,0,0),(.35,.72,1),0,.3) if SH in(4,5) else None
if SH==4: SPK=blob((1,1,1),glow('spark',(.5,.88,1),30),pr['tip'],n=2,k=3); GLW.parent=pr['tip']
if SH==5: GLW.parent=cr; GLW.location=(0,2.2,3.0)
if SH==8: FLA=lamp((0,1,1.6),(1,.72,.38),0,1.5)
if SH==9:
    WH=empty('rolling'); 
    g,sp=CO.wheel(C['M'],WH,(0,0,0),.66,'w'); 
    WH2=g
    WH.rotation_mode='ZXY'
if SH==3:   # the flames leave the mouth where it was at that moment
    EM=[]
    for i in range(210): b=.58+i/210*1.02; pose(b); m=DR['throat'].matrix_world; EM.append((b,m.translation.copy(),(m.to_3x3()@V((-.13,-1,-.24))).normalized()))
    _p=pose
    def pose(t):
        _p(t)
        for i,o in enumerate(FL):
            b,p,d=EM[i]; q=t-b; r=random.Random(i); life=r.uniform(.45,.66)
            if q<0 or q>life: o.location=(0,0,-900); continue
            e=q/life; side=V((r.gauss(0,1),r.gauss(0,1),r.gauss(0,1)))*(.16+1.5*e)*.42; o.location=p+d*(27*q)+V((0,-17*q,.8*e*e*2))+side; z=(.22+.88*e**.75)*(1-sm(.78,1,e))*r.uniform(.75,1.2); o.scale=(z*.92,z*1.35,z*.92); o.rotation_euler=(r.random()*.8+q*3,r.random()*6,r.random()); o.color=(*ramp(HOT,e*r.uniform(.8,1.1)),1)
        FF.location=cr.location+V((-3.0,1.0,2.2)); FF.data.energy=2600*sm(.75,1.0,t)*(1-sm(1.65,2.1,t))*(1+.35*nz(t*20,9))
    FF=lamp((0,0,0),(1,.42,.10),0,1.5)
# ---- write the movement down, then draw
def movers(): return [o for o in D.objects if o.type in('EMPTY','CAMERA','LIGHT') or o in pool or o is SHD or o.name.startswith('blob') and o.parent and o.parent.name.startswith('tip')]
MV=movers()
def key(f):
    for o in MV:
        o.keyframe_insert('location',frame=f); o.keyframe_insert('rotation_quaternion' if o.rotation_mode=='QUATERNION' else 'rotation_euler',frame=f); o.keyframe_insert('scale',frame=f)
        if o.type=='LIGHT' and o in(GLW,globals().get('FLA'),globals().get('FF')): o.data.keyframe_insert('energy',frame=f)
        if o in pool and SH in(3,5,7,8,9): o.keyframe_insert('color',frame=f)
    cam.keyframe_insert('lens',frame=f); cam.dof.keyframe_insert('focus_distance',frame=f); cam.dof.keyframe_insert('aperture_fstop',frame=f)
    if SH==5: CRK.keyframe_insert('default_value',frame=f)
    if DR:
        for b in DR['arm'].pose.bones: b.rotation_mode='XYZ'; b.keyframe_insert('rotation_euler',frame=f)
        for w in DR['wings']:
            for k in w.data.shape_keys.key_blocks[1:]: k.keyframe_insert('value',frame=f)
    for k in st['smile']+pr['smile']: k.keyframe_insert('value',frame=f)
t0=time.time(); bpy.context.preferences.edit.keyframe_new_interpolation_type='LINEAR'
if MODE=='rough':
    s.render.resolution_x=480; s.render.resolution_y=270; s.cycles.samples=10; fr=range(0,N,6)
    for f in fr: pose(f/FPS); bpy.context.view_layer.update(); shot(f'r{SH}_{f:03d}.jpg')
else:
    a,b=(int(A[2]),int(A[3])) if len(A)>3 else (0,N); w,h,sp=(1600,900,20) if MODE=='full' else (1280,720,16); c_=s.cycles; c_.max_bounces=3; c_.diffuse_bounces=1; c_.glossy_bounces=1; c_.adaptive_threshold=.06; c_.adaptive_min_samples=8; s.render.resolution_x=w; s.render.resolution_y=h; s.cycles.samples=sp; s.render.use_motion_blur=True
    for f in range(a-1,b+1): pose(f/FPS); key(f)
    print('keys',round(time.time()-t0,1))
    for f in range(a,b):
        p=OUT+f'{MODE}/s{SH}_{f:03d}.jpg'
        if os.path.exists(p): continue
        s.frame_set(f); s.render.filepath=p; t1=time.time(); bpy.ops.render.render(write_still=True); print('F',f,round(time.time()-t1,1),flush=True)
print('SHOT',SH,'done',round(time.time()-t0,1),'s')
