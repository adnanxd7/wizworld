using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Academy
{
    /// <summary>A true mirror image for a flat piece of water: a second, smaller camera looks at the scene from below the surface.</summary>
    [DefaultExecutionOrder(200)]
    public class PlanarMirror : MonoBehaviour
    {
        public float scale = .5f, near = 26, lift = .03f; public LayerMask see = ~(1 << 4 | 1 << 11); public int rendererIndex = 1; Camera cam; RenderTexture rt; Renderer me; MaterialPropertyBlock mp; public Bounds area; bool on; /// <summary>While the game gets ready every water draws its mirror image, seen or not: it needs graphics programs of its own.</summary>
        [System.NonSerialized] public static bool All; /// <summary>For slow graphics chips: a smaller mirror image.</summary>
        [System.NonSerialized] public static bool Weak;
        void OnEnable() { me = GetComponent<Renderer>(); mp = new MaterialPropertyBlock(); RenderPipelineManager.beginCameraRendering += Begin; RenderPipelineManager.endCameraRendering += End; }
        void OnDisable() { RenderPipelineManager.beginCameraRendering -= Begin; RenderPipelineManager.endCameraRendering -= End; Set(false); if (cam) Destroy(cam.gameObject); if (rt) { rt.Release(); Destroy(rt); } }
        void Begin(ScriptableRenderContext c, Camera k) { if (k == cam) GL.invertCulling = true; }
        void End(ScriptableRenderContext c, Camera k) { if (k == cam) GL.invertCulling = false; }
        void Set(bool b) { on = b; if (cam) cam.enabled = b; if (me) { me.GetPropertyBlock(mp); mp.SetFloat("_PlanarOn", b ? 1 : 0); if (rt) mp.SetTexture("_PlanarTex", rt); me.SetPropertyBlock(mp); } }
        void Need(Camera main)
        {
            var s = Weak ? scale * .55f : scale; int w = Mathf.Max(64, (int)(main.pixelWidth * s)), h = Mathf.Max(64, (int)(main.pixelHeight * s));
            if (!cam) { var g = new GameObject("Mirror camera") { hideFlags = HideFlags.DontSave }; cam = g.AddComponent<Camera>(); cam.enabled = false; var d = cam.GetUniversalAdditionalCameraData(); d.renderShadows = false; d.renderPostProcessing = false; d.requiresColorOption = CameraOverrideOption.Off; d.requiresDepthOption = CameraOverrideOption.Off; d.volumeLayerMask = 0; d.antialiasing = AntialiasingMode.None; d.SetRenderer(rendererIndex); }
            if (!rt || rt.width != w || rt.height != h) { if (rt) { cam.targetTexture = null; rt.Release(); Destroy(rt); } rt = new RenderTexture(w, h, 24, RenderTextureFormat.DefaultHDR) { name = "Mirror", useMipMap = false, wrapMode = TextureWrapMode.Clamp }; }
        }
        void LateUpdate()
        {
            var main = CamRig.I ? CamRig.I.cam : Camera.main; if (!main) return; var y = me ? me.bounds.center.y : transform.position.y; var p = main.transform.position; var close = me && !me.forceRenderingOff && p.y > y + .05f && (All || Mathf.Sqrt(me.bounds.SqrDistance(p)) < near && GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(main), me.bounds));
            if (!close) { if (on) Set(false); return; }
            if (Weak && on && !All && (Time.frameCount & 1) == 0) { cam.enabled = false; return; }      // every second picture keeps the last mirror image
            Need(main); cam.CopyFrom(main); cam.targetTexture = rt; cam.depth = main.depth - 10; cam.cullingMask = see; cam.farClipPlane = Mathf.Min(main.farClipPlane, 700); cam.allowHDR = true;
            var m = Matrix4x4.identity; m.m11 = -1; m.m13 = 2 * y; cam.worldToCameraMatrix = main.worldToCameraMatrix * m; cam.transform.position = new Vector3(p.x, 2 * y - p.y, p.z);
            var n = cam.worldToCameraMatrix.MultiplyVector(Vector3.up).normalized; var o = cam.worldToCameraMatrix.MultiplyPoint(new Vector3(p.x, y - lift, p.z)); cam.projectionMatrix = main.nonJitteredProjectionMatrix; cam.projectionMatrix = cam.CalculateObliqueMatrix(new Vector4(n.x, n.y, n.z, -Vector3.Dot(o, n))); if (!on) Set(true); else { cam.enabled = true;  me.GetPropertyBlock(mp); mp.SetTexture("_PlanarTex", rt); me.SetPropertyBlock(mp); }
        }
    }
}
