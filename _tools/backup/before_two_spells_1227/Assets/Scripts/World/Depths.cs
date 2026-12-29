using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>Chapter 2: the sunken hall below the stairs, its broken path and closed door, and the cavern where the mother of the watcher lies in the dark.</summary>
    [DefaultExecutionOrder(56)]
    public class Depths : MonoBehaviour
    {
        public static Depths I; public Riddle path, door; public Mend way, seal; public Ward ward; public Kindle[] crystals = new Kindle[0]; public Prowler young, mother; public Transform cavern; public Light[] dawn = new Light[0]; public Beneath above; public DragonReturn back; [Tooltip("How far below the water she lies, and how high she stands afterwards")] public float lie = -3.4f, stand = -1.2f; public Vector3 doorAt = new Vector3(0, 0, 30);
        [NonSerialized] public int stage; Guide g; Hints h; Player p; CamRig rig; float[] power; float rise, riseWant, motherY; bool here;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { I = null; }
        Vector3 W(float x, float y, float z) => transform.TransformPoint(new Vector3(x, y, z));
        /// <summary>A place on the floor of the cavern, in the cave's own measures.</summary>
        Vector3 K(float x, float z, float up = 0) { var q = cavern.TransformPoint(new Vector3(x, 0, z)); q.y = Physics.Raycast(q + Vector3.up * 6, Vector3.down, out var r, 14, 1 << 10, QueryTriggerInteraction.Ignore) ? r.point.y : transform.position.y; q.y += up; return q; }
        float Deep => cavern.InverseTransformPoint(p.transform.position).z;
        void Awake()
        {
            I = this; power = Array.ConvertAll(dawn, l => l.intensity); foreach (var l in dawn) l.intensity = 0; young.gameObject.SetActive(false); mother.gameObject.SetActive(false); motherY = mother.transform.position.y;
        }
        void Start() { seal.GetComponent<SpellTarget>().ready = false; door.slabs[0].target.wrongSpell = () => { if (door.asked && !door.busy && !door.done && g) g.Tell(L("There is nothing to mend here. It only needs to open.", 3.4f, Face.Mood.Warm)); }; }
        static Guide.Line L(string words, float time, Face.Mood mood = Face.Mood.Calm, string move = null) => new Guide.Line { words = words, time = time, mood = mood, move = move };
        IEnumerator Talk(params Guide.Line[] ls) { while (g.Talking) yield return null; g.Tell(ls); yield return null; while (g.Talking) yield return null; }
        static IEnumerator Wait(float s) { for (var t = 0f; t < s; t += Time.deltaTime) yield return null; }
        int walk; /// <summary>The professor walks from point to point and waits when you fall behind.</summary>
        IEnumerator Go(Vector3 look, params Vector3[] at)
        {
            var me = ++walk; foreach (var a in at) { while (me == walk && U.Flat(p.transform.position - g.transform.position).magnitude > 9 && Vector3.Dot(U.Flat(p.transform.position - g.transform.position), U.Flat(a - g.transform.position)) < 0) { g.Hold(g.transform.position, p.transform.position); yield return null; } if (me != walk) yield break; g.Hold(a, look); for (var t = 0f; me == walk && t < 14 && U.Flat(a - g.transform.position).magnitude > .5f; t += Time.deltaTime) yield return null; if (me != walk) yield break; }
        }
        void Walk(Vector3 look, params Vector3[] at) => StartCoroutine(Go(look, at));

        /// <summary>Everything is dark; the two stand at the foot of the stairs, and the picture comes back.</summary>
        public void Begin(Vector3? at = null)
        {
            if (here) return; here = true; p = Player.I; rig = CamRig.I; g = Level.I.guide; h = Level.I.hints; Level.I.floor = transform.position.y - 5; g.Quiet(); young.gameObject.SetActive(true); mother.gameObject.SetActive(true); Pose(); p.lantern.Give(true);
            p.Teleport(at ?? W(.75f, .05f, -2.3f), 0); g.spoke = true; g.Place(at != null ? at.Value + new Vector3(-1.4f, 0, 1.2f) : W(-.75f, .02f, -1.0f), W(0, 1, 12)); rig.Behind(p.transform, 4); rig.yaw = 0; rig.Release(0); Level.I.Here(); StartCoroutine(Play());
        }
        void Pose() { young.Place(young.transform.position, young.transform.eulerAngles.y); mother.Place(mother.transform.position, mother.transform.eulerAngles.y); young.low = .3f; mother.crouch = 1; mother.low = 1; mother.lids = .8f; mother.glow = .10f; mother.firePower = .8f; }
        void Update()
        {
            if (!here) return; var dt = Time.deltaTime; rise = Mathf.MoveTowards(rise, riseWant, dt / 6.5f); var e = U.Ease(rise); var q = mother.transform.position; q.y = transform.position.y + Mathf.Lerp(lie, stand, e); mother.transform.position = q; if (stage >= 5) { mother.crouch = 1 - e; mother.glow = Mathf.Lerp(.25f, 1.0f, e); mother.firePower = Mathf.Lerp(1.5f, 16, e); }
            for (var i = 0; i < dawn.Length; i++) dawn[i].intensity = power[i] * Mathf.Clamp01(rise * 1.6f - .3f * i); if (stage < 5) mother.look = young.transform.position;
        }
        int Lit { get { var n = 0; foreach (var c in crystals) if (c.done) n++; return n; } }

        IEnumerator Play()
        {
            var pad = Controls.PadInUse; h.Say("", 0); h.talk.text = ""; p.control = false; p.face.mood = Face.Mood.Wonder; yield return Wait(.5f); h.Black(0, 2.6f); yield return Wait(1.2f); p.control = true; Walk(W(0, 2, 20), W(-.8f, 0, 2.2f), W(-.9f, 0, 4.2f));
            yield return Talk(L("The water has gone down. The seal is holding it back.", 3.6f, Face.Mood.Wonder), Guide.Reply("There's a whole hall down here.", 2.2f)); h.Title("The Sunken Hall", 5);
            yield return Talk(L("The builders called it the Sunken Hall. I thought it was only a story.", 4.6f, Face.Mood.Wonder, "m_gestic_presentation_right_01")); p.face.mood = Face.Mood.Calm; Walk(W(0, 1, 14), W(-.8f, 0, 6.5f), W(-1.0f, 0, 10.2f)); h.Say("Follow the professor", 6); stage = 1;
            // ---- the broken path
            while (P.z < 7.4f) yield return null; yield return Talk(L("The path is broken. But the stones carry an inscription. Finish it, and they may remember.", 5.4f, Face.Mood.Warm, "m_gestic_talk_relaxed_01")); path.Ask(); stage = 2;
            h.Say("\"If the light ... , the guardian cannot rest.\"" + (pad ? "\nAim at the words that belong there and cast Restora" : "\nAim at the words that belong there with the right mouse button, then click left to cast Restora"), 0); while (!path.busy && !path.done) yield return null; h.Say("", 0); while (!way.done) yield return null; Level.I.Here(true);
            Walk(W(0, 1.6f, 30), W(-.8f, 0, 13), W(-.8f, 0, 22), W(-1.5f, 0, 27.2f)); h.Say("Cross the path", 5);
            yield return Talk(Guide.Reply("The guardian? Is that what attacked us?", 2.6f), L("Perhaps it wasn't attacking. Perhaps it was afraid.", 4.0f, Face.Mood.Worried));
            // ---- a door that is only closed
            while (P.z < 25.2f) yield return null; yield return Talk(L("This door isn't broken, so Restora won't help you. Which spell will?", 4.4f, Face.Mood.Warm, "m_gestic_talk_relaxed_01")); door.Ask(); stage = 3;
            h.Say(pad ? "Choose Aperis, then aim at the door and cast" : "1 chooses Restora, 2 chooses Aperis.  Aim at the door and cast the right one", 0); while (!door.busy && !door.done) yield return null; h.Say("", 0); while (!door.done) yield return null; var eye = K(-1, 2, 1.5f);
            Walk(eye, W(-1.1f, 0, 30.4f), W(-1.0f, 0, 32.4f), K(-.9f, 23), K(-.8f, 17), K(-.4f, 13)); h.Say("Go on into the dark", 5);
            // ---- the cavern
            while (Deep > 24) yield return null; h.Title("The Deep Cavern", 5); Level.I.Here(true); while (Deep > 13.5f) yield return null; yield return Meet();
            // ---- three dark crystals
            stage = 4; foreach (var c in crystals) c.Ready(); Walk(young.transform.position, Near(-3.6f, 1.2f)); StartCoroutine(Talk(L("The ward drinks its light from the crystals. Wake all three, and then mend the seal.", 5.2f, Face.Mood.Alert, "m_gestic_talk_relaxed_01"))); var n = -1;
            while (Lit < crystals.Length) { if (Lit != n) { n = Lit; h.Say((pad ? "Wake the dark crystals with Restora" : "Wake the dark crystals with Restora (press 1)") + ".  " + n + " of " + crystals.Length, 0); mother.glow = .10f + .05f * n; mother.lids = .8f - .12f * n; if (n > 0) Sfx.Play("deep_move", mother.Head, .5f, 1.1f); } yield return null; }
            StartCoroutine(Talk(L("That's all of them. Now the seal!", 2.4f, Face.Mood.Alert))); var aim = seal.GetComponent<SpellTarget>(); aim.ready = true; h.Say(pad ? "Aim at the broken seal in the floor and cast Restora" : "Go to the broken seal in the floor, aim at it and cast Restora", 0); while (!seal.busy && !seal.done) yield return null; h.Say("", 0); while (!seal.done) yield return null; yield return Rises();
        }
        Vector3 P => transform.InverseTransformPoint(p.transform.position);
        Vector3 Near(float x, float z) { var c = cavern.InverseTransformPoint(ward.transform.position); return K(c.x + x, c.z + z); }
        /// <summary>The young one stands in the way; behind it lies something far bigger.</summary>
        IEnumerator Meet()
        {
            p.control = false; h.Say("", 0); var a = young.transform.position; var to = U.Flat(p.transform.position - a).normalized; var side = Vector3.Cross(Vector3.up, to); young.look = p.actor.Eyes.position; young.fury = .5f; Sfx.Play("beast_growl", young.Head, 1); p.face.mood = Face.Mood.Worried; g.Look.mood = Face.Mood.Alert; p.actor.lookPoint = young.Head; p.actor.lookWant = 1;
            rig.Play(new CamRig.Shot(a + to * 7.5f + side * 1.6f + Vector3.up * 1.2f, a + Vector3.up * 1.5f, a + to * 5.6f + side * 1.2f + Vector3.up * 1.3f, a + Vector3.up * 1.6f, 4.4f, 50, 42), 0); yield return Wait(.9f); yield return Talk(L("Stay behind me.", 2.0f, Face.Mood.Alert)); yield return Talk(Guide.Reply("It isn't attacking. Look behind it.", 2.6f)); young.fury = .1f; young.low = .5f; young.look = mother.Head;
            // ---- over its back, to the water
            var m = mother.transform.position; m.y = transform.position.y; var d = U.Flat(a - m).normalized; var s2 = Vector3.Cross(Vector3.up, d); Sfx.Play("deep_move", mother.Head, 1); rig.Shake(.35f, 3); mother.lids = .15f; mother.glow = .55f; mother.fury = .3f; rig.Play(new CamRig.Shot(a + d * 6.5f + s2 * 3.4f + Vector3.up * 2.1f, m + Vector3.up * 1.2f, a + d * 4.0f + s2 * 3.8f + Vector3.up * 2.9f, m + Vector3.up * 1.8f, 9.5f, 56, 46), 0);
            yield return Wait(1.6f); yield return Talk(Guide.Reply("She's enormous.", 1.6f), L("Its mother. The ward has kept her alive all this time, and now it's broken.", 5.0f, Face.Mood.Worried)); mother.lids = .8f; mother.glow = .10f; mother.fury = 0; yield return Talk(Guide.Reply("Then we can mend it.", 1.8f));
            rig.Behind(p.transform, 8); rig.yaw = U.Yaw(U.Flat(ward.transform.position - p.transform.position)); rig.Release(1.2f); p.actor.lookWant = 0; p.face.mood = Face.Mood.Alert; p.control = true;
        }
        /// <summary>The ward turns again and she gets up.</summary>
        IEnumerator Rises()
        { walk++;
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
            h.Black(1, 1.8f); yield return Wait(2.4f); h.Title("The Guardian Wakes", 5.5f);  yield return Wait(7.5f); stage = 6; mother.low = .2f; p.face.mood = Face.Mood.Calm; g.Look.mood = Face.Mood.Warm; p.actor.lookWant = 0; rig.Behind(p.transform); rig.Release(0); yield return Wait(.4f); h.Black(0, 2); p.control = true; Level.I.Here(); if (back) { yield return Wait(2.5f); yield return back.Play(); yield return Wait(1.5f); h.Title("Chapter 2 is complete", 6); h.Say("To be continued", 7); }
        }
        Vector3 Ground(Vector3 q) { q.y = Physics.Raycast(new Vector3(q.x, transform.position.y + 5, q.z), Vector3.down, out var r, 14, 1 << 10, QueryTriggerInteraction.Ignore) ? r.point.y + .03f : transform.position.y; return q; }

        // ---- for tests that start further on
        /// <summary>0 foot of the stairs, 1 the path is whole, 2 the door is open, 3 the crystals shine.</summary>
        public static void Jump(int n)
        {
            var d = I; Player.I.canCast = true; Player.I.caster.Learn(Spell.Restora); if (n >= 1) Player.I.caster.Learn(Spell.Aperis); Level.AtCalm(); if (Level.I.watcher) Level.I.watcher.beast.gameObject.SetActive(false); if (n >= 1) { d.path.Finish(); d.way.Finish(); } if (n >= 2) d.door.Finish(); if (n >= 3) foreach (var c in d.crystals) c.Finish(); Level.I.Skipped(); Level.I.hints.Black(1, 0); d.Begin(n == 0 ? null : n == 1 ? d.W(.6f, .05f, 23) : d.W(.6f, .05f, 31.8f));
        }
    }
}
