from lib import *
def hsv(s,c,h=.5,sa=1.,v=1.): return s.n('HueSaturation',{'Color':c,'Hue':h,'Saturation':sa,'Value':v}).outputs[0]
def rock(size,disp=True):
    """Layered sandstone. size: how big the bands are, in metres."""
    s=N('rock%g'%size); p=s.pos(); z=s.sep(p)
    q=s.scale(p,(1/size,)*3)
    warp=s.add(s.mul(s.sub(s.noise(q,.16,3),.5),2.2),s.mul(s.sub(s.noise(q,.9,4),.5),.35))
    h=s.add(s.mul(z[2],1/size),warp)                                    # strata coordinate
    hv=s.comb(0.,0.,h); hw=s.comb(s.mul(z[0],.05/size),s.mul(z[1],.05/size),h)
    band=s.noise(hw,1.3,5,.72); fine=s.noise(hw,7.,4,.65)
    c=s.ramp(band,[(.28,hexl(0x6e3526)),(.40,hexl(0x9c5236)),(.48,hexl(0xb7714b)),(.54,hexl(0x8a4531)),(.62,hexl(0xc98f66)),(.72,hexl(0xa35a3c))])
    c=s.mix(s.mul(s.rng(fine,.5,.75),.45),c,hexl(0xd6ab84)); mott=s.noise(q,2.3,6,.65); c=s.mix(.55,c,s.ramp(mott,[(.25,(.33,.31,.30)),(.6,(.72,.71,.70)),(.8,(1.,.98,.95))]),'MULTIPLY'); c=s.mix(.35,c,(1.35,1.3,1.25),'MULTIPLY')
    # dark desert varnish running down steep faces, dust on top
    streak=s.noise(s.scale(q,(2.2,2.2,.16)),1.,4,.6); up=s.sep(s.nrm())[2]; steep=s.rng(up,.55,.15)
    c=s.mix(s.mul(s.mul(s.rng(streak,.56,.76),steep),.55),c,hexl(0x3c2721)); c=s.mix(s.mul(s.rng(up,.45,.9),.75),c,hexl(0xc48a5c))
    # shape
    ledge=s.noise(hw,2.4,3,.6); ledge2=s.math('SMOOTH_MIN',s.rng(ledge,.38,.62),.85,.2); big=s.noise(q,.55,5,.6); crack=s.rng(s.vor(s.scale(q,(1.,1.,.45)),.75,'DISTANCE_TO_EDGE'),0.,.07); small=s.noise(q,5.,6,.7)
    d=s.add(s.add(s.mul(ledge2,.20),s.mul(big,.42)),s.add(s.mul(crack,.07),s.add(s.mul(s.rng(fine,.3,.7),.045),s.mul(small,.07))))
    g=s.noise(p,38.,4,.7); b=s.bump(s.add(s.mul(g,.3),s.noise(p,9.,5,.65)),.05*min(size,3),.5)
    return s.finish(s.bsdf(Base_Color=c,Roughness=.93,Normal=b,Specular_IOR_Level=.25),d,mid=.42,scale=size*.8)
PRINTS=[]
def sand():
    s=N('sand'); p=s.pos(); z=s.sep(p)
    c=s.ramp(s.noise(p,.35,5,.6),[(.3,hexl(0xb27c4c)),(.5,hexl(0xc48f5d)),(.72,hexl(0xcf9f6e))]); c=s.mix(s.mul(s.rng(s.noise(p,90.,2,.8),.5,.8),.3),c,hexl(0x7b4a2c))
    w=s.vec('ADD',p,s.scale(s.noise(p,.55,3,.5,col=True),(.9,.9,0)))
    rp=s.n('TexWave',{'Vector':s.scale(w,(.55,.95,0)),'Scale':2.1,'Distortion':1.6,'Detail':1.5,'Detail Scale':1.3},wave_type='BANDS',bands_direction='DIAGONAL',wave_profile='SIN').outputs[1]
    patch=s.rng(s.noise(p,.28,2),.34,.62); rip=s.mul(rp,patch); un=s.noise(p,.45,3,.45); lump=s.noise(p,2.2,3,.5)
    c=s.mix(s.mul(s.sub(1.,rip),.10),c,hexl(0x9a6540))
    d=s.add(s.mul(rip,.017),s.add(s.mul(un,.24),s.mul(lump,.022)))
    for (x,zz,a) in PRINTS: # footprints: a pressed oval with a raised rim
        dx,dy=s.sub(z[0],x),s.sub(z[1],-zz); ca,sa=math.cos(a),math.sin(a); u=s.add(s.mul(dx,ca),s.mul(dy,sa)); v=s.sub(s.mul(dy,ca),s.mul(dx,sa)); rr=s.math('SQRT',s.add(s.mul(s.mul(u,u),1/.05**2),s.mul(s.mul(v,v),1/.13**2)))
        d=s.add(d,s.add(s.mul(s.rng(rr,1.12,.75),-.032),s.mul(s.mul(s.rng(rr,.95,1.2),s.rng(rr,1.9,1.25)),.014)))
    b=s.bump(s.add(s.noise(p,170.,2,.8),s.mul(s.noise(p,35.,4,.7),1.2)),.005,.8)
    return s.finish(s.bsdf(Base_Color=c,Roughness=.95,Normal=b,Specular_IOR_Level=.2),d,mid=.13,scale=1.)
def plaster(grey=.0):
    s=N('plaster'); p=s.pos(); c0=s.col(); z=s.sep(p)
    c=hsv(s,c0,sa=.55,v=.74); m=s.noise(p,.7,6,.62); c=s.mix(.75,c,s.ramp(m,[(.28,(.50,.46,.42)),(.5,(.86,.84,.82)),(.75,(1.02,1.,.98))]),'MULTIPLY')
    st=s.noise(s.scale(p,(1.8,1.8,.13)),1.1,5,.65); c=s.mix(s.mul(s.rng(st,.52,.74),.5),c,hexl(0x6b4a38))
    chip=s.rng(s.add(s.noise(p,1.9,7,.68),s.mul(s.rng(z[2],2.2,0.),.07)),.665,.68); c=s.mix(chip,c,s.mix(s.noise(p,7.,4),hexl(0x8c5a40),hexl(0xb98a66)))
    ao=s.n('AmbientOcclusion',{'Distance':.7},samples=3).outputs[1]; c=s.mix(s.rng(ao,.85,.25,0.,.65),c,hexl(0x4a3328))
    h=s.add(s.mul(s.noise(p,5.,6,.62),.5),s.add(s.mul(s.noise(p,40.,3,.7),.14),s.mul(chip,-.55)))
    cr=s.rng(s.vor(s.vec('ADD',p,s.scale(s.noise(p,1.4,4,.6,col=True),(.9,.9,.9))),.55,'DISTANCE_TO_EDGE'),0.,.012); cr=s.math('MAXIMUM',cr,s.rng(s.noise(p,.33,3),.60,.52)); h=s.add(h,s.mul(cr,.35)); c=s.mix(s.mul(s.sub(1.,cr),.5),c,(.03,.02,.015))
    return s.finish(s.bsdf(Base_Color=c,Roughness=s.rng(m,.3,.7,.92,.78),Normal=s.bump(h,.045,.75),Specular_IOR_Level=.3))
def pave(shine=.0):
    s=N('pave'); p=s.pos(); w=s.vec('ADD',p,s.scale(s.vec('SUBTRACT',s.noise(p,.55,3,.5,col=True),(.5,.5,.5)),(.38,.38,0)))
    br=s.n('TexBrick',{'Vector':w,'Color1':(0,0,0,1),'Color2':(1,1,1,1),'Mortar':(.5,.5,.5,1),'Scale':1.,'Mortar Size':.022,'Mortar Smooth':.55,'Brick Width':1.25,'Row Height':.82},offset=.37,squash=.75,squash_frequency=3); tone=br.outputs[0]; mo=br.outputs[1]
    c=s.ramp(s.add(s.mul(tone,.62),s.mul(s.noise(p,1.1,6,.65),.38)),[(.12,hexl(0x7d5540)),(.4,hexl(0xa67a5d)),(.65,hexl(0xbd9473)),(.9,hexl(0xcfab89))]); sp=s.noise(p,24.,5,.75); c=s.mix(.4,c,s.ramp(sp,[(.3,(.45,.42,.4)),(.65,(1.,1.,1.))]),'MULTIPLY')
    dust=s.rng(s.noise(p,.45,5,.6),.45,.68); c=s.mix(s.mul(mo,.85),c,hexl(0x8d6242)); c=s.mix(s.mul(dust,.5),c,hexl(0xbd8a5c))
    h=s.add(s.mul(s.sub(1.,mo),.55),s.add(s.mul(s.noise(p,2.5,6,.6),.35),s.add(s.mul(tone,.12),s.mul(sp,.08))))
    r=s.add(s.mul(s.rng(s.noise(p,2.,5),.35,.7,.38,.72),1.-shine),s.mul(dust,.3))
    return s.finish(s.bsdf(Base_Color=c,Roughness=r,Normal=s.bump(h,.04,.9)))
def wood():
    s=N('wood'); p=s.pos(); c=hsv(s,s.col(),sa=.75,v=.62); uv=s.n('UVMap',uv_map='uv').outputs[0]
    g=s.noise(s.scale(p,(3.,3.,14.)),1.5,6,.7,.6); c=s.mix(.8,c,s.ramp(g,[(.3,(.38,.33,.3)),(.55,(.95,.92,.9)),(.8,(1.1,1.05,1.))]),'MULTIPLY')
    return s.finish(s.bsdf(Base_Color=c,Roughness=s.rng(g,.3,.7,.8,.55),Normal=s.bump(g,.02,.6)))
def bark():
    s=N('bark'); p=s.pos(); g=s.noise(s.scale(p,(9.,9.,2.2)),1.2,6,.7,1.2); c=s.ramp(g,[(.3,hexl(0x2e211a)),(.55,hexl(0x6b5444)),(.75,hexl(0x988070))])
    return s.finish(s.bsdf(Base_Color=c,Roughness=.95,Normal=s.bump(g,.06,1.)))
def wear(s,c,metalc,amt=.5):
    b=s.n('Bevel',{'Radius':.02},samples=4).outputs[0]; d=s.n('VectorMath',operation='DOT_PRODUCT'); s.set(d.inputs[0],b); s.set(d.inputs[1],s.nrm()); e=s.rng(d.outputs['Value'],.995,.93)
    w=s.math('GREATER_THAN',s.add(s.mul(e,.5),s.noise(s.pos(),14.,6,.7)),.86 if amt>.4 else .95); return s.mix(w,c,metalc),w
def metal():
    s=N('metal'); p=s.pos(); c0=s.col(); r=s.sep(c0); cop=s.rng(s.sub(r[0],r[1]),.15,.28)   # copper parts are orange in the game
    n=s.noise(p,3.,6,.65); cu=s.ramp(n,[(.3,hexl(0x6d3a24)),(.5,hexl(0xb86f4a)),(.7,hexl(0xd08a60))]); pat=s.rng(s.noise(p,2.1,7,.72),.57,.66); cu=s.mix(s.mul(pat,.8),cu,hexl(0x4f8878))
    pa=hsv(s,c0,sa=.85,v=.5); pa,w=wear(s,pa,hexl(0x77706a),.5); rust=s.rng(s.noise(p,4.,7,.7),.6,.68); pa=s.mix(s.mul(rust,.85),pa,hexl(0x5e3019))
    c=s.mix(cop,pa,cu); me=s.add(s.mul(cop,s.sub(1.,s.mul(pat,.9))),s.mul(s.sub(1.,cop),s.mul(w,.9)))
    return s.finish(s.bsdf(Base_Color=c,Metallic=me,Roughness=s.rng(n,.3,.7,.5,.26),Normal=s.bump(s.noise(p,7.,5,.6),.012,.5)))
def cloth():
    s=N('cloth'); p=s.pos(); c=hsv(s,s.col(),sa=.85,v=.7); c=s.mix(.6,c,s.ramp(s.noise(p,1.6,6,.65),[(.3,(.55,.53,.5)),(.7,(1.,1.,1.))]),'MULTIPLY'); uv=s.n('UVMap',uv_map='uv').outputs[0]
    f=s.noise(s.scale(p,(1.,1.,.35)),2.6,3,.5); wv=s.n('TexWave',{'Vector':p,'Scale':60.}).outputs[1]
    sh=s.bsdf(Base_Color=c,Roughness=.9,Sheen_Weight=.3,Normal=s.bump(s.add(f,s.mul(wv,.02)),.09,.7)); tr=s.n('BsdfTranslucent',{'Color':c}).outputs[0]; x=s.n('MixShader',{'Fac':.25}); s.set(x.inputs[1],sh); s.set(x.inputs[2],tr)
    return s.finish(x.outputs[0])
def shell(name='shell'):
    """Painted machine casing with chipped edges, grime and fine scratches."""
    s=N(name); p=s.n('TexCoord').outputs['Object']; c0=s.col(); r=s.sep(c0); cop=s.rng(s.sub(r[0],r[1]),.18,.3)
    c=hsv(s,c0,sa=1.,v=.72); c,w=wear(s,c,hexl(0x8d8a86),.6); gr=s.noise(p,2.2,7,.68); ao=s.n('AmbientOcclusion',{'Distance':.25},samples=3).outputs[1]; c=s.mix(s.add(s.mul(s.rng(gr,.5,.72),.28),s.rng(ao,.8,.2,0.,.6)),c,hexl(0x3b2a20))
    cu=s.ramp(gr,[(.3,hexl(0x7a4028)),(.6,hexl(0xc47a52))]); c=s.mix(cop,c,cu)
    return s.finish(s.bsdf(Base_Color=c,Metallic=s.math('MAXIMUM',cop,s.mul(w,.9)),Roughness=s.add(s.rng(gr,.35,.7,.28,.5),s.mul(w,.1)),Coat_Weight=.25,Coat_Roughness=.2,Normal=s.bump(s.add(s.mul(s.noise(p,30.,3),.1),s.mul(w,-.4)),.004,.6)))
def glow(strength,name='glow',flat=None):
    s=N(name); c=s.col() if flat is None else flat
    return s.finish(s.bsdf(Base_Color=c,Roughness=.3,Emission_Color=c,Emission_Strength=strength),haze=False)
def glass():
    s=N('glassday'); p=s.pos(); return s.finish(s.bsdf(Base_Color=(.02,.025,.03),Roughness=.12,Normal=s.bump(s.noise(p,2.,2),.01,.3),Specular_IOR_Level=.8))
def flat():
    s=N('flat'); p=s.pos(); c=hsv(s,s.col(),sa=.8,v=.7); c=s.mix(.4,c,s.ramp(s.noise(p,6.,5),[(.3,(.5,.5,.5)),(.7,(1,1,1))]),'MULTIPLY'); return s.finish(s.bsdf(Base_Color=c,Roughness=.75,Normal=s.bump(s.noise(p,20.,4),.01,.5)))
def water():
    s=N('water'); p=s.pos(); return s.finish(s.bsdf(Base_Color=(.03,.10,.10),Roughness=.04,Specular_IOR_Level=.6,Normal=s.bump(s.noise(p,5.,3,.5,.6),.03,.35)))
def leaf(a=0x55663a,b=0x8b8f52):
    s=N('leaf'); r=s.rid(); c=s.mix(r,hexl(a),hexl(b)); sh=s.bsdf(Base_Color=c,Roughness=.6); tr=s.n('BsdfTranslucent',{'Color':s.mix(.5,c,(.35,.38,.08))}).outputs[0]; x=s.n('MixShader',{'Fac':.35}); s.set(x.inputs[1],sh); s.set(x.inputs[2],tr); return s.finish(x.outputs[0])
def sign(path):
    s=N('sign'); im=s.n('TexImage',{'Vector':s.n('UVMap',uv_map='uv').outputs[0]}); im.image=bpy.data.images.load(path); p=s.pos(); worn=s.rng(s.noise(p,9.,7,.7),.70,.62); x=s.n('MixShader'); s.set(x.inputs[0],s.mul(im.outputs[1],worn)); s.set(x.inputs[1],s.n('BsdfTransparent').outputs[0]); s.set(x.inputs[2],s.bsdf(Base_Color=hsv(s,im.outputs[0],v=.7),Roughness=.8)); return s.finish(x.outputs[0])
def mesh_():
    s=N('wire'); uv=s.sep(s.n('UVMap',uv_map='uv').outputs[0]); a=s.math('FRACT',s.mul(s.add(uv[0],uv[1]),5.)); b=s.math('FRACT',s.mul(s.sub(uv[0],uv[1]),5.)); m=s.math('MINIMUM',s.math('MINIMUM',a,b),s.math('MINIMUM',s.sub(1.,a),s.sub(1.,b))); x=s.n('MixShader'); s.set(x.inputs[0],s.math('LESS_THAN',m,.07)); s.set(x.inputs[1],s.n('BsdfTransparent').outputs[0]); s.set(x.inputs[2],s.bsdf(Base_Color=(.06,.06,.07),Metallic=.8,Roughness=.45)); return s.finish(x.outputs[0])
