using UnityEngine;

namespace Academy
{
    /// <summary>Shared effect pieces: ribbons, sparks, dust, light rings.</summary>
    public class Fx : ScriptableObject
    {
        public Material ribbon, glow, spark, dust, smoke, ring, shield, rune, mote; public ParticleSystem burst, fizzle, dustPuff, sparksUp, debris, embers;
        static Fx it; public static Fx Get => it ? it : it = Resources.Load<Fx>("Fx");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { it = null; all.Clear(); FlashLight.Idle.Clear(); Bolt.Idle.Clear(); }
        // ---- effects are made once and used again: making new ones in the middle of a spell stops the browser for a moment
        class Made { public ParticleSystem system; public ParticleSystem[] parts; public float until; }
        static readonly System.Collections.Generic.Dictionary<ParticleSystem, System.Collections.Generic.List<Made>> all = new System.Collections.Generic.Dictionary<ParticleSystem, System.Collections.Generic.List<Made>>();
        static Made Add(ParticleSystem p) { if (!all.TryGetValue(p, out var l)) all[p] = l = new System.Collections.Generic.List<Made>(); var m = new Made { system = Instantiate(p) }; m.system.name = p.name; m.parts = m.system.GetComponentsInChildren<ParticleSystem>(true); m.system.gameObject.SetActive(false); l.Add(m); return m; }
        static Made Take(ParticleSystem p) { if (all.TryGetValue(p, out var l)) { l.RemoveAll(x => !x.system); Made old = null; foreach (var m in l) { if (m.until < Time.time) return m; if (old == null || m.until < old.until) old = m; } if (l.Count >= 10) return old; } return Add(p); }
        static ParticleSystem Spawn(ParticleSystem p, Vector3 at, Quaternion r, float size = 1) => Spawn(p, at, r, size, null);
        static ParticleSystem Spawn(ParticleSystem p, Vector3 at, Quaternion r, float size, Color? c)
        {
            if (!p) return null; var m = Take(p); m.until = Time.time + 8; var s = m.system; s.gameObject.SetActive(true); s.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); s.transform.SetPositionAndRotation(at, r); s.transform.localScale = Vector3.one * size;
            if (c != null) foreach (var q in m.parts) { if (q.name.Contains("dust")) continue; var n = q.main; n.startColor = new ParticleSystem.MinMaxGradient(c.Value, Color.Lerp(c.Value, Color.white, .45f)); } s.Play(true); return s;
        }
        static void Tint(ParticleSystem p, Color c) { if (!p) return; foreach (var q in p.GetComponentsInChildren<ParticleSystem>()) { if (q.name.Contains("dust")) continue; var m = q.main; m.startColor = new ParticleSystem.MinMaxGradient(c, Color.Lerp(c, Color.white, .45f)); } }
        public static void Burst(Vector3 p, Vector3 n, Color c, float size) { Spawn(Get.burst, p, Quaternion.LookRotation(n), size, c); Flash(p, c, 22 * size, 8, .5f); Sfx.Play("spell_hit", p, .8f * size); }
        public static void Fizzle(Vector3 p, Color c) { Spawn(Get.fizzle, p, Quaternion.identity, 1, c * .7f); Flash(p, c, 6, 4, .3f); Sfx.Play("fizzle", p); }
        public static ParticleSystem Dust(Vector3 p, float size = 1) => Spawn(Get.dustPuff, p, Quaternion.identity, size);
        public static ParticleSystem Debris(Vector3 p, float size = 1) => Spawn(Get.debris, p, Quaternion.identity, size);
        public static ParticleSystem Sparkle(Vector3 p, Color c, float size = 1) { var s = Instantiate(Get.sparksUp, p, Quaternion.identity); s.transform.localScale = Vector3.one * size; s.Play(true); Destroy(s.gameObject, 8); Tint(s, c); return s; }
        /// <summary>Draws every effect once, as tiny specks while the screen is still black, so that the first spell does not have to wait for them.</summary>
        public static System.Collections.IEnumerator Warm(Camera cam)
        {
            var f = Get; if (!f || !cam) yield break; foreach (var p in new[] { f.burst, f.fizzle, f.dustPuff, f.debris }) if (p) for (var n = 0; n < 3; n++) Add(p); for (var n = 0; n < 4; n++) FlashLight.Make(); for (var n = 0; n < 2; n++) Bolt.Make(); var own = new MaterialPropertyBlock(); own.SetFloat("_Rehearsal", 1);      // the beam colours its strands one by one, which needs a program of its own
            var box = new GameObject("Warm up").transform; box.SetParent(cam.transform, false); box.localPosition = Vector3.forward * 3; var i = 0; Vector3 At() => new Vector3(-.5f + .1f * (i++ % 11), -.2f + .1f * (i / 11), 0);
            foreach (var p in new[] { f.burst, f.fizzle, f.dustPuff, f.sparksUp, f.debris, f.embers }) { if (!p) continue; var s = Instantiate(p, box); s.transform.localPosition = At(); s.transform.localScale = Vector3.one * .02f; s.Play(true); }
            foreach (var tinted in new[] { false, true }) foreach (var m in new[] { f.ribbon, f.glow, f.spark, f.dust, f.smoke, f.ring, f.shield, f.rune, f.mote })
            {
                if (!m) continue; var l = new GameObject("line").AddComponent<LineRenderer>(); l.transform.SetParent(box, false); l.useWorldSpace = false; l.sharedMaterial = m; l.widthMultiplier = .004f; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; var a = At(); l.SetPosition(0, a); l.SetPosition(1, a + Vector3.right * .01f);
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.transform.SetParent(box, false); q.transform.localPosition = At(); q.transform.localScale = Vector3.one * .008f; var r = q.GetComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; if (tinted) { l.SetPropertyBlock(own); r.SetPropertyBlock(own); }
            }
            for (var k = 0; k < 4; k++) yield return null; if (box) Destroy(box.gameObject);
        }
        /// <summary>A light that jumps up and dies away.</summary>
        public static void Flash(Vector3 p, Color c, float power, float range, float time) { FlashLight.Show(p, c, power, range, time); }
    }
}
