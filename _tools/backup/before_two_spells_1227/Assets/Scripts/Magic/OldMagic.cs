using System;
using UnityEngine;

namespace Academy
{
    /// <summary>The ancient magic that only the student sees: bright blue-white threads that wind round each other like something alive.</summary>
    public class OldMagic : MonoBehaviour
    {
        public TrailRenderer[] threads = new TrailRenderer[0]; public ParticleSystem motes; public Transform heart; public Light glow; [Tooltip("Half the size of the swirl in metres")] public float size = 5; public float power = 40;
        [NonSerialized] public float show; [NonSerialized] public Vector3 drift; float up, clock;
        public float Now => up;
        /// <summary>Where thread i is, measured from the middle, for a swirl of half size 1.</summary>
        public static Vector3 Path(int i, float t)
        {
            var k = i * 2.399f; var s = .75f + .5f * Mathf.Repeat(i * .618f, 1); var a = t * s * 1.9f + k; var r = .30f + .55f * (.5f + .5f * Mathf.Sin(t * .53f * s + k * 1.7f)); var tilt = Quaternion.Euler(28 * Mathf.Sin(t * .31f + k), 0, 32 * Mathf.Cos(t * .27f + k * 1.3f));
            return tilt * new Vector3(Mathf.Cos(a) * r * 1.25f, .50f * Mathf.Sin(t * .9f * s + k * 2.1f), Mathf.Sin(a) * r);
        }
        public void Clear() { up = 0; show = 0; foreach (var t in threads) if (t) { t.emitting = false; t.Clear(); } if (motes) motes.Clear(); Set(); }
        void Set()
        {
            var e = up * up * (3 - 2 * up); for (var i = 0; i < threads.Length; i++) { var t = threads[i]; t.transform.localPosition = Path(i, clock) * size * Mathf.Lerp(.25f, 1, e); t.widthMultiplier = size * .05f * e * (.6f + .8f * Mathf.Repeat(i * .618f, 1)); }
            if (heart) { if (CamRig.I && CamRig.I.cam) heart.rotation = CamRig.I.cam.transform.rotation; heart.localScale = Vector3.one * size * 1.5f * e * (1 + .10f * Mathf.Sin(clock * 5.1f)); if (heart.gameObject.activeSelf != e > .01f) heart.gameObject.SetActive(e > .01f); } if (glow) glow.intensity = power * e * (1 + .18f * Mathf.Sin(clock * 7.3f));
        }
        void Update()
        {
            var dt = Time.deltaTime; clock += dt; up = Mathf.MoveTowards(up, show, dt / (show > up ? 1.5f : .7f)); transform.position += drift * dt; Set(); foreach (var t in threads) if (t.emitting != up > .03f) t.emitting = up > .03f; if (motes) { var m = motes.emission; m.rateOverTimeMultiplier = 60 * up; }
        }
    }
}
