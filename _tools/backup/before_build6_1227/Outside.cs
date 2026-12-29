using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>Chapter One. A spell is a word, and it only obeys someone who knows what it means: first a question, then the spell, then a way that only this spell opens.
    /// This half: the cliffs, the broken bridge, the dragon over the sea, and the fallen arch.</summary>
    [DefaultExecutionOrder(60)]
    public partial class Outside : MonoBehaviour
    {
        public const float From = -700, Door = -492, To = -440;      // the headland, and the golden hall with the room behind it
        public Vector3 start, swirlAt, inside, insideProf; public float startYaw; [Header("The way")] public Mend bridge, arch; public Renderer panel; public Collider panelBlock; public OldMagic swirl;
        [NonSerialized] public bool on, entered; [NonSerialized] public int stage; float open, openWant; MaterialPropertyBlock mp; static readonly int Open = Shader.PropertyToID("_Open"); bool prompt;
        Player p => Player.I; CamRig rig => CamRig.I; Guide G => Level.I.guide; Hints H => Level.I.hints; Vector3 W(Vector3 v) => transform.TransformPoint(v); Vector3 W(float x, float y, float z) => transform.TransformPoint(x, y, z); static Vector3 X(float x, float y, float z) => new Vector3(x, y, z); float Z => p.transform.position.z - transform.position.z;

        void Awake() { mp = new MaterialPropertyBlock(); if (relics.Length == 0) { enabled = false; return; } Show(0); Hall0(); }      // the older level only uses the place, not the story
        void Show(float metres) { open = metres; if (!panel) return; panel.GetPropertyBlock(mp); mp.SetFloat(Open, metres); mp.SetVector("_Mid", W(swirlAt)); panel.SetPropertyBlock(mp); }
        /// <summary>Before the student wakes.</summary>
        public void Ready(Player q) { if (!enabled) return; on = true; G.spoke = true; q.canCast = false; q.caster.Voice = Speak; q.Teleport(W(start), startYaw); }
        public void Woke() => StartCoroutine(Story(0));
        IEnumerator Story(int from)
        {
            if (from <= 0) yield return Cliff(); if (from <= 1) yield return Lesson(); if (from <= 2) yield return Cross(); if (from <= 3) yield return AtWall(); if (from <= 4) yield return Enter(); if (from <= 5) yield return Treasures(); if (from <= 6) yield return Word(); if (from <= 7) yield return Fight(); yield return Paper();
        }
        /// <summary>For tests: 1 at the broken bridge, 2 on it, 3 before the wall, 4 into the hall, 5 at the treasures, 6 the second word, 7 the fight, 8 the room behind.</summary>
        public void Skip(int to)
        {
            StopAllCoroutines(); Trace.Reset(); p.control = true; rig.Release(0); G.Quiet(); G.title = Name; if (to >= 2) { p.canCast = true; p.caster.Learn(Spell.Restora); bridge.Finish(); } if (to >= 4) { arch.Finish(); openWant = 1.35f; Show(1.35f); } if (to >= 5) Shut(); if (to >= 7) p.caster.Learn(Spell.Aperis);
            var at = to switch { 0 => start, 1 => X(-.5f, 12.7f, 45.5f), 2 => X(0, 12.7f, 49), 3 => X(0, 15.1f, 93), 4 => X(0, 16.9f, 102.5f), 5 => X(0, 16.9f, 124), 6 or 7 => X(-.5f, 16.9f, 130), _ => X(0, 16.9f, 137) }; p.Teleport(W(at), 0); G.Place(Firm(at + X(1.1f, 0, 1.6f)), W(at)); G.Free(); rig.Behind(p.transform); if (to >= 5) entered = true; StartCoroutine(Story(to));
        }

        // ---- talking: the words follow each other without a pause, Tab goes on to the next line, and the view can cut between the two
        const string Name = "Professor Varen"; bool held = true, film; bool Next() { var h = Controls.SkipHeld; var r = h && !held; held = h; return r; }
        static Guide.Line P(string words, Face.Mood mood, string move = null) => new Guide.Line { words = words, time = 1.5f, mood = mood, move = move };
        static Guide.Line S(string words, Face.Mood mood = Face.Mood.Calm, string move = null) => new Guide.Line { words = words, time = 1.5f, mood = mood, move = move, student = true };
        static IEnumerator Wait(float s) { for (var t = 0f; t < s; t += Time.deltaTime) yield return null; }
        IEnumerator Say(params Guide.Line[] ls)
        {
            foreach (var l in ls)
            {
                var who = l.student ? p.actor : G.Body; (l.student ? p.face : G.Look).mood = l.mood; if (!string.IsNullOrEmpty(l.move)) who.upper.Play(l.move, .35f, .5f); var time = H.Talk(l.student ? "Student" : Name, l.words, l.time) + .10f; for (var t = 0f; t < time && !(film && Next()); t += Time.deltaTime) yield return null;
            }
        }
        /// <summary>The place that nobody else can hear speaks a word.</summary>
        IEnumerator Whisper(string word) { p.face.mood = Face.Mood.Wonder; rig.Shake(.12f, 1.6f); yield return Wait(H.Talk("The hall", word, 2) + .1f); }
        Vector3 Firm(Vector3 at) { var w = W(at); return Physics.Raycast(w + Vector3.up * 1.6f, Vector3.down, out var h, 5, ~(1 << 2 | 1 << 4 | 1 << 8 | 1 << 9 | 1 << p.gameObject.layer | 1 << G.gameObject.layer), QueryTriggerInteraction.Ignore) ? h.point : w; }
        // where the two stand while they talk, their eyes, and on which side the camera stays
        Vector3 eyeS, eyeP; float line = 1; const float TallS = 1.53f, TallP = 1.68f;
        void Stand(Vector3 student, Vector3 prof, float side = 1)
        {
            film = true; line = side; p.control = false; var a = Firm(student); var b = Firm(prof); p.Teleport(a, U.Yaw(b - a)); G.Quiet(); G.Place(b, a); eyeS = a + Vector3.up * TallS; eyeP = b + Vector3.up * TallP; p.actor.lookPoint = eyeP; p.actor.lookWant = 1; H.Say("", 0);
        }
        /// <summary>Past the shoulder of the one who listens, at the face of the one who speaks.</summary>
        CamRig.Shot Over(bool student, float fov = 32) { var far = student ? eyeS : eyeP; var near = student ? eyeP : eyeS; var d = U.Flat(far - near).normalized; var r = Vector3.Cross(Vector3.up, d) * (student ? -line : line); var from = near - d * .52f + r * .47f + Vector3.up * .07f; var at = far - Vector3.up * .07f + r * -.15f; return new CamRig.Shot(from, at, from + d * .14f, at, 16, fov, fov - 2) { hand = .3f, still = true, aperture = 2.6f }; }
        /// <summary>One face alone.</summary>
        CamRig.Shot Near(bool student, float fov = 26, float time = 10) { var far = student ? eyeS : eyeP; var near = student ? eyeP : eyeS; var d = U.Flat(far - near).normalized; var r = Vector3.Cross(Vector3.up, d) * (student ? -line : line); var from = far - d * 1.45f + r * .50f + Vector3.up * .03f; var high = Vector3.up * (student ? .05f : -.03f); return new CamRig.Shot(from, far + high, from + d * .22f, far + high, time, fov, fov - 2) { hand = .3f, still = true, aperture = 2.8f }; }
        IEnumerator Scene(params Guide.Line[] ls) { var was = -1; foreach (var l in ls) { var k = l.student ? 1 : 0; if (k != was) { was = k; rig.Play(Over(l.student), 0); } yield return Say(l); } }
        void Free(float yaw = float.NaN, float blend = .8f) { film = false; p.actor.lookWant = 0; p.face.mood = Face.Mood.Calm; if (!float.IsNaN(yaw)) p.transform.rotation = Quaternion.Euler(0, yaw, 0); rig.Behind(p.transform); rig.Release(blend); p.control = true; }
        /// <summary>A question between two people: a wrong idea gets an answer that helps, and then the student thinks again.</summary>
        IEnumerator Quiz(string[] say, int right, Func<int, Guide.Line[]> back)
        {
            var tried = new bool[3]; while (true) { var k = -1; p.face.mood = Face.Mood.Wonder; rig.Play(Near(true, 28, 14), 0); yield return Replies.Ask(H, say, tried, i => k = i); rig.Play(Over(true), 0); yield return Say(S(say[k], k == right ? Face.Mood.Warm : Face.Mood.Wonder)); if (k == right) break; tried[k] = true; rig.Play(Over(false), 0); yield return Say(back(k)); }
        }
        IEnumerator Glance(Vector3 at, float time) { for (var t = 0f; t < time; t += Time.deltaTime) { rig.focus = at; rig.focusWeight = p.control && !p.Aiming ? .7f * Mathf.Sin(Mathf.Clamp01(t / time) * Mathf.PI) : 0; yield return null; } rig.focusWeight = 0; }
        Guide.Stop A(float x, float z, bool wait = false) => new Guide.Stop { at = W(x, 0, z), wait = wait };
        static string Key(string keys, string pad) => Controls.PadInUse ? pad : keys;
        /// <summary>What to cast on what, always with the buttons: nobody should have to remember them.</summary>
        void Bid(string spell, string on) => H.Say("Cast " + spell + " on the " + on + Key(":  hold right mouse, click left", ":  hold LT, press RT"), 0);

        // ---- the word is spoken, and the light leaves the wand while it still sounds
        int take; AudioSource mouth;
        /// <summary>Calls the spell's name aloud and returns when the light may leave the wand. The recordings take turns; in the fight they are shouted.</summary>
        float Speak(Spell s)
        {
            var bank = VoiceBank.Get; if (!bank) return 0; var n = s == Spell.Restora ? loud ? 3 : 1 + take++ % 2 : loud ? 2 : 1; var l = bank.lines.Find(x => x.text == s + "! (" + n + ")"); if (l == null || !l.clip) return 0;
            if (!mouth) { mouth = p.gameObject.AddComponent<AudioSource>(); mouth.spatialBlend = .35f; mouth.minDistance = 4; mouth.dopplerLevel = 0; mouth.reverbZoneMix = 1; mouth.priority = 1; } mouth.Stop(); mouth.clip = l.clip; mouth.volume = Sfx.Volume; mouth.time = .05f; mouth.Play(); p.face.Say(l, mouth); return s == Spell.Restora ? n == 1 ? .88f : n == 2 ? .72f : 1.12f : n == 1 ? .62f : 1.38f;      // shortly before the word ends
        }

        // ---- 1 the cliffs
        IEnumerator Cliff()
        {
            G.title = Name; stage = 1; Stand(start, start + X(.55f, 0, 1.55f), -1);
            yield return Scene(P("Easy. Easy now. Don't sit up too fast.", Face.Mood.Warm), S("We fell. We fell all that way... how are we alive?", Face.Mood.Fear), P("I have no idea. Truly. Something caught us, and it wasn't me.", Face.Mood.Worried), S("Where's Mr. Pell?", Face.Mood.Worried), P("I didn't see him land. We'll find him. Come on, up you get.", Face.Mood.Worried, "m_gestic_talk_relaxed_01"));
            G.Follow(new[] { A(.4f, 7), A(.2f, 13), A(-.1f, 17.6f, true), A(-.5f, 27), A(-.9f, 34.6f, true), A(-.7f, 39), A(.6f, 46.6f, true) }); Free(8); Level.I.Here(); H.Say(Key("W A S D to walk, mouse to look, Shift to run", "Left stick to walk, right stick to look around"), 7);
            while (Z < 3.2f) yield return null; StartCoroutine(Glance(W(60, -4, 70), 4)); yield return Say(S("That's the sea. We were over the mountains.", Face.Mood.Wonder), P("We were. So whatever caught us has carried us a very long way.", Face.Mood.Worried)); while (Z < 9.5f) yield return null; StartCoroutine(Glance(W(8, 24, 118), 4));
            yield return Say(S("What is that place?", Face.Mood.Wonder), P("I don't know. I've taught the history of this coast for thirty years, and there is nothing on that headland. Nothing at all.", Face.Mood.Wonder)); H.Title("The Headland That Isn't There", 5); yield return Wait(1.6f);
            Sfx.Play("dragon_far", W(90, 30, 90), 1); rig.Shake(.2f, 1.6f); yield return Wait(1.0f); yield return Say(S("It's still out there.", Face.Mood.Fear), P("Then we keep moving. Jump, and don't look down.", Face.Mood.Stern)); if (Z < 21) H.Say(Key("Space to jump. Run, and it will be easy", Controls.Button(3) + " to jump. Run, and it will be easy"), 0); while (Z < 22.6f) yield return null; H.Say("", 0);
            while (Z < 30.5f) yield return null; if (Z < 35) H.Say("Walk against the wall to climb it", 0); while (Z < 36.6f) yield return null; H.Say("", 0); while (Z < 44.6f) yield return null;
        }
        // ---- 2 the question, the first word, and the first spell
        IEnumerator Lesson()
        {
            stage = 2; G.title = Name; Level.I.Here(); Stand(X(-.75f, 12.7f, 46.6f), X(.45f, 12.7f, 47.9f), -1); rig.Play(new CamRig.Shot(W(-1.9f, 14.5f, 44.2f), W(2.2f, 12.6f, 62), W(-1.5f, 14.7f, 44.9f), W(2.6f, 13.0f, 66), 5.4f, 52, 46) { ease = true, still = true }, 0); yield return Say(P("There was a bridge here once. The stones still remember it.", Face.Mood.Wonder, "m_gestic_presentation_right_01"));
            yield return Scene(S("Then we're stuck.", Face.Mood.Worried), P("Not if you're as quick as they tell me. Rebuild. Return. Repair. What is that little \"re\" saying, every time?", Face.Mood.Warm, "m_gestic_talk_relaxed_01")); H.Title("<color=#FFD98F>RE</color>BUILD     <color=#FFD98F>RE</color>TURN     <color=#FFD98F>RE</color>PAIR", 60, .92f);
            yield return Quiz(new[] { "Quickly?", "Carefully?", "Back. Back to how it was." }, 2, k => new[] { k == 0 ? P("I've met builders. It does not mean quickly. When you return somewhere, where do you go?", Face.Mood.Warm) : P("You can repair a chair very carelessly. Believe me. But when it's done, what do you have?", Face.Mood.Warm) }); H.Title("", 0);
            yield return Scene(P("Back. Again. Exactly that. Now listen, because this is the only secret there is. A spell is a word, and it only obeys someone who knows what it means.", Face.Mood.Stern, "m_gestic_talk_relaxed_01"), S("So if I just shouted it...", Face.Mood.Wonder), P("You'd look very silly. Restora. Back to how it was. Draw the circle, and finish where you began.", Face.Mood.Warm));
            p.Teleport(p.transform.position, 14); G.Place(Firm(X(-2.2f, 12.7f, 48.0f)), p.transform.position); film = false; yield return Trace.Draw(Spell.Restora, Key("Move the mouse along the light: once round, back to where it began", "Move a stick along the light: once round, back to where it began")); Learn(Spell.Restora, "back to how it was"); Free(6);
            H.Say(Key("Hold the right mouse button to aim at the broken bridge. Left click casts Restora", "Hold the left trigger to aim at the broken bridge. The right trigger casts Restora"), 0); var tg = bridge.GetComponent<SpellTarget>(); tg.ready = true; StartCoroutine(Glance(tg.Point, 2.5f)); while (!bridge.busy && !bridge.done) yield return null; H.Say("", 0);
            // the bridge comes up out of the sea, seen from the side
            yield return Wait(.7f); p.control = false; G.Hold(Firm(X(1.3f, 12.7f, 46.8f)), W(0, 13, 60)); rig.Play(new CamRig.Shot(W(16.5f, 14.8f, 52.5f), W(-.5f, 11.9f, 57), W(20.5f, 17.4f, 61.5f), W(0, 11.7f, 63), bridge.total - .4f, 50, 46) { hand = .2f }, 0); while (bridge.busy) yield return null; yield return Wait(.8f);
            Stand(X(-.6f, 12.7f, 47.2f), X(.75f, 12.7f, 48.1f), -1); yield return Scene(S("I did that. That was me!", Face.Mood.Warm), P("That was you. Shall we cross, before it changes its mind?", Face.Mood.Warm));
        }
        void Learn(Spell s, string meaning) { p.caster.Learn(s); p.canCast = true; Sfx.Flat("ui_spell", .9f); H.Title(s + "\n<size=34>" + meaning + "</size>", 4.5f); }
        // ---- 3 over the bridge, and what comes up beside it
        IEnumerator Cross()
        {
            stage = 3; G.Follow(new[] { A(.5f, 52), A(.5f, 64), A(.3f, 76), A(0, 82, true), A(.2f, 90), A(-1.3f, 97), A(-1.9f, 101.4f) }); Free(0); H.Say("Cross the bridge", 5); Level.I.Here(); while (Z < 56.5f) yield return null; yield return Pass();
            while (Z < 80.5f) yield return null; G.Quiet(); yield return Say(S("It looked right at me. It could have...", Face.Mood.Fear), P("But it didn't. And dragons don't do mercy. It wants something.", Face.Mood.Worried)); Level.I.Here();
        }
        static readonly Vector3[] Flight_ = { X(64, -30, 14), X(44, -17, 32), X(26, 0, 52), X(15.5f, 13.2f, 67), X(6, 25, 84), X(-16, 42, 108), X(-70, 62, 150), X(-150, 80, 200) };
        static Vector3 Along(float u) { u = Mathf.Clamp(u, 0, .9999f) * (Flight_.Length - 3) + 1; var i = (int)u; return U.Spline(Flight_[i - 1], Flight_[i], Flight_[i + 1], Flight_[Mathf.Min(i + 2, Flight_.Length - 1)], u - i); }
        /// <summary>The dragon rises out of the sea beside the bridge, looks at the student, and goes.</summary>
        IEnumerator Pass()
        {
            Sfx.Play("dragon_roar", W(40, -10, 40), 1, .9f); rig.Shake(.4f, 1.4f); drake.gameObject.SetActive(true); drake.beat = .85f; drake.power = 1.15f; drake.spread = 1; drake.claws = 0; drake.jawWant = 0; drake.lookWant = 1; drake.Down = () => { Sfx.Play("dragon_wing", drake.transform.position, 1); if ((drake.transform.position - p.transform.position).magnitude < 26) rig.Shake(.5f, .5f); }; var t = drake.transform; t.position = W(Along(0)); G.Quiet(); StartCoroutine(Say(P("Run! Don't look up, just run!", Face.Mood.Alert))); p.face.mood = Face.Mood.Fear; var roar = false; const float time = 6.4f;
            for (var a = 0f; a < 1; a += Time.deltaTime / time)
            {
                var u = a * .92f + .08f * Mathf.Sin(a * Mathf.PI * 2) / (Mathf.PI * 2); var at = W(Along(u)); var d = W(Along(u + .01f)) - at; if (d.sqrMagnitude > 1e-5f) t.SetPositionAndRotation(at, Quaternion.Slerp(t.rotation, Quaternion.LookRotation(d) * Quaternion.Euler(0, 0, -34 * Mathf.Sin(Mathf.Clamp01(a * 1.35f) * Mathf.PI)), 1 - Mathf.Exp(-7 * Time.deltaTime))); drake.look = p.actor.Eyes.position; drake.lookWant = 1 - U.Smooth(.55f, .75f, a);
                if (!roar && a > .47f) { roar = true; drake.jawWant = 1; Sfx.Play("dragon_roar", drake.Mouth, 1); rig.Shake(.9f, 1.2f); Fx.Debris(p.transform.position + p.transform.forward * 3 + X(1.6f, .3f, 0), .8f); } if (a > .66f) drake.jawWant = 0; if (p.control && !p.Aiming && a > .16f && a < .86f) { rig.heading ??= 0; rig.focus = a < .60f ? drake.Head : p.transform.position + X(0, 1.6f, 12); rig.focusWeight = 1; } else rig.focusWeight = 0; yield return null;
            }
            rig.focusWeight = 0; drake.Down = null; drake.gameObject.SetActive(false); p.face.mood = Face.Mood.Alert;
        }
        // ---- 4 the ruined wall: an arch that fell, and a stone that turns clear
        IEnumerator AtWall()
        {
            stage = 4; while (Z < 95.4f) yield return null; swirl.show = 1; Sfx.Play("crystal_hum", W(swirlAt), 1); yield return Wait(.6f); G.Quiet(); StartCoroutine(Glance(W(swirlAt), 3.6f)); yield return Say(S("There. It's that light again. On the wall.", Face.Mood.Wonder), P("I see a wall. A perfectly ordinary wall.", Face.Mood.Wonder)); if (!arch.done) { yield return Say(S("The arch has fallen. It's asking to be put back.", Face.Mood.Wonder), P("Then you know the word.", Face.Mood.Warm)); }
            var tg = arch.GetComponent<SpellTarget>(); tg.ready = !arch.done; if (!arch.done) Bid("Restora", "fallen arch"); while (!arch.done) { if (arch.busy) H.Say("", 0); yield return null; } openWant = 1.35f; H.Say("Go closer to the light", 0); while (open < .55f) yield return null; H.Say("", 0);
            yield return Say(S("No, there's something behind it. A hall, I think. It's all gold.", Face.Mood.Wonder)); prompt = true; var warned = false; while (!entered) { if (!warned && Far(swirlAt) < 3.6f) { warned = true; StartCoroutine(Say(P("Now wait a moment, don't touch any...", Face.Mood.Alert))); } yield return null; }
        }
        float Far(Vector3 at) => U.Flat(p.transform.position - W(at)).magnitude;
        void OnDestroy() => Climb.Off = false;
        /// <summary>Ground below this height has no way back up: ledges on the cliffs, the ravine under the bridge.</summary>
        public float Low(float z) { z -= transform.position.z; return z > 19 && z < 24 ? 6.9f : z < 36.5f ? Mathf.Lerp(7.3f, 8.7f, Mathf.InverseLerp(12, 32, z)) : z < 48 ? 10.2f : z < 78 ? 10.6f : z < 88 ? 11.6f : 12.6f; }
        void Update()
        {
            if (!on || !Level.I || !G) return; Climb.Off = stage > 4; var dt = Time.deltaTime; if (openWant > 0 && !entered) Show(Mathf.MoveTowards(open, openWant * Mathf.InverseLerp(11f, 3.6f, Far(swirlAt)), dt * .55f)); if (prompt && !entered && p.control && Far(swirlAt) < 2.4f) { H.Near(Key("E", Controls.Button(0)) + "   Touch the light", 1); if (Controls.Interact) entered = true; } Hall(dt);
        }
        /// <summary>For the start in a browser: everything that shows up later is there once, so that its graphics programs get made.</summary>
        public void Rouse(bool on) { foreach (var o in new[] { drake.gameObject, guardian.gameObject, frontBroken }) o.SetActive(on); guardian.enabled = drake.enabled = !on; shield.enabled = on; if (!on) { fire.Stop(); Fx.Get.ToString(); } }
    }
}
