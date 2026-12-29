R='WizWorld/Assets/Academy/'
def ed(f,*rs):
    p=R+f; s=open(p,encoding='utf8',newline='').read()
    for a,b in rs: assert s.count(a)==1,(f,s.count(a),a[:80]); s=s.replace(a,b)
    return p,s
out=[]
out.append(ed('Scripts/World/Level.cs',
 ('public float reflection = .35f, skyBoost = 1; [Tooltip("Only','public float reflection = .35f, skyBoost = 1; [Tooltip("Browsers only: how thick the air is, 1 is usual")] public float haze = 1; [Tooltip("Only'),
 ('(!z.when || z.when.busy || z.when.done)','(tour != null || !z.when || z.when.busy || z.when.done)'),
 ('hf = Color.clear; float sum = 0, r = 0, k = 0;\n            foreach (var z in zones)\n            {\n                var w = Weight(z, at);','hf = Color.clear; float sum = 0, r = 0, k = 0, thick = 0;\n            foreach (var z in zones)\n            {\n                var w = Weight(z, at); thick += z.haze * w;'),
 ('air.a = Mathf.Lerp(.014f, .0035f, day);','thick /= sum; air *= Mathf.Sqrt(thick); air.a = Mathf.Lerp(.014f, .0035f, day) * thick;'),
 ('var turn = 0; var clock = Time.realtimeSinceStartup;','''var turn = 0; var clock = Time.realtimeSinceStartup;
            // things that only show later: the creatures, stones that wait below, and the shadows a lamp throws
            var woken = new System.Collections.Generic.List<GameObject>(); void Rouse(Prowler q) { if (q && !q.gameObject.activeSelf) { q.gameObject.SetActive(true); woken.Add(q.gameObject); } } if (depths) { Rouse(depths.young); Rouse(depths.mother); } if (watcher) Rouse(watcher.beast);
            var torch = new GameObject("Torch").AddComponent<Light>(); torch.type = LightType.Point; torch.range = 40; torch.intensity = .02f; torch.shadows = LightShadows.Soft;'''),
 ('foreach (var q in z.parts) if (q) q.forceRenderingOff = false; foreach (var v in veils)','var hidden = Array.FindAll(z.parts, q => q && !q.enabled); foreach (var q in hidden) q.enabled = true; foreach (var q in z.parts) if (q) q.forceRenderingOff = false; foreach (var v in veils)'),
 ('(turn - 1 + k / 6f) / zones.Length) + " %", 0); yield return null; }','(turn - 1 + k / 6f) / zones.Length) + " %", 0); torch.transform.position = rig.spy.Value; yield return null; }\n                foreach (var q in hidden) q.enabled = false;'),
 ('            rig.spy = null; tour = null;','            Destroy(torch.gameObject); foreach (var o in woken) o.SetActive(false); rig.spy = null; tour = null;')))
out.append(ed('Editor/Build/Chapter.cs',('reflection = .5f, skyBoost = 2.6f, heroA = C(.42f, 1.3f, 1.8f)','reflection = .5f, skyBoost = 2.6f, haze = .45f, heroA = C(.42f, 1.3f, 1.8f)')))
out.append(ed('Editor/Build/DepthsBuild.cs',
 ('new Vector3(27, .8f, Cave + 1), C(.16f, .62f, .85f), 60, 26, false, .3f)','new Vector3(19, 4.5f, Cave + 1), C(.30f, .66f, .90f), 95, 26, false, .3f)'),
 ('new Vector3(20.5f, 0, wa.z); d.mother = Beast("The mother", 3.3f,','new Vector3(17.5f, 0, wa.z); d.mother = Beast("The mother", 3.7f,'),('Ground(k, 20.5f, c.z)','Ground(k, 17.5f, c.z)')))
p,s=ed('Scripts/World/Depths.cs',('mother.lids = .35f; mother.fury = .3f;','mother.lids = .15f; mother.glow = .55f; mother.fury = .3f;'),('mother.lids = .8f; mother.fury = 0; yield','mother.lids = .8f; mother.glow = .10f; mother.fury = 0; yield'))
i=s.index('        IEnumerator Rises()'); j=s.index('            h.Black(1, 1.8f); yield return Wait(2.4f); h.Title("The Guardian Wakes"')
new='''        IEnumerator Rises()
        {
            // o points to the open side of the cavern: from there nothing stands between them and her
            stage = 5; p.control = false; ward.Wake(); var c = ward.transform.position; var m = mother.transform.position; m.y = transform.position.y; var d = U.Flat(c - m).normalized; var o = -Vector3.Cross(Vector3.up, d); var me = Ground(c + o * 7.6f + d * 1.0f); p.Teleport(me, U.Yaw(U.Flat(m - me))); g.Place(Ground(c + o * 9.0f + d * 1.6f), m); p.actor.lookPoint = c + Vector3.up * 2; p.actor.lookWant = 1; p.face.mood = Face.Mood.Wonder; g.Look.mood = Face.Mood.Wonder;
            rig.Play(new CamRig.Shot(c + d * 7.0f + o * 9.5f + Vector3.up * 1.7f, c + Vector3.up * 1.4f, c + d * 6.0f + o * 8.8f + Vector3.up * 1.9f, c + Vector3.up * 2.4f, 5.2f, 54, 50), 0); yield return Wait(4.6f);
            // ---- she rises out of the water
            riseWant = 1; mother.lids = 0; mother.low = .3f; mother.look = me + Vector3.up * 4; p.actor.lookPoint = m + Vector3.up * 4; Sfx.Play("deep_move", mother.Head, 1); rig.Shake(.5f, 6); for (var i = 0; i < 3; i++) Fx.Dust(m + d * 3 + o * (i * 2 - 2), 1.6f);
            rig.Play(new CamRig.Shot(c + d * 5.6f + o * 7.4f + Vector3.up * 1.0f, m + Vector3.up * 1.4f, c + d * 6.6f + o * 7.8f + Vector3.up * 1.2f, m + Vector3.up * 3.8f, 7.5f, 42, 48), 0); yield return Wait(2.6f); yield return Talk(Guide.Reply("Professor... she's waking up.", 2.4f), L("Don't move. Let her look at you.", 2.8f, Face.Mood.Alert)); yield return Wait(.6f);
            // ---- eye to eye
            mother.low = .75f; mother.look = p.actor.Eyes.position; young.look = mother.Head; young.low = 0; yield return Wait(.5f); var f = mother.Head; p.actor.lookPoint = f; var to = U.Flat(me - m).normalized; var by = Vector3.Cross(Vector3.up, to); if (Vector3.Dot(by, o) > 0) by = -by; rig.Play(new CamRig.Shot(me + to * 1.8f + by * .85f + Vector3.up * 1.5f, f, me + to * 2.1f + by * .8f + Vector3.up * 1.65f, f, 6.5f, 34, 28) { focusDistance = -1 }, 0); yield return Wait(1.4f); yield return Talk(Guide.Reply("She isn't angry.", 1.8f), L("No. She's thanking you.", 2.6f, Face.Mood.Warm)); p.face.mood = Face.Mood.Warm;
            // ---- and the whole cavern hears her
            mother.low = 0; rig.Play(new CamRig.Shot(c + d * 6.5f + o * 10.5f + Vector3.up * 2.2f, m + Vector3.up * 3.4f, c + d * 9 + o * 11.5f + Vector3.up * 4.0f, m + Vector3.up * 3.4f, 7, 52, 56), 0); yield return Wait(.8f); StartCoroutine(mother.Roar(3)); StartCoroutine(young.Roar(2)); yield return Wait(4.2f);
'''
s=s[:i]+new.replace('\n','\r\n' if '\r\n' in s else '\n')+s[j:]; out.append((p,s))
for p,s in out: open(p,'w',encoding='utf8',newline='').write(s)
print('written',len(out))
