using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>The flooded stairs under the old hall: light that breathes below the water, and, once, something very large that passes in front of it.</summary>
    public class Beneath : MonoBehaviour
    {
        public Light deep, near; public Transform shape; public Renderer water; public Vector3 from = new Vector3(-5.6f, -2.6f, 20.7f), to = new Vector3(6.4f, -2.3f, 20.2f); public float time = 5.4f; public Vector3[] dust = new Vector3[0];
        [NonSerialized] public bool stirring; [Tooltip("0 bright, 1 as low as before a storm")] [NonSerialized] public float hush; float a, b, dark, rough; MaterialPropertyBlock mp; static readonly int Bump = Shader.PropertyToID("_Bump"), GlowIn = Shader.PropertyToID("_GlowIn"), Mirror = Shader.PropertyToID("_Mirror"); float bump, mirror; Color glow;
        void Awake() { a = deep ? deep.intensity : 0; b = near ? near.intensity : 0; mp = new MaterialPropertyBlock(); if (water) { bump = water.sharedMaterial.GetFloat(Bump); glow = water.sharedMaterial.GetColor(GlowIn); mirror = water.sharedMaterial.GetFloat(Mirror); } if (shape) shape.gameObject.SetActive(false); }
        void Update()
        {
            var t = Time.time; var k = (.90f + .10f * U.Noise(t * .7f, 3)) * (1 - dark) * (1 - .55f * hush); if (deep) deep.intensity = a * k; if (near) near.intensity = b * k; if (!water) return; mp.Clear(); mp.SetFloat(Bump, bump * (1 + 3.2f * rough)); mp.SetColor(GlowIn, glow * k); mp.SetFloat(Mirror, mirror * k * k); water.SetPropertyBlock(mp);
        }
        /// <summary>It passes below; afterwards the light stays low.</summary>
        public void Stir() { if (!stirring) StartCoroutine(Pass()); }
        /// <summary>Quiet water again.</summary>
        public void Calm() { StopAllCoroutines(); stirring = false; dark = rough = 0; if (shape) shape.gameObject.SetActive(false); }
        IEnumerator Pass()
        {
            stirring = true; var w = transform.TransformPoint(new Vector3(0, -2, 20)); Sfx.Play("deep_move", w, 1); if (shape) shape.gameObject.SetActive(true); var n = 0;
            for (var t = 0f; t < time + 1.6f; t += Time.deltaTime)
            {
                var u = Mathf.Clamp01(t / time); var e = u * u * (3 - 2 * u) * .4f + u * .6f; if (shape) { shape.localPosition = Vector3.Lerp(from, to, e) + Vector3.up * (.25f * Mathf.Sin(t * 1.7f)); shape.localRotation = Quaternion.Euler(6 * Mathf.Sin(t * 1.3f), 4 * Mathf.Sin(t * .8f), 7 * Mathf.Sin(t * 1.1f + 1)); }
                rough = Mathf.MoveTowards(rough, u < .9f ? 1 : .3f, Time.deltaTime * .8f); dark = .25f * U.Smooth(.1f, .5f, u) + .60f * U.Smooth(.74f, 1, u); while (n < dust.Length && t > time * (.28f + .11f * n)) { var q = transform.TransformPoint(dust[n]); Fx.Dust(q, .9f); if (n % 2 == 0) Sfx.Play("stone_fall", q, .7f, .9f); n++; } yield return null;
            }
            if (shape) shape.gameObject.SetActive(false); stirring = false;
        }
    }
}
