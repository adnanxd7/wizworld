using System.Collections.Generic;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Feeds the film's fire: the burning breath as a row of places that fly on after they have left the mouth.</summary>
    public static class FilmFire
    {
        class Node { public Vector3 p, v; public float age, along; public bool gap; }
        static readonly List<Node> all = new(); static readonly Vector4[] a = new Vector4[56], b = new Vector4[56]; static GameObject box; static float along, owed, hit, clock; static bool was; static int turn; const float Life = 1.35f, Step = 1 / 32f;
        public static void On()
        {
            Off(); box = GameObject.CreatePrimitive(PrimitiveType.Cube); box.name = "Film fire"; Object.DestroyImmediate(box.GetComponent<Collider>()); var r = box.GetComponent<MeshRenderer>(); r.sharedMaterial = new Material(Shader.Find("Hidden/Academy/FilmFire")); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; box.SetActive(false); DragonFire.Film = Tick;
        }
        public static void Off() { DragonFire.Film = null; all.Clear(); was = false; hit = 0; if (box) Object.DestroyImmediate(box); }
        public static Material Mat => box ? box.GetComponent<MeshRenderer>().sharedMaterial : null;
        static float Wide(float age) => .20f + 5.4f * Mathf.Pow(age, .92f);
        static void Tick(bool on, Vector3 mouth, Vector3 dir, Vector3 carry, float speed, float dt, Transform ball, float up)
        {
            if (!box) return; if (dt < 0) { all.Clear(); was = false; hit = 0; box.SetActive(false); return; } clock += dt; var slow = Mathf.Exp(-.45f * dt); var struck = false; var sh = ball && up > .5f;
            foreach (var n in all) { n.age += dt; n.v = n.v * slow + Vector3.up * (3.2f * dt); n.p += n.v * dt; }
            all.RemoveAll(n => n.age > Life);
            if (sh) for (var i = all.Count - 1; i >= 0; i--) { if (ball.InverseTransformPoint(all[i].p).magnitude > .53f) continue; struck = true; if (i + 1 < all.Count) all[i + 1].gap = true; all.RemoveAt(i); }      // the shield stops it
            hit = Mathf.MoveTowards(hit, struck ? 1 : 0, dt * (struck ? 9 : 3.2f));
            if (on)
            {
                var t = clock * 5; var side = Vector3.Cross(dir, Vector3.up).normalized; var d = (dir + (side * (Mathf.PerlinNoise(t, 1) - .5f) + Vector3.up * (Mathf.PerlinNoise(t, 7) - .5f)) * .11f).normalized; if (!was) { owed = 0; all.Add(new Node { gap = true }); } along += speed * dt; owed += dt; var last = all[^1]; last.p = mouth; last.v = carry + d * speed; last.age = 0; last.along = along; if (owed >= Step) { owed -= Step; all.Add(new Node { p = mouth, v = last.v, along = along }); }
                Shader.SetGlobalVector("_FWay", dir);
            }
            was = on; while (all.Count > 55) all.RemoveAt(0); box.SetActive(all.Count > 1 || hit > .01f); if (!box.activeSelf) return;
            var lo = Vector3.one * 1e6f; var hi = -lo; for (var i = 0; i < all.Count; i++) { var n = all[i]; var r = Wide(n.age); a[i] = new Vector4(n.p.x, n.p.y, n.p.z, n.gap || i == 0 ? -r : r); b[i] = new Vector4(n.age / Life, n.along, 0, 0); lo = Vector3.Min(lo, n.p - Vector3.one * r * 1.4f); hi = Vector3.Max(hi, n.p + Vector3.one * r * 1.4f); }
            if (hit > .01f && ball) { var e = ball.lossyScale * .5f + Vector3.one * 2.4f; var m = Mathf.Max(e.x, e.z); lo = Vector3.Min(lo, ball.position - new Vector3(m, e.y, m)); hi = Vector3.Max(hi, ball.position + new Vector3(m, e.y, m)); Shader.SetGlobalMatrix("_FBall", ball.worldToLocalMatrix); Shader.SetGlobalVector("_FPole", ball.InverseTransformPoint(mouth).normalized); }
            box.transform.position = (lo + hi) / 2; box.transform.localScale = hi - lo; Shader.SetGlobalVectorArray("_FNode", a); Shader.SetGlobalVectorArray("_FMore", b); Shader.SetGlobalInteger("_FCount", all.Count); Shader.SetGlobalVector("_FLow", lo); Shader.SetGlobalVector("_FHigh", hi); Shader.SetGlobalFloat("_FTurn", ++turn % 64); Shader.SetGlobalFloat("_FHit", hit); Shader.SetGlobalFloat("_FClock", clock);
        }
        public static string State() => all.Count + " places, hit " + hit.ToString("F2") + ", box " + (box && box.activeSelf);
    }
}
