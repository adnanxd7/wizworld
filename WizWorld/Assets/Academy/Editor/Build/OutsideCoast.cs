using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    /// <summary>The coast: a line where the land ends, cliffs hung from it down into the sea, rocks standing in the water, and the hills behind.</summary>
    public static partial class OutsideBuild
    {
        public const float Sea = -24;
        // ---- where the land ends, walked with the sea on the right
        static readonly Vector2[] Line =
        {
            new(230,-560), new(150,-430), new(84,-330), new(66,-250), new(40,-190), new(42,-140), new(20,-92), new(17,-60), new(10.5f,-34), new(9,-18), new(7.4f,-5), new(6.6f,6), new(5.9f,14), new(5.6f,17.6f), new(4.9f,19.6f), new(2.4f,20.3f), new(.2f,20.55f), new(-2.4f,20.4f), new(-4.8f,20.7f), new(-6.4f,21.5f), new(-4.9f,22.35f), new(-2.2f,22.55f), new(.3f,22.45f), new(2.6f,22.75f), new(4.9f,23.6f), new(5.8f,25.8f), new(6.3f,31), new(6.6f,38), new(5.6f,44), new(4.1f,48.2f), new(2.6f,50.2f), new(-2.6f,50.3f), new(-7.5f,51.6f), new(-14,55), new(-19.5f,59.5f), new(-21,63.4f), new(-19,67.6f), new(-13,71.4f), new(-6.6f,74.6f), new(-2.6f,75.4f), new(2.8f,75.5f), new(6.5f,77.6f), new(11.5f,82.4f), new(17.5f,88), new(24.5f,93.5f), new(30.5f,101), new(33,111), new(31.5f,123), new(26.5f,134), new(25,147), new(32,163), new(46,180), new(53,204), new(47,232), new(60,262), new(92,300), new(100,350), new(150,405), new(240,470), new(330,600)
        };
        static List<Vector2> edge; static float[] eds; const float EX = -64, EZ = -74, ES = .5f; const int EW = 232, EH = 500;
        static Vector2 Curve(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t) => .5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t);
        static List<Vector2> Edge()
        {
            if (edge != null) return edge; edge = new List<Vector2>(); var n = Line.Length; for (var i = 0; i + 1 < n; i++) { Vector2 a = Line[Mathf.Max(i - 1, 0)], b = Line[i], c = Line[i + 1], d = Line[Mathf.Min(i + 2, n - 1)]; var near = b.y > -75 && b.y < 165; var k = Mathf.Max(2, Mathf.RoundToInt((c - b).magnitude / (near ? .45f : 3))); for (var j = 0; j < k; j++) edge.Add(Curve(a, b, c, d, j / (float)k)); }
            edge.Add(Line[n - 1]); return edge;
        }
        /// <summary>How far inland a point is; below zero it is out over the sea.</summary>
        static float Slow(float x, float z)
        {
            var l = Edge(); var best = 1e9f; var side = 1f; var p = new Vector2(x, z); for (var i = 0; i + 1 < l.Count; i++) { var a = l[i]; var e = l[i + 1] - a; var q = p - a; var t = Mathf.Clamp01(Vector2.Dot(q, e) / e.sqrMagnitude); var d = q - e * t; var m = d.sqrMagnitude; if (m < best - 1e-6f) { best = m; side = e.x * q.y - e.y * q.x; } } return Mathf.Sqrt(best) * (side >= 0 ? 1 : -1);
        }
        static float Inland(float x, float z)
        {
            if (eds == null) { Edge(); var a = new float[EW * EH]; Parallel.For(0, EH, j => { for (var i = 0; i < EW; i++) a[j * EW + i] = Slow(EX + i * ES, EZ + j * ES); }); eds = a; }
            float u = (x - EX) / ES, v = (z - EZ) / ES; if (u < 0 || v < 0 || u >= EW - 1 || v >= EH - 1) return Slow(x, z); int k = (int)u, m = (int)v; u -= k; v -= m; k += m * EW; return Mathf.Lerp(Mathf.Lerp(eds[k], eds[k + 1], u), Mathf.Lerp(eds[k + EW], eds[k + EW + 1], u), v);
        }
        // ---- the shape of the rock face: broken shelves, upright cracks, buttresses
        static float Rnd(int a, int b) { unchecked { var h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffff) / 65535f; } }
        static float Pn(float x, float y) => Mathf.PerlinNoise(x + 517.3f, y + 293.7f);
        /// <summary>How far the rock stands out from the line, s metres along and y up; how deep the place lies in a crack; which bed of stone it is.</summary>
        static float Rock(float s, float y, out float crack, out float bed)
        {
            var big = 1 - Mathf.Abs(2 * Pn(s * .043f, y * .011f) - 1); var o = (big - .55f) * 5.2f; var gully = Mathf.Pow(1 - Mathf.Abs(2 * Pn(s * .088f + 40, y * .016f) - 1), 9); o -= gully * 3.4f; o += (Pn(s * .19f, y * .13f + 9) - .5f) * 1.7f;
            // beds of stone, each cut into blocks that stand out differently
            float Blocks(float hgt, float wide, float amount, int seed, out float joint, out float id)
            {
                var yy = y + (Pn(s * .05f + seed, 3) - .5f) * 3.2f + s * .045f; var r = yy / hgt; var k = Mathf.FloorToInt(r); r -= k; var w = wide * (.65f + .8f * Rnd(k, seed)); var q = s / w + Rnd(k, seed + 1) * 7 + (Pn(s * .3f, y * .4f + seed) - .5f) * .35f; var i = Mathf.FloorToInt(q); q -= i;
                var here = Rnd(i, k * 31 + seed); id = Rnd(k, seed + 5); var next = q < .5f ? Rnd(i - 1, k * 31 + seed) : Rnd(i + 1, k * 31 + seed); var eq = Mathf.Min(q, 1 - q) * w; var er = Mathf.Min(r, 1 - r) * hgt; joint = 1 - S(0, .30f, Mathf.Min(eq, er)); return Mathf.Lerp((here + next) * .5f, here, S(0, .28f, eq)) * amount - joint * .16f * amount;
            }
            o += Blocks(3.3f, 4.6f, 1.5f, 11, out var j1, out var b1); o += Blocks(1.15f, 1.9f, .5f, 57, out var j2, out var b2);
            // broken off in planes: every patch is a tilted facet with a sharp edge to the next
            float Facets(float size, float amp, float tilt, int seed, out float edge) { float a = s / size, b = y / size * 1.25f + (Pn(s * .11f + seed, 5) - .5f) * 1.5f; int i0 = Mathf.FloorToInt(a), k0 = Mathf.FloorToInt(b); float d1 = 9, d2 = 9, v0 = 0; for (var i = i0 - 1; i <= i0 + 1; i++) for (var k = k0 - 1; k <= k0 + 1; k++) { var dx = a - i - .15f - .7f * Rnd(i, k * 17 + seed); var dy = b - k - .15f - .7f * Rnd(i, k * 17 + seed + 1); var q = Mathf.Sqrt(dx * dx + dy * dy); if (q < d1) { d2 = d1; d1 = q; v0 = (Rnd(i, k * 17 + seed + 2) - .5f) * amp + (dx * (Rnd(i, k * 17 + seed + 3) - .5f) + dy * (Rnd(i, k * 17 + seed + 4) - .75f)) * tilt * size; } else if (q < d2) d2 = q; } edge = 1 - S(0, .16f, d2 - d1); return v0; }
            o += Facets(4.2f, 1.9f, .75f, 301, out var f1) + Facets(1.5f, .55f, .7f, 777, out var f2); j1 = Mathf.Max(j1 * .8f, f1); j2 = Mathf.Max(j2 * .8f, f2); o += (Pn(s * .9f, y * 1.1f) - .5f) * .30f; crack = Mathf.Clamp01(Mathf.Max(j1 * .85f, j2 * .55f) + gully * .8f); bed = Mathf.Clamp01(b1 * .65f + b2 * .35f); return o;
        }
        static readonly (float off, float drop)[] Lip = { (-1.7f, .10f), (-1.1f, -.035f), (-.5f, -.03f), (-.08f, .05f), (.16f, .30f), (.26f, .72f) };
        /// <summary>A face of rock hung from a line of points: top edge, outward side, height of the ground there.</summary>
        static void Face(Transform g, string name, IList<Vector2> l, System.Func<float, float, float> top, float step, float lean, System.Func<int, float> wild, bool ring, int part, System.Func<Vector2, bool> solid, float s0 = 0)
        {
            int n = l.Count, rows = Mathf.CeilToInt((l.Max(q => top(q.x, q.y)) - Sea + 3) / step) + Lip.Length; var v = new Vector3[n * rows]; var c = new Color[n * rows]; var rest = new Vector4[n * rows]; var nx = new Vector2[n]; var ss = new float[n];
            for (var i = 0; i < n; i++) { var a = l[ring ? (i + n - 2) % n : Mathf.Max(i - 1, 0)]; var b = l[ring ? (i + 1) % n : Mathf.Min(i + 1, n - 1)]; var e = (b - a).normalized; nx[i] = new Vector2(e.y, -e.x); if (i > 0) ss[i] = ss[i - 1] + (l[i] - l[i - 1]).magnitude; }
            { var sm = new Vector2[n]; const int w = 6; for (var i = 0; i < n; i++) { var q = Vector2.zero; for (var j = -w; j <= w; j++) q += nx[ring ? (i + j + 2 * n) % n : Mathf.Clamp(i + j, 0, n - 1)] * (w + 1 - Mathf.Abs(j)); sm[i] = q.normalized; } nx = sm; }
            var len = ss[n - 1];
            var ys = l.Select(q => top(q.x, q.y)).ToArray(); var tops = new float[Lip.Length, n]; for (var k = 0; k < Lip.Length; k++) for (var i = 0; i < n; i++) { var q = l[i] + nx[i] * Lip[k].off; tops[k, i] = Mathf.Min(top(q.x, q.y), ys[i] + 1.5f); }
            Parallel.For(0, n, i =>
            {
                var y0 = ys[i]; var s = s0 + ss[i]; for (var k = 0; k < rows; k++)
                {
                    float y, o, cr = 0, bd = .5f; if (k < Lip.Length) { o = Lip[k].off; y = tops[k, i] - Lip[k].drop; }
                    else
                    {
                        var u = (k - Lip.Length + 1) / (float)(rows - Lip.Length); y = Mathf.Lerp(y0 - Lip[Lip.Length - 1].drop, Sea - 3, u); var drop = y0 - y; var r = Rock(s, y, out cr, out bd); if (ring) { var back = Rock(s - len - .001f, y, out var c2, out var b2); var m = S(len * .72f, len, ss[i]); r = Mathf.Lerp(r, back, m); cr = Mathf.Lerp(cr, c2, m); } var foot = S(9, 0, y - Sea) * 1.6f * wild(i); o = Lip[Lip.Length - 1].off + drop * lean * Mathf.Min(1, wild(i) * 1.6f) + r * wild(i) * S(.3f, 6, drop) + foot; if (drop < 6) o = Mathf.Max(o, .2f - drop * .10f);
                    }
                    var p = l[i] + nx[i] * o; var id = k * n + i; v[id] = new Vector3(p.x, y, p.y); rest[id] = v[id]; var moss = k < Lip.Length ? .62f : Mathf.Lerp(.44f, .12f, S(0, 12, y0 - y)); c[id] = new Color(k < Lip.Length ? 1 : Mathf.Lerp(1, .40f, cr), k < Lip.Length ? 0 : (1 - cr) * .35f, moss, bd);
                }
            });
            // smooth normals over the whole face before it is cut into parts
            var nor = new Vector3[n * rows]; for (var k = 0; k < rows; k++) for (var i = 0; i < n; i++) { Vector3 At(int a, int b) => v[Mathf.Clamp(b, 0, rows - 1) * n + (ring ? (a + n) % n : Mathf.Clamp(a, 0, n - 1))]; nor[k * n + i] = Vector3.Cross(At(i, k - 1) - At(i, k + 1), At(i + 1, k) - At(i - 1, k)).normalized; if (nor[k * n + i].sqrMagnitude < .5f) nor[k * n + i] = Vector3.up; }
            var last = ring ? n : n - 1; for (var a = 0; a < last; a += part)
            {
                var b = Mathf.Min(a + part, last); var w = b - a + 1; var vv = new List<Vector3>(); var nn = new List<Vector3>(); var cc = new List<Color>(); var rr = new List<Vector4>(); var t = new List<int>(); for (var k = 0; k < rows; k++) for (var i = a; i <= b; i++) { var id = k * n + i % n; vv.Add(v[id]); nn.Add(nor[id]); cc.Add(c[id]); rr.Add(rest[id]); }
                for (var k = 0; k < rows - 1; k++) for (var i = 0; i < w - 1; i++) { var q = k * w + i; t.AddRange(new[] { q, q + 1, q + w, q + 1, q + w + 1, q + w }); }
                var m = new Mesh { name = name + a / part, indexFormat = IndexFormat.UInt32 }; m.SetVertices(vv); m.SetNormals(nn); m.SetColors(cc); m.SetUVs(0, vv.ConvertAll(q => new Vector2(q.x + q.z, q.y))); m.SetUVs(1, rr); m.SetTriangles(t, 0); m.RecalculateTangents(); m.RecalculateBounds(); var o = Garden.Show(name, g, TreeMaker.Save(m, "coast_" + m.name), Setup.Get("Stone/Coast"), false); if (solid(l[(a + b) / 2 % n])) o.AddComponent<MeshCollider>().sharedMesh = o.GetComponent<MeshFilter>().sharedMesh; else o.GetComponent<Renderer>().shadowCastingMode = l[a % n].magnitude < 190 ? ShadowCastingMode.On : ShadowCastingMode.Off;
            }
        }
        /// <summary>A rock standing in the sea, green on top when it is high enough.</summary>
        static void Stack(Transform g, string name, float x, float z, float r, float top, int seed, float lean = .12f, float step = .8f)
        {
            var l = new List<Vector2>(); var n = Mathf.Max(18, Mathf.RoundToInt(2 * Mathf.PI * r / step)); for (var i = 0; i < n; i++) { var a = i * 2 * Mathf.PI / n; var q = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); l.Add(new Vector2(x, z) + q * r * (1 + .55f * (Pn(q.x * 1.3f + seed * 7.1f, q.y * 1.3f) - .5f))); }
            float Top(float a, float b) { var d = Mathf.Sqrt((a - x) * (a - x) + (b - z) * (b - z)) / r; var tilt = Rnd(seed, 3) * 6.283f; return top + (N(a + seed * 9, b, .13f) * 5.2f + N(a, b + seed, .5f) * 1.1f) * Mathf.Min(1, r / 6) + (1 - d) * r * .34f + ((a - x) * Mathf.Cos(tilt) + (b - z) * Mathf.Sin(tilt)) * .30f; }
            Face(g, name, l, Top, step, lean, _ => Mathf.Clamp(r / 9, .28f, 1), true, 9999, _ => false, seed * 137);
            // the top
            var v = new List<Vector3> { new(x, Top(x, z), z) }; var t = new List<int>(); for (var k = 1; k <= 5; k++) for (var i = 0; i < n; i++) { var q = Vector2.Lerp(new Vector2(x, z), l[i], k / 5f); v.Add(new Vector3(q.x, Top(q.x, q.y) - (k == 5 ? .02f : 0), q.y)); } for (var i = 0; i < n; i++) { var j = (i + 1) % n; t.AddRange(new[] { 0, 1 + j, 1 + i }); for (var k = 0; k < 4; k++) { int a = 1 + k * n + i, b = 1 + k * n + j; t.AddRange(new[] { a, b, a + n, b, b + n, a + n }); } }
            Garden.Show(name + " top", g, Make("coast_" + name.Replace(' ', '_').ToLower() + "_top", v, t), Setup.Get("Stone/Coast"), false).GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        }
        static float Wide(float x, float z) { var e = Slow(x, z); return 9 + S(4, 60, e) * 16 + S(50, 260, e) * 46 + N(x, z, .021f) * 22 * S(0, 50, e) + N(x, z, .06f) * 7 * S(0, 30, e); }
        static float Blend(float x, float z) { var q = Mathf.Max(Mathf.Max(-34 - x, x - 38), Mathf.Max(-14 - z, z - 140)); return S(0, 26, q); }
        static void CoastMats()
        {
            var m = Setup.Mat("Stone/Coast", "Academy/Stone"); m.CopyPropertiesFromMaterial(Setup.Get("Stone/Cliff")); object T(string n, string k) => Setup.Tex("Assets/Academy/Art/Tex/" + n + "_" + k + ".jpg"); const string a = "marble_cliff_05", b = "forrest_ground_01";
            Setup.Mat("Stone/Coast", "Academy/Stone", "_A", T(a, "c"), "_AN", T(a, "nor"), "_AM", T(a, "arm"), "_AScale", .17f, "_ATint", C(.60f, .59f, .57f), "_ANormal", 1.6f, "_Rough", 1.05f, "_B", T(b, "c"), "_BN", T(b, "nor"), "_BM", T(b, "arm"), "_BScale", .34f, "_BTint", C(.62f, .60f, .46f), "_BSlope", new Vector4(.66f, .86f, 0, 0), "_Ground", 1, "_GROUND", true, "_Macro", 1, "_MACRO", true, "_MacroScale", .09f, "_Moss", .30f, "_MossUp", 1.25f, "_MossOn", 1, "_MOSS", true, "_MTint", C(.44f, .50f, .27f), "_Var", .85f, "_TintLo", C(.42f, .42f, .44f), "_TintHi", C(1.24f, 1.17f, 1.05f), "_DirtTint", C(.13f, .125f, .12f), "_Edge", .5f, "_WetY", Sea + 2.6f, "_Wet", 0f, "_WorldGrain", 1, "ACADEMY_REST_WS", true);
            var d = -(SunTurn * Vector3.forward); var sky = Setup.Mat("Fx/CoastSky", "Academy/Sky"); sky.CopyPropertiesFromMaterial(Garden.SkyMat()); Setup.Mat("Fx/CoastSky", "Academy/Sky", "_SunDir", new Vector4(d.x, d.y, d.z, 0), "_Top", C(.10f, .24f, .50f), "_Mid", C(.34f, .53f, .76f), "_Low", C(.92f, .82f, .70f), "_Cover", .50f);
            Setup.Mat("Fx/Sea", "Academy/Sea", "_Waves", Setup.Tex("Assets/Academy/Art/Fx/water_nor.png"), "_FoamTex", Setup.Tex("Assets/Academy/Art/Fx/foam_data.png"), "_Top", sky.GetColor("_Top"), "_Middle", sky.GetColor("_Mid"), "_Low", sky.GetColor("_Low"), "_SunCol", sky.GetColor("_SunCol"), "_Sky", sky.GetFloat("_Power"), "_Air", .0003f);
        }
        /// <summary>The sun stands over the sea, a little behind: it lights the ruin and the cliffs from the side.</summary>
        public static readonly Quaternion SunTurn = Quaternion.Euler(27, 300, 0);
        static void Water(Transform land)
        {
            // a picture of how far every bit of water is from the nearest rock; the waves break by it
            const int R = 512; const float x0 = -60, z0 = -150, w = 330, dp = 420, far = 40; var pts = new List<Vector2>(); foreach (var f in land.GetComponentsInChildren<MeshFilter>()) if (f.name.StartsWith("Cliff") || f.name.StartsWith("Stack")) foreach (var q in f.sharedMesh.vertices) if (Mathf.Abs(q.y - Sea) < .55f && q.x > x0 - far && q.x < x0 + w + far && q.z > z0 - far && q.z < z0 + dp + far) pts.Add(new Vector2(q.x, q.z));
            var cell = new Dictionary<(int, int), List<Vector2>>(); foreach (var q in pts) { var k = (Mathf.FloorToInt(q.x / 8), Mathf.FloorToInt(q.y / 8)); if (!cell.TryGetValue(k, out var l)) cell[k] = l = new List<Vector2>(); l.Add(q); } var px = new Color[R * R]; var dist = new float[R * R];
            Parallel.For(0, R, j => { for (var i = 0; i < R; i++) { var p = new Vector2(x0 + (i + .5f) / R * w, z0 + (j + .5f) / R * dp); var best = far * far; int cx = Mathf.FloorToInt(p.x / 8), cz = Mathf.FloorToInt(p.y / 8); for (var ring = 0; ring <= 6; ring++) { if ((ring - 1) * 8 > 0 && (ring - 1) * 8 * (ring - 1) * 8 > best) break; for (var a = -ring; a <= ring; a++) for (var b = -ring; b <= ring; b++) if (Mathf.Max(Mathf.Abs(a), Mathf.Abs(b)) == ring && cell.TryGetValue((cx + a, cz + b), out var l)) foreach (var q in l) best = Mathf.Min(best, (q - p).sqrMagnitude); } dist[j * R + i] = Mathf.Sqrt(best); } });
            // which way the water is drawn: in towards the rock, then along it, with slow whirls
            float D(int i, int j) => dist[Mathf.Clamp(j, 0, R - 1) * R + Mathf.Clamp(i, 0, R - 1)]; for (var j = 0; j < R; j++) for (var i = 0; i < R; i++) { var gr = new Vector2((D(i + 3, j) - D(i - 3, j)) * R / w, (D(i, j + 3) - D(i, j - 3)) * R / dp) / 6; gr /= Mathf.Max(gr.magnitude, .3f); var d = D(i, j); float x = i * w / R, z = j * dp / R; var side = Mathf.PerlinNoise(x * .021f + 7, z * .021f + 3) > .5f ? 1 : -1; var fl = -gr * Mathf.Lerp(.35f, 1, S(0, 9, d)) + new Vector2(-gr.y, gr.x) * side * Mathf.Exp(-d / 7) + new Vector2(Mathf.PerlinNoise(x * .05f, z * .05f) - .5f, Mathf.PerlinNoise(x * .05f + 50, z * .05f) - .5f) * 1.1f; px[j * R + i] = new Color(d / far, fl.x, fl.y, 1); }
            var tx = new Texture2D(R, R, TextureFormat.RGBAHalf, false, true) { name = "Shore", wrapMode = TextureWrapMode.Clamp }; tx.SetPixels(px); tx.Apply(); const string at = "Assets/Academy/Art/Fx/Shore.asset"; AssetDatabase.DeleteAsset(at); AssetDatabase.CreateAsset(tx, at);
            Setup.Mat("Fx/Sea", "Academy/Sea", "_Shore", tx, "_ShoreAt", new Vector4(x0, z0 + B, 1 / w, 1 / dp), "_ShoreFar", far, "_Calm", new Vector4(94, 62 + B, 134, 176));
            { var ri = land.gameObject.AddComponent<Ripples>(); ri.pools = new[] { new Ripples.Pool { centre = land.TransformPoint(X(60, Sea + .3f, 50)), half = new Vector2(140, 190), light = C(.95f, .92f, .74f), strength = 1.5f, reach = 6.5f, scale = .55f } }; }      // light thrown up by the water plays over the foot of the cliffs
            // fine near the coast, one wide frame round it
            var v = new List<Vector3>(); var t = new List<int>(); const float st = 1.9f; const int nx = 142, nz = 186; for (var j = 0; j <= nz; j++) for (var i = 0; i <= nx; i++) v.Add(X(-40 + i * st, Sea, -114 + j * st)); for (var j = 0; j < nz; j++) for (var i = 0; i < nx; i++) { var k = j * (nx + 1) + i; if (Inland(v[k].x, v[k].z) > 9 && v[k].z > EZ + 4 && v[k].z < EZ + 240) continue; t.AddRange(new[] { k, k + nx + 1, k + 1, k + 1, k + nx + 1, k + nx + 2 }); }
            Garden.Show("Sea", land, Make("coast_sea", v, t), Setup.Get("Fx/Sea"), false); var o = v.Count; float ax = -40, bx = -40 + nx * st, az = -114, bz = -114 + nz * st; v = new List<Vector3>(); t = new List<int>(); const float F = 7000; void Q(float a, float b, float c, float d) { var k = v.Count; v.AddRange(new[] { X(a, Sea, c), X(a, Sea, d), X(b, Sea, c), X(b, Sea, d) }); t.AddRange(new[] { k, k + 1, k + 2, k + 2, k + 1, k + 3 }); } Q(-700, ax, -F, F); Q(bx, F, -F, F); Q(ax, bx, -F, az); Q(ax, bx, bz, F); Garden.Show("Sea far", land, Make("coast_sea_far", v, t), Setup.Get("Fx/Sea"), false); foreach (var q in land.GetComponentsInChildren<MeshRenderer>()) if (q.name.StartsWith("Sea")) { q.shadowCastingMode = ShadowCastingMode.Off; q.gameObject.layer = 4; }
        }
        /// <summary>Quick looks at the place from anywhere, in local metres: "px,py,pz,tx,ty,tz,fov;..."</summary>
        public static string Pics(string file, int w, int h, int cols, int frames, string views)
        {
            var vs = views.Split(';'); var rows = (vs.Length + cols - 1) / cols; var big = new Texture2D(w * cols, h * rows, TextureFormat.RGB24, false); for (var i = 0; i < vs.Length; i++) { var f = System.Array.ConvertAll(vs[i].Split(','), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)); var tmp = file + ".tmp.png"; if (Air.I) Air.I.Set(X(f[0], f[1], f[2] + B)); Shot.Look(tmp, f[0], f[1], f[2] + B, f[3], f[4], f[5] + B, f.Length > 6 ? f[6] : 56, w, h, frames); var t = new Texture2D(2, 2); t.LoadImage(System.IO.File.ReadAllBytes(tmp)); System.IO.File.Delete(tmp); big.SetPixels(i % cols * w, (rows - 1 - i / cols) * h, w, h, t.GetPixels()); Object.DestroyImmediate(t); }
            big.Apply(); System.IO.File.WriteAllBytes(file, big.EncodeToJPG(90)); Object.DestroyImmediate(big); return file;
        }
        static void Coast(Transform land)
        {
            CoastMats(); var g = Kit.Group("Coast", land); var l = Edge(); int i0 = l.FindIndex(q => q.y > -74), i1 = l.FindIndex(q => q.y > 162); float Top(float x, float z) { var b = Blend(x, z); return b <= 0 ? H(x, z) : b >= 1 ? Wide(x, z) : Mathf.Lerp(H(x, z), Wide(x, z), b); }
            float Wild(Vector2 p) => p.y > 47 && p.y < 77 && p.x < 5 ? .55f : p.y > 18.6f && p.y < 24.6f && p.x < 4.6f ? .16f : 1; var near = l.GetRange(i0, i1 - i0 + 1); Face(g, "Cliff", near, Top, .42f, .13f, i => Wild(near[i]), false, 64, q => q.y > -14 && q.y < 112); Face(g, "Cliff far south", l.GetRange(0, i0 + 1), Top, 1.7f, .16f, _ => 1.25f, false, 90, _ => false, 900); Face(g, "Cliff far north", l.GetRange(i1, l.Count - i1), Top, 1.7f, .16f, _ => 1.25f, false, 90, _ => false, 1900);
            // the land behind, coarse, with a hole where the fine ground lies
            { var v = new List<Vector3>(); var t = new List<int>(); const float st = 5; const int nx = 118, nz = 206; for (var j = 0; j <= nz; j++) for (var i = 0; i <= nx; i++) { float x = -330 + i * st, z = -520 + j * st; v.Add(X(x, 0, z)); } Parallel.For(0, v.Count, k => { var q = v[k]; q.y = Top(q.x, q.z) - .9f * (1 - Blend(q.x, q.z)) - .05f; v[k] = q; }); var e = new float[v.Count]; Parallel.For(0, v.Count, k => e[k] = Slow(v[k].x, v[k].z)); for (var j = 0; j < nz; j++) for (var i = 0; i < nx; i++) { var k = j * (nx + 1) + i; if (Mathf.Min(Mathf.Min(e[k], e[k + 1]), Mathf.Min(e[k + nx + 1], e[k + nx + 2])) < 1.2f) continue; float cx = v[k].x + st / 2, cz = v[k].z + st / 2; if (cx > -29 && cx < 34 && cz > -9 && cz < 135) continue; t.AddRange(new[] { k, k + nx + 1, k + 1, k + 1, k + nx + 1, k + nx + 2 }); } var o = Garden.Show("Ground far", g, Make("coast_land", v, t), Setup.Get("Stone/Coast"), false); o.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; }
            { // between the coarse land and the line of the cliff: a finer strip along the edge
                foreach (var (a, b, name) in new[] { (0, i0 + 1, "s"), (i1, l.Count, "n"), (i0, i1 + 1, "m") }) { var v = new List<Vector3>(); var t = new List<int>(); var w = new[] { .4f, 3f, 7f, 12f, 18f }; for (var i = a; i < b; i++) { var e = (l[Mathf.Min(i + 1, l.Count - 1)] - l[Mathf.Max(i - 1, 0)]).normalized; var inn = new Vector2(-e.y, e.x); foreach (var q in w) { var p = l[i] + inn * q; v.Add(X(p.x, Top(p.x, p.y) - (name == "m" && Blend(p.x, p.y) <= 0 ? .5f : .04f) * (q > .5f ? 1 : .4f), p.y)); } } for (var i = 0; i < b - a - 1; i++) { var p = l[a + i]; if (name == "m" && Blend(p.x, p.y) <= 0) continue; for (var k = 0; k < w.Length - 1; k++) { var q = i * w.Length + k; t.AddRange(new[] { q, q + 1, q + w.Length, q + w.Length, q + 1, q + w.Length + 1 }); } } if (t.Count > 0) Garden.Show("Ground rim " + name, g, Make("coast_rim_" + name, v, t), Setup.Get("Stone/Coast"), false).GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; }
            }
            // rocks in the water: one carries the pier of the bridge
            Stack(g, "Stack pier", 0, 62.8f, 3.6f, 3.4f, 1, .10f, .45f); var n0 = 2; foreach (var (x, z, r, top) in new[] { (40f, 50f, 5.6f, 2.5f), (51f, 63f, 3.8f, -9f), (29f, 71f, 2.4f, -19.5f), (22f, 38f, 2.8f, -20.5f), (27f, 12f, 2.2f, -21f), (74f, 20f, 7.5f, 3f), (86f, 31f, 4.5f, -9f), (20f, 28f, 1.7f, -21.8f), (98f, 118f, 9.5f, 9f), (76f, 131f, 5f, -9f), (150f, 70f, 11f, 8f), (128f, -40f, 9f, 3f), (60f, -50f, 5f, -9f), (31f, -22f, 3f, -19f), (210f, 170f, 17f, 20f), (52f, 88f, 3f, -20f), (44f, 101f, 2.2f, -21f), (17f, 60f, 1.8f, -21.6f), (-9f, 60.5f, 1.6f, -21.9f) }) Stack(g, "Stack " + n0, x, z, r, top, n0++, .20f + .07f * Rnd(n0, 8), r > 8 ? .9f : .6f);
            Water(land);
        }
    }
}
