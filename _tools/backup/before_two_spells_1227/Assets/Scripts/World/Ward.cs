using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>The old ward in the floor: two rings and a hub of carved stones. Once it is whole, the signs light up one after another, the rings lift out of the floor and turn round each other.</summary>
    public class Ward : MonoBehaviour
    {
        public Transform outer, inner, hub, gem; public Transform[] outerStones = new Transform[0], innerStones = new Transform[0], hubStones = new Transform[0]; public Light glow; [Tooltip("Keeps people out of the turning stones")] public Collider guard; public float height = 1.95f, power = 26; [ColorUsage(false, true)] public Color signs = new Color(.9f, 3.1f, 4.2f);
        [NonSerialized] public float lit, up, flare; float a, b, c, spin, upWant, litWant; Renderer[] rs; Renderer gr; MaterialPropertyBlock mp; bool whole; Vector3 gem0; static readonly int Sign = Shader.PropertyToID("_CarveGlow"), Power = Shader.PropertyToID("_Power");
        void Awake() { mp = new MaterialPropertyBlock(); if (gem) { gr = gem.GetComponentInChildren<Renderer>(); gem0 = gem.localPosition; } var l = new System.Collections.Generic.List<Renderer>(); foreach (var t in hubStones) l.Add(t.GetComponent<Renderer>()); foreach (var t in innerStones) l.Add(t.GetComponent<Renderer>()); foreach (var t in outerStones) l.Add(t.GetComponent<Renderer>()); rs = l.ToArray(); if (glow) glow.intensity = 0; }
        void Join() { if (whole) return; whole = true; foreach (var t in outerStones) t.SetParent(outer, true); foreach (var t in innerStones) t.SetParent(inner, true); foreach (var t in hubStones) t.SetParent(hub, true); foreach (var r in rs) { var k = r.GetComponent<Collider>(); if (k) k.enabled = false; } if (guard) guard.enabled = true; }
        public void Wake() { Join(); litWant = 1; StartCoroutine(Rise()); }
        IEnumerator Rise() { Sfx.Play("ward_turn", transform.position + Vector3.up, 1); for (var t = 0f; t < 1.1f; t += Time.deltaTime) yield return null; upWant = 1; }
        /// <summary>The rings go back into the floor; the signs keep a little of their light.</summary>
        public void Rest() { upWant = 0; litWant = .35f; }
        void Update()
        {
            var dt = Time.deltaTime; lit = Mathf.MoveTowards(lit, litWant, dt / 1.5f); up = Mathf.MoveTowards(up, upWant, dt / 2.4f); flare = Mathf.MoveTowards(flare, 0, dt * .8f); if (!whole) return; var e = U.Ease(up); spin = Mathf.MoveTowards(spin, upWant > 0 ? 1 : 0, dt * .6f);
            if (upWant > 0) { a += dt * 34 * spin; b -= dt * 47 * spin; c += dt * 66 * spin; } else { a = Home(a, dt); b = Home(b, dt); c = Home(c, dt); }
            var at = Vector3.up * (height * e + .05f * Mathf.Sin(Time.time * 1.1f) * e); outer.localPosition = Vector3.Lerp(Vector3.zero, at, e); inner.localPosition = outer.localPosition; hub.localPosition = Vector3.Lerp(Vector3.zero, at, U.Ease(Mathf.Clamp01(up * 1.15f)));
            outer.localRotation = Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(0, a * .55f, 0) * Quaternion.Euler(76, 0, 0), e) * Quaternion.Euler(0, a, 0); inner.localRotation = Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(0, b * .6f + 70, 0) * Quaternion.Euler(0, 0, 64), e) * Quaternion.Euler(0, b, 0); hub.localRotation = Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(c * .5f, 0, 24), e) * Quaternion.Euler(0, c, 0);
            for (var i = 0; i < rs.Length; i++) { var k = Mathf.Clamp01(lit * (rs.Length + 5) - i) * (.82f + .18f * Mathf.Sin(Time.time * 2.3f + i)); mp.Clear(); mp.SetColor(Sign, new Color(signs.r * k * (1 + flare), signs.g * k * (1 + flare), signs.b * k * (1 + flare), 1)); rs[i].SetPropertyBlock(mp); }
            if (gem) { gem.localPosition = gem0 + hub.localPosition * 1.0f; gem.localRotation = Quaternion.Euler(0, c * .4f, 0); if (gr) { mp.Clear(); mp.SetFloat(Power, .15f + lit * (1.0f + flare * 1.5f)); gr.SetPropertyBlock(mp); } } if (glow) { glow.transform.position = transform.TransformPoint(at + Vector3.up * .2f); glow.intensity = power * lit * (.8f + .2f * Mathf.Sin(Time.time * 1.9f)) * (1 + 2.5f * flare); }
        }
        static float Home(float x, float dt) { x = Mathf.Repeat(x + 180, 360) - 180; return Mathf.MoveTowards(x, 0, dt * (30 + Mathf.Abs(x) * .9f)); }
    }
}
