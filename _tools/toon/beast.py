"""beast.py : the dragon, black with orange wings, big head and jaw; flies towards -Y"""
from lib import *
def dragon():
    S=paint('scale',(.040,.036,.052),.38,bump=.35,bscale=9,top=(.13,.10,.20),under=(.07,.025,.03),coat=.25); B=paint('belly',(.62,.25,.07),.5,sss=.15,under=(.45,.13,.03)); H=paint('horn',(.50,.40,.28),.35,top=(.78,.68,.5),coat=.3); MM=paint('wingskin',(.80,.20,.025),.5,sss=.35,under=(.75,.13,.01),bump=.2,bscale=3); GUM=paint('gum',(.30,.03,.03),.4); T=paint('dtongue',(.72,.10,.09),.3,sss=.2); W=paint('dtooth',(.95,.90,.78),.2,coat=.5); NO=paint('nostril',(.012,.006,.008),.6); E=eyepaint('deye',(.95,.55,.03))
    root=empty('dragon'); a=D.armatures.new('bones'); arm=link(D.objects.new('bones',a),root); bpy.context.view_layer.objects.active=arm; bpy.ops.object.mode_set(mode='EDIT')
    N=[V((0,-1.1,.15)),V((0,-1.9,.55)),V((0,-2.6,1.0)),V((0,-3.2,1.25))]; TL=[V((0,1.1,0))]+[V((0,1.1+1.05*i,-.05*i)) for i in range(1,7)]; seg=[('chest',V((0,1.1,0)),V((0,-1.1,.15)),None)]+[(f'n{i}',N[i],N[i+1],'chest' if i==0 else f'n{i-1}') for i in range(3)]+[(f't{i}',TL[i],TL[i+1],'chest' if i==0 else f't{i-1}') for i in range(6)]
    for n,h,t,p in seg: b=a.edit_bones.new(n); b.head=h; b.tail=t; b.roll=0; b.parent=a.edit_bones[p] if p else None
    bpy.ops.object.mode_set(mode='OBJECT')
    def skin(o):
        g={n:o.vertex_groups.new(name=n) for n,*_ in seg}
        for v in o.data.vertices:
            w=[]
            for n,h,t,_ in seg: d=t-h; k=max(0,min(1,(v.co-h).dot(d)/d.length_squared)); w.append(((v.co-h-d*k).length**-6 if (v.co-h-d*k).length>1e-3 else 1e18,n))
            w.sort(reverse=True); w=w[:3]; q=sum(x for x,_ in w)
            for x,n in w: g[n].add([v.index],x/q,'REPLACE')
        o.parent=arm; o.modifiers.new('a','ARMATURE').object=arm; return o
    body=[blob((1.02,1.45,.98),S,n=2.2,loc=(0,-.25,.05)),blob((.86,1.1,.84),S,n=2.1,loc=(0,.85,-.02)),tube(bez((0,-.9,.1),(0,-1.9,.35),(0,-2.4,.95),(0,-3.25,1.27),12),[.90,.84,.78,.72,.67,.63,.60,.58,.56,.55,.55,.55],S),tube(TL,[.74,.62,.50,.39,.29,.20,.10],S)]
    skin(fuse(body,.075,S,'dbody'))
    for i in range(15):   # belly plates
        t=i/14; 
        if i<6: p=V((0,-3.0+.36*i,.62-.21*i)); w=.42+.05*i; r=(.75-.08*i,0,0)
        else: p=V((0,-.95+.36*(i-6),-.80+.0*i)); w=.72-.045*(i-6); r=(.06*(i-9),0,0); p.z+=.012*(i-7)**2
        o=blob((w,.25,.14),B,n=2.6,loc=p,rot=r); bpy.context.view_layer.update(); o.data.transform(o.matrix_world); o.matrix_world=Matrix(); skin(o)
    ridge=[(0,-3.0,1.80),(0,-2.55,1.62),(0,-2.05,1.33),(0,-1.5,1.12),(0,-.9,1.06),(0,-.3,1.05),(0,.3,.98),(0,.9,.84),(0,1.5,.66),(0,2.15,.50),(0,2.85,.36),(0,3.6,.22),(0,4.4,.08),(0,5.3,-.04)]
    for i,p in enumerate(ridge):
        h=.46*(1-i*.045); o=tube([(0,p[1]-.05,p[2]-.12),(0,p[1]+.05,p[2]+h*.45),(0,p[1]+.26,p[2]+h)],[.20*(1-i*.04),.13*(1-i*.04),.02],H,seg=10,flat=.6); skin(o)
    o=blob((.36,.42,.09),H,n=1.4,loc=(0,7.5,-.32)); bpy.context.view_layer.update(); o.data.transform(o.matrix_world); o.matrix_world=Matrix(); skin(o)
    # head
    hr=empty('dheadroot'); hd=empty('dhead',hr); up=empty('upper',hd)
    def sk(v): v.x*=lerp(.80,1.0,sm(-1,.35,v.y)); v.z*=lerp(.62,1,sm(-.8,.35,v.y)); return v
    blob((.92,1.15,.62),S,up,(0,-.45,.24),n=2.7,f=sk,k=5); blob((.62,.42,.30),S,up,(0,-1.32,.22),n=2.6)
    for s in(-1,1):
        blob((.17,.20,.15),S,up,(s*.30,-1.62,.42),n=2.1); blob((.075,.05,.085),NO,up,(s*.31,-1.795,.43),n=2)
        g=empty('dE',up,(s*.50,-.72,.70)); blob((.27,.27,.27),E,e:=empty('dball',g,rot=(.05,0,s*.10)),n=2,k=5); tube([(s*-.34,-.20,.02),(s*-.02,-.17,.17),(s*.34,.06,.30)],[.12,.17,.11],S,g,14); blob((.31,.24,.13),S,g,(0,.04,-.24),n=2)
        tube(bez((s*.55,.10,.62),(s*.95,.55,.95),(s*1.0,1.05,1.35),(s*.72,1.45,1.75),10),[.23,.215,.20,.18,.16,.135,.11,.08,.05,.015],H,up,14); tube(bez((s*.80,.05,.15),(s*1.15,.30,.15),(s*1.3,.55,.25),(s*1.35,.80,.40),8),[.15,.14,.12,.10,.08,.06,.035,.01],H,up,12)
        for i,(y,l) in enumerate(((-1.55,.24),(-1.30,.17),(-1.05,.20),(-.80,.15),(-.55,.17),(-.30,.13))): x=lerp(.42,.76,sm(-1.6,-.6,y)); tube([(s*x,y,.02),(s*x,y,-.10),(s*x*.97,y-.02,-.04-l)],[.085,.07,.012],W,up,10)
    for x in(-.15,.15): tube([(x,-1.68,.04),(x,-1.70,-.08),(x,-1.69,-.18)],[.07,.055,.01],W,up,10)
    blob((.62,.95,.10),GUM,up,(0,-.62,.02),n=2.8)
    jaw=empty('jaw',hd,(0,.10,-.02)); 
    def jw(v): v.x*=lerp(.72,1,sm(-1,.4,v.y)); return v
    blob((.78,1.02,.25),S,jaw,(0,-.75,-.20),n=2.8,f=jw,k=5); blob((.60,.90,.10),GUM,jaw,(0,-.76,-.02),n=2.8,f=jw); blob((.30,.72,.10),T,jaw,(0,-.72,.06),(.06,0,0),n=2.3); blob((.55,.75,.14),B,jaw,(0,-.72,-.36),n=2.6,f=jw)
    for s in(-1,1):
        for y,l in((-1.58,.22),(-1.33,.15),(-1.08,.18),(-.82,.13),(-.56,.13)): x=lerp(.36,.62,sm(-1.6,-.6,y)); tube([(s*x,y,-.04),(s*x,y,.08),(s*x*.97,y-.02,.05+l)],[.08,.065,.012],W,jaw,10)
        tube([(s*.30,-1.45,-.40),(s*.32,-1.50,-.58),(s*.33,-1.42,-.76)],[.11,.07,.01],H,jaw,10)
    hr.parent=arm; hr.parent_type='BONE'; hr.parent_bone='n2'; bpy.context.view_layer.update(); hr.matrix_world=Matrix.Translation((0,-3.25,1.30)); throat=empty('throat',hd,(0,-1.75,-.10))
    # wings: arm, three fingers and skin, bent as shape keys
    wings=[]
    def wing(side,fl):
        A1=fl*.75+.18; A2=A1-(.55-.25*fl); sh=V((.62*side,-.45,.55)); d1=V((side*math.cos(A1),-.12,math.sin(A1))); el=sh+d1*1.75; d2=V((side*math.cos(A2),-.30,math.sin(A2))); wr=el+d2*1.55; A3=A2-.30+.18*fl; tips=[wr+V((side*math.cos(A3+.05)*c,s,math.sin(A3+.05)*c)) for c,s in((3.1,-.35),(3.0,1.0),(2.3,2.15),(1.2,2.9))]; inn=[el+V((side*.1,2.75,-.15+.2*fl)),sh+V((side*.05,2.3,-.35))]; return sh,el,wr,tips,inn
    def geo(side,fl):
        sh,el,wr,tips,inn=wing(side,fl); vs=[];fs=[];mat=[]
        def tb(p,r,m,seg=10):
            o=tube(p,r,None,seg=seg); k=len(vs); vs.extend(v.co.copy() for v in o.data.vertices); fs.extend([tuple(i+k for i in q.vertices) for q in o.data.polygons]); mat.extend([m]*len(o.data.polygons)); D.objects.remove(o)
        up=V((0,0,.25)); tb([sh,sh.lerp(el,.5)+up*.3,el],[.34,.27,.24],0,14); tb([el,el.lerp(wr,.5)+up*.2,wr],[.24,.19,.17],0,14); tb([wr,wr+V((side*.02,-.35,.30)),wr+V((side*.10,-.45,.62))],[.13,.09,.01],1)
        fing=[[wr.lerp(t,q)+up*(.9*math.sin(q*pi)*(.6)) for q in(0,.25,.5,.75,1)] for t in tips]
        for f in fing: tb(f,[.14,.105,.085,.06,.018],0)
        ribs=fing+[[el.lerp(inn[0],q)+up*.3*math.sin(q*pi) for q in(0,.25,.5,.75,1)],[sh.lerp(inn[1],q) for q in(0,.25,.5,.75,1)]]
        def cr(P,q): q*=4; i=min(3,int(q)); return P[i].lerp(P[i+1],q-i)
        NU,NV=10,14
        for a,b in zip(ribs,ribs[1:]):
            k=len(vs)
            for i in range(NU+1):
                u=i/NU
                for j in range(NV+1): v=j/NV; e=v*(1-.20*math.sin(u*pi)); p=cr(a,e).lerp(cr(b,e),u); p.z-=.28*math.sin(u*pi)*math.sin(min(1,v*1.1)*pi*.6)*(1 if fl>-2 else 0); vs.append(p)
            for i in range(NU):
                for j in range(NV): q=k+i*(NV+1)+j; fs.append((q,q+1,q+NV+2,q+NV+1)); mat.append(2)
        return vs,fs,mat
    for side in(-1,1):
        vs,fs,mt=geo(side,0); o=mesh('wing',vs,fs,None,root); o.data.materials.append(S); o.data.materials.append(H); o.data.materials.append(MM); o.data.polygons.foreach_set('material_index',mt); o.shape_key_add(name='mid')
        for n,f in(('up',1),('down',-1)): k=o.shape_key_add(name=n); q=geo(side,f)[0]; [setattr(k.data[i],'co',c) for i,c in enumerate(q)]
        o.modifiers.new('t','SOLIDIFY').thickness=.03; wings.append(o)
    # legs with claws
    legs=[]
    for nm,y,z,sc in(('f',-.85,-.45,1.0),('b',.95,-.35,1.15)):
        for s in(-1,1):
            g=empty('leg'+nm,root,(s*.72,y,z)); g.scale=(sc,)*3; tube(bez((0,0,.1),(s*.35,.15,-.25),(s*.35,-.05,-.7),(s*.22,-.45,-.95),9),[.36,.35,.32,.28,.24,.21,.19,.19,.20],S,g,16); f=empty('foot',g,(s*.22,-.52,-1.0)); blob((.25,.24,.17),S,f,n=2.4)
            for i in(-1,0,1): tube(bez((i*.13,-.12,0),(i*.20,-.40,.08),(i*.22,-.55,-.02),(i*.2,-.52,-.10),6),.085,S,f,10); tube([(i*.2,-.50,-.06),(i*.21,-.62,-.18),(i*.2,-.60,-.38)],[.08,.06,.008],H,f,10)
            legs.append(g)
    return dict(root=root,arm=arm,head=hd,jaw=jaw,wings=wings,legs=legs,throat=throat)
def fly(R,flap=0,neck=(0,0),tail=(0,0),jaw=.1,head=(0,0,0),claws=0):
    """neck/tail (up, side) bends in radians, shared over the bones; flap -1..1"""
    pb=R['arm'].pose.bones
    for i in range(3): b=pb[f'n{i}']; b.rotation_mode='XYZ'; b.rotation_euler=(neck[0]/3,0,neck[1]/3)
    for i in range(6): b=pb[f't{i}']; b.rotation_mode='XYZ'; b.rotation_euler=(tail[0]/6*(1+.2*i),0,tail[1]/6*(1+.2*i))
    for w in R['wings']: k=w.data.shape_keys.key_blocks; k['up'].value=max(0,flap); k['down'].value=max(0,-flap)
    R['jaw'].rotation_euler=(jaw,0,0); R['head'].rotation_euler=head
    for i,g in enumerate(R['legs']): g.rotation_euler=((-1.25*claws+.55*(1-claws)) if i<2 else .75-.6*claws,0,0)
