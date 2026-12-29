"""The same carriage before the crash: whole, with doors shut, curtains, a lamp in front, brass cradles for the crystals that carry it, and four sail-fins. Blender, Unity closed."""
src=open('C:/Users/addu3/Desktop/wizworld/_tools/wreck.py',encoding='utf8').read().split('COL={')[0]
def rep(a,b,n=1):
    global src
    assert src.count(a)==n,(src.count(a),a[:80]); src=src.replace(a,b)
rep("o+=side(1,True,[(.70,.16,3,5)]); o+=side(-1,True,[(-.66,.22,1,4),(.72,.13,0,2)])","o+=side(1,True,[]); o+=side(-1,True,[]); o+=doors()")
rep("ja=.16 if (e<0 and k in (5,6,7)) else 0","ja=0"); rep("hole={2:(.34,.40),3:(.30,.46),4:(.42,.34),7:(-.55,.16)}","hole={}"); rep("q.z=2.36-(.09*math.exp(-((q.x-.46)**2+(q.y+.3)**2)*9))","q.z=2.36")
rep("for s,a,b,k in ((1,-.92,-.56,1),(-1,.45,.86,2),(-1,-.90,-.50,4)): o.append(cloth(s*.60,a,b,1.44,1.99,s,k))","for s in (-1,1):\n        for a,b in ((-.93,-.70),(-.60,-.41),(.41,.60),(.70,.93)): o.append(curtain(s*.60,a,b,1.40,1.99,s))")
rep("jag=(0,.18 if k==2 else 0)","jag=(0,0)"); rep("Euler((.0,.32 if s>0 else 0,0))","Euler((0,0,0))")
i=src.index("    # wheels: the back left one is smashed"); j=src.index("    return o\ndef door():"); src=src[:i]+"    o+=prow()\n"+src[j:]
exec(src)
SAIL='Prop/Sail'
def curtain(x,y0,y1,z0,z1,s):
    bm=bmesh.new(); nx,nz=14,10; g=[]; lw=[]
    for i in range(nx+1):
        u=i/nx; col=[]
        for k in range(nz+1): v=k/nz; z=z1+(z0-z1)*v; w=.020*math.sin(u*22)*(.5+.5*v); pinch=1-.45*math.exp(-((v-.62)/.16)**2); col.append(bm.verts.new((x-s*(.03+w),(y0+y1)/2+(y1-y0)*(u-.5)*pinch,z))); lw.append((v,u,0))
        g.append(col)
    for i in range(nx):
        for k in range(nz): bm.faces.new((g[i][k],g[i+1][k],g[i+1][k+1],g[i][k+1]))
    o=obj('curtain',bm,VEL); mod(o,'SOLIDIFY',thickness=.004); o=apply(o); v=np.array([p.co for p in o.data.vertices]); return tag(smooth(o,80),v[:,[1,2,0]])
def doors():
    o=[]
    for s in (-1,1): o+=place(door(),Matrix.Translation((s*.650,0,1.405))@Matrix.Rotation(-s*math.pi/2,4,'Z'))
    return o
def lampbox(M):
    L=[lathe([(0,0),(.030,.0),(.046,.018),(.050,.03),(.050,.042),(.044,.046),(.044,.052),(0,.052)],18,BRASS),lathe([(0,.235),(.044,.235),(.052,.243),(.052,.256),(.036,.285),(.020,.300),(.020,.318),(.030,.324),(.030,.334),(.012,.345),(0,.350)],18,BRASS)]
    for i in range(4): a=math.pi/4+i*math.pi/2; L.append(tube([(.043*math.cos(a),.043*math.sin(a),.05),(.043*math.cos(a),.043*math.sin(a),.24)],.004,6,BRASS))
    return place([plain(smooth(q,45)) for q in L],M)
def prow():
    """a curved arm in front with a lamp, and two brass cradles under the floor"""
    K=[(1.40,.54),(1.95,.52),(2.45,.66),(2.85,1.02),(3.00,1.46),(2.86,1.78),(2.62,1.84)]; q=[]
    for i in range(len(K)-1):
        k0,k1,k2,k3=[np.array(K[min(max(j,0),len(K)-1)]) for j in (i-1,i,i+1,i+2)]
        for u in np.linspace(0,1,6)[:-1]: q.append(.5*(2*k1+(k2-k0)*u+(2*k0-5*k1+4*k2-k3)*u*u+(3*k1-k0-3*k2+k3)*u**3))
    q.append(np.array(K[-1])); pts=[(0,float(v[0]),float(v[1])) for v in q]; mid=Vector((0,2.35,1.25)); o=[bar(pts,.080,.070,mat=WOOD,bev=.014,taper=lambda u:1-.55*u,ups=[(Vector(v)-mid).normalized() for v in pts])]; o+=lampbox(Matrix.Translation((0,2.62,1.44))); o.append(plain(smooth(tube([(0,2.62,1.79),(0,2.62,1.84)],.007,6,IRON),50)))
    for y in (-.62,.62):
        for r,z in ((.17,.36),(.12,.22)): o.append(plain(smooth(tube(ringpts((0,y,z),r,26,'z'),.012,8,BRASS,closed=True),60)))
        for i in range(4): a=math.pi/4+i*math.pi/2; o.append(plain(smooth(tube([(.17*math.cos(a)*.6,y+.17*math.sin(a)*.6,.50),(.17*math.cos(a)*1.15,y+.17*math.sin(a)*1.15,.44),(.17*math.cos(a),y+.17*math.sin(a),.36),(.12*math.cos(a),y+.12*math.sin(a),.22),(.05*math.cos(a),y+.05*math.sin(a),.13)],.010,7,BRASS),60)))
    return o
def fin(n=5,span=2.7):
    """one sail: ribs that spread from a pivot, cloth between them; it reaches out along +x"""
    o=[]; A=np.radians(np.linspace(24,-62,n)); L=span*np.array([.96,1.0,.90,.72,.50]); 
    def pt(k,t): a=A[k]; r=L[k]*t; return Vector((math.cos(a)*r,math.sin(a)*r,.34*t*t*L[k]/span-.03*math.sin(t*math.pi)))
    for k in range(n): o.append(bar([pt(k,t) for t in np.linspace(.0,1.03,9)],.050,.040,mat=WOOD,bev=.010,taper=lambda u:1.1-.72*u)); q=pt(k,1.03); d=(pt(k,1.03)-pt(k,.95)).normalized(); o.append(plain(smooth(tube([q-d*.05,q+d*.02,q+d*.09],.016,8,BRASS,rf=lambda u:1.25-.95*u),60)))
    o.append(plain(smooth(tube([(0,0,-.09),(0,0,.09)],.055,14,BRASS),40)))
    for k in range(n-1):
        bm=bmesh.new(); nu,nv=16,12; g=[]; lw=[]
        for i in range(nu+1):
            t=.10+.88*i/nu; row=[]
            for j in range(nv+1):
                v=j/nv; e=t*(1-.13*math.sin(math.pi*v)*(i/nu)**2); p=pt(k,e).lerp(pt(k+1,e),v); p.z-=.12*math.sin(math.pi*v)*math.sin(math.pi*min(1,i/nu*1.02))**.8+.012*math.sin(i*.9+k); row.append(bm.verts.new(p)); lw.append((e*2.4,v*1.2,0))
            g.append(row)
        for i in range(nu):
            for j in range(nv): bm.faces.new((g[i][j],g[i+1][j],g[i+1][j+1],g[i][j+1]))
        c=obj('sail',bm,SAIL); mod(c,'SOLIDIFY',thickness=.006); c=apply(c); v=np.array([p.co for p in c.data.vertices]); o.append(tag(smooth(c,80),v[:,[0,2,1]]))
    return o
COL={PAINT:(.16,.02,.03,1),WOOD:(.10,.05,.03,1),OLD:(.3,.2,.1,1),IRON:(.12,.12,.13,1),BRASS:(.75,.5,.18,1),VEL:(.03,.12,.12,1),'Prop/Satchel':(.2,.1,.05,1),SAIL:(.55,.44,.30,1)}
P=[]; OUT='C:/Users/addu3/Desktop/wizworld/_tools/out/'
def show():
    for n,c in COL.items():
        m=slot(n); m.use_nodes=True; b=m.node_tree.nodes.get('Principled BSDF'); b.inputs['Base Color'].default_value=c; b.inputs['Roughness'].default_value=.35 if n in (BRASS,PAINT) else .6; b.inputs['Metallic'].default_value=1 if n in (BRASS,IRON) else 0
def clear():
    for o in [o for o in bpy.data.objects if o.type=='MESH']: bpy.data.objects.remove(o,do_unlink=True)
P.append(out(coach(),'body',.45)); show(); shot(OUT+'coach1.png',res=900,dist=2.7,dirn=(.9,1,.30)); clear()
P.append(out(wheel(.62,12),'wheel_back',.2)); clear(); P.append(out(wheel(.46,10),'wheel_front',.2)); clear(); P.append(out(fin(),'fin',.2)); shot(OUT+'coach2.png',res=700,dist=2.7,dirn=(.3,-.6,1)); clear(); save(ART+'coach.amesh',P)
