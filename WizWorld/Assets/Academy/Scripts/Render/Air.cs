using System;
using UnityEngine;

namespace Academy
{
    /// <summary>How thick the air is along the way, and how it shines: outdoors in the low sun, indoors in beams.</summary>
    [ExecuteAlways]
    public class Air : MonoBehaviour
    {
        [Serializable] public class Place { public float from, to, blend = 6, thick = .012f, ground, thin = .12f, reach = 110, forward = .72f, patchy = .5f; [ColorUsage(false, true)] public Color sun = Color.white, sky = Color.grey; }
        [Serializable] public class Shaft { public Vector3 at, dir = Vector3.down; public float wide = .5f, end = 1.4f, length = 8; [ColorUsage(false, true)] public Color colour = Color.white; [NonSerialized] public float power = 1; }
        public static Air I; public Place[] places = new Place[0]; public Shaft[] shafts = new Shaft[0]; public float sea = -1000; [NonSerialized] public float more = 1; Shaft[] close; readonly Vector4[] a = new Vector4[6], b = new Vector4[6], c = new Vector4[6];
        void OnEnable() => I = this; void OnDisable() { if (I == this) I = null; Shader.SetGlobalVector("_AFog", Vector4.zero); }
        void LateUpdate() { if (Application.isPlaying && CamRig.I) Set(CamRig.I.cam.transform.position); }
        public void Set(Vector3 eye)
        {
            float sum = 0; Vector4 f = default, s = default, k = default; foreach (var p in places) { var w = Mathf.Clamp01((eye.z - p.from) / p.blend + .5f) * Mathf.Clamp01((p.to - eye.z) / p.blend + .5f); sum += w; f += new Vector4(p.thick * more, p.ground, p.thin, p.reach) * w; s += new Vector4(p.sun.r, p.sun.g, p.sun.b, p.forward) * w; k += new Vector4(p.sky.r, p.sky.g, p.sky.b, p.patchy) * w; }
            if (sum < .001f) { Shader.SetGlobalVector("_AFog", Vector4.zero); return; } Shader.SetGlobalVector("_AFog", f / sum); Shader.SetGlobalVector("_AFogSun", s / sum); Shader.SetGlobalVector("_AFogSky", k / sum); Shader.SetGlobalVector("_AFogSea", new Vector4(sea, 0, 0, 0));
            // only the beams near the eye count
            var n = 0; if (close == null || close.Length != shafts.Length) close = (Shaft[])shafts.Clone(); Array.Sort(close, (p, q) => (p.at - eye).sqrMagnitude.CompareTo((q.at - eye).sqrMagnitude)); foreach (var q in close) { if (n == 6 || q.power < .001f || (q.at - eye).sqrMagnitude > 60 * 60) continue; var d = q.dir.normalized; a[n] = new Vector4(q.at.x, q.at.y, q.at.z, q.wide); b[n] = new Vector4(d.x, d.y, d.z, q.length); c[n++] = new Vector4(q.colour.r * q.power, q.colour.g * q.power, q.colour.b * q.power, q.end); }
            Shader.SetGlobalVectorArray("_AShaftA", a); Shader.SetGlobalVectorArray("_AShaftB", b); Shader.SetGlobalVectorArray("_AShaftC", c); Shader.SetGlobalFloat("_AShafts", n);
        }
    }
}
