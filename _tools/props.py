import sys; sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools')
from kit import *
clean(); random.seed(2)
# ---------------- wand: 35 cm, turned handle, slightly crooked; grip at the origin, pointing up (+z -> becomes forward in the game)
bend=lambda p: Vector((p.x+.010*max(0,p.z-.10)*math.sin(p.z*16)*1.6,p.y+.006*max(0,p.z-.05)*math.sin(p.z*11+1)*1.5,p.z))
prof=[(0,-.082),(.0052,-.081),(.0092,-.076),(.0098,-.070),(.0078,-.064),(.0066,-.061),(.0088,-.058),(.0092,-.055),(.0074,-.051)]
for i in range(15):
    z=-.048+i*.0062; prof.append((.0086+.0010*math.sin(i*math.pi/14)+(.0009 if i%2 else 0),z))
prof+=[(.0076,.045),(.0096,.049),(.0100,.053),(.0082,.058),(.0066,.062)]
for i in range(26):
    u=i/25; z=.066+u*.205; prof.append((.0060*(1-u)+.0019*u+.0004*math.sin(i*2.3),z))
prof+=[(.0013,.274),(0,.2755)]
w=lathe(prof,18,'Prop/Wood','wand',twist=9,bend=bend,flute=.16,flutes=3,fz=(.07,.20)); smooth(w,50)
r1=lathe([(.0060,.0455),(.0104,.0462),(.0110,.050),(.0104,.0538),(.0060,.0545)],20,'Prop/Brass','r1'); smooth(r1,50)
r2=lathe([(.0050,-.0645),(.0094,-.0640),(.0098,-.0615),(.0094,-.0590),(.0050,-.0585)],20,'Prop/Brass','r2'); smooth(r2,50)
wand=join([w,r1,r2],'Wand'); P=[piece(wand,'Wand',ao=.02,rays=20,edge=.7)]
# ---------------- lantern: hangs from its ring at the origin
B='Prop/Brass'; parts=[]
parts.append(tube(ringpts((0,0,-.022),.022,22,'y'),.0030,8,B,closed=True))
parts.append(lathe([(0,-.046),(.010,-.047),(.0125,-.051),(.008,-.056),(.012,-.060),(.030,-.066),(.050,-.080),(.056,-.088),(.057,-.094),(.050,-.097),(.030,-.096),(0,-.095)],28,B))
for i in range(6):
    a=i*math.pi/3; p=lambda r,z,a=a:(r*math.cos(a),r*math.sin(a),z); parts.append(tube([p(.047,-.092),p(.050,-.13),p(.052,-.18),p(.050,-.225),p(.048,-.245)],.0028,7,B))
for z in (-.128,-.214): parts.append(tube(ringpts((0,0,z),.0515,30,'z'),.0018,6,B,closed=True))
parts.append(lathe([(0,-.238),(.046,-.238),(.054,-.242),(.057,-.249),(.054,-.257),(.060,-.262),(.062,-.268),(.056,-.274),(.030,-.277),(0,-.277)],28,B))
for i in range(12):
    a=i*math.pi/6; parts.append(box(.004,.010,.008,(.0535*math.cos(a),.0535*math.sin(a),-.091),Euler((0,0,a)),B,bev=.001))
for q in parts: smooth(q,45)
cd=lathe([(0,-.238),(.017,-.238),(.0172,-.212),(.0165,-.196),(.0150,-.193),(.006,-.1945),(0,-.195)],20,'Prop/Parchment'); smooth(cd,50); parts.append(cd)
wk=tube([(0,0,-.196),(.0008,0,-.188),(.002,.001,-.183)],.0011,6,'Prop/Iron'); parts.append(wk)
lan=join(parts,'Lantern'); P.append(piece(lan,'Lantern',ao=.05,rays=24,edge=.8))
gl=lathe([(.0465,-.236),(.0485,-.20),(.0490,-.165),(.0485,-.13),(.0465,-.097)],28,'Glass'); smooth(gl,80); P.append(piece(gl,'LanternGlass',ao=0,edge=0))
save(ART+'props_hand.amesh',P)
wand2=bpy.data.objects.get('Wand'); 
if wand2: wand2.location=(.25,0,-.12); wand2.scale=(1,1,1)
for n,c in (('Prop/Brass',(.75,.52,.2,1)),('Prop/Wood',(.12,.05,.025,1)),('Prop/Parchment',(.8,.72,.55,1)),('Glass',(.9,.7,.4,1))):
    m=slot(n); m.use_nodes=True; b=m.node_tree.nodes.get('Principled BSDF')
    if b: b.inputs['Base Color'].default_value=c; b.inputs['Roughness'].default_value=.35 if 'Brass' in n else .55; b.inputs['Metallic'].default_value=1 if 'Brass' in n else 0
bpy.data.objects['lathe.004' if 'lathe.004' in bpy.data.objects else gl.name].hide_render=True
shot('C:/Users/addu3/Desktop/wizworld/_tools/out/props.png',res=800,dist=3.4)
