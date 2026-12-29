exec(open('fix1.py',encoding='utf8').read().split("s=open('people.py'")[0])
ed('sky.py',[("a=(.25,.20,.27)","a=(.17,.13,.24)"),("top=(.46,.40,.42),under=(.13,.09,.17)","top=(.33,.27,.36),under=(.08,.05,.15)")])
ed('film.py',[("FL=puffs(130,objcol(glow('flame',(1,.5,.1),4),5.0),'flame')","FL=puffs(210,flamepaint(),'flame')"),
 ("def ramp(L,x):","def _r(): pass\ndef ramp(L,x):"),
 ("FL=puffs(210","""def flamepaint():
    \"\"\"hot yellow in the middle, the puff's own colour outside, soft see-through edge\"\"\"
    m=D.materials.new('flame'); m.use_nodes=True; n=m.node_tree.nodes; l=m.node_tree.links; n.clear(); o=n.new('ShaderNodeOutputMaterial'); e=n.new('ShaderNodeEmission'); i=n.new('ShaderNodeObjectInfo'); w=n.new('ShaderNodeLayerWeight'); w.inputs[0].default_value=.5; c=n.new('ShaderNodeMix'); c.data_type='RGBA'; hot=n.new('ShaderNodeVectorMath'); hot.operation='MULTIPLY'; hot.inputs[1].default_value=(1.25,2.0,1.6); l.new(i.outputs['Color'],hot.inputs[0]); l.new(hot.outputs[0],c.inputs[6]); l.new(i.outputs['Color'],c.inputs[7]); f=n.new('ShaderNodeMapRange'); f.inputs[1].default_value=0; f.inputs[2].default_value=.55; l.new(w.outputs['Facing'],f.inputs[0]); l.new(f.outputs[0],c.inputs[0]); l.new(c.outputs[2],e.inputs[0]); e.inputs[1].default_value=1.9
    r=n.new('ShaderNodeMapRange'); r.interpolation_type='SMOOTHSTEP'; r.inputs[1].default_value=.30; r.inputs[2].default_value=.98; r.inputs[3].default_value=.92; r.inputs[4].default_value=0; l.new(w.outputs['Facing'],r.inputs[0]); t=n.new('ShaderNodeBsdfTransparent'); x=n.new('ShaderNodeMixShader'); l.new(r.outputs[0],x.inputs[0]); l.new(t.outputs[0],x.inputs[1]); l.new(e.outputs[0],x.inputs[2]); l.new(x.outputs[0],o.inputs[0]); return m
FL=puffs(210"""),
 ("HOT=[(0,(1,.80,.32)),(.25,(1,.50,.08)),(.55,(1,.20,.015)),(.8,(.55,.05,.008)),(1,(.10,.02,.015))]","HOT=[(0,(1,.62,.14)),(.2,(1,.40,.04)),(.5,(1,.16,.008)),(.8,(.62,.045,.004)),(1,(.16,.015,.008))]"),
 ("for i in range(130): b=.58+i/130*1.45;","for i in range(210): b=.58+i/210*1.02;"),("(m.to_3x3()@V((0,-1,-.24)))","(m.to_3x3()@V((-.13,-1,-.24)))"),
 ("*(.25+2.6*e)*.42","*(.16+1.5*e)*.42"),("z=(.30+1.35*e**.75)","z=(.22+.88*e**.75)"),("life=r.uniform(.62,.85)","life=r.uniform(.45,.66)"),
 ("dod=sm(.55,1.15,t)*(1-sm(1.6,2.2,t))","dod=sm(.55,1.05,t)*(1-sm(1.85,2.4,t))"),("(1-sm(2.0,2.2,t)),claws=.3","(1-sm(1.65,1.9,t)),claws=.3"),("(1-sm(2.0,2.4,t))*(1+.35","(1-sm(1.65,2.1,t))*(1+.35"),
 (".05+.08*math.exp(-((t-.72)/.09)",".04+.05*math.exp(-((t-.72)/.09)"),("2.3-.8*sm(brk,brk+1,t)),27","2.75-1.2*sm(brk,brk+1,t)),25"),
 ("q=max(0,t+.02); hh=r.random()","q=max(0,t+.07); hh=r.random()"),
])
