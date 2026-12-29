using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    /// <summary>Fresh footprints of something heavy, laid on the stones it walked over.</summary>
    public static class Prints
    {
        static readonly int[] Box = { 0, 1, 3, 0, 3, 2, 4, 6, 7, 4, 7, 5, 0, 4, 5, 0, 5, 1, 2, 3, 7, 2, 7, 6, 0, 2, 6, 0, 6, 4, 1, 5, 7, 1, 7, 3 };      // all sides, seen from outside
        /// <summary>Follows a way and leaves the marks of four paws, the hind ones almost in those of the front ones.</summary>
        public static GameObject Put(string name, Transform parent, Vector3[] way, float size = .52f, float stride = 1.55f, float width = .29f, int seed = 4)
        {
            // ---- a smooth line through the points, measured along its length
            var line = new List<Vector3>(); Vector3 At(int i) => way[Mathf.Clamp(i, 0, way.Length - 1)]; for (var i = 0; i < way.Length - 1; i++) for (var k = 0; k < 24; k++) { var t = k / 24f; Vector3 a = At(i - 1), b = At(i), c = At(i + 1), d = At(i + 2); line.Add(.5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * (t * t) + (3 * b - a - 3 * c + d) * (t * t * t))); }
            line.Add(way[^1]); var len = new float[line.Count]; for (var i = 1; i < line.Count; i++) len[i] = len[i - 1] + Vector3.Distance(line[i], line[i - 1]); var total = len[^1];
            Vector3 On(float s, out Vector3 dir) { s = Mathf.Clamp(s, 0, total - .001f); var i = 1; while (len[i] < s) i++; dir = (line[i] - line[i - 1]).normalized; return Vector3.Lerp(line[i - 1], line[i], (s - len[i - 1]) / Mathf.Max(len[i] - len[i - 1], .0001f)); }
            var v = new List<Vector3>(); var nn = new List<Vector3>(); var uv = new List<Vector4>(); var col = new List<Color>(); var tri = new List<int>(); var r = new System.Random(seed); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); var made = 0;
            void Mark(float s, int side, float k, float strong)
            {
                var p = On(s, out var f); f.y = 0; f.Normalize(); var x = Vector3.Cross(Vector3.up, f); p += x * (side * width + R(-.02f, .02f)); f = Quaternion.Euler(0, side * 5 + R(-7, 7), 0) * f; x = Vector3.Cross(Vector3.up, f); if (!Physics.Raycast(p + Vector3.up * 1.6f, Vector3.down, out var mid, 4, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) || mid.normal.y < .85f) return;
                var c = mid.point; var half = size * k * .625f; foreach (var (cx, cz) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) }) { var q = c + (x * cx + f * cz) * half; if (!Physics.Raycast(new Vector3(q.x, c.y + .5f, q.z), Vector3.down, out var h, 1.2f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) || Mathf.Abs(h.point.y - c.y) > .07f) return; }      // not over an edge
                var b = v.Count; for (var i = 0; i < 8; i++) { v.Add(c + x * ((i & 1) * 2 - 1) * half + f * ((i >> 1 & 1) * 2 - 1) * half + Vector3.up * ((i >> 2) * .24f - .12f)); nn.Add(Vector3.up); uv.Add(new Vector4(c.x, c.z, f.x, f.z)); col.Add(new Color(side, size * k * 1.25f, c.y, strong)); }
                foreach (var i in Box) tri.Add(b + i); made++;
            }
            var n = 0; for (var s = .3f; s < total - .2f; s += stride / 2) { var side = n++ % 2 == 0 ? -1 : 1; var fade = Mathf.Clamp01(s / 1.5f + .25f) * Mathf.Clamp01((total - s) / 3.5f + .15f); Mark(s + R(-.03f, .03f), side, 1, fade * R(.8f, 1)); Mark(s - size * R(.62f, .82f), side, .88f, fade * R(.55f, .85f)); }
            var m = new Mesh { name = name, indexFormat = IndexFormat.UInt32 }; m.SetVertices(v); m.SetNormals(nn); m.SetUVs(0, uv); m.SetColors(col); m.SetTriangles(tri, 0); m.RecalculateBounds(); var g = new GameObject(name); g.transform.SetParent(parent, false); g.AddComponent<MeshFilter>().sharedMesh = m; var rr = g.AddComponent<MeshRenderer>(); rr.sharedMaterial = Setup.Mat("Print", "Academy/Print", "_BaseMap", Setup.Tex("Assets/Academy/Art/Fx/print_data.png"), "_Strength", 1f); rr.shadowCastingMode = ShadowCastingMode.Off; rr.receiveShadows = false; rr.lightProbeUsage = LightProbeUsage.Off; rr.reflectionProbeUsage = ReflectionProbeUsage.Off; Debug.Log($"footprints {name}: {made} over {total:F1} m"); return g;
        }
    }
}
