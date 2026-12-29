using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    /// <summary>The garden on the cliff where the stairs come out: a cobbled path, a clear pool, amber trees and a long view.</summary>
    public static class Garden
    {
        static Color C(float r, float g, float b) => new Color(r, g, b);
        public const float Y = 3.3f, Z = 80.67f; public static readonly Vector3 Pool = new Vector3(8.4f, 3.12f, 98); public static readonly Vector2 PoolR = new Vector2(5.2f, 6.6f);
        public static Grade.G Look() => new Grade.G { exposure = .74f, contrast = 13, saturation = 9, bloom = .34f, bloomAt = 1.1f, vignette = .20f, density = .0055f, height = true, baseH = 2, maxH = 16, albedo = C(.95f, .90f, .82f), aniso = .70f, far = 60, analytic = .0034f, farColor = C(.58f, .67f, .82f), analyticHeight = true, analyticBase = -10, analyticMax = 95, maxDist = 1500, shadows = C(.96f, 1f, 1.05f), highs = C(1.03f, 1f, .96f), temp = 2 };
        public static readonly Color Sky = C(.72f, .86f, 1.08f), Mid = C(.66f, .66f, .70f), Low = C(.34f, .30f, .22f); public static readonly Quaternion SunTurn = Quaternion.Euler(31, 214, 0); public const float SunPower = 4.5f; public static readonly Color SunColor = C(1f, .80f, .54f);
        public static Material SkyMat() { var d = -(SunTurn * Vector3.forward); return Setup.Mat("Fx/GardenSky", "Academy/Sky", "_Clouds", Setup.Tex("Assets/Academy/Art/Fx/cloud_data.png"), "_SunDir", new Vector4(d.x, d.y, d.z, 0)); }
        static float S(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
        static float N(float x, float z, float f) => Mathf.PerlinNoise(x * f + 31.7f, z * f + 11.3f) - .5f;
        public static float PathX(float z) { z = Mathf.Min(z, 110); return Mathf.Sin((z - Z) * .13f) * 1.7f * S(Z + 2, Z + 10, z); }
        public static float PoolD(float x, float z) { var dx = (x - Pool.x) / PoolR.x; var dz = (z - Pool.z) / PoolR.y; return Mathf.Sqrt(dx * dx + dz * dz) + N(x, z, .35f) * .22f; }
        public static float H(float x, float z)
        {
            var off = Mathf.Abs(x - PathX(z)); var calm = 1 - S(103, 107, z) * (1 - S(6, 10, Mathf.Abs(x))); var rough = (N(x, z, .22f) * .7f + N(x, z, .7f) * .20f) * S(1.6f, 5, off) * calm; var ax = Mathf.Abs(x); var side = (S(11.5f, 17, ax) * 1.7f + S(15, 21, ax) * (2.2f + N(x, z, .15f) * 3)) * (1 - S(105, 111.5f, z)); var h = Y - .05f + rough + side + S(1.6f, 6, off) * .18f * calm; var p = PoolD(x, z); h = Mathf.Lerp(Pool.y - 1.25f + N(x, z, .5f) * .4f, h, S(.55f, 1.12f, p)); if (p < 1.35f) h = Mathf.Min(h, Mathf.Lerp(h, Pool.y + .16f, 1 - S(1.0f, 1.35f, p)));
            var rim = BridgeBuild.RimGarden(x); h -= S(rim - .95f, rim + 3.2f, z) * 40; return h;
        }
        public static Mesh Sheet(string name, float x0, float x1, float z0, float z1, float step, System.Func<float, float, float> h, System.Func<float, float, bool> keep, System.Func<float, float, float> deep)
        {
            int nx = Mathf.RoundToInt((x1 - x0) / step) + 1, nz = Mathf.RoundToInt((z1 - z0) / step) + 1; var v = new Vector3[nx * nz]; var c = new Color[nx * nz]; var uv = new Vector2[nx * nz]; var rest = new List<Vector4>(nx * nz); var t = new List<int>();
            for (var j = 0; j < nz; j++) for (var i = 0; i < nx; i++) { float x = x0 + i * step, z = z0 + j * step; var k = j * nx + i; v[k] = new Vector3(x, h(x, z), z); c[k] = new Color(1, 0, deep(x, z), .5f); uv[k] = new Vector2(x, z); rest.Add(v[k]); if (i < nx - 1 && j < nz - 1 && keep(x + step / 2, z + step / 2)) t.AddRange(new[] { k, k + nx, k + 1, k + 1, k + nx, k + nx + 1 }); }
            var m = new Mesh { name = name, indexFormat = IndexFormat.UInt32 }; m.SetVertices(v); m.SetColors(c); m.SetUVs(0, uv); m.SetUVs(1, rest); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); return TreeMaker.Save(m, name);
        }
        public static GameObject Show(string n, Transform root, Mesh m, Material mat, bool solid) { var g = new GameObject(n); g.transform.SetParent(root, false); g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = mat; if (solid) g.AddComponent<MeshCollider>().sharedMesh = m; return g; }

        public static Transform Shell(Transform parent)
        {
            var root = Kit.Group("Garden", parent); var r = new System.Random(12); float R(float a, float b) => a + (float)r.NextDouble() * (b - a);
            var ground = Show("Ground", root, Sheet("garden_ground", -26, 26, Z - 1.2f, 124, .4f, H, (x, z) => !(Mathf.Abs(x) < 2.6f && z < Z + .1f) && (z < 111 || H(x, z) > Y - 1.7f), (x, z) => .4f), Setup.Get("Stone/GardenGround"), true);
            // cobbles that truly stand up: a fine sheet whose points are moved by the height picture
            const float W = 1.75f; float Edge(float x, float z) => 1 - S(W - .55f, W, Mathf.Abs(x - PathX(z)) + N(x, z, 1.3f) * .5f); Show("Cobbled path", root, Sheet("garden_path", -3.9f, 3.9f, Z - .3f, 112.5f, .055f, (x, z) => H(x, z) + Mathf.Lerp(-.14f, .055f, Edge(x, z)), (x, z) => Edge(x, z) > .02f, Edge), Setup.Get("Stone/Cobbles"), false);
            // pool
            var w = GameObject.CreatePrimitive(PrimitiveType.Plane); w.name = "Pool"; Object.DestroyImmediate(w.GetComponent<Collider>()); w.transform.SetParent(root, false); w.transform.localPosition = Pool; w.transform.localScale = new Vector3(PoolR.x * .24f, 1, PoolR.y * .24f); w.GetComponent<Renderer>().sharedMaterial = Setup.Get("Fx/PoolWater"); w.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; w.layer = 4;
            // trees
            var trees = Trees = new[] { TreeMaker.Grow("tree_a", 3, 8.5f), TreeMaker.Grow("tree_b", 11, 7f, 7, 38), TreeMaker.Grow("tree_c", 29, 10f, 7, 31, 1.15f) }; var mats = new[] { Setup.Get("Tree/Bark"), Setup.Get("Tree/Amber") }; var ti = 0;
            foreach (var (x, z, k, s) in new[] { (-6.2f, 90f, 2, 1f), (5.6f, 88.2f, 1, .95f), (-9.8f, 97.5f, 0, 1.05f), (15.2f, 95.5f, 2, 1f), (-5.6f, 105.5f, 1, 1.05f), (12.4f, 106.5f, 0, 1f), (-15f, 88f, 0, 1.1f), (16.5f, 86f, 1, 1.15f) })
            {
                var g = Show("Tree " + ti++, root, trees[k], mats[0], false); g.GetComponent<MeshRenderer>().sharedMaterials = mats; g.transform.localPosition = new Vector3(x, H(x, z) - .05f, z); g.transform.localRotation = Quaternion.Euler(0, x * 57, 0); g.transform.localScale = Vector3.one * s; var cc = g.AddComponent<CapsuleCollider>(); cc.radius = .34f; cc.height = 5; cc.center = new Vector3(0, 2.2f, 0);
            }
            // rock around the garden, and over the end of the stairs
            void Rock(string id, float x, float y, float z, float yaw, float s, string piece = null, float pitch = 0) => Kit.Scan(id, root, new Vector3(x, y, z), new Vector3(pitch, yaw, 0), s, piece, true, .004f);
            foreach (var q in Cliffs) Open(Kit.Scan(q.id, root, new Vector3(q.x, q.y, q.z), new Vector3(q.pitch, q.yaw, 0), q.s, null, true, .004f)); Ruins(root);
            foreach (var (x, z, s, k) in new[] { (3.4f, 93.4f, .8f, 1), (13.6f, 101.8f, 1.1f, 3), (4.6f, 103.6f, .9f, 4), (-4.4f, 84.6f, .8f, 2), (4.9f, 84.4f, 1f, 5), (-8.4f, 109.4f, 1.2f, 6), (9.2f, 110.2f, 1.1f, 1), (-13, 102, 1.3f, 3) }) Rock("rock_moss_set_01", x, H(x, z) - .22f * s, z, x * 91, s, "rock_moss_set_01_rock0" + k);
            // the old arch at the edge: what is left of a gate that once led on
            var arch = Kit.Group("Old arch", root, new Vector3(PathX(110), Y - .12f, 110)); foreach (var p in Kit.Set("gateway").pieces) if (Mathf.Abs(p.mesh.bounds.center.x) < 6.2f) Kit.Piece(p, arch, true);
            // far mountains, seen through the haze
            for (var i = 0; i < 15; i++) { var a = (-70 + i * 10) * Mathf.Deg2Rad; var d = R(520, 980); var s = R(15, 26); Kit.Piece("mountainside", "mountainside@1", root, new Vector3(Mathf.Sin(a) * d, -118, Z + 30 + Mathf.Cos(a) * d), Quaternion.Euler(0, a * Mathf.Rad2Deg + Turn + R(-25, 25), 0), s, false).GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; }
            Massif(root); Plants(root, r);
            // you can look over the edge but not walk off it
            void Stop(Vector3 p, Vector3 s) { var b = new GameObject("Edge").AddComponent<BoxCollider>(); b.gameObject.layer = 9; b.transform.SetParent(root, false); b.transform.localPosition = p; b.size = s; } Stop(new Vector3(-18.5f, 8, 96), new Vector3(1, 20, 40)); Stop(new Vector3(18.5f, 8, 96), new Vector3(1, 20, 40));
            Blades(root, r); Carpet(root, r);
            var pr = new GameObject("Garden reflections").AddComponent<ReflectionProbe>(); pr.transform.SetParent(root, false); pr.transform.localPosition = new Vector3(3, 6.2f, 96); pr.size = new Vector3(44, 30, 38); pr.center = new Vector3(-3, 6, 1); pr.resolution = 256; pr.boxProjection = false; pr.hdr = true; pr.farClipPlane = 900; pr.nearClipPlane = .3f; pr.importance = 3; pr.clearFlags = ReflectionProbeClearFlags.Skybox;
            // drifting leaves and light specks
            var lf = FxMaker.Sys("Falling leaves", root, Setup.Get("Fx/Mote"), true, 8, FxMaker.R(7, 13), FxMaker.R(.1f, .4f), FxMaker.R(.012f, .03f), .004f, 220); lf.transform.localPosition = new Vector3(0, 7.5f, 97); FxMaker.Emit(lf, 18); FxMaker.Shape(lf, ParticleSystemShapeType.Box, 1, 0, new Vector3(28, 7, 30)); FxMaker.Curl(lf, .35f, .25f); var mm = lf.main; mm.startColor = new Color(1.6f, 1.0f, .4f); FxMaker.Fade(lf, Color.white, Color.white, (0, 0), (.15f, 1), (.85f, 1), (1, 0)); return root;
        }
        /// <summary>The mountain that the passage comes out of, seen when you look back. Left open where the hall and the stairs run through it.</summary>
        static void Massif(Transform root)
        {
            static bool In(Vector3 p) => p.z < 82.5f && p.y < 10.5f && Mathf.Abs(p.x) < 17; var i = 0;
            foreach (var (x, y, z, yaw, s) in new[] { (0f, -7f, 60f, 3f, 4.2f), (-33f, -12f, 66f, 24f, 4f), (34f, -12f, 66f, -22f, 3.8f), (-17f, -18f, 28f, 10f, 7.6f), (28f, -20f, 20f, -14f, 8.4f), (-62f, -26f, 34f, 30f, 7f), (66f, -26f, 40f, -34f, 7f), (28f, -8f, 86f, -58f, 1.9f), (-28f, -8f, 86f, 58f, 1.9f) })
            { var g = Kit.Piece("mountainside", "mountainside@1", root, new Vector3(x, y, z), Quaternion.Euler(0, yaw + 180, 0), s, false); g.name = "Mountain " + i++; var f = g.GetComponent<MeshFilter>(); f.sharedMesh = Clear(f.sharedMesh, f.transform, "massif" + i, In); g.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; }
        }
        /// <summary>For trying out where more rock should stand, also while the game runs.</summary>
        public static string Try(string id, float x, float y, float z, float yaw, float s, float pitch = 0) { var root = GameObject.Find("Tried") ?? new GameObject("Tried"); Kit.Scan(id, root.transform, new Vector3(x, y, z), new Vector3(pitch, yaw + 180, 0), s, null, false, .004f); return "ok"; }
        public static string Untry() { var root = GameObject.Find("Tried"); if (root) Object.DestroyImmediate(root); return "gone"; }
        public static Mesh[] Trees; public static float Turn = 0; struct Cl { public string id; public float x, y, z, yaw, s, pitch; } static Cl K(string id, float x, float y, float z, float yaw, float s, float pitch = 0) => new Cl { id = id, x = x, y = y, z = z, yaw = yaw + 180, s = s, pitch = pitch };
        static Cl[] Cliffs => new[]
        {
            K("namaqualand_cliff_02", -16.0f, 2.2f, 79.6f, 0, 1.15f), K("namaqualand_cliff_02", 16.2f, 2.0f, 79.8f, 0, 1.15f), K("mountainside", -6.9f, 2.2f, 77.8f, 4, .95f), K("mountainside", 7.2f, 2.0f, 77.7f, -5, .95f), K("namaqualand_cliff_01", .3f, 9.4f, 76.9f, 0, 1.35f),
            K("namaqualand_cliff_02", -19.6f, 3.4f, 90, 90, 1.35f), K("namaqualand_cliff_02", -20.4f, 3.2f, 107, 82, 1.3f), K("namaqualand_cliff_02", 19.8f, 3.4f, 91, 270, 1.35f), K("namaqualand_cliff_02", 20.4f, 3.2f, 107.5f, 278, 1.3f), K("mountainside", -21.5f, 6, 99, 90, 1.25f), K("mountainside", 22, 6, 99.5f, 270, 1.3f),
        };
        /// <summary>Takes away the parts of a rock that would stand inside the stairway or its doorway.</summary>
        static void Open(GameObject rock)
        {
            static bool In(Vector3 p) => p.z > 60 && p.z < 82.5f && Mathf.Abs(p.x) < 3.35f && p.y < 9.7f; foreach (var f in rock.GetComponentsInChildren<MeshFilter>()) f.sharedMesh = Clear(f.sharedMesh, f.transform, rock.name, In); foreach (var c in rock.GetComponentsInChildren<MeshCollider>()) c.sharedMesh = Clear(c.sharedMesh, c.transform, rock.name, In);
        }
        static Mesh Clear(Mesh m, Transform t, string id, System.Func<Vector3, bool> inside)
        {
            var v = System.Array.ConvertAll(m.vertices, t.TransformPoint); var bad = System.Array.ConvertAll(v, q => inside(q)); if (!System.Array.Exists(bad, q => q)) return m; var o = Object.Instantiate(m); for (var s = 0; s < m.subMeshCount; s++) { var a = m.GetTriangles(s); var k = new List<int>(a.Length); for (var i = 0; i < a.Length; i += 3) if (!bad[a[i]] && !bad[a[i + 1]] && !bad[a[i + 2]]) { k.Add(a[i]); k.Add(a[i + 1]); k.Add(a[i + 2]); } o.SetTriangles(k, s); }
            o.RecalculateBounds(); return TreeMaker.Save(o, "cut_" + id + "_" + Mathf.RoundToInt(t.position.x * 10) + "_" + m.vertexCount);
        }
        /// <summary>Low broken walls and blocks that belonged to whatever stood here.</summary>
        static void Ruins(Transform root)
        {
            var g = Kit.Group("Ruins", root); foreach (var (n, x, z, yaw, s) in new[] { ("ruin0", -3.9f, 86.4f, 82f, 1f), ("ruin2", 4.7f, 90.6f, -74f, 1f), ("ruin1", -4.6f, 99.6f, 66f, 1.1f), ("ruin0", 9.6f, 90.2f, 12f, 1f), ("ruin1", 3.1f, 106.4f, -48f, 1f) }) Kit.Piece("garden_ruins", n, g, new Vector3(x, H(x, z) - .10f, z), Quaternion.Euler(0, yaw, 0), s);
            var r = new System.Random(9); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); foreach (var (x, z) in new[] { (-3.1f, 88.3f), (-4.8f, 87.9f), (3.6f, 88.2f), (5.6f, 92.6f), (-3.6f, 101.2f), (-5.6f, 101.0f), (3.9f, 107.6f), (2.6f, 104.9f), (-4.9f, 108.6f), (6.9f, 108.9f), (3.0f, 82.9f), (-3.4f, 82.6f) }) { var k = r.Next(5); Kit.Piece("garden_ruins", "block" + k, g, new Vector3(x, H(x, z) + R(-.02f, .12f), z), Quaternion.Euler(R(-22, 22), R(0, 360), R(-22, 22)), R(.8f, 1.2f)); }
        }
        static readonly Vector2[] Trunks = { new Vector2(-6.2f, 90f), new Vector2(5.6f, 88.2f), new Vector2(-9.8f, 97.5f), new Vector2(15.2f, 95.5f), new Vector2(-5.6f, 105.5f), new Vector2(12.4f, 106.5f), new Vector2(-15f, 88f), new Vector2(16.5f, 86f) };
        static bool Free(float x, float z, float path, float water) { if (Mathf.Abs(x - PathX(z)) < path || PoolD(x, z) < water) return false; foreach (var t in Trunks) if ((t - new Vector2(x, z)).sqrMagnitude < .20f) return false; return true; }
        /// <summary>Grass made of single blades, denser in patches, leaning every way.</summary>
        public static void Blades(Transform root, System.Random r, string tag = "garden_blades_", float x0 = -18, float x1 = 18, float z0 = 81, float z1 = 117, System.Func<float, float, float> hh = null, System.Func<float, float, float, bool> free = null)
        {
            float R(float a, float b) => a + (float)r.NextDouble() * (b - a); var m = Setup.Mat("Tree/Grass", "Academy/Grass", "_Root", C(.10f, .13f, .035f), "_Tip", C(.46f, .52f, .16f), "_Dry", C(.80f, .62f, .26f), "_Through", 1.9f); const float cell = 6, step = .080f; var total = 0; var home = hh == null; if (home) { hh = H; free = (a, b, w) => Free(a, b, w, 1.06f + (w - 1.32f) * .107f); }
            for (var cx = x0; cx < x1; cx += cell) for (var cz = z0; cz < z1; cz += cell)
            {
                var v = new List<Vector3>(); var n = new List<Vector3>(); var c = new List<Color>(); var rest = new List<Vector4>(); var t = new List<int>(); var tan = new List<Vector4>(); var org = new Vector3(cx + cell / 2, Y, cz + cell / 2);
                for (var gx = cx; gx < cx + cell; gx += step) for (var gz = cz; gz < cz + cell; gz += step)
                {
                    float x = gx + R(0, step), z = gz + R(0, step); var patch = Mathf.PerlinNoise(x * .35f + 7, z * .35f); var fine = Mathf.PerlinNoise(x * 1.7f, z * 1.7f + 5); if (R(0, 1) > .42f + patch * .95f || !free(x, z, 1.32f + fine * .75f)) continue; var ax = Mathf.Abs(x); if (home && ax > 14 && R(14, 18.5f) < ax) continue; var y = hh(x, z); if (y < Y - 1.2f || Mathf.Abs(hh(x + .3f, z) - y) > .32f || Mathf.Abs(hh(x, z + .3f) - y) > .32f) continue;
                    var edge = 1 - S(.0f, 1.2f, Mathf.Abs(x - PathX(z)) - 1.5f); var len = Mathf.Lerp(.15f, .44f, patch * .65f + R(0, .35f)) * (1 - edge * .35f) * (home && PoolD(x, z) < 1.3f ? 1.35f : 1); var w = R(.0055f, .0090f) * (1 + len); var a = R(0, 360) * Mathf.Deg2Rad; var side = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var fwd = new Vector3(-side.z, 0, side.x); var bend = fwd * len * R(.10f, .55f); var p = new Vector3(x, y - .015f, z) - org; var id = R(0, 1); var dry = Mathf.Clamp01(R(-.35f, .8f)); var k = v.Count; var nn = (fwd * -.8f + Vector3.up * .5f).normalized;
                    void P(Vector3 q, float h) { v.Add(q); n.Add(nn); tan.Add(new Vector4(side.x, 0, side.z, 1)); c.Add(new Color(h, id, dry, len)); rest.Add(p); } P(p - side * w, 0); P(p + side * w, 0); var mid = p + Vector3.up * len * .55f + bend * .30f; P(mid - side * w * .78f, .55f); P(mid + side * w * .78f, .55f); P(p + Vector3.up * len * .94f + bend, 1); t.AddRange(new[] { k, k + 2, k + 1, k + 1, k + 2, k + 3, k + 2, k + 4, k + 3 });
                }
                if (t.Count == 0) continue; total += t.Count / 3; var mesh = new Mesh { indexFormat = IndexFormat.UInt32 }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetTangents(tan); mesh.SetColors(c); mesh.SetUVs(1, rest); mesh.SetTriangles(t, 0); mesh.RecalculateBounds(); var bb = mesh.bounds; bb.Expand(.6f); mesh.bounds = bb; var g = Show("Grass", root, TreeMaker.Save(mesh, tag + (int)((cx - x0) / cell) + "_" + (int)((cz - z0) / cell)), m, false); g.transform.localPosition = org; g.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
            Debug.Log("grass triangles " + total);
        }
        /// <summary>Fallen leaves lying under the trees and on the path.</summary>
        static void Carpet(Transform root, System.Random r)
        {
            float R(float a, float b) => a + (float)r.NextDouble() * (b - a); var mat = Setup.Mat("Tree/Fallen", "Academy/Foliage"); mat.CopyPropertiesFromMaterial(Setup.Get("Tree/Amber")); Setup.Mat("Tree/Fallen", "Academy/Foliage", "_Wind", 0f, "_Stiff", .01f, "_Up", .5f, "_BaseColor", C(.86f, .74f, .62f), "_Through", .3f); var v = new List<Vector3>(); var n = new List<Vector3>(); var c = new List<Color>(); var uv = new List<Vector2>(); var tan = new List<Vector4>(); var t = new List<int>();
            for (var i = 0; i < 620; i++)
            {
                float x, z; if (i < 420) { var q = Trunks[r.Next(Trunks.Length)]; var a = R(0, 6.283f); var d = Mathf.Sqrt(R(.02f, 1)) * 4.6f; x = q.x + Mathf.Cos(a) * d; z = q.y + Mathf.Sin(a) * d; } else { z = R(Z + .8f, 111); x = PathX(z) + R(-2.4f, 2.4f); } if (Mathf.Abs(x) > 17 || z < Z + .5f || z > 112 || PoolD(x, z) < 1.12f) continue; var s = R(.16f, .40f); var on = Mathf.Abs(x - PathX(z)) < 1.5f ? .10f : .035f; float hh(float qx, float qz) => H(qx, qz) + on; var y = R(0, 360); var rot = Quaternion.Euler(0, y, 0); var id = R(0, 1); var k = v.Count; var lift = R(0, .05f);
                for (var j = 0; j < 4; j++) { var u = new Vector2(j == 1 || j == 2 ? 1 : 0, j >= 2 ? 1 : 0); var o = rot * new Vector3((u.x - .5f) * s, 0, (u.y - .5f) * s); v.Add(new Vector3(x + o.x, hh(x + o.x, z + o.z) + (j == 2 ? lift : 0), z + o.z)); n.Add(Vector3.up); tan.Add(rot * Vector3.right); c.Add(new Color(1, 0, .5f, id)); uv.Add(u); } for (var j = k; j < k + 4; j++) tan[j] = new Vector4(tan[j].x, tan[j].y, tan[j].z, 1); t.AddRange(new[] { k, k + 2, k + 1, k, k + 3, k + 2 });
            }
            var low = Vector3.up * -60; var m = new Mesh(); m.SetVertices(v.ConvertAll(q => q - low)); m.SetNormals(n); m.SetTangents(tan); m.SetColors(c); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); var g = Show("Fallen leaves", root, TreeMaker.Save(m, "garden_fallen"), mat, false); g.transform.localPosition = low; g.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        }
        /// <summary>Only the garden, for quick looks.</summary>
        public static string Preview()
        {
            UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single); Chapter.Mats(); Grade.Put("Garden", Look()); BridgeBuild.Shell(Shell(null)); Sun(); RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Sky; RenderSettings.ambientEquatorColor = Mid; RenderSettings.ambientGroundColor = Low; RenderSettings.reflectionIntensity = .9f; new GameObject("soft").AddComponent<SunSoft>(); return "garden preview";
        }
        public static Light Sun() { var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = SunPower; sun.color = SunColor; sun.shadows = LightShadows.Soft; sun.transform.rotation = SunTurn; sun.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>(); RenderSettings.sun = sun; RenderSettings.skybox = SkyMat(); return sun; }
        public static void Plants(Transform root, System.Random r, string tag = "garden_", float share = 1, float x0 = -17, float x1 = 17, float z0 = Z + .6f, float z1 = 112, System.Func<float, float, float> hh = null, System.Func<float, float, float, bool> free = null)
        {
            float R(float a, float b) => a + (float)r.NextDouble() * (b - a); var sets = new[] { ("fern_02", new[] { "fern_02_a", "fern_02_b", "fern_02_c" }, 120, 1.25f, 4f), ("celandine_01", new[] { "celandine_01_a", "celandine_01_b", "celandine_01_c" }, 260, 1.3f, 1f), ("flower_gazania", new[] { "flower_gazania_f", "flower_gazania_g", "flower_gazania_h" }, 1100, 2.6f, 0f), ("flower_ursinia", new[] { "flower_ursinia_a", "flower_ursinia_b", "flower_ursinia_c" }, 380, 2.7f, 0f), ("flower_empodium", new[] { "flower_empodium_a", "flower_empodium_b", "flower_empodium_c" }, 480, 2.5f, 0f) };
            var home = hh == null; if (home) hh = H; foreach (var (id, names, count0, size, away) in sets)
            {
                var count = (int)(count0 * share); var set = Kit.Set(id); var parts = System.Array.ConvertAll(names, n => set.Find(n + "@1")); if (System.Array.Exists(parts, p => p == null)) { Debug.LogWarning("missing plant in " + id); continue; } var cells = new Dictionary<(int, int), List<CombineInstance>>();
                for (var i = 0; i < count; i++)
                {
                    float x = R(x0, x1), z = R(z0, z1); var bloom = id[1] == 'l'; if (bloom && home) { var side = R(0, 1); x = PathX(z) + (i % 2 == 0 ? 1 : -1) * (1.6f + 7 * side * side); if (Mathf.PerlinNoise(x * .45f + id.Length * 9, z * .45f) < .36f) continue; } var off = Mathf.Abs(x - PathX(z)); if (off < 1.55f + away * .3f + R(0, .5f) || (home && PoolD(x, z) < 1.13f)) continue; if (!home && !free(x, z, 1.6f)) continue; if (id[0] == 'g' && Mathf.PerlinNoise(x * .3f, z * .3f) < R(.1f, .55f)) continue; var y = hh(x, z); if (Mathf.Abs(hh(x + .4f, z) - y) > .4f || Mathf.Abs(hh(x - .4f, z) - y) > .4f || (!home && (y < Y - .8f || Mathf.Abs(hh(x, z + .4f) - y) > .4f))) continue; var key = (Mathf.FloorToInt(x / 9), Mathf.FloorToInt(z / 9)); if (!cells.TryGetValue(key, out var l)) cells[key] = l = new List<CombineInstance>(); var p = parts[r.Next(parts.Length)];
                    var org = new Vector3(key.Item1 * 9 + 4.5f, 0, key.Item2 * 9 + 4.5f); org.y = Y; for (var s = 0; s < p.mesh.subMeshCount; s++) l.Add(new CombineInstance { mesh = p.mesh, subMeshIndex = s, transform = Matrix4x4.TRS(new Vector3(x, y - .02f, z) - org, Quaternion.Euler(R(-7, 7), R(0, 360), R(-7, 7)), Vector3.one * size * R(.7f, 1.3f)) });
                }
                foreach (var (key, l) in cells) { var m = new Mesh { indexFormat = IndexFormat.UInt32 }; m.CombineMeshes(l.ToArray(), true, true); var g = Show(id, root, TreeMaker.Save(m, tag + id + "_" + key.Item1 + "_" + key.Item2), Kit.Mats(parts[0])[0], false); g.transform.localPosition = new Vector3(key.Item1 * 9 + 4.5f, Y, key.Item2 * 9 + 4.5f); if (id[1] == 'l') g.layer = 11; g.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; }
            }
        }
    }
}
