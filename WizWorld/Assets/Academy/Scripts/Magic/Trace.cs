using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Academy
{
    /// <summary>Learning a spell with the hand: a path of light hangs in the air, the wand follows it, and the word comes letter by letter.</summary>
    public static class Trace
    {
        /// <summary>Tests: the light runs by itself.</summary>
        public static bool Auto; public static bool Busy { get; private set; } public static void Reset() => Busy = false; const float Pull = 46;      // so many degrees of mouse or stick movement draw the whole shape
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { Auto = Busy = false; }
        /// <summary>Restora: once round, back to where it began. Aperis: up one side of a doorway, over its arch, and down the other side.</summary>
        public static Vector2 Path(Spell s, float u)
        {
            if (s == Spell.Restora) { var a = (.25f - u) * Mathf.PI * 2; return new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * .40f; }
            const float w = .27f, low = -.44f, high = .12f; var up = high - low; var over = Mathf.PI * w; var all = 2 * up + over; var d = Mathf.Clamp01(u) * all; if (d < up) return new Vector2(-w, low + d); if (d < up + over) { var a = Mathf.PI * (1 - (d - up) / over); return new Vector2(Mathf.Cos(a) * w, high + Mathf.Sin(a) * w * 1.15f); } return new Vector2(w, high - (d - up - over));
        }
        public static IEnumerator Draw(Spell s, string hint)
        {
            var p = Player.I; var rig = CamRig.I; var h = Level.I.hints; var a = p.actor; var wand = p.caster.wand; var c = Caster.Tint(s); Busy = true; p.control = false; var t = p.transform; var mid = t.position + Vector3.up * 1.52f + t.forward * 1.2f; Vector3 At(float u) { var q = Path(s, u); return mid + t.right * q.x + Vector3.up * q.y; }
            var mp = new MaterialPropertyBlock(); LineRenderer Line(float w, float bright) { var l = new GameObject("Path of light").AddComponent<LineRenderer>(); l.sharedMaterial = Fx.Get.ribbon; l.positionCount = 73; l.widthMultiplier = w; l.numCapVertices = 4; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mp.Clear(); mp.SetColor("_BaseColor", c * bright); l.SetPropertyBlock(mp); return l; }
            Transform Star(float size, float bright) { var g = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.Destroy(g.GetComponent<Collider>()); g.name = "Star"; g.transform.localScale = Vector3.one * size; var r = g.GetComponent<Renderer>(); r.sharedMaterial = Fx.Get.glow; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mp.Clear(); mp.SetColor("_BaseColor", c * bright); r.SetPropertyBlock(mp); return g.transform; }
            var ghost = Line(.014f, .55f); var lit = Line(.038f, 3.2f); var head = Star(.20f, 3.5f); var guide = Star(.10f, 1.6f); var word = Object.Instantiate(h.title, h.title.transform.parent); word.name = "Word"; word.rectTransform.anchorMin = word.rectTransform.anchorMax = new Vector2(.5f, .80f); word.fontSize = 76; { var k = word.color; k.a = 1; word.color = k; } var name = s.ToString().ToUpperInvariant(); var hum = Sfx.Loop("crystal_hum", head.gameObject);
            var eye = t.position - t.forward * 1.45f + t.right * .60f + Vector3.up * 1.66f; rig.Play(new CamRig.Shot(eye, mid + t.right * .08f - Vector3.up * .04f, eye + t.forward * .22f, mid + t.right * .06f, 9, 46, 42) { hand = .25f, still = true, ease = true }, .5f); h.Say(hint, 0);
            float u = 0, time = 0, run = 0; a.wandWant = 1; wand.colour = c; var done = 0f;
            while (done < 1)
            {
                var dt = Time.deltaTime; time += dt; var m = Controls.Look + Controls.Move * (75 * dt); var tan = (Path(s, Mathf.Min(u + .012f, 1)) - Path(s, Mathf.Max(u - .012f, 0))).normalized; if (time > .35f) { var go = Mathf.Max(0, Vector2.Dot(m, tan)) + m.magnitude * .22f; if (Auto) go += 40 * dt; if (time > 8) go += Mathf.Min(time - 8, 3) * 7 * dt; u = Mathf.Min(1, u + Mathf.Min(go / Pull, dt / .62f)); } if (u >= 1) done += dt / .55f;
                run = Mathf.Repeat(run + dt * .55f, 1); var fade = 1 - U.Smooth(.35f, 1, done); for (var i = 0; i <= 72; i++) { ghost.SetPosition(i, At(i / 72f)); lit.SetPosition(i, At(u * i / 72f)); } ghost.widthMultiplier = .014f * U.Smooth(0, .5f, time) * fade; lit.widthMultiplier = (.030f + .05f * Mathf.Sin(done * Mathf.PI)) * fade;
                var face = rig.cam.transform.rotation; var tip = At(u); head.SetPositionAndRotation(tip, face); head.localScale = Vector3.one * (.20f + .05f * Mathf.Sin(time * 11) + .5f * Mathf.Sin(done * Mathf.PI)) * fade; var ahead = u + (1 - u) * run * .6f; guide.SetPositionAndRotation(At(ahead), face); guide.localScale = Vector3.one * .10f * Mathf.Sin(run * Mathf.PI) * (u < 1 ? 1 : 0);
                a.wandWant = 1; a.gesture = null; a.aimPoint = tip; a.aimDir = (tip - (t.position + Vector3.up * 1.42f)).normalized; wand.power = .35f + .65f * u; wand.colour = c; if (hum) { hum.volume = (.25f + .5f * u) * fade * Sfx.Volume; hum.pitch = .8f + .7f * u; }
                var n = Mathf.RoundToInt(u * name.Length); word.text = "<color=#FFE6B4>" + name.Substring(0, n) + "</color><color=#FFFFFF1C>" + name.Substring(n) + "</color>"; { var k = word.color; k.a = U.Smooth(0, .5f, time) * (1 - U.Smooth(.6f, 1, done)); word.color = k; } yield return null;
            }
            h.Say("", 0); Fx.Flash(mid, c, 16, 8, .5f); foreach (var o in new Component[] { ghost, lit, head, guide, word }) Object.Destroy(o.gameObject); Busy = false;
        }
    }
}
