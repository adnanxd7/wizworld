A='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/'
def r(p,*ab):
    s=open(A+p,encoding='utf8').read()
    for a,b in ab: assert s.count(a)==1,(p,s.count(a),a); s=s.replace(a,b)
    return p,s
out=[]
out.append(r('Scripts/World/Riddle.cs',
 ('A sealed door that asks a question','A sealed way (a door, or a bridge) that may ask a question'),
 ('public int right = 1; public string question = "";','public int right = 1; public string question = ""; [Tooltip("What the right answer sets in motion")] public Mend then;'),
 ('static void Nothing() {}','') if False else ('void Ready(bool on)','bool sent; void Ready(bool on)'),
 ('slabs[i].words.SetPropertyBlock(mp);','if (!slabs[i].words) return; slabs[i].words.SetPropertyBlock(mp);'),
 ('Light(U.Smooth(1.2f, 5.2f, openT));','if (then && !sent && openT > 2.4f) { sent = true; then.Begin(); } Light(U.Smooth(1.2f, 5.2f, openT));')))
out.append(r('Scripts/World/Mend.cs',('/// <summary>Puts every stone in its place at once.</summary>','/// <summary>Starts without a spell of its own, when something else sets it off.</summary>\n        public void Begin() { if (!busy && !done) StartCoroutine(fromBelow ? Rise() : Build()); }\n        /// <summary>Puts every stone in its place at once.</summary>')))
out.append(r('Scripts/World/Level.cs',
 ('public Riddle riddle;','[Tooltip("The question before the bridge, and the sealed door")] public Riddle riddle, door;'),
 ('z > 103 && (!guide || guide.Told(bridgeStop) || (alone += Time.deltaTime) > 9)','z > 100.5f && (!guide || guide.Told(bridgeStop) || (alone += Time.deltaTime) > 16)'),
 ('Next(pad ? "Hold the left trigger to aim at the broken bridge, then cast Restora" : "Hold the right mouse button to aim at the broken bridge, then click left to cast Restora"); break;','{ riddle.Ask(); Next(riddle.question + (pad ? "\\nAim at your answer and cast Restora" : "\\nAim at your answer with the right mouse button, then click left to cast Restora")); } break;'),
 ('if (!riddle) break; if (riddle.done) step = 13; else if (!guide || guide.Told(doorStop) || (z > doorAt - 14 && (alone += Time.deltaTime) > 9)) { riddle.Ask(); Next(riddle.question + (pad ? "\\nAim at your answer and cast Restora" : "\\nAim at your answer with the right mouse button, then click left to cast Restora")); } break;','if (!door) break; if (door.done) step = 13; else if (z > doorAt - 13.5f) { door.Ask(); Next(pad ? "The door is sealed. Aim at it and cast Restora" : "The door is sealed. Aim at it with the right mouse button, then click left to cast Restora"); } break;'),
 ('case 12: if (riddle.busy || riddle.done)','case 12: if (door.busy || door.done)'),('case 13: if (riddle.done)','case 13: if (door.done)'),
 ('AtBridge(); I.bridge.Finish();','AtBridge(); I.riddle.Finish(); I.bridge.Finish();'),('AtDoor(); I.riddle.Finish();','AtDoor(); I.door.Finish();')))
b=r('Editor/Build/BridgeBuild.cs',
 ('public static (Mend bridge, Riddle riddle, Transform nave) Shell','public static (Mend bridge, Riddle riddle, Riddle door, Transform nave) Shell'),
 ('var riddle = Hall(root); return (bridge, riddle, Nave());','var door = Hall(root); var riddle = Question(root, bridge); return (bridge, riddle, door, Nave());'),
 ('t.size = 3.6f; t.reach = 32;','t.size = 3.6f; t.reach = 32; t.ready = false;'),
 ('var rd = g.gameObject.AddComponent<Riddle>(); rd.question = "Which sentence is grammatically correct?"; rd.right = 1; AMeshSet.Piece P(string n)','var rd = g.gameObject.AddComponent<Riddle>(); rd.right = 0; AMeshSet.Piece P(string n)'))
s=b[1]; i=s.index('            var why = new[] {'); j=s.index('            // light that comes on behind the round window'); block=s[i:j]
s=s[:i]+'''            { var o = Kit.Group("Seal", g, new Vector3(0, 0, .6f)); var t = o.gameObject.AddComponent<SpellTarget>(); t.spell = Spell.Restora; t.label = "Sealed door"; t.centre = new Vector3(0, 3.4f, 0); t.size = 2.6f; t.reach = 22; rd.slabs = new[] { new Riddle.Slab { target = t, why = "" } }; }
'''+s[j:]
n=block.replace('var z = Tablets - Front + (i == 1 ? .35f : 0);','var z = i == 1 ? .35f : 0;').replace('H(X + x, Front + z) - Up - .05f','Garden.H(at.x + x, at.z + z) - at.y - .05f').replace('(i - 1) * 3.5f','(i - 1) * 3.3f')
assert n!=block and 'Garden.H' in n and 'i == 1 ? .35f : 0;' in n
k=s.rindex('    }\n}'); s=s[:k]+'''        /// <summary>Three stones before the broken bridge carry three answers; the right one wakes the bridge.</summary>
        static Riddle Question(Transform root, Mend bridge)
        {
            var at = new Vector3(Garden.PathX(109), Y, 109f); var g = Kit.Group("Question", root, at); var rd = g.gameObject.AddComponent<Riddle>(); rd.question = "Which sentence is grammatically correct?"; rd.right = 1; rd.then = bridge; AMeshSet.Piece P(string n) => Kit.Set("front").Find(n);
'''+n+'''            return rd;
        }
'''+s[k:]
out.append((b[0],s))
out.append(r('Editor/Build/Chapter.cs',
 ('lv.riddle = beyond.riddle;','lv.riddle = beyond.riddle; lv.door = beyond.door;'),('when = lv.riddle,','when = lv.door,'),('lv.bridge, lv.riddle, lv.watcher.seal','lv.bridge, lv.riddle, lv.door, lv.watcher.seal'),
 ('S(P(104) - .6f, 104), S(P(108) - .7f, 108.2f), S(P(110) - 1.35f, 112.0f), S(P(120) - .8f, 114.6f)','S(P(101) - .6f, 101), S(P(104) - 2.6f, 104.4f), S(P(107) - 4.3f, 106.6f), S(P(120) - .8f, 114.6f)'),
 ('look = new Vector3(P(120), 1, 127) } };','look = new Vector3(P(120), 1, 127) }, new Guide.Line { words = "You\'ve learnt the spell. Now let\'s see whether you understand when to use it.", move = "m_gestic_talk_relaxed_01", time = 5.4f, mood = Face.Mood.Warm, look = new Vector3(P(109), 4.3f, 109) } };')))
p,c=out.pop(); i=c.index(' g.way[25].say = new[]'); j=c.index(' return g;',i); c=(c[:i]+c[j:]).replace('g.way[25].until = lv.riddle','g.way[25].until = lv.door'); out.append((p,c))
p,t=r('Editor/PlayTest.cs',('l.bridge.busy || l.riddle.busy)','l.bridge.busy || l.riddle.busy || l.door.busy)'),('bold && !l.riddle.done','bold && !l.door.done'),
 ('else if (!l.bridge.done) Shoot(l.bridge.GetComponent<SpellTarget>()); else if (l.Step == 12) { var s = l.riddle.slabs[l.riddle.right].target;','else if (l.Step == 8 || l.Step == 12) { var s = l.Step == 8 ? l.riddle.slabs[l.riddle.right].target : l.door.slabs[0].target;'),
 (' else if (!l.bridge.done && l.Step == 8) Shoot(l.bridge.GetComponent<SpellTarget>());',''),
 ('else if (!l.riddle.done && l.Step == 12) { var s =','else if (!l.door.done && l.Step == 12) Shoot(l.door.slabs[0].target);\n            else if (!l.riddle.done && l.Step == 8) { var s ='))
out.append((p,t))
import sys
if 'go' in sys.argv:
    for p,s in out: open(A+p,'w',encoding='utf8',newline='\n').write(s)
print('fits',len(out))
