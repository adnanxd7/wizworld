using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    /// <summary>The second layer of a place: hanging lights, furniture, roots, plants and signs that somebody lived here.</summary>
    public static class Dress
    {
        static Color C(float r, float g, float b) => new Color(r, g, b); static readonly Color Warm = C(1f, .74f, .48f); const int Solid = ~(1 << 2 | 1 << 4 | 1 << 8 | 1 << 9);
        static System.Random r; static float R(float a, float b) => a + (float)r.NextDouble() * (b - a);
        static void Flame(Transform o, Vector3 at, Vector3 size) { var f = new GameObject("Flame"); f.transform.SetParent(o, false); f.transform.localPosition = at; f.transform.localScale = size; f.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Academy/Art/Fx/FlameCards.asset"); var q = f.AddComponent<MeshRenderer>(); q.sharedMaterial = Setup.Get("Fx/Flame"); q.shadowCastingMode = ShadowCastingMode.Off; }
        static void Light(Transform o, Vector3 at, float power, float range, float fog = .5f) { var l = Kit.Lamp("Warm light", o, at, Warm, power, range, false, fog); l.gameObject.AddComponent<Flicker>().power = power; }
        static bool Floor(float x, float z, float from, out RaycastHit h) => Physics.Raycast(new Vector3(x, from, z), Vector3.down, out h, 12, Solid, QueryTriggerInteraction.Ignore) && h.normal.y > .75f;
        static GameObject Put(string id, Transform g, Vector3 p, Vector3 e, float s, string piece = null, bool solid = false, bool shadows = true, float far = .012f) => Kit.Scan(id, g, p, e, s, piece, solid, far, shadows);

        // ---------------------------------------------------------------- the cave
        static void Waymark(Transform g, float x, float z)
        {
            if (!Floor(x, z, 5, out var h)) return; var o = Kit.Group("Waymark", g, h.point); var stone = Put("rock_moss_set_01", o, new Vector3(0, -.10f, 0), new Vector3(0, x * 50, 0), .62f, "rock_moss_set_01_rock0" + (1 + Mathf.Abs((int)(x * 7)) % 6), true); Physics.SyncTransforms(); var y = Physics.Raycast(h.point + Vector3.up * 3, Vector3.down, out var t, 4, Solid) ? t.point.y - h.point.y : .4f;
            Put("wooden_lantern_01", o, new Vector3(0, y - .02f, 0), new Vector3(0, x * 90, 0), 1.35f, null, false, false); Flame(o, new Vector3(0, y + .10f, 0), Vector3.one * 2.2f); Light(o, new Vector3(0, y + 1.05f, 0), 3.6f, 9);
        }
        public static void Cave(Transform cave)
        {
            r = new System.Random(21); var g = Kit.Group("Second layer", cave);
            foreach (var (x, z) in new[] { (3.4f, -8.0f), (-3.2f, -1.0f), (-9.6f, -6.6f), (1.7f, 3.0f), (-2.6f, 8.6f), (2.5f, 13.2f), (-6.3f, 21.6f), (4.6f, 22.4f) }) Waymark(g, x, z);
            // an old camp beside the path
            { const float cx = 5.0f, cz = 9.4f; if (Floor(cx, cz, 5, out var h)) { var c = Kit.Group("Old camp", g, h.point); Put("stone_fire_pit", c, new Vector3(0, -.06f, 0), Vector3.zero, 1.1f, null, true); Flame(c, new Vector3(0, .10f, 0), new Vector3(9, 11, 9)); Flame(c, new Vector3(.18f, .06f, .10f), new Vector3(6, 7, 6)); Flame(c, new Vector3(-.16f, .06f, -.12f), new Vector3(6, 8, 6)); Light(c, new Vector3(0, 1.4f, 0), 20, 13, .7f);
                void On(string id, float x, float z, Vector3 e, float s, string piece = null, float up = 0) { if (Floor(cx + x, cz + z, 5, out var q)) Put(id, g, q.point + Vector3.up * (up - .02f), e, s, piece, true); }
                On("tree_stump_01", 1.9f, .4f, new Vector3(0, 40, 0), .8f); On("wine_barrel_01", 1.6f, 2.0f, new Vector3(0, 70, 0), 1); On("wooden_barrels_01", 2.4f, 1.7f, new Vector3(0, 10, 0), 1, "wooden_barrels_01_barrel01"); On("wooden_barrels_01", 1.0f, 2.5f, new Vector3(0, 80, 0), 1, "wooden_barrels_01_barrel02"); } }
            // the academy's colours beside its old gateway
            Banner(g, new Vector3(-4.1f, 5.6f, 20), Vector3.forward, 1.35f, 0); Banner(g, new Vector3(4.1f, 5.6f, 20), Vector3.forward, 1.35f, 0);
            // green where light and water are
            foreach (var (cx, cz, m, sp) in new[] { (-9.2f, -14.8f, 12, 2.4f), (-3.0f, -8.2f, 8, 1.5f), (3.8f, -6.4f, 12, 1.8f), (-3.6f, .8f, 10, 1.6f), (-10.8f, -4.4f, 9, 1.8f), (3.0f, 4.8f, 12, 1.7f), (-3.6f, 10.4f, 12, 1.7f), (3.6f, 15.2f, 11, 1.7f), (-3.8f, 17.2f, 11, 1.5f), (4.0f, 20.8f, 11, 1.6f), (-4.0f, 23.4f, 8, 1.2f), (9.0f, 1.0f, 12, 2.6f), (9.4f, 14.0f, 10, 2.2f) }) Green(g, cx, cz, m, sp, 5, (x, z) => CaveBuild.Off(new Vector3(x, 0, z), CaveBuild.Path) > 1.25f && Vector2.Distance(new Vector2(x, z), new Vector2(-4.6f, -14.2f)) > 2.6f);
        }
        static void Green(Transform g, float cx, float cz, int m, float sp, float from, System.Func<float, float, bool> free, float size = 1)
        {
            for (var i = 0; i < m; i++)
            {
                var x = cx + R(-sp, sp); var z = cz + R(-sp, sp); if (free != null && !free(x, z)) continue; if (!Floor(x, z, from, out var h) || h.point.y < -1.7f) continue; var p = h.point - Vector3.up * .02f; var e = new Vector3(R(-7, 7), R(0, 360), R(-7, 7));
                switch (r.Next(6)) { case 0: Put("shrub_02", g, p - Vector3.up * .22f, e, size * R(.55f, .95f), "shrub_02_" + "abcd"[r.Next(4)], false, false); break; case 1: Put("anthurium_botany_01", g, p, e, size * R(1.0f, 1.8f), "anthurium_botany_01_" + "abc"[r.Next(3)], false, false); break; case 2: case 3: Put("calathea_orbifolia_01", g, p, e, size * R(1.0f, 1.9f), "calathea_orbifolia_01_" + "abc"[r.Next(3)], false, false); break; default: Put("fern_02", g, p, e, size * R(.8f, 1.6f), "fern_02_" + "abc"[r.Next(3)], false, false); break; }
            }
        }

        /// <summary>A long cloth with the academy's crest, hanging in soft folds from a rod against the wall found in a direction.</summary>
        public static void Banner(Transform g, Vector3 from, Vector3 dir, float s, int colour)
        {
            if (!Physics.Raycast(from, dir, out var h, 14, Solid)) { Debug.LogWarning("no wall for a banner at " + from); return; } var o = Kit.Group("Banner", g, h.point - dir * .16f); o.localRotation = Quaternion.LookRotation(dir); o.localScale = Vector3.one * s;
            var c = new GameObject("cloth"); c.transform.SetParent(o, false); c.AddComponent<MeshFilter>().sharedMesh = Cloth(); c.AddComponent<MeshRenderer>().sharedMaterial = Setup.Mat("Cloth/Banner" + colour, "Academy/Foliage", "_BaseMap", Setup.Tex("Assets/Academy/Art/Tex/carve/banner_" + (colour == 0 ? "teal" : "red") + "_leaf_c.png"), "_BumpMap", Setup.Tex("Assets/Academy/Art/Tex/quatrefoil_jacquard_fabric_nor.jpg"), "_Cut", .4f, "_Through", .25f, "_Wind", 0f, "_ANormal", .35f, "_Up", 0f);
            var rod = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.DestroyImmediate(rod.GetComponent<Collider>()); rod.name = "rod"; rod.transform.SetParent(o, false); rod.transform.localPosition = new Vector3(0, .02f, 0); rod.transform.localRotation = Quaternion.Euler(0, 0, 90); rod.transform.localScale = new Vector3(.045f, .72f, .045f); rod.GetComponent<Renderer>().sharedMaterial = Setup.Get("Prop/Brass");
        }
        static Mesh cloth;
        static Mesh Cloth()
        {
            if (cloth) return cloth; const int nx = 25, ny = 41; var v = new Vector3[nx * ny]; var uv = new Vector2[nx * ny]; var col = new Color[nx * ny]; var t = new System.Collections.Generic.List<int>();
            for (var j = 0; j < ny; j++) for (var i = 0; i < nx; i++) { var u = i / (nx - 1f); var w = j / (ny - 1f); var k = j * nx + i; v[k] = new Vector3((u - .5f) * 1.2f * (1 - .05f * w), -2.4f * w, -.02f - .045f * w * (1 + Mathf.Sin(u * 17 + w * 1.3f)) - .05f * Mathf.Sin(w * 3.1f)); uv[k] = new Vector2(u, 1 - w); col[k] = Color.white; if (i < nx - 1 && j < ny - 1) t.AddRange(new[] { k, k + 1, k + nx, k + 1, k + nx + 1, k + nx }); }
            var m = new Mesh { name = "banner" }; m.vertices = v; m.uv = uv; m.colors = col; m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); return cloth = TreeMaker.Save(m, "banner_cloth");
        }

        // ---------------------------------------------------------------- the passage and the hall
        static void Hang(Transform g, float x, float z, float want, float s, float power, float range, float from = 1.4f)
        {
            if (!Physics.Raycast(new Vector3(x, from, z), Vector3.up, out var up, 20, Solid)) return; var y = Mathf.Min(want, up.point.y - .88f * s - .10f); var o = Kit.Group("Hanging light", g, new Vector3(x, y, z)); Put("lantern_chandelier_01", o, Vector3.zero, new Vector3(0, x * 30, 0), s, null, false, false); Flame(o, new Vector3(0, .26f * s, 0), Vector3.one * 5 * s);
            var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.DestroyImmediate(c.GetComponent<Collider>()); c.name = "chain"; c.transform.SetParent(o, false); var len = up.point.y - y - .87f * s; c.transform.localPosition = new Vector3(0, .87f * s + len / 2, 0); c.transform.localScale = new Vector3(.022f, len / 2, .022f); c.GetComponent<Renderer>().sharedMaterial = Setup.Get("Prop/Iron"); c.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; Light(o, new Vector3(0, -.15f, 0), power, range);
        }
        /// <summary>Stands something with its back to the wall found in a direction.</summary>
        static Transform Back(Transform g, string id, Vector3 from, Vector3 dir, float depth, float s = 1, float yaw = 0)
        {
            if (!Physics.Raycast(from + Vector3.up * 1.0f, dir, out var h, 12, Solid)) { Debug.LogWarning("no wall for " + id); return null; } var p = h.point - dir * (depth * s + .05f); p.y = Floor(p.x, p.z, from.y + 1.5f, out var f) ? f.point.y : from.y; return Put(id, g, p, Quaternion.LookRotation(dir).eulerAngles + new Vector3(0, yaw, 0), s, null, true).transform;
        }
        static void Desk(Transform o, string id, Vector3 at, float yaw, float s, string piece = null) { if (o) Put(id, o, at, new Vector3(0, yaw, 0), s, piece, false, false); }
        public static void Passage(Transform pass)
        {
            r = new System.Random(33); var g = Kit.Group("Second layer", pass); float HZ = PassageBuild.HZ, HB = 4.5f, HE = PassageBuild.HE; Vector3 L = Vector3.left, Rt = Vector3.right;
            foreach (var z in new[] { 33.0f, 37.2f, 41.4f }) Hang(g, 0, z, 2.6f, .85f, 5.5f, 8);
            foreach (var x in new[] { -4.9f, 4.9f }) foreach (var z in new[] { HZ + 2.6f, HZ + 9f, HZ + 15.4f }) Hang(g, x, z, 3.6f, 1.5f, 13, 11);
            // reading corners along the walls of the hall
            Back(g, "wooden_bookshelf_worn", new Vector3(-5, 0, HZ + 5.9f), L, .29f, 1.15f); Back(g, "wooden_bookshelf_worn", new Vector3(-5, 0, HZ + 7.6f), L, .29f, 1.15f); Back(g, "GothicCabinet_01", new Vector3(-5, 0, HZ + 15.2f), L, .46f, 1.05f); Back(g, "vintage_grandfather_clock_01", new Vector3(5, 0, HZ + 3.0f), Rt, .20f, 1.15f); Back(g, "wooden_bookshelf_worn", new Vector3(5, 0, HZ + 15.6f), Rt, .29f, 1.15f);
            var a = Back(g, "GothicCommode_01", new Vector3(5, 0, HZ + 5.2f), Rt, .30f); Desk(a, "mantel_clock_01", new Vector3(.18f, 1.21f, 0), 12, 1.3f); Desk(a, "brass_vase_01", new Vector3(-.36f, 1.21f, .02f), 0, .8f); Desk(a, "horse_head", new Vector3(.46f, 1.21f, 0), 200, .9f);
            var t = Kit.Group("Table", g, new Vector3(-4.6f, 0, HZ + 6.6f)); if (Floor(-4.6f, HZ + 6.6f, 2, out var tf)) t.position = tf.point; Put("gothic_coffee_table", t, Vector3.zero, Vector3.zero, 1.1f, null, true); Desk(t, "wooden_candlestick", new Vector3(.1f, .62f, .15f), 0, 1.2f); Desk(t, "brass_vase_03", new Vector3(-.3f, .62f, .1f), 0, 1.2f); Desk(t, "Lantern_01", new Vector3(.32f, .62f, -.25f), 40, 1.2f); Light(t, new Vector3(.1f, 1.05f, .1f), 5, 6);
            foreach (var (x, z, id, p) in new[] { (-6.6f, HZ + 12.9f, "wooden_barrels_01", "wooden_barrels_01_barrel01"), (-7.1f, HZ + 13.6f, "wine_barrel_01", null) }) if (Floor(x, z, 2, out var q)) Put(id, g, q.point, new Vector3(0, x * 40, 0), 1, p, true);
            // plants under the open roof, and banners high on the walls
            foreach (var (cx, cz, m, sp) in new[] { (-2.6f, HZ + 11.4f, 9, 1.0f), (2.7f, HZ + 11.8f, 9, 1.0f), (-2.7f, HZ + 6.4f, 6, .8f), (2.8f, HZ + 6.6f, 6, .8f), (-1.85f, HE + 4.6f, 5, .3f), (1.85f, HE + 5.0f, 5, .3f) }) Green(g, cx, cz, m, sp, 1.4f, (x, z) => Mathf.Abs(x) > 1.6f, .75f);
foreach (var sd in new[] { L, Rt }) foreach (var (z, k) in new[] { (HZ + 4.5f, 0), (HZ + 9f, 1), (HZ + 13.5f, 0) }) Banner(g, new Vector3(0, 5.3f, z), sd, 1.15f, k);
        }

        /// <summary>The hall before the academy: its colours on the walls and a few old lights.</summary>
        public static void Nave(Transform nave, float front, float floor)
        {
            r = new System.Random(55); var g = Kit.Group("Second layer"); var x0 = nave.position.x; foreach (var s in new[] { Vector3.left, Vector3.right }) foreach (var (z, k) in new[] { (5.5f, 0), (10.5f, 1), (15.5f, 0) }) Banner(g, new Vector3(x0, floor + 5.2f, front + z), s, 1.15f, k);
            foreach (var z in new[] { 4.2f, 9.6f }) { if (!Physics.Raycast(new Vector3(x0, floor + 1.4f, front + z), Vector3.up, out var up, 20, Solid)) continue; Hang(g, x0, front + z, Mathf.Min(floor + 4.6f, up.point.y - 1.6f), 1.5f, 9, 10, floor + 1.4f); }
            g.SetParent(nave, true);
        }

        // ---------------------------------------------------------------- the garden
        public static void Cliffs(Transform garden)
        {
            r = new System.Random(44); var g = Kit.Group("Second layer", garden);
            foreach (var (z, s) in new[] { (84.6f, -1), (92.4f, 1), (100.6f, -1), (108.0f, 1) }) { var x = Garden.PathX(z) + s * 2.25f; if (!Floor(x, z, Garden.Y + 4, out var h)) continue; var o = Kit.Group("Path lamp", g, h.point); Put("street_lamp_01", o, new Vector3(0, -.05f, 0), new Vector3(0, z * 20, 0), .92f, null, true); Light(o, new Vector3(0, 3.0f, 0), 14, 9, .4f); }
            foreach (var (z, s) in new[] { (86.8f, 1), (90.2f, -1), (95.0f, 1), (97.8f, -1), (103.0f, 1), (106.0f, -1) }) for (var i = 0; i < 6; i++) { var zz = z + R(-1.3f, 1.3f); var x = Garden.PathX(zz) + s * R(2.5f, 4.6f); if (!Floor(x, zz, Garden.Y + 4, out var h) || Garden.PoolD(x, zz) < 1.2f) continue; if (i < 2) Put("shrub_02", g, h.point - Vector3.up * .24f, new Vector3(0, R(0, 360), 0), R(.6f, 1f), "shrub_02_" + "abcd"[r.Next(4)], false, false); else Put("periwinkle_plant", g, h.point - Vector3.up * .02f, new Vector3(R(-6, 6), R(0, 360), R(-6, 6)), R(1.0f, 1.6f), "periwinkle_plant_0" + (1 + r.Next(3)), false, false); }
            foreach (var t in g.GetComponentsInChildren<Transform>()) t.gameObject.layer = 11; foreach (var q in g.GetComponentsInChildren<Renderer>()) if (q.name == "far" || q.name == "near") q.shadowCastingMode = q.transform.parent.name == "street_lamp_01" && q.name == "far" ? ShadowCastingMode.On : ShadowCastingMode.Off;
        }
    }
}
