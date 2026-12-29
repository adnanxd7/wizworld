using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Academy.EditorTools
{
    public static class Setup
    {
        const string S = "Assets/Academy/Settings/", M = "Assets/Academy/Materials/", CT = "Assets/Academy/Characters/Textures/";

        public static string Define()
        {
            var t = NamedBuildTarget.Standalone; var d = PlayerSettings.GetScriptingDefineSymbols(t).Split(';').Where(x => x != "").ToList();
            if (!d.Contains("VOLUMETRIC_FOG")) { d.Add("VOLUMETRIC_FOG"); PlayerSettings.SetScriptingDefineSymbols(t, string.Join(";", d)); }
            return string.Join(";", d);
        }

        static void P(SerializedObject o, string n, object v)
        {
            var p = o.FindProperty(n); if (p == null) { Debug.LogWarning("no property " + n); return; }
            switch (v) { case int i: p.intValue = i; break; case float f: p.floatValue = f; break; case bool b: p.boolValue = b; break; case Vector3 q: p.vector3Value = q; break; case UnityEngine.Object u: p.objectReferenceValue = u; break; }
        }

        public static string Pipeline()
        {
            if (!File.Exists(S + "Academy_RPAsset.asset")) AssetDatabase.CopyAsset("Assets/Settings/PC_RPAsset.asset", S + "Academy_RPAsset.asset");
            if (!File.Exists(S + "Academy_Renderer.asset")) AssetDatabase.CopyAsset("Assets/Settings/PC_Renderer.asset", S + "Academy_Renderer.asset");
            var rp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(S + "Academy_RPAsset.asset"); var rd = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(S + "Academy_Renderer.asset");
            var o = new SerializedObject(rp); o.FindProperty("m_RendererDataList").GetArrayElementAtIndex(0).objectReferenceValue = rd;
            P(o, "m_MSAA", 1); P(o, "m_MainLightShadowmapResolution", 4096); P(o, "m_ShadowDistance", 95f); P(o, "m_ShadowCascadeCount", 4); P(o, "m_Cascade4Split", new Vector3(.07f, .2f, .48f)); P(o, "m_ShadowDepthBias", .6f); P(o, "m_ShadowNormalBias", .6f);
            P(o, "m_AdditionalLightsShadowmapResolution", 4096); P(o, "m_AdditionalLightsShadowResolutionTierLow", 256); P(o, "m_AdditionalLightsShadowResolutionTierMedium", 512); P(o, "m_AdditionalLightsShadowResolutionTierHigh", 1024); P(o, "m_SoftShadowQuality", 2);
            P(o, "m_LightProbeSystem", 0); P(o, "m_ColorGradingMode", 1); P(o, "m_OpaqueDownsampling", 1); P(o, "m_HDRColorBufferPrecision", 0);
            o.ApplyModifiedPropertiesWithoutUndo();
            foreach (var f in rd.rendererFeatures.OfType<ScreenSpaceAmbientOcclusion>())
            {
                var so = new SerializedObject(f); P(so, "m_Settings.AOMethod", 0); P(so, "m_Settings.Downsample", true); P(so, "m_Settings.AfterOpaque", false); P(so, "m_Settings.Source", 1); P(so, "m_Settings.Intensity", 1.15f); P(so, "m_Settings.DirectLightingStrength", .3f); P(so, "m_Settings.Radius", .42f); P(so, "m_Settings.Samples", 1); P(so, "m_Settings.BlurQuality", 0); P(so, "m_Settings.Falloff", 70f); so.ApplyModifiedPropertiesWithoutUndo();
            }
#if VOLUMETRIC_FOG
            if (!rd.rendererFeatures.OfType<VolumetricFogRendererFeature>().Any())
            {
                var f = ScriptableObject.CreateInstance<VolumetricFogRendererFeature>(); f.name = "VolumetricFog"; AssetDatabase.AddObjectToAsset(f, rd); AssetDatabase.TryGetGUIDAndLocalFileIdentifier(f, out _, out long id);
                var r = new SerializedObject(rd); var a = r.FindProperty("m_RendererFeatures"); a.arraySize++; a.GetArrayElementAtIndex(a.arraySize - 1).objectReferenceValue = f; var m = r.FindProperty("m_RendererFeatureMap"); m.arraySize++; m.GetArrayElementAtIndex(m.arraySize - 1).longValue = id; r.ApplyModifiedPropertiesWithoutUndo();
            }
#endif
            EditorUtility.SetDirty(rd); EditorUtility.SetDirty(rp); AssetDatabase.SaveAssets();
            QualitySettings.renderPipeline = rp; GraphicsSettings.defaultRenderPipeline = rp;
            return "quality " + QualitySettings.names[QualitySettings.GetQualityLevel()] + " features " + string.Join(",", rd.rendererFeatures.Select(f => f ? f.name + ":" + f.isActive : "null"));
        }

        public static Texture2D Tex(string p) { var t = AssetDatabase.LoadAssetAtPath<Texture2D>(p); if (!t) Debug.LogWarning("missing texture " + p); return t; }

        /// <summary>Makes or updates a material. Values are name/value pairs; a bool switches a keyword.</summary>
        public static Material Mat(string name, string shader, params object[] kv)
        {
            var p = M + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); var sh = Shader.Find(shader); if (!sh) throw new Exception("no shader " + shader);
            if (!m) { m = new Material(sh); Directory.CreateDirectory(Path.GetDirectoryName(p)); AssetDatabase.CreateAsset(m, p); } else if (m.shader != sh) m.shader = sh;
            for (var i = 0; i < kv.Length; i += 2)
            {
                var k = (string)kv[i];
                switch (kv[i + 1])
                {
                    case Texture t: m.SetTexture(k, t); break; case float f: m.SetFloat(k, f); break; case int n: m.SetFloat(k, n); break; case double q: m.SetFloat(k, (float)q); break; case Color c: m.SetColor(k, c); break; case Vector4 v: m.SetVector(k, v); break; case Vector2 v2: m.SetVector(k, v2); break;
                    case bool b: if (b) m.EnableKeyword(k); else m.DisableKeyword(k); break; case null: m.SetTexture(k, null); break;
                }
            }
            m.enableInstancing = true; EditorUtility.SetDirty(m); return m;
        }
        public static Material Get(string name) => AssetDatabase.LoadAssetAtPath<Material>(M + name + ".mat");
        public static Color C(float r, float g, float b, float a = 1) => new Color(r, g, b, a);

        public static string CharacterMats()
        {
            foreach (var w in new[] { "Student", "Professor", "Pell" })
            {
                var skin = w == "Professor" ? C(.73f, .77f, .74f) : C(.80f, .71f, .66f);      // his photographed skin is far too red
                Mat("Char/" + w + "_Body", "Academy/Character", "_BaseMap", Tex(CT + w + "_Body_Color.png"), "_BumpMap", Tex(CT + w + "_Body_Normal.png"), "_Mask", Tex(CT + w + "_Body_Mask.png"), "_SkinTint", skin, "_Fuzz", 1.4f, "_Weave", 1.3f, "_WeaveScale", 6f, "_WeaveC", Tex(TX + "poly_wool_herringbone_c.jpg"), "_WeaveN", Tex(TX + "poly_wool_herringbone_nor.jpg"));
                Mat("Char/" + w + "_Head", "Academy/Character", "_BaseMap", Tex(CT + w + "_Head_Color.png"), "_BumpMap", Tex(CT + w + "_Head_Normal.png"), "_Mask", Tex(CT + w + "_Head_Mask.png"), "_SkinTint", skin, "_RimLight", C(.36f, .38f, .40f), "_Fuzz", 0f);
            }
            Mat("Char/Student_Hair", "Academy/Hair", "_BaseMap", Tex(CT + "Student_Locks_Color.png"), "_BumpMap", Tex(CT + "Student_Locks_Normal.png"), "_BaseColor", C(.56f, .60f, .70f), "_Spec", .75f);
            Mat("Char/Professor_Hair", "Academy/Hair", "_BaseMap", Tex(CT + "Professor_Hair_Color.png"), "_Spec", .25f);
            return "ok";
        }

        const string TX = "Assets/Academy/Art/Tex/", TM = "Assets/Academy/Art/Tex/m/";
        static Texture2D TexQ(string p) => AssetDatabase.LoadAssetAtPath<Texture2D>(p);

        /// <summary>One material per scanned model: rocks and props get Scan, plants get Foliage.</summary>
        public static string ScanMats()
        {
            var n = 0; var moss = Tex(TX + "coast_sand_rocks_02_c.jpg");
            var mossy = new HashSet<string> { "mountainside", "namaqualand_cliff_01", "namaqualand_cliff_02", "coastal_cliff_01", "rock_face_01", "rock_face_02", "rock_moss_set_01", "rock_moss_set_02", "boulder_01", "namaqualand_boulder_02", "namaqualand_boulders_01", "root_cluster_01", "pine_roots_a", "pine_roots_b", "root_cluster_02", "tree_stump_01", "stone_fire_pit", "dead_quiver_trunk", "dead_tree_trunk_02", "gothic_statue", "lion_head", "rock_07", "rock_09", "stone_01", "namaqualand_rocks_01" };
            foreach (var f in Directory.GetFiles(TM, "*_c.*"))
            {
                if (f.EndsWith(".meta")) continue; var b = Path.GetFileNameWithoutExtension(f); b = b.Substring(0, b.Length - 2); var leaf = b.EndsWith("_leaf"); if (leaf) b = b.Substring(0, b.Length - 5); n++;
                var c = TexQ(f.Replace('\\', '/')); var nm = TexQ(TM + b + "_nor.jpg"); var arm = TexQ(TM + b + "_arm.jpg");
                if (leaf) Mat("Scan/" + b, "Academy/Foliage", "_BaseMap", c, "_BumpMap", nm, "_ARM", arm);
                else { var ms = mossy.Contains(b); Mat("Scan/" + b, "Academy/Scan", "_BaseMap", c, "_BumpMap", nm, "_ARM", arm, "_M", moss, "_MossOn", ms ? 1 : 0, "_MOSS", ms, "_Moss", .25f); }
            }
            AssetDatabase.SaveAssets(); return n + " scan materials";
        }

        static object[] St(string a, float scale) => new object[] { "_A", Tex(TX + a + "_c.jpg"), "_AN", Tex(TX + a + "_nor.jpg"), "_AM", Tex(TX + a + "_arm.jpg"), "_AScale", scale };
        static object[] Gr(string a, float scale) => new object[] { "_B", Tex(TX + a + "_c.jpg"), "_BN", Tex(TX + a + "_nor.jpg"), "_BM", Tex(TX + a + "_arm.jpg"), "_BScale", scale, "_Ground", 1, "_GROUND", true };
        static object[] Moss(float amount, float up = 1) => new object[] { "_M", Tex(TX + "coast_sand_rocks_02_c.jpg"), "_MossOn", 1, "_MOSS", true, "_Moss", amount, "_MossUp", up, "_MTint", C(.62f, .70f, .46f) };
        public static object[] J(params object[][] a) => a.SelectMany(x => x).ToArray();

        public static string StoneMats()
        {
            // ruins: cut stone blocks, floor slabs, carved panels
            Mat("Stone/Block", "Academy/Stone", J(St("rock_boulder_dry", .42f), Moss(.32f), new object[] { "_ATint", C(.62f, .60f, .56f), "_ANormal", 1.3f, "_Rough", 1.05f, "_Edge", .8f, "_Var", .7f, "_Shift", 1f }));
            Mat("Stone/BlockDark", "Academy/Stone", J(St("dark_rock_02", .40f), Moss(.22f), new object[] { "_ATint", C(1.5f, 1.45f, 1.4f), "_ANormal", 1.2f, "_Edge", .9f, "_Var", .7f }));
            Mat("Stone/Slab", "Academy/Stone", J(St("marble_cliff_05", .38f), Moss(.30f, .7f), new object[] { "_ATint", C(.58f, .56f, .53f), "_ANormal", 1.1f, "_Edge", .7f, "_Var", .8f, "_Wet", .15f }));
            Mat("Stone/Cave", "Academy/Stone", J(St("dark_rock_02", .22f), Gr("river_small_rocks", .35f), Moss(.10f), new object[] { "_ATint", C(1.45f, 1.42f, 1.42f), "_ANormal", 1.7f, "_Macro", 1, "_MACRO", true, "_Wet", .35f, "_BTint", C(.75f, .74f, .74f), "_WorldGrain", 1, "ACADEMY_REST_WS", true, "_Var", 0f, "_Edge", .5f }));
            Mat("Stone/Cliff", "Academy/Stone", J(St("rock_wall_02", .16f), Gr("aerial_grass_rock", .22f), Moss(.35f), new object[] { "_ATint", C(1.1f, 1.08f, 1.05f), "_ANormal", 1.6f, "_Macro", 1, "_MACRO", true, "_WorldGrain", 1, "ACADEMY_REST_WS", true, "_Var", 0f, "_Edge", .4f }));
            // the same cut stone for walls that never move: grain fixed to the world, every block with its own piece of stone
            var ws = new object[] { "_WorldGrain", 1, "ACADEMY_REST_WS", true, "_Shift", 1f }; Mat("Stone/Wall", "Academy/Stone", J(St("rock_boulder_dry", .42f), Moss(.32f), new object[] { "_ATint", C(.62f, .60f, .56f), "_ANormal", 1.3f, "_Rough", 1.05f, "_Edge", .8f, "_Var", .7f }, ws));
            Mat("Stone/Floor", "Academy/Stone", J(St("marble_cliff_05", .38f), Moss(.26f, .55f), new object[] { "_ATint", C(.52f, .50f, .47f), "_ANormal", 1.2f, "_Edge", .7f, "_Var", .8f, "_Wet", .18f }, ws));
            Mat("Stone/Mortar", "Academy/Stone", J(St("river_small_rocks", .6f), new object[] { "_MossOn", 0, "_MOSS", false, "_ATint", C(.30f, .28f, .25f), "_ANormal", 1f, "_Edge", 0f, "_Var", 0f, "_WorldGrain", 1, "ACADEMY_REST_WS", true }));
            // glowing minerals
            Mat("Fx/Crystal", "Academy/Crystal"); Mat("Fx/CrystalBlue", "Academy/Crystal", "_BaseColor", C(.10f, .24f, .5f), "_GlowA", C(.18f, .75f, 2.2f), "_GlowB", C(.45f, .95f, 1.9f)); Mat("Fx/CrystalGreen", "Academy/Crystal", "_BaseColor", C(.12f, .42f, .34f), "_GlowA", C(.22f, 1.7f, 1.25f), "_GlowB", C(.6f, 1.6f, 1.2f));
            // hand-modelled props
            object[] Pr(string a, float sc) => new object[] { "_A", Tex(TX + a + "_c.jpg"), "_AN", Tex(TX + a + "_nor.jpg"), "_AM", Tex(TX + a + "_arm.jpg"), "_AScale", sc };
            Mat("Prop/Satchel", "Academy/Prop", J(Pr("brown_leather", 2.6f), new object[] { "_ATint", C(.75f, .62f, .52f), "_Edge", .8f, "_EdgeTint", C(.55f, .36f, .2f) }));
            Mat("Prop/Brass", "Academy/Prop", J(Pr("metal_plate_02", 3f), new object[] { "_ATint", C(6f, 4.4f, 2.1f), "_Metal", 1f, "_Rough", .55f, "_Edge", 1f, "_EdgeTint", C(1f, .82f, .48f) }));
            Mat("Prop/Iron", "Academy/Prop", J(Pr("metal_plate_02", 1.4f), new object[] { "_ATint", C(1.6f, 1.5f, 1.45f), "_Metal", .85f, "_Rough", .8f, "_Edge", 1f, "_EdgeTint", C(.6f, .55f, .5f) }));
            Mat("Prop/Wood", "Academy/Prop", J(Pr("dark_wood", 1.2f), new object[] { "_ATint", C(.55f, .55f, .58f), "_Edge", .8f, "_EdgeTint", C(.5f, .3f, .16f), "_Rough", .85f }));
            Mat("Prop/WoodLight", "Academy/Prop", J(Pr("wood_table_001", 1.5f), new object[] { "_ATint", C(1.3f, 1.2f, 1.1f), "_Edge", .8f, "_EdgeTint", C(.6f, .38f, .2f), "_Rough", .8f }));
            Mat("Prop/Velvet", "Academy/Prop", J(Pr("velour_velvet", 1.8f), new object[] { "_ATint", C(.12f, .42f, .40f), "_Edge", .2f, "_EdgeTint", C(.2f, .5f, .5f) }));
            Mat("Prop/Jacquard", "Academy/Prop", J(Pr("quatrefoil_jacquard_fabric", 1.5f), new object[] { "_ATint", C(.18f, .55f, .45f), "_Edge", .2f }));
            Mat("Prop/Parchment", "Academy/Prop", J(Pr("worn_cracked_plaster", .4f), new object[] { "_ATint", C(1.25f, 1.12f, .88f), "_ANormal", .2f, "_Edge", .3f }));
            Mat("Char/Satchel", "Academy/Character", "_BaseMap", Tex(TX + "brown_leather_c.jpg"), "_BumpMap", Tex(TX + "brown_leather_nor.jpg"), "_Mask", Tex(CT + "Leather_Mask.png"), "_BaseColor", C(.72f, .58f, .48f), "_Fuzz", 0f, "_ANormal", 1.2f);
            Mat("Char/Scarf", "Academy/Character", "_BaseMap", Tex(TX + "poly_wool_herringbone_c.jpg"), "_BumpMap", Tex(TX + "poly_wool_herringbone_nor.jpg"), "_Mask", Tex(CT + "Cloth_Mask.png"), "_BaseColor", C(.22f, .42f, .30f), "_Fuzz", 1.8f, "_ANormal", 1.6f);
            Mat("Char/Pell_Scarf", "Academy/Character", "_BaseMap", Tex(TX + "poly_wool_herringbone_c.jpg"), "_BumpMap", Tex(TX + "poly_wool_herringbone_nor.jpg"), "_Mask", Tex(CT + "Cloth_Mask.png"), "_BaseColor", C(.50f, .10f, .10f), "_Fuzz", 1.8f, "_ANormal", 1.6f);
            Mat("Char/Pell_Hair", "Academy/Hair", "_BaseMap", Tex(CT + "Pell_Hair_Color.png"), "_Spec", .04f, "_BaseColor", C(.75f, .72f, .72f));
            Mat("Char/Bandage", "Academy/Character", "_BaseMap", Tex(TX + "poly_wool_herringbone_c.jpg"), "_BumpMap", Tex(TX + "poly_wool_herringbone_nor.jpg"), "_Mask", Tex(CT + "Cloth_Mask.png"), "_BaseColor", C(1.75f, 1.62f, 1.4f), "_Fuzz", .8f, "_ANormal", 1.2f);
            AssetDatabase.SaveAssets(); return "stone and prop materials ok";
        }

        public static string BeastMats()
        {
            object[] B(string a, float sc, Color t, Color b, float n, float rough, float edge) => new object[] { "_A", Tex(TX + a + "_c.jpg"), "_AN", Tex(TX + a + "_nor.jpg"), "_AM", Tex(TX + a + "_arm.jpg"), "_AScale", sc, "_ATint", t, "_Belly", b, "_ANormal", n, "_Rough", rough, "_Edge", edge };
            Mat("Beast/DragonHide", "Academy/Beast", J(B("worn_cracked_plaster", .50f, C(.50f, .45f, .44f), C(.95f, .78f, .60f), 1.6f, .62f, .45f), new object[] { "_ScalesOn", 1, "_SCALES", true, "_ScaleSize", 7.5f, "_ScaleBump", .85f })); Mat("Beast/DragonWing", "Academy/Beast", J(B("worn_cracked_plaster", .6f, C(.24f, .17f, .155f), C(.30f, .20f, .17f), .8f, .8f, .2f), new object[] { "_Skin", C(.17f, .10f, .085f), "_Through", C(.95f, .30f, .12f) }));
            Mat("Beast/Horn", "Academy/Beast", J(B("worn_cracked_plaster", 1.4f, C(.52f, .46f, .40f), C(.40f, .35f, .30f), .5f, .5f, 1.2f))); Mat("Beast/Tooth", "Academy/Beast", J(B("worn_cracked_plaster", .6f, C(1.25f, 1.12f, .9f), C(1.25f, 1.12f, .9f), .3f, .5f, .3f)));
            var moss = new object[] { "_M", Tex(TX + "coast_sand_rocks_02_c.jpg"), "_MossOn", 1, "_MOSS", true, "_MTint", C(.62f, .70f, .46f) }; Mat("Beast/Guardian", "Academy/Beast", J(B("dark_rock_02", .62f, C(1.55f, 1.5f, 1.42f), C(1.1f, 1.06f, 1f), 1.5f, 1f, .9f), moss, new object[] { "_Moss", .20f, "_Glow", .6f, "_GlowColor", C(4.2f, 1.35f, .22f) }));
            Mat("Beast/GuardianStone", "Academy/Beast", J(B("rock_boulder_dry", .55f, C(.60f, .58f, .54f), C(.45f, .43f, .40f), 1.5f, 1.05f, .8f), moss, new object[] { "_Moss", .42f, "_Glow", 0f })); Mat("Beast/GuardianHorn", "Academy/Beast", J(B("dark_rock_02", .9f, C(.85f, .80f, .74f), C(.7f, .66f, .6f), 1.1f, .7f, 1.1f), new object[] { "_Glow", 0f }));
            Mat("Beast/DragonEye", "Academy/Eye", "_Iris", C(1.5f, .72f, .09f), "_Rim", C(.45f, .08f, .01f), "_Pupil", .26f, "_Slit", 1f, "_Size", .85f, "_Lid", .24f, "_LidColor", C(.10f, .085f, .08f)); Mat("Beast/GuardianEye", "Academy/Eye", "_Iris", C(3.4f, 1.5f, .25f), "_Rim", C(1.4f, .35f, .04f), "_Pupil", 0f, "_Slit", 0f, "_Size", 1.35f, "_White", C(.05f, .03f, .02f), "_Lid", .56f); AssetDatabase.SaveAssets(); return "creature materials ok";
        }

        public static string UVs()
        {
            var o = ""; foreach (var f in new[] { "Student", "Professor", "Satchel" }) foreach (var a in AssetDatabase.LoadAllAssetsAtPath("Assets/Academy/Characters/" + f + ".fbx")) if (a is Mesh m) { var uv = m.uv; var hi = new Vector2(-9, -9); var lo = -hi; foreach (var q in uv) { hi = Vector2.Max(hi, q); lo = Vector2.Min(lo, q); } o += f + "/" + m.name + " v" + m.vertexCount + " uv" + uv.Length + " " + lo + hi + " shapes" + m.blendShapeCount + "\n"; }
            return o;
        }

        public static string Shaders()
        {
            var o = "";
            foreach (var g in AssetDatabase.FindAssets("t:Shader", new[] { "Assets/Academy/Shaders" }))
            {
                var p = AssetDatabase.GUIDToAssetPath(g); var s = AssetDatabase.LoadAssetAtPath<Shader>(p); var ms = ShaderUtil.GetShaderMessages(s);
                o += s.name + (ms.Length == 0 ? " ok" : "\n  " + string.Join("\n  ", ms.Select(x => x.severity + " " + x.message + " (" + Path.GetFileName(x.file) + ":" + x.line + ")").Distinct().Take(8))) + "\n";
            }
            return o;
        }
    }
}
