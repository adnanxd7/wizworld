using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Academy
{
    /// <summary>Volumetric fog and light that also work in a browser: 18 samples of air along every ray, lit by the sun through its shadow map and by soft shafts indoors. Drawn small, smoothed, and laid over the picture.</summary>
    public class AirLight : ScriptableRendererFeature
    {
        public Shader shader; [Range(1, 4), Tooltip("2 = half the size of the picture")] public int small = 2; Material m; Pass pass; public static bool Off; /// <summary>For slow graphics chips: drawn smaller, with fewer samples.</summary>
        public static bool Weak; static readonly int Steps = Shader.PropertyToID("_AirSteps"), Fog = Shader.PropertyToID("_AFog"), Tex = Shader.PropertyToID("_BlitTexture"), Bias = Shader.PropertyToID("_BlitScaleBias"), Size = Shader.PropertyToID("_ASmall");
        public override void Create() { if (shader && !m) m = CoreUtils.CreateEngineMaterial(shader); pass = new Pass { renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing }; }
        protected override void Dispose(bool all) { CoreUtils.Destroy(m); m = null; }
        public override void AddRenderPasses(ScriptableRenderer r, ref RenderingData d) { var k = d.cameraData.cameraType; if (Off || !m || k == CameraType.Preview || k == CameraType.Reflection || Shader.GetGlobalVector(Fog).x <= 0) return; pass.ConfigureInput(ScriptableRenderPassInput.Depth); pass.m = m; pass.small = Weak ? small + 1 : small; Shader.SetGlobalFloat(Steps, Weak ? 10 : 18); r.EnqueuePass(pass); }
        class Pass : ScriptableRenderPass
        {
            public Material m; public int small = 2; class Data { public Material m; public TextureHandle from; public int pass; public Vector4 size; } static readonly MaterialPropertyBlock mp = new MaterialPropertyBlock();
            public override void RecordRenderGraph(RenderGraph g, ContextContainer f)
            {
                var res = f.Get<UniversalResourceData>(); var cam = f.Get<UniversalCameraData>(); var d = cam.cameraTargetDescriptor; if (!res.cameraDepthTexture.IsValid()) return; int w = Mathf.Max(d.width / small, 8), h = Mathf.Max(d.height / small, 8);
                TextureHandle T(string n) => g.CreateTexture(new TextureDesc(w, h) { format = GraphicsFormat.R16G16B16A16_SFloat, name = n, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, clearBuffer = false }); var a = T("_AirA"); var b = T("_AirB"); var size = new Vector4(1f / w, 1f / h, w, h);
                Step(g, res, TextureHandle.nullHandle, a, 0, size, "Air light"); Step(g, res, a, b, 1, size, "Air smooth across"); Step(g, res, b, a, 2, size, "Air smooth down"); Step(g, res, a, res.activeColorTexture, 3, size, "Air over the picture");
            }
            void Step(RenderGraph g, UniversalResourceData res, TextureHandle from, TextureHandle to, int pass, Vector4 size, string name)
            {
                using var b = g.AddRasterRenderPass<Data>(name, out var q); q.m = m; q.from = from; q.pass = pass; q.size = size; if (from.IsValid()) b.UseTexture(from); b.UseTexture(res.cameraDepthTexture); if (pass == 0 && res.mainShadowsTexture.IsValid()) b.UseTexture(res.mainShadowsTexture); b.UseAllGlobalTextures(true); b.SetRenderAttachment(to, 0, pass == 3 ? AccessFlags.ReadWrite : AccessFlags.WriteAll);
                b.SetRenderFunc(static (Data x, RasterGraphContext c) => { mp.Clear(); if (x.from.IsValid()) mp.SetTexture(Tex, x.from); mp.SetVector(Bias, new Vector4(1, 1, 0, 0)); mp.SetVector(Size, x.size); c.cmd.DrawProcedural(Matrix4x4.identity, x.m, x.pass, MeshTopology.Triangles, 3, 1, mp); });
            }
        }
    }
}
