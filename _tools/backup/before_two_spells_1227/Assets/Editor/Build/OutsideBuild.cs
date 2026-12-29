using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    /// <summary>The mountainside below the ruins: a path that turns and climbs, a wall of black glass, broad stairs, a ruined wall, and the golden hall behind it.</summary>
    public static partial class OutsideBuild
    {
        static Color C(float r, float g, float b, float a = 1) => new Color(r, g, b, a); static Vector3 X(float x, float y, float z) => new Vector3(x, y, z);
        public const float B = -600, Top = 16.8f, Glass = 84, Wall = 106, Hall = 108.2f, End = 134, Half = 6.6f;
        // where the path goes; two points one above the other are a ledge to climb
        static readonly Vector3[] P = { X(0, 3.3f, -4), X(0, 3.4f, 7), X(4, 3.9f, 13), X(12, 4.7f, 18), X(15, 5.3f, 24), X(10, 6.2f, 30.5f), X(6.4f, 6.5f, 32.6f), X(6.3f, 7.75f, 32.65f), X(-6, 8.6f, 37.5f), X(-14.5f, 9.7f, 43), X(-13, 10.5f, 49.5f), X(-6.4f, 10.9f, 52.6f), X(-6.3f, 12.3f, 52.65f), X(6, 13.1f, 58), X(13.5f, 13.7f, 64), X(12, 14.2f, 71), X(3, 14.8f, 77.5f), X(0, 14.95f, 82), X(0, 15, 94), X(0, Top, 99), X(0, Top, 110) };
        static float S(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
        static float N(float x, float z, float f) => Mathf.PerlinNoise(x * f + 131.7f, z * f + 211.3f) - .5f;
        static void Near(float x, float z, out float y, out float d, out float wide)
        {
            float best = 1e9f, sum = 0, all = 0; y = 0; for (var i = 0; i + 1 < P.Length; i++) { var a = P[i]; var e = P[i + 1] - a; var l = e.x * e.x + e.z * e.z; if (l < .02f) continue; var t = Mathf.Clamp01(((x - a.x) * e.x + (z - a.z) * e.z) / l); var qx = a.x + e.x * t - x; var qz = a.z + e.z * t - z; var q = Mathf.Sqrt(qx * qx + qz * qz); var yy = a.y + e.y * t; if (q < best) { best = q; y = yy; } var w = 1 / (q * q * q + .05f); sum += yy * w; all += w; }
            d = best; wide = sum / all;
        }
        /// <summary>How far outside of the walkable part a point is.</summary>
        static float Off(float x, float z, float d) => d - 6.2f * S(85.5f, 88.5f, z) - 3.4f * (1 - S(4, 9, z)) * S(-9, -5, z);
        public static float H(float x, float z)
        {
            Near(x, z, out var y, out var d0, out var w); var d = Off(x, z, d0); var ax = Mathf.Abs(x); y = Mathf.Lerp(y, w, S(2.6f, 5, d)); if (z > 93.6f && z < 99.4f && d < 2.6f) y -= .16f;
            var rough = (N(x, z, .21f) * .8f + N(x, z, .73f) * .24f) * S(1.3f, 3.4f, d); var outer = z < 82 ? S(11, 16, ax) * S(2, 4, d) : 0; var bank = (3.5f + 3.0f * N(x, z, .09f) + 1.6f * N(x, z, .31f)) * S(2.1f, 4.1f, d) * (1 - outer); var h = y + rough + bank + S(4.5f, 11, d) * 2.4f * (1 - outer);
            h += S(83, 87, z) * S(2.6f, 5, d) * (6 + 5 * N(x, z, .12f)); if (z > Wall + .6f) h = Mathf.Lerp(h, Top + 13 + 3 * N(x, z, .1f), S(Wall + .5f, Wall + 1.5f, z)); if (z > 92 && z < Wall + 1 && d0 < 10) h = Mathf.Min(h, Mathf.Lerp(y, h, S(8.7f, 10.2f, d0)));
            // the valley: everything falls away on the outer side of the turnings and below the place where they landed
            h -= (S(20, 25, ax) * (1 - S(80, 86, z)) + S(-9.5f, -13, z)) * 46; return h;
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
            GameObject Pane(string n, float z, bool back, Material m) { var pv = new List<Vector3>(); var pt = new List<int>(); var mx = Mathf.RoundToInt(2 * ArchW / .1f) + 2; var my = 58; for (var j = 0; j <= my; j++) for (var i = 0; i <= mx; i++) pv.Add(X(-ArchW - .1f + i * .1f, j * .1f - .1f, 0)); for (var j = 0; j < my; j++) for (var i = 0; i < mx; i++) { if (Arch(-ArchW - .1f + (i + .5f) * .1f, (j + .5f) * .1f - .1f) > .08f) continue; var k = j * (mx + 1) + i; pt.AddRange(back ? new[] { k, k + 1, k + mx + 1, k + 1, k + mx + 2, k + mx + 1 } : new[] { k, k + mx + 1, k + 1, k + 1, k + mx + 1, k + mx + 2 }); } var q = Garden.Show(n, g, Make("outside_" + n.Replace(' ', '_').ToLower(), pv, pt), m, false); q.transform.localPosition = X(0, Top, z); return q; }
            o.panel = Pane("Hidden way", Wall + .60f, false, Setup.Get("Stone/Clearing")).GetComponent<Renderer>(); Pane("Hidden way back", Wall + .66f, true, Setup.Get("Stone/Clearing"));
            var bl = new GameObject("Closed way in").AddComponent<BoxCollider>(); bl.gameObject.layer = 9; bl.transform.SetParent(g, false); bl.transform.localPosition = X(0, Top + 3, Wall + .75f); bl.size = X(5, 7, .3f); o.panelBlock = bl;
            var dark = Setup.Get("Stone/HallGold"); Box("Jamb left", g, -3, -ArchW, Top - .3f, Top + 7, Wall + .67f, Hall, dark); Box("Jamb right", g, ArchW, 3, Top - .3f, Top + 7, Wall + .67f, Hall, dark); Box("Jamb top", g, -3, 3, Top + Spring + 2.35f, Top + 7, Wall + .67f, Hall, dark, false); Box("Earth above", g, -3.4f, 3.4f, Top + 6.7f, Top + 10.5f, Wall + .70f, Wall + .95f, Setup.Get("Stone/GardenGround"), false);
        }
        static void GoldenHall(Transform g, Outside o)
        {
            var gold = Setup.Get("Prop/Gold"); var stone = Setup.Get("Stone/HallGold"); var floor = Setup.Get("Stone/HallFloor"); const float Y = Top, Sp = 5.2f; Box("Hall floor", g, -Half - .4f, Half + .4f, Y - .4f, Y, Wall + .3f, End + 3, floor); Box("Hall left", g, -Half - .5f, -Half, Y, Y + Sp, Hall, End, stone); Box("Hall right", g, Half, Half + .5f, Y, Y + Sp, Hall, End, stone);
            Box("Front left", g, -Half, -3, Y, Y + 12, Hall - .4f, Hall, stone); Box("Front right", g, 3, Half, Y, Y + 12, Hall - .4f, Hall, stone); Box("Front top", g, -3, 3, Y + 6.9f, Y + 12, Hall - .4f, Hall, stone, false); Box("End left", g, -Half, -1.9f, Y, Y + 12, End, End + .5f, stone); Box("End right", g, 1.9f, Half, Y, Y + 12, End, End + .5f, stone); Box("End top", g, -1.9f, 1.9f, Y + 4.4f, Y + 12, End, End + .5f, stone, false); Box("End dark", g, -2.4f, 2.4f, Y, Y + 5, End + 3, End + 3.2f, Setup.Get("Stone/Dark"));
            // the vault, with golden ribs
            Mesh Vault(string n, float r, float z0, float z1, bool rib) { var v = new List<Vector3>(); var t = new List<int>(); const int k = 40; for (var i = 0; i <= k; i++) { var a = Mathf.PI * i / k; var c = Mathf.Cos(a); var s = Mathf.Sin(a); v.Add(X(c * r, s * r * .86f, z0)); v.Add(X(c * r, s * r * .86f, z1)); } for (var i = 0; i < k; i++) { var q = i * 2; t.AddRange(rib ? new[] { q, q + 2, q + 1, q + 1, q + 2, q + 3 } : new[] { q, q + 1, q + 2, q + 1, q + 3, q + 2 }); } if (rib) { var b = v.Count; for (var i = 0; i <= k; i++) { var a = Mathf.PI * i / k; foreach (var z in new[] { z0, z1 }) foreach (var rr in new[] { r, r + .5f }) v.Add(X(Mathf.Cos(a) * rr, Mathf.Sin(a) * rr * .86f, z)); } for (var i = 0; i < k; i++) { var q = b + i * 4; t.AddRange(new[] { q, q + 1, q + 4, q + 4, q + 1, q + 5, q + 2, q + 6, q + 3, q + 3, q + 6, q + 7 }); } } return Make(n, v, t); }
            var va = Garden.Show("Vault", g, Vault("outside_vault", Half + .05f, Hall - .2f, End + .2f, false), stone, false); va.transform.localPosition = X(0, Y + Sp, 0); var ri = Vault("outside_rib", Half - .28f, -.22f, .22f, true); var col = Turned("outside_column", (0, .52f), (.16f, .52f), (.20f, .44f), (.34f, .46f), (.42f, .36f), (.6f, .32f), (3.9f, .27f), (4.0f, .33f), (4.08f, .33f), (4.14f, .27f), (4.5f, .46f), (4.62f, .52f), (4.8f, .52f)); var ring = Turned("outside_ring", (0, .34f), (.05f, .37f), (.12f, .37f), (.17f, .33f));
            for (var i = 0; i < 6; i++) { var z = Hall + 1.6f + i * 4.55f; var q = Garden.Show("Rib " + i, g, ri, gold, false); q.transform.localPosition = X(0, Y + Sp, z); foreach (var s in new[] { -1, 1 }) { var c = Garden.Show("Column", g, col, i % 2 == 0 ? gold : stone, false); c.transform.localPosition = X(s * 4.35f, Y, z); var cc = c.AddComponent<CapsuleCollider>(); cc.radius = .5f; cc.height = 5; cc.center = X(0, 2.4f, 0); foreach (var y in new[] { .72f, 2.1f, 3.5f }) { var e = Garden.Show("Ring", g, ring, gold, false); e.transform.localPosition = X(s * 4.35f, Y + y, z); } Box("Beam " + i + (s < 0 ? "l" : "r"), g, s < 0 ? -Half : 4.0f, s < 0 ? -4.0f : Half, Y + 4.8f, Y + 5.2f, z - .24f, z + .24f, gold, false); } }
            foreach (var s in new[] { -1, 1 }) { Box("Cornice " + s, g, s < 0 ? -Half : Half - .22f, s < 0 ? -Half + .22f : Half, Y + Sp - .2f, Y + Sp + .12f, Hall, End, gold, false); Box("Skirting " + s, g, s < 0 ? -Half : Half - .12f, s < 0 ? -Half + .12f : Half, Y, Y + .34f, Hall, End, gold, false); }
            // The floor inlay is baked with the gallery trim.
            // what was left here: statues between the columns, chests, vessels, light that never went out
            for (var i = 0; i < 5; i++) foreach (var s in new[] { -1, 1 }) { var z = Hall + 3.9f + i * 4.55f; var at = X(s * 5.55f, Y, z); if (i % 2 == 0) { Box("Plinth " + i + s, g, at.x - .55f, at.x + .55f, Y, Y + .7f, z - .55f, z + .55f, gold); Kit.Scan(i == 2 ? "horse_statue_01" : "gothic_statue", g, at + Vector3.up * .7f, X(0, s > 0 ? -90 : 90, 0), i == 2 ? 1.7f : 1.15f, null, false); } else { if (s * (i - 2) > 0) { var ch = Kit.Group("Chest", g, at); ch.localRotation = Quaternion.Euler(0, s > 0 ? -90 : 90, 0); Kit.All("treasure_chest", ch); } else Kit.Scan("brass_vase_01", g, at, Vector3.zero, 2.6f, null, false); Chapter.Candles(g, at + X(-s * .2f, 0, 1.0f), "brass_candleholder_03", 2.4f); } }
            for (var i = 0; i < 3; i++) { var z = Hall + 5.6f + i * 7.6f; Kit.Lamp("Hall light " + i, g, X(0, Y + 6.3f, z), C(1f, .82f, .56f), 15, 13, i == 1, .4f); Kit.Scan("lantern_chandelier_01", g, X(0, Y + 7.0f, z), Vector3.zero, 1.5f, null, false); }
            var door = Kit.Group("Way on", g, X(0, Y, End + .2f)); Kit.Scan("large_castle_door", door, Vector3.zero, X(0, 180, 0), 1.6f, "large_castle_door_frame", false); o.exitZ = End + .5f;
            var pr = new GameObject("Golden reflections").AddComponent<ReflectionProbe>(); pr.transform.SetParent(g, false); pr.transform.localPosition = X(0, Y + 2.6f, (Hall + End) / 2); pr.size = X(2 * Half + 1, 13, End - Hall + 4); pr.center = X(0, 3, 0); pr.resolution = 256; pr.hdr = true; pr.importance = 4; pr.boxProjection = true;
        }
        /// <summary>Rock faces along the uphill sides, blocks and broken walls, plants, and far mountains.</summary>
        static void Rocks(Transform g)
        {
            var r = new System.Random(21); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); var n = 0; var ids = new[] { "rock_face_01", "rock_face_02", "namaqualand_cliff_02", "namaqualand_cliff_01" }; var put = new List<Vector2>();
            for (var i = 0; i + 1 < P.Length - 3; i++) { var a = P[i]; var e = P[i + 1] - a; var l = new Vector2(e.x, e.z).magnitude; if (l < 1) continue; var u = X(e.x / l, 0, e.z / l); var side = X(u.z, 0, -u.x); for (var s = 1.5f; s < l; s += 3.6f) foreach (var q in new[] { -1, 1 }) { var at = a + X(u.x, 0, u.z) * s + side * (q * R(3.3f, 3.8f)); Near(at.x, at.z, out var y, out var d, out _); if (d < 3 || Mathf.Abs(at.x) > 15.5f || at.z < -4 || at.z > 81 || H(at.x, at.z) - y < 2 || put.Any(k => (k - new Vector2(at.x, at.z)).magnitude < 3.1f)) continue; put.Add(new Vector2(at.x, at.z)); var id = ids[r.Next(ids.Length)]; var face = Kit.Scan(id, g, Vector3.zero, X(0, Mathf.Atan2(-side.x * q, -side.z * q) * Mathf.Rad2Deg + 180 + R(-18, 18), 0), 1, null, false, .006f); Fit(face, R(4.6f, 6.4f), X(at.x, y - .5f, at.z)); n++; } }
            // both sides of the black glass and of the court
            foreach (var (x, z, yaw, wide) in new[] { (-7.6f, 84.4f, 0f, 7.5f), (7.6f, 84.4f, 0f, 7.5f), (-10.4f, 90f, 90f, 7f), (10.4f, 90f, -90f, 7f), (-10.8f, 96.5f, 90f, 7f), (10.8f, 96.5f, -90f, 7f), (-11f, 103f, 90f, 7f), (11f, 103f, -90f, 7f) }) { var f = Kit.Scan(ids[n++ % 4], g, Vector3.zero, X(0, yaw + (yaw == 0 ? 0 : 180), 0), 1, null, true, .006f); Fit(f, wide, X(x, 14.4f, z)); }
            foreach (var (x, z, s) in new[] { (-3.4f, 3.5f, 1f), (3.9f, 5.2f, 1.2f), (13.2f, 20f, .9f), (-10.6f, 40.2f, 1.1f), (9.7f, 61.6f, 1.2f), (-5f, 90f, .9f), (5.6f, 92.4f, 1f), (-6.6f, 101f, 1.1f) }) Kit.Scan("rock_moss_set_01", g, X(x, H(x, z) - .2f * s, z), X(0, x * 91, 0), s, "rock_moss_set_01_rock0" + (1 + n++ % 6), true, .004f);
            foreach (var (k, x, z, yaw, s) in new[] { ("ruin0", -11.8f, 46f, 60f, 1.2f), ("ruin2", 16.2f, 22.5f, -30f, 1f), ("ruin1", 10.6f, 67.5f, 120f, 1.1f), ("ruin0", -6.6f, 89f, 80f, 1.2f), ("ruin2", 6.4f, 96f, -75f, 1.2f), ("ruin1", -6.2f, 102.6f, 20f, 1f) }) Kit.Piece("garden_ruins", k, g, X(x, H(x, z) - .12f, z), Quaternion.Euler(0, yaw, 0), s);
            for (var i = 0; i < 26; i++) { var z = i < 10 ? R(86, 105) : R(4, 82); Near(0, z, out _, out _, out _); var x = i < 10 ? R(-7, 7) : R(-15, 15); Near(x, z, out _, out var d, out _); if (i >= 10 && (d < 1.6f || d > 3) || i < 10 && Mathf.Abs(x) < 2.2f || z > 93 && z < 99.6f) continue; Kit.Piece("garden_ruins", "block" + r.Next(5), g, X(x, H(x, z) + R(-.04f, .1f), z), Quaternion.Euler(R(-22, 22), R(0, 360), R(-22, 22)), R(.8f, 1.3f)); }
            // what is left of the outer walls: an arch over the path, more broken walls, and trees on the banks
            { var a = X(7.4f, 0, 74.3f); var u = U.Flat(P[16] - P[15]).normalized; Near(a.x, a.z, out var ay, out _, out _); var arch = Kit.Group("Old arch", g, X(a.x, ay - .15f, a.z)); arch.localRotation = Quaternion.LookRotation(u); foreach (var p in Kit.Set("gateway").pieces) if (Mathf.Abs(p.mesh.bounds.center.x) < 6.2f) Kit.Piece(p, arch, true); }
            { var mats = new[] { Setup.Get("Tree/Bark"), Setup.Get("Tree/Amber") }; var i = 0; foreach (var (x, z, k, sc) in new[] { (-6.4f, 3f, 0, .9f), (6.6f, 6.5f, 1, .95f), (3.6f, 22.5f, 2, .8f), (15.8f, 34f, 0, .9f), (-1.2f, 43.5f, 1, 1f), (-15.6f, 36.5f, 2, .8f), (-1.8f, 62f, 0, .95f), (16.8f, 56f, 1, .9f), (4.2f, 67.5f, 2, .75f), (-6.2f, 74.5f, 1, .95f), (-8.2f, 98f, 0, .8f), (8.6f, 101.5f, 1, .8f) }) { var o = Garden.Show("Tree " + i++, g, Garden.Trees[k], mats[0], false); o.GetComponent<MeshRenderer>().sharedMaterials = mats; o.transform.localPosition = X(x, H(x, z) - .1f, z); o.transform.localRotation = Quaternion.Euler(0, i * 77, 0); o.transform.localScale = Vector3.one * sc; } }
            // edges of the ledges, so that they read as something to climb
            foreach (var (a, dir) in new[] { (P[7], P[8] - P[7]), (P[12], P[13] - P[12]) }) { var u = U.Flat(dir).normalized; var side = X(u.z, 0, -u.x); for (var i = -2; i <= 2; i++) { var q = a + side * (i * .98f) + u * .16f; var b = Kit.Piece("garden_ruins", "block" + (i + 7) % 5, g, Vector3.zero, Quaternion.identity, 1, true); b.name = "Ledge"; var m = b.GetComponent<MeshFilter>().sharedMesh.bounds; b.transform.localScale = X(1.02f / m.size.x, .42f / m.size.y, .62f / m.size.z); b.transform.localRotation = Quaternion.LookRotation(u); b.transform.localPosition = q + Vector3.down * .20f - b.transform.localRotation * Vector3.Scale(m.center, b.transform.localScale); } }
            for (var i = 0; i < 17; i++) { var a = (90 + i * 11.5f) * Mathf.Deg2Rad; var d = R(420, 900); Kit.Piece("mountainside", "mountainside@1", g, X(Mathf.Sin(a) * d, -130, 30 + Mathf.Cos(a) * d), Quaternion.Euler(0, a * Mathf.Rad2Deg + R(-25, 25), 0), R(14, 25), false).GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; }
            foreach (var (x, z, yaw, s) in new[] { (0f, 150f, 180f, 5.5f), (-42f, 118f, 150f, 5.5f), (42f, 118f, 210f, 5.5f), (-64f, 62f, 120f, 5f), (66f, 60f, 240f, 5f) }) Kit.Piece("mountainside", "mountainside@1", g, X(x, 2, z), Quaternion.Euler(0, yaw + 180, 0), s, false).GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        }
        /// <summary>Makes a rock as wide as wanted and puts its middle foot at a place.</summary>
        static void Fit(GameObject g, float wide, Vector3 foot)
        {
            Bounds Of() { var rs = g.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var q in rs) b.Encapsulate(q.bounds); return b; } var b0 = Of(); g.transform.localScale *= wide / Mathf.Max(b0.size.x, b0.size.z); var b1 = Of(); var p = g.transform.parent; g.transform.position += (p ? p.TransformPoint(foot) : foot) - X(b1.center.x, b1.min.y, b1.center.z);
        }
        public static Outside Put(out Transform land, out Transform hall)
        {
            Mats(); var root = Kit.Group("Outside", null, X(0, 0, B)); var o = root.gameObject.AddComponent<Outside>(); land = Kit.Group("Hillside", root); hall = Kit.Group("Golden hall", root); var r = new System.Random(4);
            Garden.Show("Ground", land, Garden.Sheet("outside_ground", -30, 30, -16, 122, .4f, H, (x, z) => !(z > Wall + .1f && z < Hall + .2f && Mathf.Abs(x) < 3.1f && H(x, z) < Top + 6.8f), (x, z) => .4f), Setup.Get("Stone/GardenGround"), true);
            Garden.Show("Path", land, Garden.Sheet("outside_path", -17, 17, -6, 93.4f, .11f, (x, z) => { Near(x, z, out _, out var d, out _); return H(x, z) + Mathf.Lerp(-.12f, .045f, 1 - S(.9f, 1.55f, d + N(x, z, 1.3f) * .5f)); }, (x, z) => { Near(x, z, out _, out var d, out _); return d < 1.7f; }, (x, z) => { Near(x, z, out _, out var d, out _); return 1 - S(.9f, 1.55f, d + N(x, z, 1.3f) * .5f); }), Setup.Get("Stone/Cobbles"), false);
            for (var i = 0; i < 10; i++) Box("Step " + i, land, -7.2f, 7.2f, 14.4f, 15 + (i + 1) * .18f, 94 + i * .5f, 94 + (i + 1) * .5f + (i == 9 ? .3f : .02f), Setup.Get("Stone/Slab")); Box("Terrace", land, -9, 9, Top - .5f, Top + .012f, 99.2f, Wall + .5f, Setup.Get("Stone/Floor"));
            { var pr = new GameObject("Slope reflections").AddComponent<ReflectionProbe>(); pr.transform.SetParent(land, false); pr.transform.localPosition = X(0, 19, 60); pr.size = X(60, 60, 130); pr.center = X(0, 0, -10); pr.resolution = 256; pr.hdr = true; pr.farClipPlane = 900; pr.importance = 3; pr.clearFlags = ReflectionProbeClearFlags.Skybox; }
            RuinedWall(land, o); GlassWall(land, o); GoldenHall(hall, o); Rocks(land);
            Court(land); Gallery(hall);
            bool Free(float x, float z, float w) { Near(x, z, out _, out var d, out _); return Off(x, z, d) > w * .9f && z < 92; }
            Garden.Blades(land, new System.Random(17), "outside_blades_", -18, 18, -6, 93, H, (x, z, w) => { Near(x, z, out _, out var d, out _); return d > w - .1f && d < 7.5f; });
            Banks(land); // Needs the grass cells in place before assigning their distance limits.
            Garden.Plants(land, r, "outside_", .55f, -18, 18, -7, 92, H, Free);
            void Stop(Vector3 p, Vector3 s) { var b = new GameObject("Edge").AddComponent<BoxCollider>(); b.gameObject.layer = 9; b.transform.SetParent(root, false); b.transform.localPosition = p; b.size = s; } Stop(X(-20, 14, 36), X(1, 40, 100)); Stop(X(20, 14, 36), X(1, 40, 100)); Stop(X(0, 10, -9.2f), X(44, 30, 1));
            o.swirl = FlightBuild.Old(root, .95f, 14); o.swirlAt = X(0, Top + 1.45f, Wall - .15f); o.swirl.transform.localPosition = o.swirlAt; o.start = X(-.6f, H(-.6f, -1.5f) + .05f, -1.5f); o.startYaw = 12; o.inside = X(-.5f, Top + .05f, Hall + .9f); o.insideProf = X(.75f, Top + .02f, Hall + 1.3f);
            Guide.Stop A(float x, float z, bool wait = false, float lx = 0, float ly = 0, float lz = 0) => new Guide.Stop { at = root.TransformPoint(x, 0, z), wait = wait, look = lz == 0 ? Vector3.zero : root.TransformPoint(lx, ly, lz) };
            o.way = new[] { A(.4f, 7), A(4.4f, 12.6f), A(11.8f, 17.4f), A(14.4f, 23.6f, true, 40, 2, 20), A(10, 30), A(6.9f, 32.3f), A(3.6f, 33.9f, true, 6.3f, 7.7f, 32.7f), A(-6, 37.2f), A(-13.8f, 43, true, -40, 6, 40), A(-12.6f, 49), A(-7.1f, 52.2f), A(-3.4f, 54.1f, true, -6.3f, 12.3f, 52.7f), A(6, 57.8f), A(13, 64, true, 40, 6, 62), A(11.6f, 70.6f), A(3.2f, 77), A(1.3f, 80.4f, true, 0, 16.8f, Glass), A(.9f, 87.5f), A(1.4f, 93.2f), A(1.6f, 100), A(1.9f, 103.2f, true, 0, Top + 1.5f, Wall) }; o.glassStop = 16; o.wallStop = 20;
            o.hallWay = new[] { A(.8f, Hall + 6), A(-.7f, Hall + 12, true, 0, Top + 6, Hall + 14), A(.5f, Hall + 19), A(.6f, End - 1.2f, true, 0, Top + 2, End + 2), A(0, End + 1.6f) }; Physics.SyncTransforms(); return o;
        }
        public static Grade.G Look() { var g = Garden.Look(); g.exposure = .48f; g.temp = -9; g.saturation = -6; g.analyticMax = 120; g.baseH = 0; g.maxH = 30; g.shadows = C(1.22f, 1.32f, 1.42f); g.contrast = 6; return g; }
        public static Grade.G HallLook() { var g = PassageBuild.Look(); g.exposure = .89f; g.temp = -3; g.density = .016f; g.baseH = Top - 1; g.maxH = Top + 14; g.bloom = .41f; g.farColor = C(.20f, .13f, .05f); g.shadows = C(1.02f, .98f, .92f); return g; }
        /// <summary>Only this place, for quick looks.</summary>
        public static string Try() { UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single); Chapter.Mats(); Put(out _, out _); Garden.Sun(); Grade.Put("Outside", Look()); RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Garden.Sky; RenderSettings.ambientEquatorColor = Garden.Mid; RenderSettings.ambientGroundColor = Garden.Low; RenderSettings.reflectionIntensity = .9f; return "outside up"; }
    }
}
