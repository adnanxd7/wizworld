using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>Something waits under the old hall. It climbs the stairs, the professor holds a shield over both of you, and the ward in the floor, once mended, drives it back.</summary>
    [DefaultExecutionOrder(55)]
    public class Watcher : MonoBehaviour
    {
        public Prowler beast; public Mend seal; public Ward ward; public Renderer shield, barrier; public Light shieldLight, barrierLight; public Collider line, way; public Collider[] ring = new Collider[0]; public Beneath beneath; public Vector3 dome = new Vector3(0, 0, 4.15f); public float radius = 2.8f, stand = 12.3f, sheet = 12.9f;
        [Tooltip("0 quiet, 1 it comes, 2 the shield holds, 3 the ward works, 4 it is gone")] [NonSerialized] public int stage; [NonSerialized] public int blows;
        float quiet, up, upWant, wall, wallWant, tune = 1, hitT = 99, wallT = 99, power, wallPower, strain; Vector3 hitAt, wallAt; MaterialPropertyBlock mp; SpellTarget aim; AudioSource hum; Guide g; float gest = -1; float crack, crackNow, sentT = -9; int misses; bool breaking, warned, asked; Spell shown;
        /// <summary>How often the shield has given way.</summary>
        [NonSerialized] public int broken; public float Crack => crack;
        static readonly int Show = Shader.PropertyToID("_Show"), Hit = Shader.PropertyToID("_Hit"), CrackId = Shader.PropertyToID("_Crack");
        Vector3 W(float x, float y, float z) => transform.TransformPoint(new Vector3(x, y, z));
        void Awake()
        {
            mp = new MaterialPropertyBlock(); aim = seal.GetComponent<SpellTarget>(); aim.ready = false; if (shieldLight) { power = shieldLight.intensity; shieldLight.intensity = 0; } if (barrierLight) { wallPower = barrierLight.intensity; barrierLight.intensity = 0; } beast.gameObject.SetActive(false); shield.enabled = barrier.enabled = false; line.enabled = way.enabled = false; foreach (var c in ring) c.enabled = false;
        }
        public void Begin(Guide who) { if (stage > 0) return; g = who; stage = 1; StartCoroutine(Play()); }
        /// <summary>Everything as it is afterwards: the ward whole and awake, the way down closed by light (used by tests that start further on).</summary>
        public void Finish() { StopAllCoroutines(); stage = 4; seal.Finish(); ward.Wake(); beast.gameObject.SetActive(false); wall = wallWant = 1; way.enabled = true; line.enabled = false; foreach (var c in ring) c.enabled = false; upWant = 0; quiet = 0; }

        void Update()
        {
            var dt = Time.deltaTime; if (dt <= 0) return; hitT += dt; wallT += dt; up = Mathf.MoveTowards(up, upWant, dt / (upWant > up ? 1.1f : 1.8f)); wall = Mathf.MoveTowards(wall, wallWant, dt / 1.5f); strain = Mathf.MoveTowards(strain, upWant > 0 ? .25f + .6f * crack : 0, dt * .9f); if (stage >= 3 && gest >= 0 && up <= 0) { gest = -1; var a = g.Body; a.gesture = null; a.wandWant = 0; a.strain = 0; var w = a.GetComponentInChildren<Wand>(); if (w) w.power = 0; }
            if (asked && stage == 2 && !breaking && !Safe && Player.I.caster.spell != shown) Task();
            tune = Mathf.MoveTowards(tune, 1 - .86f * quiet, dt * .35f); if (Ambience.I) Ambience.I.music = tune; if (beneath) beneath.hush = Mathf.MoveTowards(beneath.hush, quiet, dt * .4f);
            crackNow = Mathf.MoveTowards(crackNow, crack, dt * 2.5f); Paint(shield, up, hitAt, hitT); Paint(barrier, wall, wallAt, wallT); var t = Time.time; if (shieldLight) shieldLight.intensity = power * up * (.9f + .1f * Mathf.Sin(t * 2.1f)) * (1 + 3.2f * Mathf.Exp(-hitT * 4.5f)); if (barrierLight) barrierLight.intensity = wallPower * wall * (.92f + .08f * Mathf.Sin(t * 1.4f)) * (1 + 2.5f * Mathf.Exp(-wallT * 4));
            if (wall > 0 && !hum) { hum = Sfx.Loop("loop_ward", barrier.gameObject); if (hum) { hum.volume = 0; hum.pitch = 1; } } if (hum) hum.volume = Mathf.MoveTowards(hum.volume, .42f * wall * Sfx.Volume, dt * .3f);
            // ---- the professor holds the spell
            if (g && gest >= 0) { var a = g.Body; gest += dt; a.gesture = Gesture.Shield; a.gestureTime = Mathf.Min(gest, Gesture.Shield.length); a.wandWant = 1; a.aimDir = Vector3.Slerp(a.aimDir, (W(0, 1.75f, stand) - a.Eyes.position).normalized, 1 - Mathf.Exp(-6 * dt)); a.strain = strain; var w = a.GetComponentInChildren<Wand>(); if (w) { w.colour = Blue; w.power = Mathf.Min(.5f + strain, 1.0f); } }
        }
        static readonly Color Blue = new Color(.34f, .72f, 1f);
        void Paint(Renderer r, float v, Vector3 at, float t) { r.enabled = v > .001f; if (!r.enabled) return; mp.Clear(); mp.SetFloat(Show, v); mp.SetFloat(CrackId, r == shield ? crackNow : 0); mp.SetVector(Hit, new Vector4(at.x, at.y, at.z, Mathf.Min(t, 90))); r.SetPropertyBlock(mp); }
        void Blow(Vector3 p) { if (stage == 2 && !Safe) { if (crack >= 1) { StartCoroutine(Shatter(p)); return; } crack = Mathf.Min(1, crack + .075f); if (crack > .5f && !warned) { warned = true; Level.I.hints.Talk(g.title, "The shield is cracking! Aim at the seal!", 2.8f); } } blows++; hitAt = p; hitT = 0; strain = 1.6f; Sfx.Play("shield_hit", p, 1); if (CamRig.I) CamRig.I.Shake(.62f, .8f); Fx.Flash(p, Blue, 14, 8, .35f); }
        void Knock(Vector3 p) { wallAt = p; wallT = 0; ward.flare = 1; Sfx.Play("shield_hit", p, 1, .84f); if (CamRig.I) CamRig.I.Shake(.6f, .9f); Fx.Flash(p, new Color(.4f, .95f, 1f), 13, 9, .4f); }
        static IEnumerator Wait(float s) { for (var t = 0f; t < s; t += Time.deltaTime) yield return null; }

        IEnumerator Play()
        {
            var p = Player.I; var rig = CamRig.I; var h = Level.I.hints; h.Say("", 0); quiet = 1; line.enabled = true; g.Look.mood = Face.Mood.Alert; g.Hold(W(-.62f, 0, 5.25f), W(0, 1.2f, 14));
            // ---- something moves where nobody should be
            Sfx.Play("stone_fall", W(.5f, -1.2f, 17), .55f, .9f); yield return Wait(1.0f); p.face.mood = Face.Mood.Worried; rig.focus = W(0, .7f, 14); rig.focusWeight = .55f; Sfx.Play("beast_growl", W(0, -1.6f, 19), .75f, .8f); yield return Wait(.9f); h.Talk(g.title, "Stay behind me.", 2.6f); yield return Wait(1.7f);
            p.control = false; rig.focusWeight = 0; var q = transform.InverseTransformPoint(p.transform.position); p.Teleport(W(.62f, .02f, 3.95f), transform.eulerAngles.y); g.Place(W(-.62f, 0, 5.25f), W(0, 1.2f, 14)); foreach (var c in ring) c.enabled = true; p.face.mood = Face.Mood.Alert; p.actor.lookPoint = W(0, 1, 14); p.actor.lookWant = 1;
            // ---- eyes on the stairs
            beast.gameObject.SetActive(true); beast.Place(W(0, 0, 21.9f), transform.eulerAngles.y + 180); beast.low = .7f; beast.fury = 0; beast.look = W(0, 1.4f, 5); rig.Play(new CamRig.Shot(W(1.40f, 1.74f, 2.0f), W(-.25f, .40f, 13.5f), W(1.52f, 1.58f, 3.7f), W(-.1f, .70f, 13.5f), 4.2f, 46, 38), 0);
            var climb = StartCoroutine(beast.To(13.2f, 1.45f)); yield return Wait(1.0f); h.Talk("Student", "What is that thing?", 2f); yield return Wait(2.7f);
            // ---- it comes over the top
            rig.Play(new CamRig.Shot(W(-2.15f, .60f, 9.4f), W(.15f, .95f, 14.4f), W(-2.3f, .85f, 7.7f), W(.10f, 1.95f, 12.0f), 3.8f, 52, 56), 0); beast.low = .25f; var limit = 6f; while ((beast.speed > .05f || limit > 5.5f) && (limit -= Time.deltaTime) > 0) yield return null; StopCoroutine(climb); beast.speed = 0; beast.low = 0; StartCoroutine(beast.To(stand, .9f)); yield return Wait(.35f); StartCoroutine(beast.Roar(2.1f)); yield return Wait(1.15f);
            // ---- the shield, just in time
            rig.Play(new CamRig.Shot(W(.02f, 1.02f, 2.75f), W(-.06f, 1.50f, 8.4f), W(-.04f, 1.22f, 2.35f), W(-.02f, 1.55f, 8.4f), 4.6f, 56, 52), 0); gest = 0; yield return Wait(.42f); upWant = 1; Sfx.Play("shield_up", W(0, 1.4f, 4.6f), 1); yield return Wait(.55f); yield return beast.Strike(W(.15f, 1.35f, dome.z + radius - .32f), stand - (dome.z + radius + 1.95f), () => Blow(W(.15f, 1.35f, dome.z + radius - .32f)), .55f);
            // ---- your turn
            p.caster.Released += Shot; var was = rig.distance; rig.distance = 2.2f; rig.Behind(p.transform, 9); rig.yaw = transform.eulerAngles.y; rig.Release(0); p.actor.lookWant = 0; p.control = true; stage = 2; aim.ready = true; StartCoroutine(Attack()); g.Look.mood = Face.Mood.Stern; h.Talk(g.title, "Listen carefully. Don't panic. Remember what you learnt.", 4.8f); yield return Wait(4.9f); if (!seal.busy && misses == 0 && !breaking) h.Talk("Student", "I can do this.", 1.6f);
            if (!seal.busy && !seal.done && !breaking) Task(); while (!seal.busy && !seal.done) yield return null; h.Say("", 0); while (!seal.done) yield return null; p.caster.Released -= Shot;
            // ---- the ward wakes
            stage = 3; p.control = false; while (beast.striking) yield return null; rig.distance = was; ward.Wake(); beast.look = W(0, .4f, 8.8f); beast.lids = .55f; beast.fury = .6f; rig.Play(new CamRig.Shot(W(2.25f, 1.15f, 4.9f), W(-.35f, .95f, 10.2f), W(2.1f, 1.05f, 4.4f), W(-.25f, 1.75f, 10.6f), 4.4f, 58, 54), 0); Sfx.Play("beast_growl", beast.Head, 1); yield return beast.Recoil(1.9f); var flee = StartCoroutine(beast.To(17.6f, -1.75f)); yield return Wait(.5f); upWant = 0; yield return Wait(1.0f); wallWant = 1; way.enabled = true; ward.flare = .8f; Sfx.Play("shield_up", W(0, 1.4f, sheet), 1, .84f); yield return Wait(1.35f);
            // ---- it tries once more, and learns
            rig.Play(new CamRig.Shot(W(1.35f, 1.25f, 10.9f), W(-.25f, .55f, 15.2f), W(1.15f, 1.35f, 10.7f), W(-.1f, .25f, 16.2f), 7.2f, 56, 48), 0); limit = 3; while (beast.speed < -.05f && (limit -= Time.deltaTime) > 0) yield return null; StopCoroutine(flee); beast.speed = 0; beast.lids = 0; beast.look = W(0, 1.2f, sheet); yield return Wait(.25f); yield return beast.Strike(W(-.1f, .95f, sheet + .12f), 17.6f - (sheet + 2.35f), () => Knock(W(-.1f, .95f, sheet)), .6f); beast.fury = .1f; Sfx.Play("beast_growl", beast.Head, .8f, .9f); StartCoroutine(Sink()); yield return Wait(1.9f);
            // ---- quiet
            stage = 4; quiet = .35f; upWant = 0; line.enabled = false; foreach (var c in ring) c.enabled = false; rig.Behind(p.transform, 8); rig.yaw = transform.eulerAngles.y; rig.Release(0); p.control = true; g.Look.mood = Face.Mood.Warm; p.face.mood = Face.Mood.Wonder; yield return Wait(.6f); h.Talk(g.title, "Well done.", 2.0f); yield return Wait(1.9f); h.Talk("Student", "Is it gone?", 1.7f); yield return Wait(1.9f); h.Talk(g.title, "For now. You were very brave.", 3.2f); yield return Wait(4.5f); g.Free();
        }
        // ---- casts that miss weaken the shield; the third one breaks it, and it all begins again
        bool Safe => seal.busy || seal.done || Time.time < sentT + 1.2f;
        void Task() { asked = true; shown = Player.I.caster.spell; var wrong = Player.I.caster.spell != Spell.Restora; Level.I.hints.Say(Controls.PadInUse ? (wrong ? "Choose Restora, then aim at the broken seal in the floor and cast" : "Aim at the broken seal in the floor and cast Restora") : (wrong ? "Press 2 to choose Restora, then look at the broken seal in the floor and click left" : "Look at the broken seal in the floor and click left to cast Restora"), 0); }
        void Shot(Spell s, SpellTarget t) { if (stage != 2 || breaking || Safe) return; if (t == aim && aim.ready && s == Spell.Restora) { sentT = Time.time; return; } misses++; StartCoroutine(Missed(s)); }
        IEnumerator Missed(Spell s)
        {
            yield return Wait(.35f); if (stage != 2 || breaking || Safe) yield break; crack = misses >= 3 ? 1 : Mathf.Min(1, crack + .34f); strain = 1.6f; hitAt = W(.4f, 1.5f, dome.z + radius - .4f); hitT = 0; Sfx.Play("shield_crack", hitAt, 1); if (CamRig.I) CamRig.I.Shake(.3f, .5f); Task(); var h = Level.I.hints;
            if (s != Spell.Restora) h.Talk(g.title, "Not that one. Use Restora!", 2.4f); else if (misses == 1) h.Talk("Student", "I missed!", 1.4f); else { warned = true; h.Talk(g.title, "The shield is cracking! Aim at the seal!", 2.8f); }
        }
        IEnumerator Shatter(Vector3 at)
        {
            breaking = true; broken++; aim.ready = false; var p = Player.I; var rig = CamRig.I; var h = Level.I.hints; var body = g.Body; h.Say("", 0); p.control = false; up = upWant = 0; Sfx.Play("shield_break", at, 1); rig.Shake(1.1f, 1.3f); Fx.Flash(at, Blue, 40, 14, .6f); Shards.Burst(shield, radius, at, new Color(.34f, .72f, 1.4f)); crack = crackNow = 0;
            rig.Play(new CamRig.Shot(W(1.55f, 1.55f, 1.5f), W(-.15f, 1.15f, 9f), W(1.75f, 1.05f, .9f), W(-.1f, 1.45f, 10.5f), 2.6f, 60, 54), 0); p.face.mood = Face.Mood.Pain; p.actor.full.Play("q_Hit_Knockback", .08f, .4f, 1, 0, true); gest = -1; body.gesture = null; body.wandWant = 0; body.strain = 0; body.full.Play("q_Hit_Knockback", .10f, .4f, .9f, 0, true); h.Talk(g.title, "I can't hold it!", 1.6f); yield return Wait(.95f); StartCoroutine(beast.Roar(1.5f)); yield return Wait(.25f); h.Black(1, .55f); yield return Wait(1.5f);
            // ---- up again
            while (beast.striking) yield return null; beast.Place(W(0, 0, stand), transform.eulerAngles.y + 180); beast.low = 0; beast.look = body.Eyes.position; p.Teleport(W(.62f, .02f, 3.95f), transform.eulerAngles.y); g.Place(W(-.62f, 0, 5.25f), W(0, 1.2f, 14)); body.full.Stop(.01f); rig.Behind(p.transform, 9); rig.yaw = transform.eulerAngles.y; rig.Release(0); gest = 0; p.face.mood = Face.Mood.Worried; p.actor.full.Play("q_LayToIdle", .01f, .6f, 1.25f, .25f); yield return Wait(.4f); upWant = 1; Sfx.Play("shield_up", W(0, 1.4f, 4.6f), 1); h.Black(0, .7f); yield return Wait(.5f); h.Talk(g.title, "Up. Once more. The seal in the floor.", 3.6f); yield return Wait(1.7f);
            p.face.mood = Face.Mood.Alert; p.caster.spell = Spell.Restora; misses = 0; warned = false; breaking = false; aim.ready = true; p.control = true; Task(); StartCoroutine(Attack());
        }
        IEnumerator Sink() { yield return beast.To(20.2f, -1.5f); StartCoroutine(beast.To(22.4f, -1f)); for (var t = 0f; t < 1; t += Time.deltaTime / 2.2f) { beast.sink = 1.7f * t * t; beast.lids = t; beast.glow = .5f * (1 - t); beast.firePower = Mathf.Lerp(beast.firePower, 0, t); yield return null; } beast.gameObject.SetActive(false); }
        IEnumerator Attack()
        {
            var r = new System.Random(5); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); yield return Wait(3.4f);
            while (stage == 2 && !breaking) { var x = R(-.75f, .75f); var y = R(1.15f, 1.6f); var z = dome.z + Mathf.Sqrt(Mathf.Max(radius * radius - x * x - y * y, .1f)); var p = W(x, y, z); yield return beast.Strike(p, stand - (z + 2.25f), () => Blow(p)); var rest = R(2.4f, 3.8f); for (var t = 0f; t < rest * (crack >= 1 ? .3f : 1) && stage == 2 && !breaking; t += Time.deltaTime) { beast.look = t < rest * .5f ? g.Body.Eyes.position : Player.I.actor.Eyes.position; beast.low = .25f * Mathf.Sin(t * 1.3f); yield return null; } beast.low = 0; if (stage == 2 && !breaking && crack < 1 && r.Next(3) == 0) yield return beast.Roar(1.3f); }
        }
    }
}
