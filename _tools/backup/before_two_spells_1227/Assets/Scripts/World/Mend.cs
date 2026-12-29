using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>Fallen stones that Restora lifts back into place, one by one.</summary>
    [RequireComponent(typeof(SpellTarget))]
    public class Mend : Work
    {
        public Transform[] stones; public Vector3[] home, heapPos; public Quaternion[] heapRot; public Collider block; public float each = 1.5f, total = 6.5f; [Tooltip("From which side a stone comes into its place, and where the last sparks appear")] public Vector3 lastStep = new Vector3(0, 0, -.9f), done1 = new Vector3(0, 3.6f, -.4f); public float back = 1;
        [Header("For large works that come up out of the mist")]
        public bool fromBelow; public float[] when = new float[0]; public GameObject whole; public Collider[] solid = new Collider[0];
        SpellTarget target; MaterialPropertyBlock mp; static readonly int Glow = Shader.PropertyToID("_Glow");
        void Awake()
        {
            mp = new MaterialPropertyBlock(); target = GetComponent<SpellTarget>(); target.struck = () => { if (!busy && !done) StartCoroutine(fromBelow ? Rise() : Build()); }; target.finished = () => done; target.allowed = () => !busy && !done; for (var i = 0; i < stones.Length; i++) { stones[i].localPosition = heapPos[i]; stones[i].localRotation = heapRot[i]; if (fromBelow) stones[i].GetComponent<Renderer>().enabled = false; }
            if (whole) whole.SetActive(false); foreach (var c in solid) c.enabled = false;
        }
        /// <summary>Starts without a spell of its own, when something else sets it off.</summary>
        public void Begin() { if (!busy && !done) StartCoroutine(fromBelow ? Rise() : Build()); }
        /// <summary>Puts every stone in its place at once.</summary>
        public void Finish() { if (done || busy) return; for (var i = 0; i < stones.Length; i++) { stones[i].localPosition = home[i]; stones[i].localRotation = Quaternion.identity; } Whole(); }
        void Whole() { if (whole) { whole.SetActive(true); foreach (var s in stones) s.gameObject.SetActive(false); } foreach (var c in solid) c.enabled = true; if (block) block.enabled = false; done = true; busy = false; target.ready = false; }
        IEnumerator Build()
        {
            busy = true; foreach (var s in stones) { var c = s.GetComponent<Collider>(); if (c) c.enabled = false; }
            var at = transform.position; Fx.Dust(at + new Vector3(0, .4f, -.6f), 1.6f); var sp = Fx.Sparkle(at + new Vector3(0, .5f, 0), Caster.Tint(Spell.Restora), 2.2f); var n = stones.Length; var order = new int[n]; for (var i = 0; i < n; i++) order[i] = i; Array.Sort(order, (a, b) => (home[a].y + Mathf.Abs(home[a].x) * .05f).CompareTo(home[b].y + Mathf.Abs(home[b].x) * .05f));
            var rend = Array.ConvertAll(stones, s => s.GetComponent<Renderer>()); var landed = new bool[n]; var t = 0f; if (CamRig.I) CamRig.I.Shake(.25f, 1.2f);
            while (t < total + .8f)
            {
                t += Time.deltaTime;
                for (var k = 0; k < n; k++)
                {
                    var i = order[k]; if (landed[i]) continue; var u = (t - (total - each) * k / n) / each; if (u <= 0) { var j = Mathf.Clamp01(t * .7f) * .012f; stones[i].localPosition = heapPos[i] + new Vector3(U.Noise(t * 9, i), U.Noise(t * 11, i + 50), 0) * j; continue; }
                    u = Mathf.Clamp01(u); var e = U.Ease(u); var a = heapPos[i]; var b = home[i]; var lift = Vector3.up * (1.1f + .5f * Mathf.Abs(U.Noise(i * 3.7f, 2))) + Vector3.back * (back * (1.0f + .5f * U.Noise(i * 1.9f, 4)));
                    stones[i].localPosition = U.Bezier(a, a + lift, b + lastStep, b, e); stones[i].localRotation = Quaternion.Slerp(heapRot[i], Quaternion.identity, U.Ease(Mathf.Clamp01(u * 1.15f))) * Quaternion.Euler(0, Mathf.Sin(u * Mathf.PI) * 40 * U.Noise(i * 2.3f, 6), 0);
                    mp.SetFloat(Glow, Mathf.Sin(Mathf.Clamp01(u * 1.02f) * Mathf.PI) * .75f); rend[i].SetPropertyBlock(mp); if (u >= 1) { landed[i] = true; stones[i].localPosition = b; stones[i].localRotation = Quaternion.identity; if (k % 6 == 0) Fx.Dust(transform.TransformPoint(b), .35f); Sfx.Play("stone_set", transform.TransformPoint(b), .5f); }
                }
                yield return null;
            }
            foreach (var r in rend) r.SetPropertyBlock(null); foreach (var s in stones) { var c = s.GetComponent<Collider>(); if (c) c.enabled = true; } Whole(); Fx.Burst(at + done1, Vector3.back, Caster.Tint(Spell.Restora), 1.3f);
        }
        /// <summary>Stones shoot up from the depths, hang beside their place, and close in. The light in each fades after it has landed.</summary>
        IEnumerator Rise()
        {
            const float Cool = .35f; busy = true; var n = stones.Length; var rend = Array.ConvertAll(stones, s => s.GetComponent<Renderer>()); var state = new byte[n]; var left = n; var hits = 0; var t = 0f; if (CamRig.I) CamRig.I.Shake(.3f, 2f); Fx.Sparkle(target.Point, Caster.Tint(Spell.Restora), 2.6f);
            while (left > 0)
            {
                t += Time.deltaTime;
                for (var i = 0; i < n; i++)
                {
                    if (state[i] == 3) continue; var u = (t - (when.Length == n ? when[i] : (float)i / n) * (total - each)) / each; if (u <= 0) continue; if (state[i] == 0) { state[i] = 1; rend[i].enabled = true; }
                    var b = home[i];
                    if (u < 1)
                    {
                        var a = heapPos[i]; var e = 1 - Mathf.Pow(1 - u, 2.3f); var side = new Vector3((b.x >= 0 ? 1 : -1) * (1.1f + .7f * Mathf.Abs(U.Noise(i * 1.7f, 2))), -.5f + U.Noise(i * 1.3f, 3), U.Noise(i * 2.1f, 5) * 1.4f);
                        stones[i].localPosition = U.Bezier(a, a + Vector3.up * 17, b + side * 1.5f, b, e); stones[i].localRotation = Quaternion.Slerp(heapRot[i], Quaternion.identity, U.Ease(Mathf.Clamp01(u * 1.12f - .05f))); mp.SetFloat(Glow, .9f * U.Smooth(.25f, .85f, u)); rend[i].SetPropertyBlock(mp); continue;
                    }
                    if (state[i] == 1) { state[i] = 2; stones[i].localPosition = b; stones[i].localRotation = Quaternion.identity; var w = transform.TransformPoint(b); if (hits % 3 == 0) Sfx.Play("stone_set", w, .42f); if (hits % 7 == 0) Fx.Dust(w, .45f); hits++; }
                    var c = (u - 1) * each / Cool; if (c >= 1) { state[i] = 3; left--; rend[i].SetPropertyBlock(null); } else { mp.SetFloat(Glow, .9f * (1 - c) * (1 - c)); rend[i].SetPropertyBlock(mp); }
                }
                yield return null;
            }
            Whole(); Sfx.Play("stone_fall", target.Point, .5f, .6f);
        }
    }
}
