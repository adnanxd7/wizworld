"""The carving on the old ward in the floor of the nave: rings of signs. Output: normal xy, depth, light mask."""
src=open('C:/Users/addu3/Desktop/wizworld/_tools/carve.py',encoding='utf8').read().split('W,H=1024,612')[0]; exec(src)
N=2048; K=N/3.9; p=Pic(N,N); C=N/2; rnd=random.Random(12)
def at(r,a): return (C+math.sin(a)*r,C-math.cos(a)*r)          # a: from the top of the picture (+z in the game) towards the right (+x)
class Loc:
    """draws in a small upright square whose up points away from the middle"""
    def __init__(s,r,a,size): s.r,s.a,s.k=r,a,size/2
    def __call__(s,u,v): x,y=at(s.r,s.a); c,q=math.cos(s.a),math.sin(s.a); return (x+(u*c+v*q)*s.k,y+(u*q-v*c)*s.k)
    def line(s,pts,w=9,glow=True): p.line([s(*q) for q in pts],w*(1.4 if glow and s.k>80 else 1),glow)
    def ring(s,u,v,r,w=8,glow=True,a0=0,a1=360): n=48; s.line([(u+r*math.cos(math.radians(a0+(a1-a0)*i/n)),v+r*math.sin(math.radians(a0+(a1-a0)*i/n))) for i in range(n+1)],w,glow)
    def dot(s,u,v,r,glow=True): x,y=s(u,v); p.dot(x,y,r*s.k,glow)
def letter(L,w=9,glow=True):
    P=[(-.55,-.8),(.55,-.8),(-.55,0),(.55,0),(-.55,.8),(.55,.8),(0,-.8),(0,.8),(0,0)]; st=rnd.choice([(6,7),(0,4),(1,5),(2,3)]); L.line([P[st[0]],P[st[1]]],w,glow)
    for _ in range(rnd.randint(2,3)): a,b=rnd.sample(range(9),2); L.line([P[a],P[b]],w,glow)
    q=P[rnd.randrange(9)]; (L.ring(q[0]*.8,q[1]*.8,.24,w*.8,glow) if rnd.random()<.6 else L.dot(q[0],q[1],.12,glow))
def eye(L): L.line([(-1+2*i/20,.62*math.sin(math.pi*i/20)) for i in range(21)]); L.line([(-1+2*i/20,-.62*math.sin(math.pi*i/20)) for i in range(21)]); L.ring(0,0,.34); L.dot(0,0,.13); [L.line([(.6*u,.78),(.75*u,1.02)],7) for u in (-1,-.35,.35,1)]
def wing(L): 
    L.line([(-.85,-.7),(-.5,.35),(.1,.85),(.95,.95)],12)
    for i in range(5): t=i/4; a=(-.5+1.35*t*.9,.35+.55*t**.6); L.line([a,(a[0]+.18-.1*t,a[1]-.55-.42*(1-t)),(a[0]+.02,-.62+.55*t)],7)
def wave(L):
    for k in range(3): L.line([(-1+2*i/30,-.6+k*.6+.2*math.sin(i/30*math.pi*4+k)) for i in range(31)],10)
def mount(L): L.line([(-1,-.75),(-.35,.45),(-.05,-.05),(.35,.75),(1,-.75)],11); L.line([(-.95,-.95),(.95,-.95)],8); L.ring(-.62,.78,.17); L.line([(.12,.32),(.33,.12),(.5,.36)],6)
def tree(L,u=0,v=-1,a=0,l=.78,d=0):
    e=(u+math.sin(a)*l,v+math.cos(a)*l); L.line([(u,v),e],12-3*d)
    if d<3: [tree(L,e[0],e[1],a+s*.52,l*.62,d+1) for s in (-1,1)]
def spiral(L): L.line([((.08+.85*i/60)*math.cos(i/60*math.pi*5),(.08+.85*i/60)*math.sin(i/60*math.pi*5)) for i in range(61)],10); L.dot(0,0,.1)
def gate(L):
    for r,w in ((1,10),(.66,7)): L.line([(-.72*r,-.9),(-.72*r,.1)]+[(-.72*r+.72*r*(i/10),.1+.85*r*math.sin(i/10*math.pi/2)) for i in range(11)]+[(.72*r-.72*r*(1-i/10)*1.0,.1+.85*r*math.cos(i/10*math.pi/2)) for i in range(11)]+[(.72*r,-.9)],w)
    L.dot(0,-.25,.12)
def horned(L): L.line([(-.5,.35),(-.38,-.45),(0,-.95),(.38,-.45),(.5,.35),(0,.2),(-.5,.35)],10); L.line([(-.45,.35),(-.9,.6),(-.95,1.0)],12); L.line([(.45,.35),(.9,.6),(.95,1.0)],12); L.dot(-.2,-.05,.1); L.dot(.2,-.05,.1); L.line([(0,.12),(0,-.5)],7)
SEG=2*math.pi/12
for r,w in ((1.62+.045,6),(1.62+.255,5)): p.ring(C,C,r*K,w)
for i in range(40): letter(Loc(1.77*K,2*math.pi*(i+.5)/40,58),5,False)
for sx in (-1,1):
    for sy in (-1,1): x,y=C+sx*C*.90,C+sy*C*.90; p.ring(x,y,38,6); p.ring(x,y,20,5); p.dot(x,y,8)
for r,w in ((1.15+.04,7),(1.60-.04,7),(1.15+.085,3),(1.60-.085,3)): p.ring(C,C,r*K,w)
for i in range(12): letter(Loc(1.375*K,SEG*(i+.5),146),15); q=at(1.375*K,SEG*(i+.5)+SEG*.36); p.dot(q[0],q[1],7,True); q=at(1.375*K,SEG*(i+.5)-SEG*.36); p.dot(q[0],q[1],7,True)
for r,w in ((.66+.04,7),(1.13-.04,7),(1.13-.08,3)): p.ring(C,C,r*K,w)
for i,f in enumerate((eye,wing,wave,mount,tree,spiral,gate,horned)): f(Loc(.885*K,2*math.pi*(i+.5)/8,186))
p.ring(C,C,(.64-.04)*K,7); p.ring(C,C,.24*K,8,True)
for i in range(16):
    a=2*math.pi*i/16; p.line([at(.26*K,a),at((.53 if i%2==0 else .40)*K,a)],8 if i%2==0 else 6,True); q=at((.555 if i%2==0 else .43)*K,a); p.dot(q[0],q[1],9 if i%2==0 else 6,True)
# worn a little, then written out at full size
a=np.asarray(p.d,np.float32)/255; r=np.random.default_rng(5); h,w=a.shape; small=lambda s,n: np.asarray(Image.fromarray(gaussian_filter(r.standard_normal((h//8,w//8)),s).astype(np.float32)).resize((w,h),Image.BICUBIC)); worn=small(6,1); worn=(worn-worn.min())/(worn.max()-worn.min()); a=a*np.clip(.6+worn*.8,0,1); chip=small(1.2,2); a=np.maximum(a,np.clip((chip/chip.std()-2.6)*.5,0,.6))
z=gaussian_filter(a,3.0)*.7+gaussian_filter(a,1.2)*.3; gy,gx=np.gradient(-z); k=10.0; g=gaussian_filter(np.asarray(p.g,np.float32)/255,1.8)*np.clip(.45+worn*.9,0,1); im=[np.clip(-gx*k,-1,1)*.5+.5,np.clip(gy*k,-1,1)*.5+.5,z,g]
Image.merge('RGBA',[Image.fromarray((np.clip(c,0,1)*255).astype(np.uint8)).resize((2048,2048),Image.LANCZOS) for c in im]).save(O+'ward_data.png'); v=np.clip(1-.75*z,0,1); Image.fromarray((np.stack([v,v,v],2)*200+np.stack([g*20,g*50,g*55],2)).clip(0,255).astype(np.uint8)).resize((900,900)).save('C:/Users/addu3/Desktop/wizworld/_tools/out/wardtex.jpg'); print('ward picture')
