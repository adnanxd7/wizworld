using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    public static class CaveBuild
    {
        static Color C(float r, float g, float b) => new Color(r, g, b);
        public static Grade.G Look() => new Grade.G { exposure = 1.62f, contrast = 12, saturation = 12, bloom = .48f, bloomAt = 1f, vignette = .28f, density = .022f, height = true, baseH = -1, maxH = 40, albedo = C(.72f, .82f, .92f), aniso = .55f, far = 80, analytic = .004f, farColor = C(.05f, .085f, .11f), analyticHeight = false, maxDist = 90, shadows = C(.90f, 1.0f, 1.12f), highs = C(1.07f, 1f, .92f) };
        public static void Ambient() { RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = C(.21f, .28f, .34f); RenderSettings.ambientEquatorColor = C(.14f, .18f, .21f); RenderSettings.ambientGroundColor = C(.085f, .09f, .088f); RenderSettings.reflectionIntensity = .35f; }

        public static int Parts = 7;
        public static string Preview(int parts = 7)
        {
            Parts = parts;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); Setup.StoneMats(); Setup.ScanMats(); Ambient(); Grade.Put("Cave", Look()); Shell(null); return "cave preview";
        }
        public static Vector3[] Path = { new Vector3(-3, 0, -17), new Vector3(1.5f, 0, -9), new Vector3(-1, 0, -3), new Vector3(-8, 0, -5), new Vector3(-1, 0, 4), new Vector3(0, 0, 14), new Vector3(0, 0, 28) };
        public static float Off(Vector3 p, Vector3[] path) { var b = 1e9f; for (var i = 0; i < path.Length - 1; i++) { var a = path[i]; var e = path[i + 1] - a; e.y = 0; var d = p - a; d.y = 0; var t = Mathf.Clamp01(Vector3.Dot(d, e) / e.sqrMagnitude); b = Mathf.Min(b, (d - e * t).magnitude); } return b; }

        public static Transform Shell(Transform parent)
        {
            var root = Kit.Group("Cave", parent); var shell = Kit.All("cave", root); foreach (var t in shell.GetComponentsInChildren<Transform>()) t.gameObject.layer = 10; Physics.SyncTransforms(); if ((Parts & 1) > 0) Rocks(root); Gateway(root); if ((Parts & 2) > 0) Water(root); if ((Parts & 4) > 0) Lights(root); return root;
        }
        static void Gateway(Transform root)
        {
            var g = Kit.Group("Gateway", root, new Vector3(0, 0, 27)); Kit.All("gateway", g); var m = Kit.Group("Fallen stones", g); var c = JsonCentres("gateway_move"); foreach (var p in Kit.Set("gateway_move").pieces) { var o = Kit.Piece(p, m, true); o.transform.localPosition = c[p.name]; }
        }
        public static Dictionary<string, Vector3> JsonCentres(string set) { var d = new Dictionary<string, Vector3>(); var s = System.IO.File.ReadAllText("Assets/Academy/Art/Models/" + set + ".json"); foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(s, "\"([^\"]+)\": \\[([^,]+), ([^,]+), ([^\\]]+)\\]")) { float F(int i) => float.Parse(m.Groups[i].Value, System.Globalization.CultureInfo.InvariantCulture); d[m.Groups[1].Value] = new Vector3(F(2), F(3), F(4)); } return d; }
        static void Water(Transform root)
        {
            var m = Setup.Mat("Fx/LakeWater", "Academy/Water", "_Waves", Setup.Tex("Assets/Academy/Art/Fx/water_nor.png"), "_Flow", Setup.Tex("Assets/Academy/Art/Fx/flow_data.png"), "_Deep", C(.004f, .018f, .024f), "_Shallow", C(.03f, .12f, .12f), "_Clear", 2.6f, "_Bump", .22f, "_Bend", .05f, "_Shine", .97f, "_Mirror", 1.25f, "_GlowIn", C(.0f, .020f, .026f));
            var w = GameObject.CreatePrimitive(PrimitiveType.Plane); w.name = "Lake"; Object.DestroyImmediate(w.GetComponent<Collider>()); w.transform.SetParent(root, false); w.transform.localPosition = new Vector3(20, -1.05f, 0); w.transform.localScale = new Vector3(4.2f, 1, 6); w.GetComponent<Renderer>().sharedMaterial = m; w.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; w.layer = 4;
            var stop = new GameObject("Lake edge").AddComponent<BoxCollider>(); stop.transform.SetParent(root, false); stop.gameObject.layer = 9;      // invisible bank so nobody walks into deep water
            stop.transform.localPosition = new Vector3(16.5f, 2, 0); stop.size = new Vector3(1, 12, 64);
            var pr = new GameObject("Cave reflections").AddComponent<ReflectionProbe>(); pr.transform.SetParent(root, false); pr.transform.localPosition = new Vector3(10, 3.4f, 0); pr.size = new Vector3(80, 40, 74); pr.center = new Vector3(-8, 8, -3); pr.resolution = 256; pr.boxProjection = true; pr.mode = ReflectionProbeMode.Custom; pr.hdr = true; pr.nearClipPlane = .3f; pr.farClipPlane = 120; pr.clearFlags = ReflectionProbeClearFlags.SolidColor; pr.backgroundColor = Color.black; pr.importance = 2;
        }
        static void Lights(Transform root)
        {
            var g = Kit.Group("Light", root);
            // daylight falling through the hole the carriage made
            Kit.Spot("Daylight", g, new Vector3(-9.6f, 40, -15.5f), new Vector3(-6.2f, 0, -10.5f), C(.92f, .96f, 1f), 8200, 62, 18, .7f, true, 9f);
            Kit.Lamp("Sky glow", g, new Vector3(-7.5f, 13.5f, -12), C(.60f, .76f, .92f), 210, 40, false, .35f);
            Kit.Lamp("Ground bounce", g, new Vector3(-6.5f, 1.8f, -10.5f), C(.80f, .82f, .76f), 26, 18, false, 0);
            // a crack in the roof above the gateway
            Kit.Spot("Crack light", g, new Vector3(3.5f, 15, 14), new Vector3(-.5f, 4, 27.5f), C(.72f, .84f, 1f), 620, 32, 58, .3f, true, .8f); Kit.Lamp("Gateway fill", g, new Vector3(-2, 6, 19), C(.55f, .68f, .8f), 22, 20, false, 0);
            // a second, thinner shaft over the path, and a warm glow where the lamp oil still burns
            Kit.Spot("Second shaft", g, new Vector3(7.5f, 17, 1), new Vector3(3.2f, 0, 7.5f), C(.78f, .90f, 1f), 1500, 30, 15, .5f, false, 14f); Kit.Lamp("Embers", g, new Vector3(-9.4f, .7f, -9.6f), C(1f, .52f, .20f), 9, 8, false, .6f);
            // minerals: a cluster of crystals with its own lamp, set against whatever rock is in that direction
            var teal = C(.16f, .80f, .92f); var blue = C(.20f, .55f, 1f); var green = C(.30f, .95f, .72f);
            void Min(Vector3 from, Vector3 dir, int piece, float size, Color c, string mat, float power, float range, float fog, int more = 2)
            {
                var gg = Kit.Group("Minerals", g); if (!Physics.Raycast(from, dir, out var h, 40, 1 << 10)) { Debug.LogWarning("no rock for minerals at " + from); return; } var m = Setup.Get(mat);
                for (var i = 0; i <= more; i++)
                {
                    var q = h; if (i > 0) { var side = Vector3.Cross(h.normal, i % 2 == 0 ? Vector3.up : Vector3.forward).normalized; if (!Physics.Raycast(h.point + h.normal * 1.2f + side * (i % 2 == 0 ? 1 : -1) * size * (.9f + .5f * i) + Vector3.down * .3f * i, -h.normal, out q, 6, 1 << 10)) continue; }
                    var o = Kit.Piece("crystals", "c" + (i == 0 ? piece : (piece + 2 + i) % 6), gg, q.point - q.normal * .06f, Quaternion.FromToRotation(Vector3.up, Vector3.Lerp(q.normal, Vector3.up, .25f)) * Quaternion.Euler(0, i * 77 + piece * 40, 0), size * (i == 0 ? 1 : .62f), i == 0); o.GetComponent<Renderer>().sharedMaterial = m;
                }
                Kit.Lamp("Mineral light", gg, h.point + h.normal * (.7f + size * .8f) + Vector3.up * .3f, c, power, range, false, fog);
            }
            Min(new Vector3(20, 3, 12), new Vector3(1, -.15f, .15f), 0, 1.7f, teal, "Fx/Crystal", 120, 30, .5f, 4); Min(new Vector3(20, 4, -8), new Vector3(1, 0, -.1f), 0, 1.6f, blue, "Fx/CrystalBlue", 110, 28, .5f, 4); Min(new Vector3(-18, 2.4f, 9), new Vector3(-1, -.1f, .35f), 1, 1.2f, green, "Fx/CrystalGreen", 22, 16, .5f, 3); Min(new Vector3(12, 2, 19), new Vector3(.6f, -.1f, 1), 0, 1.3f, teal, "Fx/Crystal", 55, 18, .5f, 3);
            Min(new Vector3(7.5f, 3, 2.5f), Vector3.down, 2, .9f, teal, "Fx/Crystal", 5, 8, .3f); Min(new Vector3(-6, 3, 9.5f), Vector3.down, 3, 1f, green, "Fx/CrystalGreen", 4, 7, .3f); Min(new Vector3(6.6f, 3, 16.5f), Vector3.down, 2, .8f, blue, "Fx/CrystalBlue", 5, 8, .3f); Min(new Vector3(-7.4f, 3, 20.5f), Vector3.down, 3, 1.1f, teal, "Fx/Crystal", 5, 8, .3f); Min(new Vector3(6, 3, -14), Vector3.down, 3, 1f, blue, "Fx/CrystalBlue", 4, 7, .3f); Min(new Vector3(-13, 3, -2), Vector3.down, 2, 1f, green, "Fx/CrystalGreen", 5, 8, .3f);
            Kit.Lamp("Lake glow", g, new Vector3(20, 6, 2), C(.22f, .62f, .85f), 60, 34, false, .1f); Kit.Lamp("Path fill", g, new Vector3(0, 8, 4), C(.42f, .56f, .66f), 26, 26, false, 0);
        }
        static readonly string[] Big = { "rock_moss_set_01/rock_moss_set_01_rock01", "rock_moss_set_01/rock_moss_set_01_rock02", "rock_moss_set_01/rock_moss_set_01_rock03", "rock_moss_set_01/rock_moss_set_01_rock04", "rock_moss_set_01/rock_moss_set_01_rock05", "rock_moss_set_01/rock_moss_set_01_rock06", "boulder_01/boulder_01", "namaqualand_boulder_02/namaqualand_boulder_02" };
        static readonly string[] Mid = { "rock_moss_set_02/rock_moss_set_02_rock07", "rock_moss_set_02/rock_moss_set_02_rock08", "rock_moss_set_02/rock_moss_set_02_rock09", "rock_moss_set_02/rock_moss_set_02_rock10", "rock_moss_set_02/rock_moss_set_02_rock11", "rock_moss_set_02/rock_moss_set_02_rock12", "rock_moss_set_02/rock_moss_set_02_rock13" };
        public static readonly string[] Small = { "namaqualand_boulders_01/namaqualand_boulders_01_a", "namaqualand_boulders_01/namaqualand_boulders_01_b", "namaqualand_rocks_01/namaqualand_rocks_01_a", "namaqualand_rocks_01/namaqualand_rocks_01_b", "namaqualand_rocks_01/namaqualand_rocks_01_c", "namaqualand_rocks_01/namaqualand_rocks_01_d", "rock_07/rock_07" };
        /// <summary>A fern where the ground is level enough, with a cushion of moss beside it.</summary>
        public static void Fern(Transform g, Vector3 from, float s, System.Random r, int mask)
        {
            if (!Physics.Raycast(from, Vector3.down, out var h, 8, mask) || h.normal.y < .8f || h.point.y < -1.8f) return; var k = r.Next(3); Kit.Scan("fern_02", g, h.point - Vector3.up * .02f, new Vector3(r.Next(-8, 8), r.Next(360), r.Next(-8, 8)), s, "fern_02_" + "abc"[k], false, .018f, false);
            if (k == 0) Kit.Scan("moss_01", g, h.point + new Vector3((float)r.NextDouble() * .5f - .25f, 0, (float)r.NextDouble() * .5f - .25f), new Vector3(0, r.Next(360), 0), s * 1.5f, "moss_01_" + "ab"[r.Next(2)], false, .02f, false);
        }
        static void Rocks(Transform root)
        {
            var g = Kit.Group("Rocks", root); var r = new System.Random(5); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); var mask = 1 << 10;
            // rock faces standing against the walls
            for (var i = 0; i < 46; i++)
            {
                var a = i * 137.5f; var o = new Vector3(R(-6, 14), R(.5f, 7), R(-14, 12)); if (!Physics.Raycast(o, Quaternion.Euler(R(-8, 14), a, 0) * Vector3.forward, out var h, 60, mask) || Mathf.Abs(h.normal.y) > .75f || Off(h.point, Path) < 7.5f || (Mathf.Abs(h.point.x) < 11 && h.point.z > 17)) continue;
                var one = r.Next(3) > 0; var s = R(.8f, 1.5f); var n = h.normal; n.y *= .3f; var rot = Quaternion.LookRotation(n.normalized) * Quaternion.Euler(R(-10, 10), 0, R(-14, 14)); var id = one ? "rock_face_01" : "rock_face_02"; Kit.Scan(id, g, h.point - n.normalized * (one ? 1.7f : 1.0f) * s - Vector3.up * (one ? 2.4f : 2.2f) * s, rot.eulerAngles, s, null, true, .008f);
            }
            void Scatter(string[] set, int n, float smin, float smax, float keep, float wall, float sink, bool col)
            {
                for (var i = 0; i < n; i++)
                {
                    var p = new Vector3(R(-28, 16), 14, R(-28, 22)); var top = Physics.Raycast(p + Vector3.down * 11, Vector3.down, out var h, 20, mask); if (!top || h.normal.y < .72f || Off(h.point, Path) < keep || h.point.y < -1.9f) continue;
                    if (wall > 0 && !Physics.CheckSphere(h.point + Vector3.up * (wall + .4f), wall, mask)) continue; if (Vector2.Distance(new Vector2(h.point.x, h.point.z), new Vector2(-7, -11.5f)) < 4.4f && set != Small) continue;
                    var q = set[r.Next(set.Length)].Split('/'); var s = R(smin, smax); var rot = Quaternion.FromToRotation(Vector3.up, Vector3.Lerp(Vector3.up, h.normal, .8f)) * Quaternion.Euler(R(-9, 9), R(0, 360), R(-9, 9)); Kit.Scan(q[0], g, h.point - Vector3.up * sink * s, rot.eulerAngles, s, q[1], col, set == Small ? .02f : .012f, set != Small);
                }
            }
            Scatter(Big, 190, .7f, 1.7f, 3.4f, 1.9f, .28f, true); Scatter(Mid, 260, .5f, 1.3f, 2.6f, 1.2f, .12f, true); Scatter(Small, 420, .7f, 1.9f, .9f, 0, .03f, false); Scatter(Small, 900, .22f, .7f, .25f, 0, .01f, false);
            foreach (var (cx, cz, n, sp) in new[] { (-9.8f, -13.6f, 13, 2.6f), (-4.0f, -14.5f, 9, 2.0f), (5.2f, 3.2f, 12, 2.6f), (4.4f, 10.5f, 10, 2.2f), (-5.6f, 8.2f, 10, 2.2f), (-6.6f, 18.5f, 11, 2.0f), (6.0f, 17.5f, 10, 2.0f), (3.6f, -7.5f, 9, 2.0f), (-9.5f, 1.0f, 10, 2.4f) }) for (var i = 0; i < n; i++) { var x = cx + R(-sp, sp); var z = cz + R(-sp, sp); if (Off(new Vector3(x, 0, z), Path) > 1.5f && Vector2.Distance(new Vector2(x, z), new Vector2(-4.6f, -14.2f)) > 3.4f) Fern(g, new Vector3(x, 3, z), R(.6f, 1.35f), r, mask); }
        }
    }
}
