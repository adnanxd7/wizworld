using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>After the fall: a winding way up the mountain outside of the ruins, a wall of black glass that the professor breaks, and the wall that only lets the student through.</summary>
    [DefaultExecutionOrder(60)]
    public class Outside : MonoBehaviour
    {
        public const float From = -700, Door = -492, To = -440;      // from the hillside to the hidden wall, and the golden hall behind it
        public Vector3 start; public float startYaw; public Guide.Stop[] way = new Guide.Stop[0], hallWay = new Guide.Stop[0]; public int glassStop, wallStop;
        [Header("The black glass")] public Transform[] shards = new Transform[0]; public Collider glassBlock; public Light glassGlow; public Vector3 glassAt;
        [Header("The hidden way in")] public Renderer panel; public Collider panelBlock; public OldMagic swirl; public Vector3 swirlAt, inside, insideProf; public float exitZ;
        [NonSerialized] public bool on, glassDone, entered, left; float open, openWant, castT = -1; bool prompt; Vector3 aim; MaterialPropertyBlock mp; Material glassMat; Guide.Stop[] later; int stage; float stageT;
        static readonly int Open = Shader.PropertyToID("_Open"); static readonly Color Cold = new Color(.45f, .78f, 1.5f);
        Level L => Level.I; Guide G => Level.I.guide; Hints H => Level.I.hints; Vector3 W(Vector3 v) => transform.TransformPoint(v); static Vector3 X(float x, float y, float z) => new Vector3(x, y, z);

        void Awake() { mp = new MaterialPropertyBlock(); Show(0); }
        void Show(float metres) { open = metres; if (!panel) return; panel.GetPropertyBlock(mp); mp.SetFloat(Open, metres); mp.SetVector("_Mid", W(swirlAt)); panel.SetPropertyBlock(mp); }

        /// <summary>Before the film, so that the student already lies here when it ends.</summary>
        public void Ready(Player p) { on = true; later = G.way; p.Teleport(W(start), startYaw); }
        /// <summary>The student stands again: the two talk, then the professor goes ahead.</summary>
        public void Woke() { StartCoroutine(Story()); }
        static Guide.Line P(string words, Face.Mood mood, string move = null) => new Guide.Line { words = words, time = 1.5f, mood = mood, move = move };
        static Guide.Line S(string words) => Guide.Reply(words, 1.5f);
        IEnumerator Say(params Guide.Line[] l) { while (G.Talking) yield return null; G.Tell(l); yield return null; while (G.Talking) yield return null; }
        float Far(Vector3 at) => U.Flat(Player.I.transform.position - W(at)).magnitude;

        IEnumerator Story()
        {
            var p = Player.I; H.Title("Below the Ruins", 5); L.GiveLanternIfNone();
            yield return Say(P("Easy. Easy now. Don't sit up too fast.", Face.Mood.Warm), S("We fell. We fell all that way... how are we alive?"), P("I have no idea. Truly. Something caught us, and it wasn't me.", Face.Mood.Worried), S("Where's Mr. Pell?"), P("I didn't see him land. We'll find him. Come on, up you get.", Face.Mood.Worried, "m_gestic_talk_relaxed_01"));
            G.Follow(way); stage = 1; stageT = 0; yield return AtGlass(); yield return AtWall();
        }
        /// <summary>The wall of black glass: he goes to his place before it, they talk, he breaks it.</summary>
        IEnumerator AtGlass()
        {
            var p = Player.I; var spot = way[glassStop].at; for (var t = 0f; ; ) { var near = Far(glassAt) < (t > 0 ? 11 : 9); if (near && (G.At(glassStop) || t > 14)) break; t = near ? t + Time.deltaTime : 0; yield return null; }
            stage = 2; H.Say("", 0); G.Hold(spot, W(glassAt)); for (var t = 0f; t < 5 && U.Flat(G.transform.position - spot).magnitude > .4f; t += Time.deltaTime) yield return null;
            if (U.Flat(G.transform.position - spot).magnitude > 1) { spot.y = Physics.Raycast(new Vector3(spot.x, W(glassAt).y + 3, spot.z), Vector3.down, out var h, 9, ~(1 << 2 | 1 << 9 | 1 << G.gameObject.layer | 1 << p.gameObject.layer), QueryTriggerInteraction.Ignore) ? h.point.y : W(glassAt).y; G.Place(spot, W(glassAt)); }
            p.face.mood = Face.Mood.Wonder; yield return Say(S("Is that... ice?"), P("Ice melts. No, that's an enchantment. An old one, too. Stand behind me.", Face.Mood.Stern), S("Can you break it?"), P("Let's find out, shall we?", Face.Mood.Warm)); while (Far(glassAt) > 16) yield return null; yield return Break(p); p.face.mood = Face.Mood.Calm;
            yield return Say(P("Phew. I'm too old for this.", Face.Mood.Pain), S("How did you do that? Could I learn it?"), P("You'll have to. But a spell won't listen to you until you've earned it. These ruins ask questions, you see. Answer them, and they teach you.", Face.Mood.Warm, "m_gestic_talk_relaxed_01"), S("And if I get one wrong?"), P("Then you try again. That's rather the point of learning.", Face.Mood.Warm)); G.Free(); stage = 3; H.Say("Go up the stairs", 6);
        }
        /// <summary>The light on the ruined wall, which only the student sees. The stone turns clear the nearer the student comes.</summary>
        IEnumerator AtWall()
        {
            var p = Player.I; while (Far(swirlAt) > 10.5f) yield return null; swirl.show = 1; Sfx.Play("crystal_hum", W(swirlAt), 1); for (var t = 0f; t < 1.2f; t += Time.deltaTime) yield return null; p.face.mood = Face.Mood.Wonder; stage = 4;
            StartCoroutine(Look(W(swirlAt), 3.6f)); openWant = 1.35f; yield return Say(S("There. It's that light again. On the wall."), P("I see a wall. A perfectly ordinary wall.", Face.Mood.Wonder)); while (open < .55f) yield return null; yield return Say(S("No, there's something behind it. A hall, I think. It's all gold.")); prompt = true;
            var warned = false; while (!entered) { if (!warned && Far(swirlAt) < 3.4f) { warned = true; G.Tell(P("Now wait a moment, don't touch any...", Face.Mood.Alert)); } yield return null; }
        }
        IEnumerator Look(Vector3 at, float time) { var rig = CamRig.I; for (var t = 0f; t < time; t += Time.deltaTime) { rig.focus = at; rig.focusWeight = Player.I.control && !Player.I.Aiming ? .7f * Mathf.Sin(Mathf.Clamp01(t / time) * Mathf.PI) : 0; yield return null; } rig.focusWeight = 0; }

        /// <summary>Two blows of the professor's wand: the first only cracks it.</summary>
        IEnumerator Break(Player p)
        {
            var rig = CamRig.I; var b = G.Body; var wand = b.GetComponentInChildren<Wand>(true); var tint = wand ? wand.colour : Color.white; G.Hold(G.transform.position, W(glassAt)); aim = W(glassAt + X(0, 1.9f, 0)); p.control = false; var g0 = G.transform.position; var to = U.Flat(W(glassAt) - g0).normalized; var side = Vector3.Cross(Vector3.up, to);
            rig.Play(new CamRig.Shot(g0 - to * 1.9f + side * 1.5f + Vector3.up * 1.9f, aim, g0 - to * 1.3f + side * 1.2f + Vector3.up * 1.75f, aim, 5.5f, 52, 44), .8f); G.Look.mood = Face.Mood.Stern; for (var t = 0f; t < .7f; t += Time.deltaTime) yield return null;
            for (var blow = 0; blow < 2; blow++)
            {
                castT = 0; Sfx.Play("wand_swish", b.transform.position, 1); for (var t = 0f; t < .62f; t += Time.deltaTime) yield return null; var tip = wand ? wand.transform.position : g0 + Vector3.up * 1.5f + to * .5f; Sfx.Play("bolt_fly", tip, .9f); var bolt = new GameObject("Bolt").AddComponent<LineRenderer>(); bolt.sharedMaterial = Fx.Get.ribbon; bolt.widthMultiplier = .16f; bolt.positionCount = 2; bolt.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                for (var t = 0f; t < .16f; t += Time.deltaTime) { var u = t / .16f; bolt.SetPosition(0, Vector3.Lerp(tip, aim, u * u)); bolt.SetPosition(1, Vector3.Lerp(tip, aim, Mathf.Sqrt(u))); yield return null; } Destroy(bolt.gameObject);
                Fx.Burst(aim, -to, Cold, blow == 0 ? 1.1f : 1.9f); rig.Shake(blow == 0 ? .35f : 1.1f, blow == 0 ? .5f : 1.0f); Sfx.Play("stone_fall", aim, 1);
                if (blow == 0) { StartCoroutine(Tremble(1.6f)); for (var t = 0f; t < 1.5f; t += Time.deltaTime) { if (t > .7f) castT = -1; yield return null; } }
            }
            Sfx.Play("coach_break", aim, .8f); Fx.Debris(aim, 1.6f); if (glassBlock) glassBlock.enabled = false; glassDone = true; yield return Fly(to);
            castT = -1; b.wandWant = 0; b.gesture = null; if (wand) { wand.power = 0; wand.colour = tint; } rig.Behind(p.transform); rig.Release(1.0f); p.control = true;
        }
        IEnumerator Tremble(float time)
        {
            var home = Array.ConvertAll(shards, s => s.localPosition); for (var t = 0f; t < time; t += Time.deltaTime) { var k = .035f * Mathf.Exp(-t * 2.4f); for (var i = 0; i < shards.Length; i++) shards[i].localPosition = home[i] + X(U.Noise(t * 21, i), U.Noise(t * 23, i + 40), 0) * k; if (glassGlow) glassGlow.intensity = 9 + 22 * Mathf.Exp(-t * 3); yield return null; }
            for (var i = 0; i < shards.Length; i++) shards[i].localPosition = home[i] + X(U.Noise(i * 3.1f, 2), U.Noise(i * 2.3f, 5), U.Noise(i * 1.7f, 9)) * .03f;
        }
        /// <summary>The pieces fly away from the blow, fall, and sink into the ground.</summary>
        IEnumerator Fly(Vector3 to)
        {
            var n = shards.Length; var v = new Vector3[n]; var spin = new Vector3[n]; var p = Array.ConvertAll(shards, s => s.position); var low = new float[n]; var mask = ~(1 << 2 | 1 << 9 | 1 << Player.I.gameObject.layer | 1 << G.gameObject.layer);
            for (var i = 0; i < n; i++) { var c = shards[i].GetComponent<Renderer>().bounds.center; var d = c - aim; v[i] = to * (3.2f + 4.5f / (1 + d.sqrMagnitude)) + d.normalized * (2.4f + 1.6f * U.Noise(i * 3.3f, 1)) + Vector3.up * (1.2f + 1.5f * U.Noise(i * 1.3f, 7)); spin[i] = X(U.Noise(i * 2.1f, 3), U.Noise(i * 2.7f, 4), U.Noise(i * 3.9f, 5)) * 420; low[i] = Physics.Raycast(c + to * 1.5f + Vector3.up, Vector3.down, out var h, 12, mask, QueryTriggerInteraction.Ignore) ? h.point.y - c.y + shards[i].position.y + .10f : -99; }
            for (var t = 0f; t < 4.6f; t += Time.deltaTime)
            {
                var dt = Time.deltaTime; for (var i = 0; i < n; i++) { v[i] += Vector3.down * (9.8f * dt); p[i] += v[i] * dt; if (p[i].y < low[i] && t < 3.2f) { p[i].y = low[i]; v[i] = X(v[i].x * .55f, Mathf.Abs(v[i].y) * .22f, v[i].z * .55f); spin[i] *= .5f; } else if (t >= 3.2f) v[i] = Vector3.down * .35f; shards[i].position = p[i]; shards[i].Rotate(spin[i] * dt, Space.World); }
                if (glassGlow) glassGlow.intensity = 34 * Mathf.Exp(-t * 2.2f); if (t > 1.7f) castT = -1; yield return null;
            }
            foreach (var s in shards) s.gameObject.SetActive(false); if (glassGlow) glassGlow.enabled = false;
        }

        void Update()
        {
            if (!on || !Level.I || !G) return; var dt = Time.deltaTime; var p = Player.I; stageT += dt; var b = G.Body;
            if (castT >= 0) { castT += dt; b.gesture = Gesture.Low; b.gestureTime = Mathf.Min(castT, Gesture.Low.length); b.wandWant = 1; b.aimDir = Vector3.Slerp(b.aimDir, (aim - b.Eyes.position).normalized, 1 - Mathf.Exp(-9 * dt)); var w = b.GetComponentInChildren<Wand>(); if (w) { w.colour = Cold; w.power = Mathf.Clamp01(castT * 1.6f); } } else if (stage == 2 && b.gesture != null) { b.gesture = null; b.wandWant = 0; }
            if (stage == 1 && stageT > 1.2f && stageT < 1.3f + dt) H.Say(Controls.PadInUse ? "Left stick to walk, right stick to look around" : "W A S D to walk, mouse to look, Shift to run", 7); if (stage == 1 && stageT > 9 && stageT < 9.1f + dt) H.Say("Follow the professor. Walk against a ledge to climb it", 8);
            if (openWant > 0 && !entered) { var near = Mathf.InverseLerp(12f, 3.6f, Far(swirlAt)); Show(Mathf.MoveTowards(open, openWant * near, dt * .55f)); }
            if (prompt && !entered && p.control && Far(swirlAt) < 2.3f) { H.Near(Controls.PadInUse ? Controls.Button(0) + "   Touch the light" : "E  Touch the light", 1); if (Controls.Interact) StartCoroutine(Enter(p)); }
            if (entered && !left && p.transform.position.z > W(X(0, 0, exitZ)).z && p.control) { left = true; StartCoroutine(Leave(p)); }
        }
        /// <summary>A touch, a blink of light, and both stand on the other side of the stone.</summary>
        IEnumerator Enter(Player p)
        {
            entered = true; prompt = false; p.control = false; var rig = CamRig.I; p.actor.upper.Play("q_Interact", .15f, .3f); for (var t = 0f; t < .45f; t += Time.deltaTime) { Show(open + Time.deltaTime * 2.5f); yield return null; }
            Fx.Flash(W(swirlAt), new Color(.55f, .82f, 1f), 60, 14, 1f); Sfx.Play("shield_up", W(swirlAt), 1); rig.Shake(.5f, .5f); for (var t = 0f; t < .3f; t += Time.deltaTime) yield return null; H.Black(1, .16f); for (var t = 0f; t < .55f; t += Time.deltaTime) yield return null;
            G.Quiet(); H.Talk("", "", 0); swirl.Clear(); Show(0); if (panelBlock) panelBlock.enabled = true; p.Teleport(W(inside), 0); G.Place(W(insideProf), W(inside + X(0, 0, 9))); G.Look.mood = Face.Mood.Wonder; p.face.mood = Face.Mood.Wonder;
            // first their faces with the closed wall behind them, then what they see
            rig.Play(new CamRig.Shot(W(inside + X(-.55f, 1.62f, 3.1f)), W(inside + X(-.55f, 1.5f, 0)), W(inside + X(-.5f, 1.66f, 2.6f)), W(inside + X(-.5f, 1.52f, 0)), 3.4f, 44, 40), 0); for (var t = 0f; t < .3f; t += Time.deltaTime) yield return null; H.Black(0, .7f); for (var t = 0f; t < 1.0f; t += Time.deltaTime) yield return null; StartCoroutine(Say(P("What in Merlin's name...", Face.Mood.Wonder))); for (var t = 0f; t < 2.1f; t += Time.deltaTime) yield return null;
            rig.Play(new CamRig.Shot(W(inside + X(-.3f, 2.1f, -.55f)), W(inside + X(0, 2.6f, 12)), W(inside + X(-.2f, 4.2f, 5.5f)), W(inside + X(0, 2.6f, 18)), 5.2f, 58, 52), 0); H.Title("The Golden Hall", 5); for (var t = 0f; t < 5.0f; t += Time.deltaTime) yield return null;
            rig.Behind(p.transform); rig.Release(1.2f); p.control = true; p.face.mood = Face.Mood.Calm; yield return Say(S("You really couldn't see it?"), P("No. And I'll be honest with you, that worries me more than the dragon does.", Face.Mood.Worried)); G.Follow(hallWay); H.Say("Follow the professor", 6);
        }
        /// <summary>Through the door at the far end: the buried passage.</summary>
        IEnumerator Leave(Player p) { p.control = false; H.Black(1, .7f); for (var t = 0f; t < .9f; t += Time.deltaTime) yield return null; on = false; G.way = later; L.Below(); for (var t = 0f; t < .3f; t += Time.deltaTime) yield return null; H.Black(0, .9f); p.control = true; gameObject.SetActive(false); }
        IEnumerator Late() { yield return AtGlass(); yield return AtWall(); }
        /// <summary>For tests: 1 at the black glass, 2 at the hidden wall, 3 in the hall.</summary>
        public void Skip(int to)
        {
            StopAllCoroutines(); var p = Player.I; L.GiveLanternIfNone(); G.Follow(way); if (to >= 2) { foreach (var s in shards) s.gameObject.SetActive(false); if (glassBlock) glassBlock.enabled = false; if (glassGlow) glassGlow.enabled = false; glassDone = true; stage = 4; swirl.show = 1; openWant = 1.35f; prompt = true; }
            p.Teleport(W(to == 1 ? glassAt + X(-.6f, .3f, -9) : swirlAt + X(0, -1.2f, -7)), 0); CamRig.I.Behind(p.transform); if (to == 3) StartCoroutine(Enter(p)); if (to == 1) { G.Jump(glassStop); stage = 1; StartCoroutine(Late()); }
        }
    }
}
