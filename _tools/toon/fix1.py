import re
def ed(p,L):
    s=open(p,encoding='utf8').read()
    for a,b in L: assert s.count(a)==1,(p,s.count(a),a); s=s.replace(a,b)
    open(p,'w',encoding='utf8',newline='\n').write(s)
s=open('people.py',encoding='utf8').read(); i=s.index("        for i in range(17): x=-.36"); j=s.index("\n",i)
s=s[:i]+"""        for row,(y0,z0,n_) in enumerate(((-.43,.93,9),(-.30,1.04,8),(-.12,1.09,7))):   # combed back in broad locks
            for i in range(n_): x=(-.36+.72*i/(n_-1))*(1-.08*row); r=random.uniform(.075,.10); q=random.uniform(-.03,.05); tube(bez((x,y0,z0-abs(x)*.16),(x+q,y0+.0,z0+.12-abs(x)*.12),(x*1.02+q,y0+.20,z0+.17-abs(x)*.2),(x*1.05+q*2,y0+.40,z0+.07-abs(x)*.25),9),[r*.35,r*.75,r,r*1.05,r,r*.9,r*.7,r*.45,r*.12],M['hairB'],hd,10,flat=.6)"""+s[j:]
open('people.py','w',encoding='utf8',newline='\n').write(s)
ed('people.py',[("-s*tilt*-1","-s*tilt"),
 ("def arm(R,side,elbow,wrist,turn=(0,0,0),fist=1,wand=0,key=None):","def arm(R,side,elbow,wrist,turn=(0,0,0),fist=1,wand=0,key=None,point=None):"),
 ("; h.scale=(1.12,)*3 if A else (1.25,)*3","\n    if point: X=-V(point).normalized(); Y=d.cross(X).normalized(); Z=X.cross(Y); h.rotation_quaternion=Matrix((X,Y,Z)).transposed().to_quaternion()\n    h.scale=(1.12,)*3 if A else (1.25,)*3"),
 ("    random.seed(5 if A else 9)\n","""    R['smile']=[]
    for o in mo.children:   # corners of the mouth can go up or down
        o.shape_key_add(name='mid'); k=o.shape_key_add(name='smile'); k.slider_min=-1
        for q in k.data: x=q.co.x/.17; q.co.z+=.10*x*x-.03; q.co.x*=1.10
        R['smile'].append(k)
    random.seed(5 if A else 9)
"""),
 ("    for i,s in enumerate((-1,1)):\n        R['eyes']","    for k in R['smile']: k.value=smile\n    for i,s in enumerate((-1,1)):\n        R['eyes']")])
ed('beast.py',[("hd=empty('dhead');","hr=empty('dheadroot'); hd=empty('dhead',hr);"),("hd.parent=arm; hd.parent_type='BONE'; hd.parent_bone='n2'; bpy.context.view_layer.update(); hd.matrix_world","hr.parent=arm; hr.parent_type='BONE'; hr.parent_bone='n2'; bpy.context.view_layer.update(); hr.matrix_world"),("    R['jaw'].rotation_euler=(jaw,0,0)","    R['jaw'].rotation_euler=(jaw,0,0); R['head'].rotation_euler=head")])
ed('film.py',[
 # look
 ("(1,.86,.70),46,1.2,cr)","(1,.86,.70),85,1.2,cr)"),
 # shot 1
 ("a=V((-13,-3.5,3.4))","a=V((-8.5,-10.5,3.2))"),("feel(st,max(o,.34 if t<.7 or t>3.55 else o),w*1.05,.08+.9*blink(t,(1.1,2.9)),.12,(.25*math.sin(t*1.4),.08),.05,-.10)","feel(st,max(o,.34 if t<.7 or t>3.55 else .16),w*1.05,.0+.95*blink(t,(1.1,2.9)),.16,(.25*math.sin(t*1.4),.08),.06,-.06,smile=.85)"),("feel(pr,.14,1.10,.30+.7*blink(t,(1.9,)),.34,(.3,0),.0,-.04)","feel(pr,.13,1.05,.24+.7*blink(t,(1.9,)),.34,(.3,0),.0,-.04,smile=.7)"),
 # shot 2
 ("putd(p+V((1.5*math.sin(t),lerp(15,9.5,sm(.3,1.9,t)),z))","putd(p+V((3.4+.5*math.sin(t),lerp(15,9.5,sm(.3,1.9,t)),z-.6))"),("jaw=.12+.78*sm(.85,1.15,t),claws=.4)","jaw=.12+.78*sm(.85,1.15,t),claws=.4,head=(.55*sm(.6,1.2,t),0,-.25+.12*math.sin(t*14)*sm(1,1.2,t)))"),("(0,0,lerp(1.0,2.0,sm(.5,1.3,t))),lerp(36,30,u)","(.9*sm(.5,1.3,t),0,lerp(1.0,1.9,sm(.5,1.3,t))),lerp(36,27,u)"),
 # shot 3
 ("dp=p+V((-1.2-1.5*dod,12.5,4.6))","dp=p+V((-1.6-2.2*dod,11.5,2.7))"),("(1-sm(2.0,2.2,t)),claws=.3)","(1-sm(2.0,2.2,t)),claws=.3,head=(.86,0,-.06))"),("(.2+.4*dod-1.2,0,1.9),29,","(.2+.4*dod-1.2,0,2.1),25,"),("V((0,-1,-.42))","V((0,-1,-.24))"),
 # shot 4
 ("ph=arm(pr,-1,(-1.0,-.35,-.40),(-.55,-.85,.05),wand=1,turn=(.2,0,1.25))","ph=arm(pr,-1,(-1.0,-.40,-.50),(-.72,-.95,-.05),wand=1,point=(-.22,-.40,.9))"),("lerp(.65,-.38,up)-.12*","lerp(.85,0,up)-.12*"),(".05+.20*math.exp(-((t-.72)/.09)",".05+.08*math.exp(-((t-.72)/.09)"),("for q in(3.5,3.9,3.1)]; GLW","for q in(4.2,5.6,3.6)]; GLW"),("ed.inputs[3].default_value=.10","ed.inputs[3].default_value=.035 if SH==4 else .09"),
 # shot 5
 ("lerp(8.0,2.6,e)-1.0*a+7*gone,lerp(8.5,4.9,e)-.9*sm(brk-.12,brk,t)+4.5*gone)),(lerp(-.35,.50,e)-.5*gone,0,.10)","lerp(11,6.1,e)+.5*a-1.1*sm(brk-.12,brk,t)+7*gone,lerp(6.5,3.7,e)-.5*sm(brk-.12,brk,t)+4.5*gone)),(lerp(-.1,-.42,e)+.25*sm(brk-.12,brk,t)-.2*gone,0,.10)"),("neck=(lerp(-.2,-.75,e),0),tail=(.2,.4*math.sin(t*3)),jaw=.25+.5*sm(.3,.6,t),claws=lerp(.2,.95,e))","neck=(-.25,0),tail=(.2,.4*math.sin(t*3)),jaw=.25+.5*sm(.3,.6,t),claws=lerp(.2,1.0,e)-.55*sm(brk-.12,brk+.05,t),head=(.95,0,0))"),("lerp(.018,.055,sm(hit,brk,t))","lerp(.008,.030,sm(hit,brk,t))"),("-.95*sm(brk,brk+.9,t)","-.62*sm(brk,brk+.9,t)"),("(-9.4,-6.0+1.0*u,1.2),(.1,.9,1.9-.5*sm(brk,brk+1,t)),31","(-10.2,-5.4+1.0*u,1.5),(.1,2.0,2.3-.8*sm(brk,brk+1,t)),27"),
 # shot 6
 ("0 if t<1.6 else .25,0,(-.30,.05),.07,-.44)","0,0,(-.30,.05),.07,-.44,smile=-.35)"),
 # shot 7
 ("start=V((-21,44,34))","start=V((-31,33,30))"),("start+V((3+8*t,6+3*t,3+5*t)),(-.4,-.3,-.9)","start+V((9+7*t,14+3*t,2+4*t)),(-.4,-.3,-.9)"),
 ("random.uniform(60,190),random.uniform(22,52)","random.uniform(125,200),random.uniform(26,62)"),
 # dust
 ("7:70,8:90,9:46","7:110,8:210,9:70"),("lerp(.5,2.5,1-math.exp(-q*6))*r.uniform(.7,1.2)","lerp(.4,1.75,1-math.exp(-q*6))*r.uniform(.6,1.3)"),("if i>=38: b=(i-38)*.42; qq=(t+1.5-b)%3.4","if i>=44: b=(i-44)*.131; qq=(t+1.5-b)%3.4"),("r.uniform(.9,1.7)*k_**.6,(.62","r.uniform(.8,1.5)*k_**.6,(.62"),
 ("'smoke') if SH in(3,5,7,8,9) else []","'smoke') if SH in(3,5,7,8,9) else []\nfor m in [D.materials.get('smoke')]:   # soft edges, so it is dust and not stone\n    if not m: continue\n    n=m.node_tree.nodes; l=m.node_tree.links; o=[q for q in n if q.type=='OUTPUT_MATERIAL'][0]; w=n.new('ShaderNodeLayerWeight'); w.inputs[0].default_value=.5; r=n.new('ShaderNodeMapRange'); r.interpolation_type='SMOOTHSTEP'; r.inputs[1].default_value=.10; r.inputs[2].default_value=.95; r.inputs[3].default_value=.80; r.inputs[4].default_value=0; l.new(w.outputs['Facing'],r.inputs[0]); t_=n.new('ShaderNodeBsdfTransparent'); x_=n.new('ShaderNodeMixShader'); l.new(r.outputs[0],x_.inputs[0]); l.new(t_.outputs[0],x_.inputs[1]); l.new(n['Principled BSDF'].outputs[0],x_.inputs[2]); l.new(x_.outputs[0],o.inputs[0]); s.cycles.transparent_max_bounces=28"),
 # shot 9
 ("x=lerp(9.5,3.4,","x=lerp(9.5,2.75,"),("wy=-4.6","wy=-2.3"),("V((.1,1.2,1.55)),0)","V((.25,1.2,1.35)),0)"),
 ("            for k in w.data.shape_keys.key_blocks[1:]: k.keyframe_insert('value',frame=f)\n","            for k in w.data.shape_keys.key_blocks[1:]: k.keyframe_insert('value',frame=f)\n    for k in st['smile']+pr['smile']: k.keyframe_insert('value',frame=f)\n"),
])
