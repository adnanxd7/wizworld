using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Grows trees by the fractal rule: every branch splits into smaller copies of itself, down to twigs that carry leaf cards.</summary>
    public static class TreeMaker
    {
        public const string OUT = "Assets/Academy/Art/Models/Grown/";
        class B { public List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); public List<Vector4> t = new List<Vector4>(), rest = new List<Vector4>(); public List<Color> c = new List<Color>(); public List<Vector2> uv = new List<Vector2>(); public List<int> bark = new List<int>(), leaf = new List<int>(); }
        public static Mesh Grow(string name, int seed, float height, int depth = 7, float spread = 34, float leafSize = 1.0f)
        {
            var r = new System.Random(seed); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); var b = new B(); var crown = new Vector3(0, height * .72f, 0);
            void Ring(Vector3 p, Vector3 dir, ref Vector3 side, float rad, int sides, float ao, float id) { side = Vector3.ProjectOnPlane(side, dir).normalized; var up = Vector3.Cross(dir, side); for (var i = 0; i <= sides; i++) { var a = i * Mathf.PI * 2 / sides; var o = side * Mathf.Cos(a) + up * Mathf.Sin(a); var bump = 1 + .10f * Mathf.Sin(a * 3 + id * 9) * Mathf.Clamp01(rad * 6); b.v.Add(p + o * rad * bump); b.n.Add(o); b.t.Add(new Vector4(dir.x, dir.y, dir.z, 1)); b.c.Add(new Color(ao, .25f, .5f, id)); b.uv.Add(new Vector2(i / (float)sides, 0)); b.rest.Add(p + o * rad); } }
            void Leaf(Vector3 p, Vector3 dir, float s)
            {
                for (var q = 0; q < 2; q++)
                {
                    var side = Vector3.Cross(dir, Quaternion.Euler(R(0, 360), R(0, 360), 0) * Vector3.up).normalized; if (side.sqrMagnitude < .5f) side = Vector3.right; var up = (dir + Vector3.up * .25f).normalized; side = Vector3.ProjectOnPlane(side, up).normalized; var k = b.v.Count; var id = R(0, 1);
                    for (var i = 0; i < 4; i++) { var u = i == 1 || i == 2 ? 1 : 0; var w = i >= 2 ? 1 : 0; var pos = p + side * (u - .5f) * s + up * (w - .06f) * s; b.v.Add(pos); b.n.Add(((pos - crown).normalized + Vector3.up * .35f).normalized); b.t.Add(new Vector4(side.x, side.y, side.z, 1)); b.c.Add(new Color(1, 0, .5f, id)); b.uv.Add(new Vector2(u, w)); b.rest.Add(pos); }
                    b.leaf.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
                }
            }
            void Branch(Vector3 p, Vector3 dir, float len, float rad, int d)
            {
                var sides = d == 0 ? 14 : d == 1 ? 10 : d == 2 ? 7 : d < 5 ? 5 : 3; var segs = d == 0 ? 7 : d < 3 ? 4 : 2; var side = Vector3.Cross(dir, Mathf.Abs(dir.y) > .9f ? Vector3.right : Vector3.up).normalized; var bend = new Vector3(R(-1, 1), R(-.2f, .5f), R(-1, 1)) * (d == 0 ? .10f : .22f); var end = rad * (d == 0 ? .62f : .66f); var id = R(0, 1); var first = b.v.Count; var q = p; var dd = dir;
                for (var i = 0; i <= segs; i++) { var u = i / (float)segs; var w = Mathf.Lerp(rad, end, u); if (d == 0) w *= 1 + 1.1f * Mathf.Pow(1 - u, 7); Ring(q, dd, ref side, w, sides, d == 0 ? Mathf.Lerp(.55f, 1, Mathf.Clamp01(u * 4)) : 1, id); if (i < segs) { q += dd * len / segs; dd = (dd + bend / segs + Vector3.up * (d > 1 ? .05f : 0)).normalized; } }
                for (var i = 0; i < segs; i++) for (var k = 0; k < sides; k++) { var a = first + i * (sides + 1) + k; var c = a + sides + 1; b.bark.AddRange(new[] { a, a + 1, c, a + 1, c + 1, c }); }
                if (d >= depth - 2) Leaf(q, dd, leafSize * R(.75f, 1.15f)); if (d >= depth - 1) return;
                var kids = d == 0 ? 4 : R(0, 1) < .45f ? 3 : 2; var turn = R(0, 360); for (var i = 0; i < kids; i++) { var ax = Quaternion.AngleAxis(turn + i * 360f / kids + R(-18, 18), dd) * Vector3.ProjectOnPlane(Vector3.right + Vector3.forward * .3f, dd).normalized; var nd = Quaternion.AngleAxis(spread * R(.7f, 1.25f) * (d == 0 ? 1.15f : 1), ax) * dd; Branch(q - dd * end * .4f, nd, len * R(.68f, .84f) * (d == 0 ? .82f : 1), end * R(.70f, .86f), d + 1); }
                if (d > 0 && d < 4 && R(0, 1) < .5f) { var ax = Quaternion.AngleAxis(R(0, 360), dir) * Vector3.Cross(dir, Vector3.right + Vector3.forward * .2f).normalized; Branch(Vector3.Lerp(p, q, .55f), Quaternion.AngleAxis(spread * 1.4f, ax) * dir, len * .55f, end * .5f, d + 2); }
            }
            Branch(new Vector3(0, -.15f, 0), Vector3.up, height * .34f, height * .034f, 0);
            var m = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(b.v); m.SetNormals(b.n); m.SetTangents(b.t); m.SetColors(b.c); m.SetUVs(0, b.uv); m.SetUVs(1, b.rest); m.subMeshCount = 2; m.SetTriangles(b.bark, 0); m.SetTriangles(b.leaf, 1); m.RecalculateBounds(); return Save(m, name);
        }
        public static Mesh Save(Mesh m, string name) { Directory.CreateDirectory(OUT); var p = OUT + name + ".asset"; var old = AssetDatabase.LoadAssetAtPath<Mesh>(p); if (old) { old.Clear(); EditorUtility.CopySerialized(m, old); old.name = name; EditorUtility.SetDirty(old); Object.DestroyImmediate(m); return old; } AssetDatabase.CreateAsset(m, p); return m; }
    }
}
