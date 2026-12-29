using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    /// <summary>What moves along the coast: a waterfall at the end of the inlet, mist that hangs over the water, and gulls.</summary>
    public static partial class OutsideBuild
    {
        const float FallZ = 63.2f;
        static void Life(Transform land)
        {
            var g = Kit.Group("Life", land); var life = g.gameObject.AddComponent<CoastLife>(); Physics.SyncTransforms();
            // where the rock stands at the end of the inlet, from its top down to the sea; the water runs over every step of it and never back under it
            var top = H(-23, FallZ) - 2.2f; var path = new List<Vector3>(); float reach = -99, v0 = 1.7f; for (var y = top; y > Sea - .4f; y -= .45f)
            {
                var rock = -99f; foreach (var dz in new[] { -1.1f, 0, 1.1f }) if (Physics.Raycast(land.TransformPoint(X(-4, y, FallZ + dz)), Vector3.left, out var hit, 40)) rock = Mathf.Max(rock, land.InverseTransformPoint(hit.point).x); if (path.Count == 0) { reach = rock - .5f; top = y; } var fly = path.Count == 0 ? reach : path[0].x + v0 * Mathf.Sqrt(2 * (top - y) / 9.8f); reach = Mathf.Max(reach, rock + .22f, Mathf.Min(fly, reach + .16f)); path.Add(X(reach, y, FallZ));
            }
            for (var k = 0; k < 2; k++) for (var i = 1; i + 1 < path.Count; i++) path[i] = X(Mathf.Max(path[i].x, (path[i - 1].x + path[i].x + path[i + 1].x) / 3), path[i].y, path[i].z);
            var v = new List<Vector3>(); var u = new List<Vector4>(); var t = new List<int>(); const int across = 7; float far = 0; foreach (var layer in new[] { 1, 0 })
            {
                var o = v.Count; far = 0; for (var j = 0; j < path.Count; j++) { if (j > 0) far += (path[j] - path[j - 1]).magnitude; var wide = Mathf.Lerp(1.5f, 3.6f, Mathf.Sqrt(j / (float)path.Count)) * (layer == 1 ? .74f : 1); for (var i = 0; i < across; i++) { var s = i / (across - 1f); var c = 2 * s - 1; v.Add(path[j] + X(.34f * (1 - c * c) + layer * -.12f, 0, c * wide / 2)); u.Add(new Vector4(s, far, layer, 0)); } }
                for (var j = 0; j + 1 < path.Count; j++) for (var i = 0; i + 1 < across; i++) { var q = o + j * across + i; t.AddRange(new[] { q, q + across, q + 1, q + 1, q + across, q + across + 1 }); }
            }
            var m = new Mesh { name = "coast_fall" }; m.SetVertices(v); m.SetUVs(0, u); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds(); var water = Setup.Mat("Fx/Fall", "Academy/Fall", "_Flow", Setup.Tex("Assets/Academy/Art/Fx/flow_data.png"), "_Tall", far); var fall = Garden.Show("Waterfall", g, TreeMaker.Save(m, "coast_fall"), water, false); fall.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            var foot = path[path.Count - 1]; life.fall = Kit.Group("Foot of the fall", g, X(foot.x, Sea + 5, foot.z));
            // spray at its foot, and thin mist that drifts out over the inlet
            ParticleSystem Mist(string n, Vector3 at, Vector3 box, ParticleSystem.MinMaxCurve life2, ParticleSystem.MinMaxCurve size, float rate, int max, Color c, Vector3 drift) { var s = FxMaker.Sys(n, g, Setup.Get("Fx/Mist"), true, 12, life2, FxMaker.R(.02f, .1f), size, 0, max); s.transform.localPosition = at; FxMaker.Emit(s, rate); FxMaker.Shape(s, ParticleSystemShapeType.Box, 1, 0, box); var q = s.main; q.startColor = c; q.prewarm = true; FxMaker.Fade(s, Color.white, Color.white, (0, 0), (.25f, 1), (.7f, 1), (1, 0)); FxMaker.Size(s, (0, .7f), (1, 1.5f)); var w = s.velocityOverLifetime; w.enabled = true; w.space = ParticleSystemSimulationSpace.World; w.x = FxMaker.R(drift.x * .5f, drift.x); w.y = FxMaker.R(drift.y * .4f, drift.y); w.z = FxMaker.R(-drift.z, drift.z); return s; }
            Mist("Spray of the fall", X(foot.x + 1.2f, Sea + 1, foot.z), X(2.2f, 1, 4), FxMaker.R(3, 5.5f), FxMaker.R(2.6f, 5), 5, 30, C(.92f, .96f, 1, .34f), X(.7f, 1.6f, .5f)); Mist("Mist over the inlet", X(-3, Sea + 4.5f, 63), X(24, 4, 15), FxMaker.R(17, 27), FxMaker.R(8, 15), .55f, 14, C(.86f, .92f, 1, .15f), X(.55f, .12f, .15f));
            // gulls: three small companies, over the inlet, round the great stack, and high up
            foreach (var (n, c, rnd, tint) in new[] { ("White", C(1.55f, 1.56f, 1.58f), .8f, 0), ("Grey", C(1.3f, 1.34f, 1.4f), .8f, 1) }) { var mt = Setup.Mat("Prop/Gull" + n, "Academy/Prop"); mt.CopyPropertiesFromMaterial(Setup.Get("Prop/Parchment")); Setup.Mat("Prop/Gull" + n, "Academy/Prop", "_ATint", c, "_Edge", 0f, "_Var", .08f, "_Rough", rnd, "_Emit", C(.30f, .31f, .33f));      // light shines through the feathers: without it they are dark sticks from below
            }
            Mesh body = TreeMaker.Save(FlightBuild.Bird(false), "gull_body"), wing = TreeMaker.Save(FlightBuild.Bird(true), "gull_wing"); var r = new System.Random(21); float R(float a, float b) => a + (float)r.NextDouble() * (b - a); var all = new List<CoastLife.Gull>(); GameObject P(string n, Mesh me, string mat, Transform p) { var q = Garden.Show(n, p, me, Setup.Get(mat), false); q.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; return q; }
            foreach (var (n, at, round, way) in new[] { (4, X(9, 5, 62), 13f, 1), (4, X(38, 13, 47), 17f, -1), (3, X(16, 27, 30), 24f, 1) }) for (var i = 0; i < n; i++)
            {
                var b = Kit.Group("Gull", g); b.localScale = Vector3.one * R(.62f, .74f); P("body", body, "Prop/GullWhite", b); var w1 = P("wing", wing, "Prop/GullGrey", b).transform; var turn = Kit.Group("other side", b); turn.localScale = new Vector3(-1, 1, 1); var w2 = P("wing", wing, "Prop/GullGrey", turn).transform; var q = R(.75f, 1.2f); all.Add(new CoastLife.Gull { bird = b, right = w1, left = w2, centre = at + X(R(-3, 3), R(-3, 4), R(-3, 3)), round = new Vector2(round * q, round * q * R(.6f, .85f)), speed = way * R(7.5f, 9.5f) / (round * q), phase = i * 6.283f / n + R(-.5f, .5f) }); b.localPosition = all[^1].centre + X(all[^1].round.x, 0, 0);
            }
            // the slopes behind the way: shrubs in loose groups and boulders, so that they do not stand there bare
            { var slope = Kit.Group("Slopes", land); var n = 0; for (var i = 0; i < 900 && n < 84; i++) { float x = R(-34, -10.4f), z = R(48, 118); Near(x, z, out _, out var d, out _); if (d < 8 || Inland(x, z) < 2.5f || z > 106 && x > -9 || Mathf.PerlinNoise(x * .19f + 3, z * .19f + 8) < .50f) continue; var rock = n % 6 == 5; var at = X(x, H(x, z) - (rock ? .35f : .06f), z); if (rock) Kit.Scan("rock_moss_set_01", slope, at, X(R(-8, 8), R(0, 360), R(-8, 8)), R(1.1f, 2.6f), "rock_moss_set_01_rock0" + (1 + n % 6), false, .006f); else Kit.Scan("shrub_0" + (1 + n % 4), slope, at, X(0, R(0, 360), 0), R(.9f, 1.7f), null, false, .006f); n++; } }
            life.gulls = all.ToArray(); Debug.Log($"waterfall {top - Sea:F1} m high, from x {path[0].x:F1} to {foot.x:F1}, {path.Count} steps");
        }
    }
}
