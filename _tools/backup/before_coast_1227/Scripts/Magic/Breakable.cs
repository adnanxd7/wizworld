using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Academy
{
    /// <summary>A loose stone that a spell can break: Impulsa takes everything around with it, other spells only the stone they hit.</summary>
    public class Breakable : MonoBehaviour
    {
        static readonly List<Breakable> all = new List<Breakable>(); public float size = .5f; public Mesh mesh; bool broken; public bool Whole => !broken; Renderer r;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { all.Clear(); }
        void OnEnable() { all.Add(this); if (!r) r = GetComponentInChildren<Renderer>(); } void OnDisable() { all.Remove(this); }
        public static bool At(Vector3 p, Vector3 from, Spell s)
        {
            var near = .35f; Breakable one = null; var hit = false;
            for (var i = all.Count - 1; i >= 0; i--)
            {
                var b = all[i]; if (!b || b.broken || !b.r) continue; var d = Vector3.Distance(b.r.bounds.ClosestPoint(p), p); if (d == 0) d = -1 / (1 + Vector3.Distance(b.r.bounds.center, p));
                if (s == Spell.Impulsa) { if (d < 2.6f) { hit = true; b.StartCoroutine(b.Break(from, 1.5f)); } } else if (d < near) { near = d; one = b; }
            }
            if (one) { hit = true; one.StartCoroutine(one.Break(from, 1)); }
            return hit;
        }
        IEnumerator Break(Vector3 from, float force)
        {
            broken = true; var c = r.bounds.center; foreach (var k in GetComponentsInChildren<Collider>()) k.enabled = false; r.enabled = false; Fx.Debris(c, size * 1.2f); Fx.Dust(c, size * 1.4f); Sfx.Play("stone_fall", c, .8f, 1.15f);
            const int n = 7; var part = new Transform[n]; var v = new Vector3[n]; var spin = new Vector3[n]; var low = new float[n]; var away = U.Flat(c - from).normalized; var off = mesh.bounds.center;
            for (var i = 0; i < n; i++)
            {
                var g = new GameObject("Piece"); g.AddComponent<MeshFilter>().sharedMesh = mesh; g.AddComponent<MeshRenderer>().sharedMaterials = r.sharedMaterials; part[i] = g.transform; var a = i * 2.399f; var side = new Vector3(Mathf.Cos(a), .25f * (i % 3), Mathf.Sin(a)); var s = .22f + .06f * (i % 4);
                g.transform.localScale = r.transform.lossyScale * s; g.transform.rotation = Random.rotation; g.transform.position = c + side * (size * .32f); v[i] = side * (1.2f + .5f * (i % 3)) * force + away * (1.8f * force) + Vector3.up * (1.6f + .7f * (i % 4)); spin[i] = Random.insideUnitSphere * 500;
                low[i] = Physics.Raycast(g.transform.position + Vector3.up * .5f + v[i] * .3f, Vector3.down, out var h, 6, ~(1 << 2 | 1 << 9), QueryTriggerInteraction.Ignore) ? h.point.y + size * s * .4f : c.y - size * .4f; g.transform.position -= g.transform.rotation * Vector3.Scale(off, g.transform.localScale);
            }
            for (var t = 0f; t < 5; t += Time.deltaTime)
            {
                var dt = Time.deltaTime; for (var i = 0; i < n; i++) { if (t > 3.6f) { part[i].position += Vector3.down * (.25f * dt); continue; } v[i] += Vector3.down * (9.8f * dt); part[i].position += v[i] * dt; if (part[i].position.y < low[i]) { var q = part[i].position; q.y = low[i]; part[i].position = q; v[i] = new Vector3(v[i].x * .5f, Mathf.Abs(v[i].y) * .28f, v[i].z * .5f); spin[i] *= .45f; if (v[i].sqrMagnitude < .1f) { v[i] = Vector3.zero; spin[i] = Vector3.zero; } } part[i].Rotate(spin[i] * dt, Space.World); }
                yield return null;
            }
            foreach (var q in part) Destroy(q.gameObject); gameObject.SetActive(false);
        }
    }
}
