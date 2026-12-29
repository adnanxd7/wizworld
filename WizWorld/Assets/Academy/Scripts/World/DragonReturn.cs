using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>The end of Chapter 2: the roof comes down on the young guardian, which teaches Impulsa by feeling for the right moment; then the dragon finds them, and Aegira has to be earned while it draws breath.</summary>
    public class DragonReturn : MonoBehaviour
    {
        public Transform[] rocks = new Transform[0]; public Drake drake; public DragonFire fire; public Renderer shield; public Light shieldLight; [NonSerialized] public bool done; [NonSerialized] public int stage;
        Hints h; Player p; CamRig rig; Guide g; Depths d; float power, show, showWant, hitT = 99; Vector3 hitAt, aim; bool burning; MaterialPropertyBlock mp; LineRenderer still, moving;
        static readonly int Show = Shader.PropertyToID("_Show"), Hit = Shader.PropertyToID("_Hit"), Crack = Shader.PropertyToID("_Crack");
        class Ask { public string words; public string[] answers; public int right; public string why; }
        static readonly Ask[] All =
        {
            new Ask { words = "\"The shield protects everyone ... stands behind it.\"", answers = new[] { "which", "who", "whose" }, right = 1, why = "People need \"who\"!" },
            new Ask { words = "\"If I raise the shield, the fire ... us.\"", answers = new[] { "won't reach", "wouldn't reach", "didn't reach" }, right = 0, why = "It can still happen, so \"won't\"!" },
            new Ask { words = "\"Fire is hot, but dragon fire is ... .\"", answers = new[] { "more hot", "hottest", "hotter" }, right = 2, why = "Two things compared: \"hotter\"!" },
            new Ask { words = "\"We have ... run from it before.\"", answers = new[] { "already", "yet", "still" }, right = 0, why = "It is done, so \"already\"!" },
        };
        int next;
        void Awake() { mp = new MaterialPropertyBlock(); if (shieldLight) { power = shieldLight.intensity; shieldLight.intensity = 0; } shield.enabled = false; drake.gameObject.SetActive(false); foreach (var r in rocks) { r.gameObject.SetActive(false); r.GetComponent<SpellTarget>().ready = false; } }
        static Guide.Line L(string words, float time, Face.Mood mood = Face.Mood.Alert) => new Guide.Line { words = words, time = time, mood = mood };
        IEnumerator Talk(params Guide.Line[] ls) { while (g.Talking) yield return null; g.Tell(ls); yield return null; while (g.Talking) yield return null; }
        static IEnumerator Wait(float s) { for (var t = 0f; t < s; t += Time.deltaTime) yield return null; }
        Vector3 Floor(Vector3 q) { q.y = Physics.Raycast(new Vector3(q.x, d.transform.position.y + 5, q.z), Vector3.down, out var r, 14, 1 << 10, QueryTriggerInteraction.Ignore) ? r.point.y : d.transform.position.y; return q; }
        void Update()
        {
            if (stage == 0) return; var dt = Time.deltaTime; show = Mathf.MoveTowards(show, showWant, dt * 3); hitT += dt; shield.enabled = show > .001f; if (shield.enabled) { mp.Clear(); mp.SetFloat(Show, show); mp.SetFloat(Crack, 0); mp.SetVector(Hit, new Vector4(hitAt.x, hitAt.y, hitAt.z, Mathf.Min(hitT, 90))); shield.SetPropertyBlock(mp); } if (shieldLight) shieldLight.intensity = power * show;
            if (drake.gameObject.activeSelf) { var m = drake.Mouth; fire.Tick(burning, m, (aim - m).normalized, Vector3.zero, dt, show > .05f ? shield.transform : null, show); if (burning && show > .5f && hitT > .3f) { hitT = 0; hitAt = shield.transform.position + (m - shield.transform.position).normalized * shield.transform.lossyScale.x * .5f + UnityEngine.Random.insideUnitSphere * .7f; } }
        }
        public IEnumerator Play()
        {
            d = Depths.I; p = Player.I; rig = CamRig.I; g = Level.I.guide; h = Level.I.hints; stage = 1; yield return Rockfall(); stage = 2; Level.I.Here(true); yield return Wait(1.2f); yield return Comes(); done = true;
        }
        // ---- Impulsa: no question here. A ring of light closes round the stone, and the spell has to leave the wand in the moment both rings meet
        IEnumerator Rockfall()
        {
            var y = d.young; var to = U.Flat(p.transform.position - y.transform.position).normalized; var side = Vector3.Cross(Vector3.up, to); rig.Shake(.8f, 2.6f); Sfx.Play("deep_move", y.Head, 1); y.fury = .3f; var end = new Vector3[rocks.Length];
            for (var i = 0; i < rocks.Length; i++) { end[i] = Floor(y.transform.position + to * (2.6f + .5f * (i % 2)) + side * ((i - (rocks.Length - 1) * .5f) * 1.5f)) + Vector3.up * .55f; rocks[i].gameObject.SetActive(true); rocks[i].position = end[i] + Vector3.up * (13 + 2 * i); }
            for (var t = 0f; t < 1.6f; t += Time.deltaTime) { for (var i = 0; i < rocks.Length; i++) { var q = rocks[i].position; if (q.y <= end[i].y) continue; q.y = Mathf.Max(end[i].y, end[i].y + 13 + 2 * i - 14 * t * t); rocks[i].position = q; rocks[i].Rotate(40 * Time.deltaTime, 25 * Time.deltaTime, 0); if (q.y <= end[i].y) { Fx.Dust(q, 1.6f); Fx.Debris(q, 1); Sfx.Play("stone_fall", q, 1, .8f); rig.Shake(.5f, .6f); } } yield return null; }
            for (var i = 0; i < rocks.Length; i++) rocks[i].position = end[i]; Physics.SyncTransforms(); y.low = 1; y.crouch = .8f; Sfx.Play("beast_growl", y.Head, .8f, 1.25f); p.face.mood = Face.Mood.Worried;
            yield return Talk(Guide.Reply("The little one! It's trapped!", 2.2f), L("Those stones are too heavy to mend or to open. They have to be pushed. Feel for the right moment.", 5.4f));
            var mid = rocks[rocks.Length / 2]; still = Ring(1.15f, .05f); moving = Ring(1, .035f); var good = 0; var miss = 0; h.Say(Controls.PadInUse ? "Go to the stones. Cast when the two rings meet" : "Go to the stones. Click left when the two rings meet", 0);
            while (good < 3)
            {
                var near = U.Flat(p.transform.position - mid.position).magnitude < 9; var time = Mathf.Min(1.5f + .2f * miss, 2.6f) - .15f * good; var hit = false; var shot = false;
                for (var t = 0f; t < time * 1.25f && !shot; t += Time.deltaTime) { var r = Mathf.LerpUnclamped(3.4f, 1.15f, t / time); Circle(still, mid.position, near ? 1.15f : 0, good); Circle(moving, mid.position, near ? r : 0, good); if (near && !SpellBook.Holds && t > .25f && Controls.CastDown) { shot = true; hit = Mathf.Abs(r - 1.15f) < .34f + .05f * miss; } yield return null; }
                if (hit) { good++; Sfx.Play("stone_set", mid.position, .9f, .8f + .2f * good); Fx.Flash(mid.position, Caster.Tint(Spell.Impulsa), 14, 8, .35f); rig.Shake(.2f, .4f); foreach (var r in rocks) Fx.Dust(r.position, .5f); h.Note(good == 1 ? "Yes. Again." : good == 2 ? "Once more." : "", 1.2f); }
                else if (shot) { miss++; h.Note("Not yet. Wait until the rings meet.", 1.8f); } Circle(moving, mid.position, 0, good); yield return Wait(.45f);
            }
            Destroy(still.gameObject); Destroy(moving.gameObject); p.caster.Learn(Spell.Impulsa); Sfx.Flat("ui_spell", .8f); h.Title("Impulsa", 4); foreach (var r in rocks) { var t = r.GetComponent<SpellTarget>(); t.ready = true; t.struck = () => t.ready = false; }
            h.Say(Controls.PadInUse ? "You have learned Impulsa. Aim at the stones and cast" : "You have learned Impulsa, key 3. Aim at the stones and click left", 0); while (Array.Exists(rocks, r => r.gameObject.activeSelf && r.GetComponent<SpellTarget>().ready && r.GetComponent<Breakable>().Whole)) yield return null;
            h.Say("", 0); y.crouch = 0; y.low = 0; y.look = p.actor.Eyes.position; Sfx.Play("beast_growl", y.Head, .5f, 1.4f); p.face.mood = Face.Mood.Warm; yield return Talk(Guide.Reply("Go on. You're free.", 1.9f));
        }
        LineRenderer Ring(float r, float w) { var l = new GameObject("Ring").AddComponent<LineRenderer>(); l.sharedMaterial = Fx.Get.ribbon; l.positionCount = 49; l.widthMultiplier = w; l.useWorldSpace = true; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return l; }
        void Circle(LineRenderer l, Vector3 at, float r, int good)
        {
            l.enabled = r > .01f; if (!l.enabled) return; var c = rig.cam.transform; var from = at + (c.position - at).normalized * 1.4f; for (var i = 0; i < 49; i++) { var a = i * Mathf.PI * 2 / 48; l.SetPosition(i, from + (c.right * Mathf.Cos(a) + c.up * Mathf.Sin(a)) * r); }
            mp.Clear(); mp.SetColor("_BaseColor", Caster.Tint(Spell.Impulsa) * (l == still ? 1.6f + good : 2.6f)); l.SetPropertyBlock(mp);
        }
        // ---- Aegira: the dragon draws breath, one quick question, three tries; whoever fails starts again from here
        IEnumerator Comes()
        {
            p.face.mood = Face.Mood.Fear; Sfx.Play("dragon_far", p.transform.position + Vector3.up * 30, 1); rig.Shake(.7f, 2); yield return Talk(Guide.Reply("What was that?", 1.4f), L("It has found us.", 1.8f)); var ok = false; var home = p.transform.position; var yaw = p.transform.eulerAngles.y;
            while (!ok)
            {
                yield return Arrive(home); var tries = 3; ok = false;
                while (tries > 0 && !ok) { var q = All[next++ % All.Length]; var pick = -2; yield return Question(q, tries, i => pick = i); if (pick == q.right) ok = true; else { tries--; h.Talk(g.title, pick < 0 ? "Quickly!" : q.why, 2.2f); rig.Shake(.5f, .8f); Sfx.Play("dragon_inhale", drake.Mouth, 1); yield return Wait(1.6f); } }
                if (ok) break;
                // ---- the fire comes, the picture goes dark, and it starts again here
                h.Say("", 0); burning = true; Sfx.Play("dragon_fire", drake.Mouth, 1); rig.Shake(1, 1); yield return Wait(.45f); h.Black(1, .35f); yield return Wait(1.1f); burning = false; fire.Stop(); drake.gameObject.SetActive(false); p.Teleport(home, yaw); h.Talk(g.title, "Up. Once more. You can do this.", 2.6f); yield return Wait(1.2f); h.Black(0, .8f);
            }
            h.Say("", 0); p.caster.Learn(Spell.Aegira); Sfx.Flat("ui_spell", .8f); h.Title("Aegira", 4); shield.transform.position = p.transform.position + Vector3.up * 1.1f; p.actor.aimDir = (drake.Mouth - p.actor.Eyes.position).normalized; p.actor.gesture = Gesture.Shield; p.actor.gestureTime = 0; p.actor.wandWant = 1; showWant = 1; Sfx.Play("shield_up", shield.transform.position, 1); p.face.mood = Face.Mood.Alert; h.Talk("Student", "Aegira!", 1.2f);
            yield return Wait(.5f); burning = true; Sfx.Play("dragon_fire", drake.Mouth, 1); for (var t = 0f; t < 3.6f; t += Time.deltaTime) { p.actor.gestureTime = Mathf.Min(t + .5f, Gesture.Shield.length); p.actor.strain = .8f; if (hitT > .28f) rig.Shake(.25f, .3f); yield return null; } burning = false; p.actor.strain = 0;
            // ---- the mother answers
            d.mother.look = drake.Head; StartCoroutine(d.mother.Roar(3)); drake.jawWant = 0; var a = drake.transform.localPosition; var up = a + Vector3.up * 26 - drake.transform.localRotation * Vector3.forward * 14; for (var t = 0f; t < 1; t += Time.deltaTime / 3.2f) { drake.transform.localPosition = Vector3.Lerp(a, up, t * t); yield return null; }
            drake.gameObject.SetActive(false); fire.Stop(); showWant = 0; p.actor.gesture = null; p.actor.wandWant = 0; p.face.mood = Face.Mood.Warm; rig.Release(1); p.control = true; Level.I.Here(true); yield return Talk(L("You held it. Alone.", 2.4f, Face.Mood.Warm), Guide.Reply("My hands are still shaking.", 2.2f));
        }
        IEnumerator Arrive(Vector3 home)
        {
            p.control = false; var m = d.mother.transform.position; var to = U.Flat(m - home).normalized; var side = Vector3.Cross(Vector3.up, to); var stop = home + to * 15 + side * 5 + Vector3.up * 5.5f; var from = stop + Vector3.up * 24 + to * 10; drake.gameObject.SetActive(true); drake.jawWant = 0; drake.beat = 1; drake.power = 1.2f; drake.spread = 1; drake.claws = .4f; drake.look = home + Vector3.up * 1.5f; aim = home + Vector3.up * 1.2f; var turn = Quaternion.LookRotation(U.Flat(home - stop)); drake.transform.rotation = turn; Sfx.Play("dragon_roar", stop, 1);
            var eye = home - to * 3.4f - side * 1.5f + Vector3.up * 1.5f; rig.Play(new CamRig.Shot(eye, stop + Vector3.up * 1, eye + side * .3f, stop - Vector3.up * .4f, 60, 58, 52) { ease = true, hand = .7f }, 0); p.actor.lookPoint = stop; p.actor.lookWant = 1;
            for (var t = 0f; t < 1; t += Time.deltaTime / 2.4f) { drake.transform.position = Vector3.Lerp(from, stop, U.Ease(Mathf.Clamp01(t))); yield return null; } Fx.Dust(Floor(stop), 3); rig.Shake(.8f, 1.2f); drake.jawWant = .35f; h.Talk(g.title, "It's drawing breath! Answer it, and the shield is yours!", 3.4f); yield return Wait(1.2f);
        }
        IEnumerator Question(Ask q, int tries, Action<int> answer)
        {
            var time = 14f; var pick = -1; Sfx.Play("dragon_inhale", drake.Mouth, 1); for (var t = 0f; t < time && pick < 0; t += Time.deltaTime)
            {
                drake.jawWant = Mathf.Lerp(.25f, 1, t / time); var k = Controls.Answer; if (k >= 0) pick = k; var s = q.words + "\n"; for (var i = 0; i < 3; i++) s += "<color=#FFE0A0>" + (Controls.PadInUse ? Controls.Button(i) : (i + 1).ToString()) + "</color>  " + q.answers[i] + (i < 2 ? "        " : ""); s += "\n<size=26>" + Mathf.CeilToInt(time - t) + "   tries left: " + tries + "</size>"; h.Now(s); drake.transform.position += Vector3.up * (.25f * Mathf.Sin(Time.time * 2.4f) * Time.deltaTime); yield return null;
            }
            h.Now(""); answer(pick);
        }
    }
}
