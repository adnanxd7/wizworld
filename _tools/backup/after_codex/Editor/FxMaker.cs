using UnityEditor;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Makes the shared magic, dust and spark effects.</summary>
    public static class FxMaker
    {
        const string F = "Assets/Academy/Art/Fx/", P = "Assets/Academy/Prefabs/Fx/";
        static Color C(float r, float g, float b, float a = 1) => new Color(r, g, b, a);
        public static ParticleSystem.MinMaxCurve R(float a, float b) => new ParticleSystem.MinMaxCurve(a, b);

        public static Material Glow(string n, int shape, Color c, float soft = .25f, float speed = 1) => Setup.Mat("Fx/" + n, "Academy/Glow", "_Flow", Setup.Tex(F + "flow_data.png"), "_Shape", shape, "_BaseColor", c, "_Soft", soft, "_Speed", speed);
        /// <summary>Bare stone for small falling pieces.</summary>
        public static Material Grit() { var m = Setup.Mat("Fx/Grit", "Academy/Stone"); m.CopyPropertiesFromMaterial(Setup.Get("Stone/Block")); return Setup.Mat("Fx/Grit", "Academy/Stone", "_Moss", 0f, "_ATint", new Color(.42f, .40f, .37f), "_WorldGrain", 0f, "ACADEMY_REST_WS", false); }
        public static Material Smoke(string n, Color c, float soft = .8f, float glow = 0, float near = 1.2f) => Setup.Mat("Fx/" + n, "Academy/Smoke", "_SA", Setup.Tex(F + "smoke_a_data.png"), "_SB", Setup.Tex(F + "smoke_b_data.png"), "_BaseColor", c, "_Soft", soft, "_Glow", glow, "_Near", near);

        public static ParticleSystem Sys(string n, Transform parent, Material m, bool loop, float dur, ParticleSystem.MinMaxCurve life, ParticleSystem.MinMaxCurve speed, ParticleSystem.MinMaxCurve size, float grav, int max)
        {
            var g = new GameObject(n); if (parent) g.transform.SetParent(parent, false); var s = g.AddComponent<ParticleSystem>(); s.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); var a = s.main; a.loop = loop; a.duration = dur; a.startLifetime = life; a.startSpeed = speed; a.startSize = size; a.gravityModifier = grav; a.maxParticles = max; a.playOnAwake = loop; a.simulationSpace = ParticleSystemSimulationSpace.World; a.startRotation = R(0, 6.28f);
            var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.maxParticleSize = 3; return s;
        }
        public static void Shape(ParticleSystem s, ParticleSystemShapeType t, float radius, float angle = 25, Vector3? scale = null) { var q = s.shape; q.enabled = true; q.shapeType = t; q.radius = radius; q.angle = angle; if (scale != null) q.scale = scale.Value; }
        public static void Emit(ParticleSystem s, float rate, int burst = 0) { var e = s.emission; e.enabled = true; e.rateOverTime = rate; if (burst > 0) e.SetBursts(new[] { new ParticleSystem.Burst(0, burst) }); }
        public static void Fade(ParticleSystem s, Color a, Color b, params (float, float)[] al) { var c = s.colorOverLifetime; c.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(a, 0), new GradientColorKey(b, 1) }, System.Array.ConvertAll(al, k => new GradientAlphaKey(k.Item2, k.Item1))); c.color = g; }
        public static void Size(ParticleSystem s, params (float, float)[] k) { var z = s.sizeOverLifetime; z.enabled = true; var c = new AnimationCurve(); foreach (var (t, v) in k) c.AddKey(t, v); z.size = new ParticleSystem.MinMaxCurve(1, c); }
        public static void Slow(ParticleSystem s, float drag) { var l = s.limitVelocityOverLifetime; l.enabled = true; l.limit = 100; l.drag = drag; l.multiplyDragByParticleSize = false; }
        public static void Curl(ParticleSystem s, float str, float freq, float scroll = .3f) { var n = s.noise; n.enabled = true; n.strength = str; n.frequency = freq; n.scrollSpeed = scroll; n.quality = ParticleSystemNoiseQuality.Medium; }
        public static void Sheet(ParticleSystem s) { var t = s.textureSheetAnimation; t.enabled = true; t.numTilesX = 4; t.numTilesY = 4; t.frameOverTime = 0; t.startFrame = R(0, .999f); }
        public static void Spin(ParticleSystem s, float a) { var r = s.rotationOverLifetime; r.enabled = true; r.z = R(-a, a); }
        static ParticleSystem Keep(ParticleSystem s) { var g = PrefabUtility.SaveAsPrefabAsset(s.gameObject, P + s.name + ".prefab"); Object.DestroyImmediate(s.gameObject); return g.GetComponent<ParticleSystem>(); }

        public static string Build()
        {
            var fx = AssetDatabase.LoadAssetAtPath<Fx>("Assets/Academy/Resources/Fx.asset"); if (!fx) { fx = ScriptableObject.CreateInstance<Fx>(); AssetDatabase.CreateAsset(fx, "Assets/Academy/Resources/Fx.asset"); }
            fx.ribbon = Glow("Ribbon", 2, Color.white, .1f); fx.glow = Glow("Glow", 1, Color.white); fx.spark = Glow("Spark", 1, C(3, 3, 3), .05f); fx.ring = Glow("Ring", 4, Color.white, .15f); fx.mote = Glow("Mote", 1, C(.5f, .45f, .38f), .2f); fx.rune = Glow("Star", 3, Color.white, .05f); Glow("Flame", 5, C(1, .5f, .15f), .02f); Glow("Shaft", 6, C(.6f, .7f, .8f), 1.5f, .4f);
            fx.dust = Smoke("Dust", C(.46f, .41f, .345f, .40f)); fx.smoke = Smoke("SmokeDark", C(.16f, .15f, .15f, .8f)); Smoke("Mist", C(.8f, .85f, .9f, .22f), 2.5f, 0, 3); fx.shield = Setup.Mat("Fx/Shield", "Academy/Shield", "_Flow", Setup.Tex(F + "flow_data.png"), "_BaseColor", C(.27f, .66f, 1.45f), "_Edge", C(2.6f, 1.8f, .75f));
            // a spell landing
            var b = Sys("SpellBurst", null, fx.spark, false, 1, R(.35f, 1.1f), R(1.5f, 7), R(.018f, .055f), .25f, 160); Emit(b, 0, 70); Shape(b, ParticleSystemShapeType.Hemisphere, .1f); Slow(b, 3.2f); Curl(b, .8f, 1.2f); Size(b, (0, 1), (.6f, .7f), (1, 0));
            var bg = Sys("glow", b.transform, fx.glow, false, 1, R(.25f, .4f), 0, R(1.6f, 2.2f), 0, 3); Emit(bg, 0, 1); Size(bg, (0, .3f), (.2f, 1), (1, .4f)); Fade(bg, Color.white, Color.white, (0, 1), (1, 0)); var br = Sys("ring", b.transform, fx.ring, false, 1, .55f, 0, 2.6f, 0, 2); Emit(br, 0, 1); Size(br, (0, .1f), (1, 1)); Fade(br, Color.white, Color.white, (0, .8f), (1, 0)); fx.burst = Keep(b);
            var z = Sys("Fizzle", null, fx.spark, false, 1, R(.4f, .9f), R(.4f, 2), R(.012f, .03f), 1, 40); Emit(z, 0, 22); Shape(z, ParticleSystemShapeType.Sphere, .08f); Size(z, (0, 1), (1, 0)); var zs = Sys("dust", z.transform, fx.dust, false, 1, R(.9f, 1.6f), R(.1f, .5f), R(.35f, .7f), -.03f, 8); Emit(zs, 0, 5); Shape(zs, ParticleSystemShapeType.Sphere, .1f); Sheet(zs); Fade(zs, Color.white, Color.white, (0, 0), (.15f, .5f), (1, 0)); Size(zs, (0, .5f), (1, 1.6f)); fx.fizzle = Keep(z);
            // stone dust, falling grit
            var d = Sys("DustPuff", null, fx.dust, false, 1, R(1.8f, 4.2f), R(.3f, 1.9f), R(.7f, 1.8f), -.012f, 40); Emit(d, 0, 16); Shape(d, ParticleSystemShapeType.Hemisphere, .5f); d.transform.rotation = Quaternion.Euler(-90, 0, 0); Slow(d, 1.6f); Sheet(d); Spin(d, .35f); Fade(d, Color.white, Color.white, (0, 0), (.08f, .75f), (.45f, .4f), (1, 0)); Size(d, (0, .45f), (.3f, 1), (1, 1.9f));
            var dg = Sys("grit dust", d.transform, Grit(), false, 1, R(.6f, 1.3f), R(1, 4), R(.02f, .07f), 1, 40); Emit(dg, 0, 18); Shape(dg, ParticleSystemShapeType.Hemisphere, .4f); var gr = dg.GetComponent<ParticleSystemRenderer>(); gr.renderMode = ParticleSystemRenderMode.Mesh; gr.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); var dc = dg.collision; dc.enabled = true; dc.type = ParticleSystemCollisionType.World; dc.bounce = .25f; dc.dampen = .4f; fx.dustPuff = Keep(d);
            // sparks rising from mended stone
            var u = Sys("SparksUp", null, fx.spark, false, 1.2f, R(.8f, 2.2f), R(.2f, .9f), R(.012f, .04f), -.12f, 120); Emit(u, 55); Shape(u, ParticleSystemShapeType.Box, 1, 0, new Vector3(1.2f, .3f, 1.2f)); Curl(u, .6f, .9f); Size(u, (0, 0), (.15f, 1), (1, 0)); fx.sparksUp = Keep(u);
            // chunks thrown by a hit
            var e = Sys("Debris", null, Grit(), false, 1, R(1.2f, 2.4f), R(2, 8), R(.05f, .24f), 1, 60); Emit(e, 0, 34); Shape(e, ParticleSystemShapeType.Hemisphere, .4f); e.transform.rotation = Quaternion.Euler(-90, 0, 0); var er = e.GetComponent<ParticleSystemRenderer>(); er.renderMode = ParticleSystemRenderMode.Mesh; er.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); er.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; var ec = e.collision; ec.enabled = true; ec.type = ParticleSystemCollisionType.World; ec.bounce = .3f; ec.dampen = .35f; Spin(e, 6); Size(e, (0, 1), (.85f, 1), (1, 0));
            var ed = Sys("dust", e.transform, fx.dust, false, 1, R(1.4f, 3), R(1, 4), R(1, 2.4f), 0, 24); Emit(ed, 0, 14); Shape(ed, ParticleSystemShapeType.Hemisphere, .5f); Slow(ed, 2); Sheet(ed); Spin(ed, .4f); Fade(ed, Color.white, Color.white, (0, 0), (.06f, .9f), (1, 0)); Size(ed, (0, .4f), (1, 1.7f)); fx.debris = Keep(e);
            var m = Sys("Embers", null, fx.spark, true, 5, R(2, 5), R(.1f, .5f), R(.008f, .022f), -.05f, 80); Emit(m, 14); Shape(m, ParticleSystemShapeType.Box, 1, 0, new Vector3(1.5f, .3f, 1.5f)); Curl(m, .5f, .6f); Size(m, (0, 0), (.1f, 1), (1, 0)); var mm = m.main; mm.startColor = C(1, .5f, .15f); fx.embers = Keep(m);
            EditorUtility.SetDirty(fx); AssetDatabase.SaveAssets(); return "effects ready";
        }
    }
}
