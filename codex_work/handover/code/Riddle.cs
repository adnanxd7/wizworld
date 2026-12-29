using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>A sealed way (a door, or a bridge) that may ask a question: three stones carry three answers, and Restora only works on the true one.</summary>
    public class Riddle : Work
    {
        [Serializable] public class Slab { public SpellTarget target; public Renderer words; public string why; }
        public Slab[] slabs = new Slab[0]; public int right = 1; public string question = "", aloud = ""; [Tooltip("What the right answer sets in motion")] public Mend then; public Transform leafL, leafR; public Renderer glass; public Light[] lights = new Light[0]; public Collider shut; public float swing = 96; [Tooltip("The spell that the right answer teaches, or -1")] public int gift = -1; [Tooltip("The first question is answered with the hand, because no spell is known yet")] public bool byHand; int near = -1;
        [NonSerialized] public bool asked; [NonSerialized] public int tries; float openT, waitT; float[] show, hot, power; Vector3[] foot; MaterialPropertyBlock mp; Color[] ink; bool dressed;
        static readonly int Col = Shader.PropertyToID("_BaseColor"), LitId = Shader.PropertyToID("_Lit"); static readonly Color Ink = new Color(.50f, 1.25f, 1.55f), Gold = new Color(3.4f, 2.1f, .62f), Red = new Color(2.4f, .34f, .16f);
        void Awake()
        {
            mp = new MaterialPropertyBlock(); var n = slabs.Length; show = new float[n]; gone = new bool[n]; hot = new float[n]; foot = new Vector3[n]; ink = new Color[n]; power = Array.ConvertAll(lights, l => l.intensity); foreach (var l in lights) l.intensity = 0; Light(0);
            for (var i = 0; i < n; i++)
            {
                var k = i; var t = slabs[i].target; t.ready = false; foot[i] = t.transform.localPosition; ink[i] = Ink; t.allowed = () => asked && !busy && !done && k == right; t.finished = () => openT > 1.6f; t.refused = () => Wrong(k); t.struck = () => { if (!busy && !done) StartCoroutine(Open()); }; Paint(i);
            }
        }
        /// <summary>The words appear on the stones and can be answered.</summary>
        public void Ask() { if (asked) return; asked = true; Ready(true); }
        bool sent; bool[] gone; float mine; void Ready(bool on) { for (var i = 0; i < slabs.Length; i++) slabs[i].target.ready = on && !gone[i]; }
        void Wrong(int k)
        {
            if (!asked || busy || done || k == right || gone[k]) return; tries++; hot[k] = 1; gone[k] = true; Ready(false); waitT = 1; var g = Level.I ? Level.I.guide : null; if (!g || slabs[k].why == "") return; var time = slabs[k].why.Length > 72 ? 6.0f : 4.8f;
            // the other answers work again after a second; whoever casts meanwhile only cuts the explanation short
            if (g.Talking && Time.time > mine) { Level.I.hints.Talk(g.title, slabs[k].why, time); return; } if (g.Talking) g.Quiet(); mine = Time.time + time + 4; g.Tell(new Guide.Line { words = slabs[k].why, time = time, mood = Face.Mood.Warm, move = "m_gestic_talk_relaxed_01" }, Guide.Reply("I see. Let me try again.", 1.9f));
        }
        void Light(float v) { if (glass) { mp.Clear(); mp.SetFloat(LitId, v); glass.SetPropertyBlock(mp); } for (var i = 0; i < lights.Length; i++) lights[i].intensity = power[i] * v; }
        void Paint(int i) { var c = Color.Lerp(ink[i], Red, hot[i]) * show[i]; c.a = 1; mp.Clear(); mp.SetColor(Col, c); if (!slabs[i].words) return; slabs[i].words.SetPropertyBlock(mp); slabs[i].words.enabled = show[i] > .002f; }
        void Update()
        {
            var dt = Time.deltaTime; if (waitT > 0 && (waitT -= dt) <= 0 && asked && !busy && !done) Ready(true); if (busy) openT += dt; var p = Player.I; var aimed = p && p.caster ? p.caster.target : null;
            near = -1; if (byHand && asked && !busy && !done && waitT <= 0 && p && p.control)
            {
                var best = 2.3f; for (var i = 0; i < slabs.Length; i++) { if (gone[i]) continue; var d = U.Flat(slabs[i].target.Point - p.transform.position); if (d.magnitude < best && Vector3.Dot(d.normalized, p.transform.forward) > .2f) { best = d.magnitude; near = i; } }
                if (near >= 0 && Level.I) { Level.I.hints.Near(Controls.PadInUse ? Controls.Button(0) + "   Choose this answer" : "E  Choose this answer", 1); if (Controls.Interact) { p.actor.upper.Play("q_Interact", .15f, .3f); if (near == right) StartCoroutine(Open()); else Wrong(near); } }
            }
            if (asked && !done) for (var i = 0; i < slabs.Length; i++)
            {
                var good = i == right; var want = busy ? (good ? 1.5f * (1 - U.Smooth(1.3f, 3.0f, openT)) : 0) : gone[i] ? .16f : near == i || aimed == slabs[i].target ? 1.7f : 1; show[i] = Mathf.MoveTowards(show[i], want, dt * (busy ? 1.6f : .9f)); hot[i] = Mathf.MoveTowards(hot[i], 0, dt * .45f); if (busy && good) ink[i] = Color.Lerp(ink[i], Gold, 1 - Mathf.Exp(-5 * dt)); Paint(i);
            }
        }
        IEnumerator Open()
        {
            busy = true; openT = 0; if (Level.I && Level.I.guide && Level.I.guide.Talking && Time.time < mine) Level.I.guide.Quiet(); if (question != "" && Level.I && Level.I.hints) Level.I.hints.Talk("Student", aloud, 2.2f); Ready(false); if (CamRig.I) CamRig.I.Shake(.2f, 1); var sunk = false;
            while (openT < 7.4f)
            {
                var d = U.Smooth(1.0f, 3.8f, openT); if (d > 0 && !sunk) { sunk = true; foreach (var s in slabs) Fx.Dust(s.target.transform.position + Vector3.up * .2f, 1.1f); if (CamRig.I) CamRig.I.Shake(.28f, 3); }
                for (var i = 0; i < slabs.Length; i++) slabs[i].target.transform.localPosition = foot[i] + Vector3.down * (2.4f * d) + (d > 0 && d < 1 ? new Vector3(U.Noise(openT * 13, i), 0, U.Noise(openT * 12, i + 9)) * .008f : Vector3.zero);
                if (!sent && openT > 2.4f) { sent = true; if (gift >= 0 && Player.I) { Player.I.canCast = true; Player.I.caster.Learn((Spell)gift); Sfx.Flat("ui_spell", .8f); if (Level.I) Level.I.hints.Title(SpellList.All[gift].name, 4); } if (then) { if (byHand) then.GetComponent<SpellTarget>().ready = true; else then.Begin(); } } Light(U.Smooth(1.2f, 5.2f, openT)); Leaves(U.Smooth(2.9f, 7.2f, openT)); yield return null;
            }
            Shown(); busy = false; done = true;
        }
        void Leaves(float v) { if (leafL) leafL.localRotation = Quaternion.Euler(0, -swing * v, 0); if (leafR) leafR.localRotation = Quaternion.Euler(0, swing * v, 0); if (shut && v > .55f) shut.enabled = false; }
        void Shown() { Light(1); Leaves(1); foreach (var s in slabs) s.target.gameObject.SetActive(false); }
        /// <summary>Opens the door at once.</summary>
        public void Finish() { if (busy || done) return; asked = true; Ready(false); Shown(); done = true; }
    }
}
