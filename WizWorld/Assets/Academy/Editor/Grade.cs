using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Academy.EditorTools
{
    /// <summary>Colour, bloom, fog and lens settings for each place in the story.</summary>
    public static class Grade
    {
        public class G
        {
            public float exposure = 0, contrast = 8, saturation = -4, temp = 0, tint = 0, bloom = .28f, bloomAt = 1.05f, bloomMost = 65472, scatter = .68f, vignette = .24f, grain = .12f, shade = 2.4f, shadeSize = 1.1f, shadeLit = .42f; public Color bloomTint = Color.white, filter = Color.white, shadows = new Color(1, 1, 1), mids = new Color(1, 1, 1), highs = new Color(1, 1, 1);
            public bool fog = true; public float density = .02f, baseH = 0, maxH = 40, aniso = .55f, far = 90, scatterMore = 0, analytic = .004f; public Color albedo = new Color(.8f, .85f, .9f), farColor = new Color(.5f, .6f, .7f); public bool height = true, analyticHeight = true; public float analyticBase = 0, analyticMax = 400, maxDist = 3000;
        }
        public static VolumeProfile Profile(string name, G g)
        {
            var path = "Assets/Academy/Settings/Look_" + name + ".asset"; var p = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path); if (!p) { p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, path); }
            foreach (var c in p.components.ToArray()) { p.components.Remove(c); UnityEngine.Object.DestroyImmediate(c, true); }
            T A<T>() where T : VolumeComponent { var c = p.Add<T>(false); c.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(c, p); return c; }
            A<Tonemapping>().mode.Override(TonemappingMode.ACES); var b = A<Bloom>(); b.intensity.Override(g.bloom); b.threshold.Override(g.bloomAt); b.clamp.Override(g.bloomMost); b.scatter.Override(g.scatter); b.tint.Override(g.bloomTint); b.highQualityFiltering.Override(true);
            var ca = A<ColorAdjustments>(); ca.postExposure.Override(g.exposure); ca.contrast.Override(g.contrast); ca.saturation.Override(g.saturation); ca.colorFilter.Override(g.filter); var wb = A<WhiteBalance>(); wb.temperature.Override(g.temp); wb.tint.Override(g.tint);
            var sh = A<ShadowsMidtonesHighlights>(); Vector4 V(Color c) => new Vector4(c.r, c.g, c.b, 0); sh.shadows.Override(V(g.shadows)); sh.midtones.Override(V(g.mids)); sh.highlights.Override(V(g.highs));
            var v = A<Vignette>(); v.intensity.Override(g.vignette); v.smoothness.Override(.45f); var gr = A<FilmGrain>(); gr.type.Override(FilmGrainLookup.Thin2); gr.intensity.Override(g.grain); gr.response.Override(.8f);
            // GTAO: soft shade where surfaces meet. The engine reads it from here, not from the renderer's own settings
            var ao = A<ScreenSpaceAmbientOcclusionVolumeOverride>(); ao.SetAllOverridesTo(true); ao.mode = ScreenSpaceAmbientOcclusionMode.GTAO; ao.quality = ScreenSpaceAmbientOcclusionQuality.Custom; ao.sampleCount = ScreenSpaceAmbientOcclusionSampleCount.Medium; ao.downsample = true; ao.blurQuality = ScreenSpaceAmbientOcclusionBlurQuality.High; ao.depthSource = ScreenSpaceAmbientOcclusionDepthSource.DepthNormals; ao.afterOpaque = false; ao.falloffDistance = 70; ao.minimumRadiusInPixels = 24; ao.useComputeShader = false; ao.intensity = g.shade; ao.radius = g.shadeSize; ao.directLightingStrength = g.shadeLit;
#if VOLUMETRIC_FOG
            if (g.fog)
            {
                var f = A<FogVolumeComponent>(); f.volumetricFogEnabled.Override(true); f.volumetricFogDensity.Override(g.density); Enum(f.volumetricFogDensityMode, g.height ? "Height" : "Constant"); f.volumetricFogAlbedo.Override(g.albedo); f.volumetricFogBaseHeight.Override(g.baseH); f.volumetricFogMaximumHeight.Override(g.maxH); f.anisotropy.Override(g.aniso); f.cutoffDistance.Override(g.far);
                f.analyticFogEnabled.Override(g.analytic > 0); f.analyticFogColor.Override(g.farColor); f.analyticFogDensity.Override(g.analytic); Enum(f.analyticFogDensityMode, g.analyticHeight ? "Height" : "Constant"); f.analyticFogBaseHeight.Override(g.analyticBase); f.analyticFogMaximumHeight.Override(g.analyticMax); f.maxFogDistance.Override(g.maxDist);
            }
#endif
            EditorUtility.SetDirty(p); AssetDatabase.SaveAssets(); return p;
        }
        /// <summary>The lens for talks and close looks: nothing is blurred until CamRig opens it.</summary>
        public static Volume Lens(Transform parent)
        {
            const string path = "Assets/Academy/Settings/Look_Lens.asset"; var p = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path); if (!p) { p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, path); var d = p.Add<DepthOfField>(false); d.name = nameof(DepthOfField); AssetDatabase.AddObjectToAsset(d, p); d.mode.Override(DepthOfFieldMode.Bokeh); d.focusDistance.Override(3); d.focalLength.Override(45); d.aperture.Override(2.8f); d.bladeCount.Override(6); d.bladeCurvature.Override(.8f); EditorUtility.SetDirty(p); AssetDatabase.SaveAssets(); }
            var v = new GameObject("Lens").AddComponent<Volume>(); v.transform.SetParent(parent, false); v.isGlobal = true; v.priority = 900; v.weight = 0; v.sharedProfile = p; return v;
        }
        static void Enum(VolumeParameter q, string v) { var t = q.GetType(); while (t != null && !(t.IsGenericType && t.GetGenericTypeDefinition() == typeof(VolumeParameter<>))) t = t.BaseType; var e = t.GetGenericArguments()[0]; t.GetProperty("value").SetValue(q, System.Enum.Parse(e, v)); q.overrideState = true; }
        public static Volume Put(string name, G g, Transform parent = null, bool global = true, float weight = 1, float priority = 0) { var o = new GameObject("Look " + name); if (parent) o.transform.SetParent(parent, false); var v = o.AddComponent<Volume>(); v.isGlobal = global; v.weight = weight; v.priority = priority; v.sharedProfile = Profile(name, g); return v; }
    }
}
