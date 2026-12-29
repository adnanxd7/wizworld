using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    /// <summary>The cliff path above the sea, the broken bridge, broad stairs, a ruined wall, and the golden hall behind it.</summary>
    public static partial class OutsideBuild
    {
        static Color C(float r, float g, float b, float a = 1) => new Color(r, g, b, a); static Vector3 X(float x, float y, float z) => new Vector3(x, y, z);
        public const float B = -600, Top = 16.8f, Wall = 106, Hall = 108.2f, End = 134, Half = 6.6f;
        // where the path goes; two points one above the other are a ledge to climb
        static readonly Vector3[] P = { X(0, 9, -9), X(0, 9, 3), X(1, 9.3f, 10), X(.8f, 9.6f, 16), X(.1f, 9.7f, 20.5f), X(0, 9.75f, 22.5f), X(-.6f, 10.2f, 29), X(-.9f, 10.6f, 36), X(-.9f, 11.9f, 36.05f), X(-.5f, 12.3f, 42), X(0, Deck, 47.5f), X(0, Deck, 78), X(.3f, 13.3f, 84), X(0, 14.6f, 91), X(0, 15, 94), X(0, Top, 99), X(0, Top, 110) };
        public const float Gap0 = 20.5f, Gap1 = 22.5f, Ledge = 36.05f, Deck = 12.6f, Bridge0 = 50, Bridge1 = 75.6f;
        static float S(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
        static float N(float x, float z, float f) => Mathf.PerlinNoise(x * f + 131.7f, z * f + 211.3f) - .5f;
        static void Near(float x, float z, out float y, out float d, out float wide)
        {
            float best = 1e9f, sum = 0, all = 0; y = 0; for (var i = 0; i + 1 < P.Length; i++) { var a = P[i]; var e = P[i + 1] - a; var l = e.x * e.x + e.z * e.z; if (l < .02f) continue; var t = Mathf.Clamp01(((x - a.x) * e.x + (z - a.z) * e.z) / l); var qx = a.x + e.x * t - x; var qz = a.z + e.z * t - z; var q = Mathf.Sqrt(qx * qx + qz * qz); var yy = a.y + e.y * t; if (q < best) { best = q; y = yy; } var w = 1 / (q * q * q + .05f); sum += yy * w; all += w; }
            d = best; wide = sum / all;
        }
        /// <summary>How far outside of the walkable part a point is.</summary>
        static float Off(float x, float z, float d) => d - 6.2f * S(85.5f, 88.5f, z) - 2.6f * (1 - S(6, 13, z)) * S(-14, -9, z);
        static bool InGap(float z, float more = 0) => z > Gap0 - more && z < Gap1 + more;
        public static float H(float x, float z)
        {
            Near(x, z, out var y, out var d0, out var w); var d = Off(x, z, d0); var e = Inland(x, z); y = Mathf.Lerp(y, w, S(2.6f, 5, d)); if (z > 93.6f && z < 99.4f && d < 2.6f) y -= .16f;
            var left = S(1, -5, x); var h = y + (N(x, z, .21f) * .8f + N(x, z, .73f) * .24f) * S(1.3f, 3.4f, d) * S(0, 2.5f, e);
            // inland the ground climbs into the hills; towards the sea it stays low, so that the view is open
            h += left * S(3.4f, 9, d) * (2.4f + 1.8f * N(x, z, .11f)) + left * S(11, 30, e) * S(5, 11, d) * (10 + 8 * N(x, z, .05f)); h -= S(86, 94, z) * S(8, 15, x) * (1.6f + 1.2f * N(x, z, .09f));
            // the hill over the hall
            if (z > Wall + .6f) h = Mathf.Lerp(h, Top + 13 + 3 * N(x, z, .1f), S(Wall + .5f, Wall + 1.5f, z) * S(23, 9.6f, x) * S(172, 152, z)); if (z > 92 && z < Wall + 1 && d0 < 10) h = Mathf.Min(h, Mathf.Lerp(y, h, S(8.7f, 10.2f, d0)));
            // a stream cuts its bed down to the edge and feeds the waterfall
            if (x < -15 && x > -33) { var q = z - StreamZ(x); h = Mathf.Min(h, StreamY(x) - .45f + .42f * q * q + 4 * S(-30, -33, x)); }
            return h;
        }
        static void Mats()
        {
            void Like(string n, string from, string shader, params object[] v) { var m = Setup.Mat(n, shader); m.CopyPropertiesFromMaterial(Setup.Get(from)); Setup.Mat(n, shader, v); }
            Like("Prop/Gold", "Prop/Brass", "Academy/Prop", "_ATint", C(1.91f, 1.33f, .58f), "_Metal", .92f, "_Rough", .62f, "_Edge", 1f, "_EdgeTint", C(1f, .80f, .42f), "_Emit", C(.045f, .026f, .006f), "_Var", .25f);
            Like("Stone/HallGold", "Stone/Slab", "Academy/Stone", "_ATint", C(.76f, .72f, .62f), "_Moss", 0f, "_MossOn", 0, "_MOSS", false);
            Like("Stone/Ridge", "Stone/Cliff", "Academy/Stone", "_ATint", C(.67f,.7f,.74f), "_Moss", .29f, "_MossUp", 1.21f, "_AScale", .38f, "_ANormal", 1.25f);
            Like("Stone/Dressed", "Stone/Slab", "Academy/Stone", "_ATint", C(.81f,.78f,.73f), "_Moss", 0f, "_MossOn", 0, "_MOSS", false, "_ANormal", .55f, "_Rough", .62f);
            Like("Stone/Serpentine", "Stone/Slab", "Academy/Stone", "_ATint", C(.115f,.20f,.24f), "_Moss", 0f, "_MossOn", 0, "_MOSS", false, "_Rough", .38f, "_Wet", .32f, "_ANormal", .36f);
            Like("Prop/AmberGlass", "Prop/Gold", "Academy/Prop", "_Metal", .3f, "_Emit", C(2.4f,1.02f,.21f), "_ATint", C(1,.73f,.46f));
            Like("Stone/HallFloor", "Stone/Slab", "Academy/Stone", "_ATint", C(.58f, .53f, .48f), "_Moss", 0f, "_MossOn", 0, "_MOSS", false);
            Setup.Mat("Fx/BlackGlass", "Academy/Crystal", "_Obsidian", 1f, "_BaseColor", C(.009f,.012f,.015f), "_GlowA", C(.16f,.72f,.86f), "_GlowB", C(.74f,.92f,1f), "_Shine", .41f, "_Power", .69f, "_Pulse", .30f);
            var slab = "Assets/Academy/Art/Tex/monastery_stone_floor"; Setup.Mat("Stone/Clearing", "Academy/Clearing", "_A", Setup.Tex(slab + "_c.jpg"), "_AN", Setup.Tex(slab + "_nor.jpg"), "_AM", Setup.Tex(slab + "_arm.jpg"), "_AScale", .42f, "_ATint", C(.80f, .76f, .70f), "_ANormal", 1.2f, "_Edge", 0f, "_Var", 0f, "_Open", 0f);
        }
        static Mesh Make(string name, List<Vector3> v, List<int> t, float shade = 1) { var m = new Mesh { name = name, indexFormat = IndexFormat.UInt32 }; m.SetVertices(v); m.SetTriangles(t, 0); m.SetColors(v.Select(_ => new Color(shade, 0, .3f, .5f)).ToList()); m.SetUVs(0, v.Select(q => new Vector2(q.x + q.z, q.y)).ToList()); m.SetUVs(1, v.Select(q => new Vector4(q.x, q.y, q.z, 0)).ToList()); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); return TreeMaker.Save(m, name); }
        static GameObject Box(string n, Transform g, float x0, float x1, float y0, float y1, float z0, float z1, Material m, bool solid = true)
        {
            var v = new List<Vector3>(); var t = new List<int>(); var a = X(x0, y0, z0); var s = X(x1 - x0, y1 - y0, z1 - z0); foreach (var (o, u, w) in new[] { (X(0, 0, 0), X(0, 1, 0), X(1, 0, 0)), (X(1, 0, 1), X(0, 1, 0), X(-1, 0, 0)), (X(0, 0, 1), X(0, 1, 0), X(0, 0, -1)), (X(1, 0, 0), X(0, 1, 0), X(0, 0, 1)), (X(0, 1, 0), X(0, 0, 1), X(1, 0, 0)), (X(0, 0, 1), X(0, 0, -1), X(1, 0, 0)) }) { var k = v.Count; foreach (var q in new[] { o, o + u, o + u + w, o + w }) v.Add(a + Vector3.Scale(q, s)); t.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 }); }
            return Garden.Show(n, g, Make("outside_" + n.Replace(' ', '_').ToLower(), v, t), m, solid);
        }
        /// <summary>A round column, or anything else that is turned: (height, radius) from the bottom up.</summary>
        static Mesh Turned(string name, params (float y, float r)[] line)
        {
            const int n = 28; var v = new List<Vector3>(); var t = new List<int>(); for (var j = 0; j + 1 < line.Length; j++) { var k = v.Count; for (var i = 0; i <= n; i++) { var a = i * 2 * Mathf.PI / n; foreach (var (y, r) in new[] { line[j], line[j + 1] }) v.Add(X(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r)); } for (var i = 0; i < n; i++) { var q = k + i * 2; t.AddRange(new[] { q, q + 1, q + 2, q + 2, q + 1, q + 3 }); } } return Make(name, v, t);
        }
        // ---- the ruined wall with three blind arches; the middle one is not what it seems
        const float ArchW = 1.75f, Spring = 2.9f; static float Arch(float x, float y) { x = Mathf.Abs(x); if (y < Spring) return x - ArchW; var r = ArchW * 1.6f; return new Vector2(x + r - ArchW, y - Spring).magnitude - r; }      // below zero inside of a pointed arch
        static float Front(float x, float y)
        {
            var d = Mathf.Min(Arch(x, y), Mathf.Min(Arch(x - 5.2f, y), Arch(x + 5.2f, y))); var z = d < 0 ? -.62f * S(0, .10f, -d) : .16f * (1 - S(.26f, .32f, d)); if (d > .34f) { var row = Mathf.Floor(y / .52f); var u = Mathf.Repeat(x + (row % 2) * .47f + 40, .94f); var joint = Mathf.Min(Mathf.Min(u, .94f - u), Mathf.Min(y - row * .52f, (row + 1) * .52f - y)); z += -.05f * (1 - S(.012f, .04f, joint)) + .05f * (Mathf.PerlinNoise(Mathf.Floor((x + (row % 2) * .47f + 40) / .94f) * 3.7f, row * 5.1f) - .5f); }
            if (Mathf.Abs(y - 6.15f) < .17f) z = .22f; return z + .03f * (Mathf.PerlinNoise(x * 2.3f + 9, y * 2.3f) - .5f);
        }
        static float Ragged(float x) => 7.6f + 1.9f * N(x, 3, .23f) + .8f * N(x, 9, .9f) - 1.6f * S(6, 11, Mathf.Abs(x));
        static void RuinedWall(Transform g, Outside o)
        {
            const float st = .065f; var nx = Mathf.RoundToInt(22 / st); var ny = Mathf.RoundToInt(9.4f / st); var v = new List<Vector3>(); var t = new List<int>(); for (var j = 0; j <= ny; j++) for (var i = 0; i <= nx; i++) { float x = -11 + i * st, y = -.2f + j * st; v.Add(X(x, y, -Front(x, y))); }
            for (var j = 0; j < ny; j++) for (var i = 0; i < nx; i++) { float x = -11 + (i + .5f) * st, y = -.2f + (j + .5f) * st; if (y > Ragged(x) || Arch(x, y) < -.13f) continue; var k = j * (nx + 1) + i; t.AddRange(new[] { k, k + nx + 1, k + 1, k + 1, k + nx + 1, k + nx + 2 }); }
            var w = Garden.Show("Ruined wall", g, Make("outside_wall", v, t), Setup.Get("Stone/Wall"), true); w.transform.localPosition = X(0, Top, Wall);
            // the piece that clears, and the same from behind so that the hall is closed
            GameObject Pane(string n, float z, bool back, Material m, bool round = false) { var pv = new List<Vector3>(); var pt = new List<int>(); var mx = Mathf.RoundToInt(2 * ArchW / .1f) + 2; var my = 58; for (var j = 0; j <= my; j++) for (var i = 0; i <= mx; i++) pv.Add(X(-ArchW - .1f + i * .1f, j * .1f - .1f, 0)); for (var j = 0; j < my; j++) for (var i = 0; i < mx; i++) { var e = Arch(-ArchW - .1f + (i + .5f) * .1f, (j + .5f) * .1f - .1f); if (round ? e < .03f : e > .08f) continue; var k = j * (mx + 1) + i; pt.AddRange(back ? new[] { k, k + 1, k + mx + 1, k + 1, k + mx + 2, k + mx + 1 } : new[] { k, k + mx + 1, k + 1, k + 1, k + mx + 1, k + mx + 2 }); } var q = Garden.Show(n, g, Make("outside_" + n.Replace(' ', '_').ToLower(), pv, pt), m, false); q.transform.localPosition = X(0, Top, z); return q; }
            o.panel = Pane("Hidden way", Wall + .60f, false, Setup.Get("Stone/Clearing")).GetComponent<Renderer>(); Pane("Hidden way back", Wall + .66f, true, Setup.Get("Stone/Clearing")); Pane("Round the hidden way", Wall + .64f, true, Setup.Get("Stone/HallGold"), true);      // or the sky shows beside the arch from within
            var bl = new GameObject("Closed way in").AddComponent<BoxCollider>(); bl.transform.SetParent(g, false); bl.transform.localPosition = X(0, Top + 3, Wall + .75f); bl.size = X(5, 7, .3f); o.panelBlock = bl;
            var dark = Setup.Get("Stone/HallGold"); Box("Jamb left", g, -3, -ArchW, Top - .3f, Top + 7, Wall + .67f, Hall, dark); Box("Jamb right", g, ArchW, 3, Top - .3f, Top + 7, Wall + .67f, Hall, dark); Box("Jamb top", g, -3, 3, Top + Spring + 2.35f, Top + 7, Wall + .67f, Hall, dark, false); Box("Earth above", g, -3.4f, 3.4f, Top + 6.7f, Top + 10.5f, Wall + .70f, Wall + .95f, Setup.Get("Stone/GardenGround"), false);
        }
        static void GoldenHall(Transform g, Transform front)
        {
            var gold = Setup.Get("Prop/Gold"); var stone = Setup.Get("Stone/HallGold"); var floor = Setup.Get("Stone/HallFloor"); const float Y = Top, Sp = 5.2f; Box("Hall floor", g, -Half - .4f, Half + .4f, Y - .4f, Y, Wall + .3f, End + .5f, floor); Box("Hall left", g, -Half - .5f, -Half, Y, Y + Sp, Hall, End, stone); Box("Hall right", g, Half, Half + .5f, Y, Y + Sp, Hall, End, stone);
            Box("Front left", front, -Half, -3, Y, Y + 12, Hall - .4f, Hall, stone); Box("Front right", front, 3, Half, Y, Y + 12, Hall - .4f, Hall, stone); Box("Front top", front, -3, 3, Y + 6.9f, Y + 12, Hall - .4f, Hall, stone, false); Box("End left", g, -Half, -1.9f, Y, Y + 12, End, End + .5f, stone); Box("End right", g, 1.9f, Half, Y, Y + 12, End, End + .5f, stone); Box("End top", g, -1.9f, 1.9f, Y + 4.56f, Y + 12, End, End + .5f, stone, false); 
            // the vault, with golden ribs
            Mesh Vault(string n, float r, float z0, float z1, bool rib) { var v = new List<Vector3>(); var t = new List<int>(); const int k = 40; for (var i = 0; i <= k; i++) { var a = Mathf.PI * i / k; var c = Mathf.Cos(a); var s = Mathf.Sin(a); v.Add(X(c * r, s * r * .86f, z0)); v.Add(X(c * r, s * r * .86f, z1)); } for (var i = 0; i < k; i++) { var q = i * 2; t.AddRange(rib ? new[] { q, q + 2, q + 1, q + 1, q + 2, q + 3 } : new[] { q, q + 1, q + 2, q + 1, q + 3, q + 2 }); } if (rib) { var b = v.Count; for (var i = 0; i <= k; i++) { var a = Mathf.PI * i / k; foreach (var z in new[] { z0, z1 }) foreach (var rr in new[] { r, r + .5f }) v.Add(X(Mathf.Cos(a) * rr, Mathf.Sin(a) * rr * .86f, z)); } for (var i = 0; i < k; i++) { var q = b + i * 4; t.AddRange(new[] { q, q + 1, q + 4, q + 4, q + 1, q + 5, q + 2, q + 6, q + 3, q + 3, q + 6, q + 7 }); } } return Make(n, v, t); }
            var va = Garden.Show("Vault", g, Vault("outside_vault", Half + .05f, Hall - .2f, End + .2f, false), stone, false); va.transform.localPosition = X(0, Y + Sp, 0); var ri = Vault("outside_rib", Half - .28f, -.22f, .22f, true); var col = Turned("outside_column", (0, .52f), (.16f, .52f), (.20f, .44f), (.34f, .46f), (.42f, .36f), (.6f, .32f), (3.9f, .27f), (4.0f, .33f), (4.08f, .33f), (4.14f, .27f), (4.5f, .46f), (4.62f, .52f), (4.8f, .52f)); var ring = Turned("outside_ring", (0, .34f), (.05f, .37f), (.12f, .37f), (.17f, .33f));
            for (var i = 0; i < 6; i++) { var z = Hall + 1.6f + i * 4.55f; var q = Garden.Show("Rib " + i, g, ri, gold, false); q.transform.localPosition = X(0, Y + Sp, z); foreach (var s in new[] { -1, 1 }) { var c = Garden.Show("Column", g, col, i % 2 == 0 ? gold : stone, false); c.transform.localPosition = X(s * 4.35f, Y, z); var cc = c.AddComponent<CapsuleCollider>(); cc.radius = .5f; cc.height = 5; cc.center = X(0, 2.4f, 0); foreach (var y in new[] { .72f, 2.1f, 3.5f }) { var e = Garden.Show("Ring", g, ring, gold, false); e.transform.localPosition = X(s * 4.35f, Y + y, z); } Box("Beam " + i + (s < 0 ? "l" : "r"), g, s < 0 ? -Half : 4.0f, s < 0 ? -4.0f : Half, Y + 4.8f, Y + 5.2f, z - .24f, z + .24f, gold, false); } }
            foreach (var s in new[] { -1, 1 }) { Box("Cornice " + s, g, s < 0 ? -Half : Half - .22f, s < 0 ? -Half + .22f : Half, Y + Sp - .2f, Y + Sp + .12f, Hall, End, gold, false); Box("Skirting " + s, g, s < 0 ? -Half : Half - .12f, s < 0 ? -Half + .12f : Half, Y, Y + .34f, Hall, End, gold, false); }
            // The floor inlay is baked with the gallery trim.
            // what was left here: statues between the columns, chests, vessels, light that never went out
            for (var i = 0; i < 5; i++) foreach (var s in new[] { -1, 1 }) { var z = Hall + 3.9f + i * 4.55f; var at = X(s * 5.55f, Y, z); if (i % 2 == 0 && (s > 0 || i == 2)) continue; if (i % 2 == 0) { Box("Plinth " + i + s, g, at.x - .55f, at.x + .55f, Y, Y + .7f, z - .55f, z + .55f, gold); Kit.Scan(i == 2 ? "horse_statue_01" : "gothic_statue", g, at + Vector3.up * .7f, X(0, s > 0 ? -90 : 90, 0), i == 2 ? 1.7f : 1.15f, null, false); } else { if (s * (i - 2) > 0) { var ch = Kit.Group("Chest", g, at); ch.localRotation = Quaternion.Euler(0, s > 0 ? -90 : 90, 0); Kit.All("treasure_chest", ch); } else Kit.Scan("brass_vase_01", g, at, Vector3.zero, 2.6f, null, false); Chapter.Candles(g, at + X(-s * .2f, 0, 1.0f), "brass_candleholder_03", 2.4f); } }
            for (var i = 0; i < 3; i++) { var z = Hall + 5.6f + i * 7.6f; Kit.Lamp("Hall light " + i, g, X(0, Y + 6.3f, z), C(1f, .82f, .56f), 15, 13, i == 1, .4f); Kit.Scan("lantern_chandelier_01", g, X(0, Y + 7.0f, z), Vector3.zero, 1.5f, null, false); }
            var pr = new GameObject("Golden reflections").AddComponent<ReflectionProbe>(); pr.transform.SetParent(g, false); pr.transform.localPosition = X(0, Y + 2.6f, (Hall + End) / 2); pr.size = X(2 * Half + 1, 13, End - Hall + 4); pr.center = X(0, 3, 0); pr.resolution = 256; pr.hdr = true; pr.importance = 4; pr.boxProjection = true;
        }
        /// <summary>Rock faces on the land side, blocks and broken walls, trees, the castle that stood here, and far mountains.</summary>
        static void Rocks(Transform g)
        {
            var r = new System.Random(21); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); var n = 0; var ids = new[] { "rock_face_01", "namaqualand_cliff_02", "rock_face_02", "namaqualand_cliff_01" }; float PathX(float z) { Near(0, z, out _, out _, out _); for (var i = 0; i + 1 < P.Length; i++) if (z >= P[i].z && z <= P[i + 1].z && P[i + 1].z > P[i].z + .2f) return Mathf.Lerp(P[i].x, P[i + 1].x, (z - P[i].z) / (P[i + 1].z - P[i].z)); return 0; }
            foreach (var z in new[] { -8f, -2.5f, 4f, 10.5f, 17f, 24.5f, 31.5f, 38.5f, 45f, 80f, 86f, 92f, 98f }) { var at = X(PathX(z) - R(7.6f, 9.2f) - (z > 78 ? 1.6f : 0), 0, z + R(-1, 1)); var f = Kit.Scan(ids[n++ % 4], g, Vector3.zero, X(R(-6, 4), 270 + R(-22, 22), R(-5, 5)), 1, null, false, .006f); Fit(f, R(6.2f, 8.6f), X(at.x, H(at.x + 2.2f, at.z) - R(.5f, 1.1f), at.z)); }
            foreach (var (x, z, s) in new[] { (-3.6f, 1.5f, 1.1f), (4.6f, 3.2f, .8f), (-3.2f, 12.6f, .9f), (4.1f, 13f, .7f), (-3.9f, 27.2f, 1.2f), (4.4f, 28.6f, .9f), (-4.2f, 41.6f, 1f), (4.0f, 42.6f, .8f), (-3.4f, 48f, 1.1f), (3.0f, 80.8f, .9f), (-3.8f, 84f, 1f), (8.6f, 90f, 1.3f), (11.4f, 99f, 1.5f), (14f, 92f, 1.2f), (-6.6f, 101f, 1.1f), (18f, 100f, 1.6f), (-6.8f, 41.4f, 1.15f) }) Kit.Scan("rock_moss_set_01", g, X(x, H(x, z) - .2f * s, z), X(0, x * 91, 0), s, "rock_moss_set_01_rock0" + (1 + n++ % 6), true, .004f);
            foreach (var (k, x, z, yaw, s) in new[] { ("ruin1", -4.4f, 45.6f, 70f, 1f), ("ruin0", 3.4f, 45.2f, -84f, .9f), ("ruin2", -4.8f, 79.6f, 60f, 1.1f), ("ruin0", 5.4f, 85.6f, -70f, 1.1f), ("ruin2", -6.8f, 90.6f, 80f, 1.2f), ("ruin1", 9.4f, 96.6f, -75f, 1.3f), ("ruin0", 13.6f, 104f, -60f, 1.2f), ("ruin1", -6.2f, 102.6f, 20f, 1f) }) Kit.Piece("garden_ruins", k, g, X(x, H(x, z) - .12f, z), Quaternion.Euler(0, yaw, 0), s);
            for (var i = 0; i < 40; i++) { var z = i < 16 ? R(78, 105) : R(2, 47); var x = i < 16 ? R(-7, 14) : PathX(z) + (i % 3 == 0 ? R(1.8f, 3.4f) : -R(1.8f, 4.6f)); Near(x, z, out _, out var d, out _); if (d < 1.7f || z > 93 && z < 99.6f && Mathf.Abs(x) < 8 || InGap(z, .8f) || Mathf.Abs(z - Ledge) < 1 || Inland(x, z) < 1.2f) continue; Kit.Piece("garden_ruins", "block" + r.Next(5), g, X(x, H(x, z) + R(-.06f, .1f), z), Quaternion.Euler(R(-22, 22), R(0, 360), R(-22, 22)), R(.7f, 1.3f)); }
            { var arch = Kit.Group("Old arch", g, X(0, Deck - .1f, 80.6f)); foreach (var p in Kit.Set("gateway").pieces) if (Mathf.Abs(p.mesh.bounds.center.x) < 6.2f) Kit.Piece(p, arch, true); }
            { var mats = new[] { Setup.Get("Tree/Bark"), Setup.Get("Tree/Amber") }; var i = 0; foreach (var (x, z, k, sc) in new[] { (-6.2f, 6.5f, 0, .9f), (-7.4f, 19.0f, 1, 1f), (-6.4f, 30f, 2, .85f), (-7.6f, 43f, 0, 1f), (-7.4f, 83f, 1, 1f), (13.6f, 88.4f, 2, .8f), (-9.6f, 97f, 0, .9f), (10.4f, 103.6f, 1, .85f), (-15f, 14f, 2, 1.1f), (-17f, 33f, 1, 1.1f), (-15f, 90f, 2, 1f), (-24f, 24f, 0, 1.2f), (-14f, 116f, 1, 1f), (4f, 121f, 2, .9f), (15f, 126f, 0, 1f), (-23f, 48f, 2, 1.1f) }) { var o = Garden.Show("Tree " + i++, g, Garden.Trees[k], mats[0], false); o.GetComponent<MeshRenderer>().sharedMaterials = mats; o.transform.localPosition = X(x, H(x, z) - .12f, z); o.transform.localRotation = Quaternion.Euler(0, i * 77, 0); o.transform.localScale = Vector3.one * sc; } }
            // an old terrace wall to climb: three uneven courses of cut stone
            { var wall = new Masonry(77); for (var j = 0; j < 3; j++) for (var x = -7.4f + (j % 2) * .4f; x < 6.6f;) { var w = wall.R(.62f, 1.15f); var y = P[7].y + .20f + j * .43f; wall.Block(X(x + w / 2, y, Ledge + .20f - j * .03f + wall.R(-.035f, .035f)), X(w - .02f, .425f, .62f), Quaternion.Euler(wall.R(-2, 2), wall.R(-3, 3), wall.R(-1.5f, 1.5f)), .05f); x += w; } wall.Save(g, "terrace_wall", "Stone/Block"); var bc = new GameObject("Ledge").AddComponent<BoxCollider>(); bc.transform.SetParent(g, false); bc.transform.localPosition = X(-.4f, P[8].y - .72f, Ledge + .20f); bc.size = X(14, 1.44f, .62f); }
            foreach (var (x, y, z, s, k) in new[] { (-4.9f, 7.6f, 21.6f, 1.5f, 1), (-3.3f, 7.4f, 21.4f, 1.6f, 4), (-1.7f, 7.7f, 21.5f, 1.4f, 2), (-.2f, 7.5f, 21.5f, 1.6f, 5), (1.4f, 7.3f, 21.6f, 1.5f, 3) }) { var q = Kit.Scan("rock_moss_set_01", g, Vector3.zero, X(12 * k, x * 131, 9 * k), 1, "rock_moss_set_01_rock0" + k, false, .004f); Fit(q, s * 1.35f, X(x, y - .55f, z)); }
            { var bc = new GameObject("Wedged stones").AddComponent<BoxCollider>(); bc.transform.SetParent(g, false); bc.transform.localPosition = X(-1.6f, 7.85f, 21.5f); bc.size = X(9, 1, 2.6f); }
            // what is left of the castle on the headland
            void Fort(string piece, float x, float y, float z, float yaw, float s, float cut = 99, int seed = 0) { var o = Kit.Scan("modular_fort_01", g, X(x, y, z), X(0, yaw, 0), s, "modular_fort_01_" + piece, false, .004f); if (cut < 90) foreach (var f in o.GetComponentsInChildren<MeshFilter>()) { var m = Object.Instantiate(f.sharedMesh); var v = m.vertices; for (var q = 0; q < m.subMeshCount; q++) { var t = m.GetTriangles(q); var k = new List<int>(); for (var i = 0; i < t.Length; i += 3) { var c = (v[t[i]] + v[t[i + 1]] + v[t[i + 2]]) / 3; var a = Mathf.Atan2(c.z, c.x); if (c.y < cut + 4.5f * (Mathf.PerlinNoise(Mathf.Cos(a) * 1.4f + seed * 5 + 9, Mathf.Sin(a) * 1.4f + 9) - .5f) + 1.1f * (Rnd(Mathf.RoundToInt(c.x * 1.3f) + Mathf.RoundToInt(c.z * 1.3f) * 31, seed) - .5f)) { k.Add(t[i]); k.Add(t[i + 1]); k.Add(t[i + 2]); } } m.SetTriangles(k, q); } m.RecalculateBounds(); f.sharedMesh = TreeMaker.Save(m, "fort_" + piece + "_" + seed + "_" + f.name); } }
            Fort("tower_round", 22, Top - 3.4f, 109.5f, 40, .95f, 11.2f, 1); Fort("wall_thick_straight_02", 14.6f, Top - 3.2f, 108.2f, 90, .9f); Fort("tower_round", -20.5f, Top - .5f, 113, 200, 1.05f, 9.5f, 2); Fort("wall_thick_straight_01", -13.6f, Top - .6f, 109, 96, .9f); Fort("tower_round", 6.5f, Top + 9.6f, 125, 0, 1.0f, 12.2f, 3); Fort("wall_thin_straight_02", -6.5f, Top + 11.4f, 119, 84, .9f); Fort("wall_thin_gate_01", 26.4f, Top - 3.5f, 121.5f, 170, 1f); Fort("wall_thick_end_01", 25.6f, Top - 3.2f, 130, 12, 1f);
            for (var i = 0; i < 13; i++) { var a = (192 + i * 13.5f) * Mathf.Deg2Rad; var d = R(430, 760); Kit.Piece("mountainside", "mountainside@1", g, X(Mathf.Sin(a) * d - 60, -46, 40 + Mathf.Cos(a) * d), Quaternion.Euler(0, a * Mathf.Rad2Deg + R(-25, 25), 0), R(15, 24), false).GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; }
        }
        /// <summary>An unseen fence that keeps people on the way.</summary>
        static void Fence(Transform g, IList<Vector2> l)
        {
            var v = new List<Vector3>(); var t = new List<int>(); for (var i = 0; i < l.Count; i++) { v.Add(X(l[i].x, 2, l[i].y)); v.Add(X(l[i].x, 32, l[i].y)); if (i > 0) { var k = i * 2 - 2; t.AddRange(new[] { k, k + 1, k + 2, k + 2, k + 1, k + 3, k, k + 2, k + 1, k + 2, k + 3, k + 1 }); } }
            var o = new GameObject("Edge"); o.layer = 9; o.transform.SetParent(g, false); o.AddComponent<MeshCollider>().sharedMesh = Make("coast_fence_" + Mathf.RoundToInt(l[0].x * 10) + "_" + Mathf.RoundToInt(l[0].y) + "_" + Mathf.RoundToInt(l[1].x * 10), v, t);      // two of them begin at the same point: with one name the second would replace the first
        }
        /// <summary>Makes a rock as wide as wanted and puts its middle foot at a place.</summary>
        static void Fit(GameObject g, float wide, Vector3 foot)
        {
            Bounds Of() { var rs = g.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var q in rs) b.Encapsulate(q.bounds); return b; } var b0 = Of(); g.transform.localScale *= wide / Mathf.Max(b0.size.x, b0.size.z); var b1 = Of(); var p = g.transform.parent; g.transform.position += (p ? p.TransformPoint(foot) : foot) - X(b1.center.x, b1.min.y, b1.center.z);
        }
        public static Outside Put(out Transform land, out Transform hall)
        {
            Mats(); BridgeBuild.Mats(); edge = null; eds = null; if (Garden.Trees == null) Garden.Trees = new[] { TreeMaker.Grow("tree_a", 3, 8.5f), TreeMaker.Grow("tree_b", 11, 7f, 7, 38), TreeMaker.Grow("tree_c", 29, 10f, 7, 31, 1.15f) };
            var root = Kit.Group("Outside", null, X(0, 0, B)); var o = root.gameObject.AddComponent<Outside>(); land = Kit.Group("Hillside", root); hall = Kit.Group("Golden hall", root); var r = new System.Random(4); Coast(land); bool Over(float x, float z) => z > Wall + .1f && z < Hall + .2f && Mathf.Abs(x) < 3.1f && H(x, z) < Top + 6.8f;
            Garden.Show("Ground", land, Garden.Sheet("outside_ground", -34, 38, -14, 140, .4f, H, (x, z) => Inland(x, z) > .1f && !Over(x, z), (x, z) => .4f), Setup.Get("Stone/GardenGround"), true); float Cob(float x, float z) { Near(x, z, out _, out var d, out _); return 1 - S(.8f, 1.5f, d + N(x, z, 1.3f) * .5f + (Pn(x * .5f, z * .5f) - .5f) * .9f); }
            // the ground is drawn in steps of .4 m: where it bends, its corners would stick through the finer path. Half the displacement, or the lowest stones sink under the ground
            float Drawn(float x, float z) { const float st = .4f; float i = Mathf.Floor((x + 34) / st), j = Mathf.Floor((z + 14) / st), x0 = -34 + i * st, z0 = -14 + j * st, u = (x - x0) / st, w = (z - z0) / st, a = H(x0, z0), b = H(x0 + st, z0), c = H(x0, z0 + st), d = H(x0 + st, z0 + st); return u + w < 1 ? a + (b - a) * u + (c - a) * w : d + (c - d) * (1 - u) + (b - d) * (1 - w); }
            Garden.Show("Path", land, Garden.Sheet("outside_path", -4, 4, -8, 93.4f, .11f, (x, z) => Mathf.Max(H(x, z), Drawn(x, z)) + Mathf.Lerp(-.12f, .05f, Cob(x, z)), (x, z) => Cob(x, z) > .02f && !InGap(z, .05f) && Mathf.Abs(z - Ledge) > .55f && Inland(x, z) > 1.0f, (x, z) => .5f * Cob(x, z)), Setup.Get("Stone/Cobbles"), false);
            for (var i = 0; i < 10; i++) Box("Step " + i, land, -7.2f, 7.2f, 14.4f, 15 + (i + 1) * .18f, 94 + i * .5f, 94 + (i + 1) * .5f + (i == 9 ? .3f : .02f), Setup.Get("Stone/Slab")); Box("Terrace", land, -9, 9, Top - .5f, Top + .012f, 99.2f, Wall + .5f, Setup.Get("Stone/Floor"));
            { var pr = new GameObject("Slope reflections").AddComponent<ReflectionProbe>(); pr.transform.SetParent(land, false); pr.transform.localPosition = X(3, 22, 40); pr.size = X(80, 90, 240); pr.center = X(0, 0, 20); pr.resolution = 256; pr.hdr = true; pr.farClipPlane = 900; pr.importance = 3; pr.clearFlags = ReflectionProbeClearFlags.Skybox; }
            var front = Kit.Group("Front whole", root); o.frontWhole = front.gameObject; RuinedWall(front, o); GoldenHall(hall, front); Rocks(land); Court(land, front, o); Gallery(hall, front); Stage(root, land, hall, o); Life(land);
            { var g = Kit.Group("Way over", land, X(-BridgeBuild.X, Deck - BridgeBuild.Y, Bridge0 - BridgeBuild.Z)); o.bridge = BridgeBuild.Bridge(g); }
            bool Free(float x, float z, float w) { Near(x, z, out _, out var d, out _); return Off(x, z, d) > w * .9f && z < 92 && Inland(x, z) > .5f && !InGap(z, .8f); }
            Garden.Blades(land, new System.Random(17), "outside_blades_", -12, 18, -13, 108, H, (x, z, w) => { Near(x, z, out _, out var d, out _); return d > w * .72f - .1f && (d < 9 || Mathf.PerlinNoise(x, z) > .5f) && Inland(x, z) > .12f && Mathf.Abs(z - Ledge) > .62f && !(z > 93.6f && Mathf.Abs(x) < 9.2f); });
            Garden.Plants(land, r, "outside_", .8f, -12, 14, -12, 92, H, Free);
            { var l = Edge(); var a = l.FindIndex(q => q.y > -13); var b = l.FindIndex(q => q.y > 49.8f); var right = new List<Vector2> { new(-9, -11.5f), new(l[a].x, -11.5f) }; for (var i = a; i < b; i += 2) { var e = (l[i + 1] - l[i - 1]).normalized; if (l[i].x < 4.7f && l[i].y > 19 && l[i].y < 24) continue; right.Add(l[i] + new Vector2(-e.y, e.x) * .6f); } right.Add(new Vector2(1.95f, 50.6f)); Fence(root, right); Fence(root, new List<Vector2> { new(-9, -11.5f), new(-7, -4), new(-5.6f, 6), new(-5, 14), new(-4.6f, 24), new(-5.2f, 34), new(-5, 44), new(-3.4f, 49), new(-1.95f, 50.6f) }); Fence(root, new List<Vector2> { new(1.95f, 75), new(2.4f, 77), new(4.6f, 81), new(8.8f, 86), new(9.2f, 107) }); Fence(root, new List<Vector2> { new(-1.95f, 75), new(-2.4f, 77), new(-5, 81), new(-7.6f, 86), new(-9, 93), new(-9, 107) }); }
            o.swirl = FlightBuild.Old(root, .95f, 14); o.swirlAt = X(0, Top + 1.45f, Wall - .15f); o.swirl.transform.localPosition = o.swirlAt; o.start = X(1.2f, H(1.2f, -1.5f) + .05f, -1.5f); o.startYaw = 12; o.inside = X(-.5f, Top + .05f, Hall + .9f); o.insideProf = X(.75f, Top + .02f, Hall + 1.3f);
            Physics.SyncTransforms(); return o;
        }
        public static Grade.G Look() { var g = Garden.Look(); g.exposure = .48f; g.shade = 1.6f; g.bloomMost = 6;      // or the sun on polished brass shines like a lamp
            g.temp = -9; g.saturation = -6; g.analyticMax = 120; g.baseH = 0; g.maxH = 30; g.shadows = C(1.22f, 1.32f, 1.42f); g.contrast = 6; return g; }
        public static Grade.G HallLook() { var g = PassageBuild.Look(); g.bloomMost = 8; g.exposure = .89f; g.temp = -3; g.density = .016f; g.baseH = Top - 1; g.maxH = Top + 14; g.bloom = .41f; g.farColor = C(.20f, .13f, .05f); g.shadows = C(1.02f, .98f, .92f); return g; }
        public static Light Sun() { var s = Garden.Sun(); s.transform.rotation = SunTurn; s.color = C(1f, .84f, .62f); RenderSettings.skybox = Setup.Get("Fx/CoastSky"); return s; }
        /// <summary>Only this place, for quick looks.</summary>
        public static string Try() { UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single); Chapter.Mats(); Put(out _, out _); Sun(); Grade.Put("Outside", Look()); RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Garden.Sky; RenderSettings.ambientEquatorColor = Garden.Mid; RenderSettings.ambientGroundColor = Garden.Low; RenderSettings.reflectionIntensity = .9f; return "outside up"; }
    }
}
