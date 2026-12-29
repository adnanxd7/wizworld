using UnityEngine;

namespace Academy
{
    /// <summary>The shield in pieces: a thin shell of light that bursts, tumbles and goes out.</summary>
    public class Shards : MonoBehaviour
    {
        Mesh m; Vector3[] v, mid, vel, axis, a; Vector3[] n; float t; MeshRenderer r; MaterialPropertyBlock mp; Color col; Vector3 hit; float radius;
        public static void Burst(Renderer shell, float radius, Vector3 hit, Color col)
        {
            var g = new GameObject("Shards"); g.transform.position = shell.transform.position; var s = g.AddComponent<Shards>(); s.radius = radius; s.hit = hit - g.transform.position; s.col = col; s.Make(shell.sharedMaterial);
        }
        void Make(Material mat)
        {
            const int N = 420; v = new Vector3[N * 3]; a = new Vector3[N * 3]; n = new Vector3[N * 3]; mid = new Vector3[N]; vel = new Vector3[N]; axis = new Vector3[N]; var uv = new Vector4[N * 3]; var tri = new int[N * 3]; var rnd = new System.Random(3); float R(float x, float y) => x + (float)rnd.NextDouble() * (y - x);
            for (var i = 0; i < N; i++)
            {
                var y = 1 - 1.25f * (i + .5f) / N; var w = Mathf.Sqrt(Mathf.Max(0, 1 - y * y)); var f = i * 2.39996f; var d = new Vector3(Mathf.Cos(f) * w, y, Mathf.Sin(f) * w); mid[i] = d * radius; var size = R(.05f, .24f); var x = Vector3.Cross(d, Vector3.up + Vector3.right * .01f).normalized; var z = Vector3.Cross(d, x); var turn = R(0, 6.28f);
                for (var k = 0; k < 3; k++) { var q = turn + k * 2.094f + R(-.45f, .45f); a[i * 3 + k] = (x * Mathf.Cos(q) + z * Mathf.Sin(q)) * size * R(.6f, 1.2f); n[i * 3 + k] = d; tri[i * 3 + k] = i * 3 + k; uv[i * 3 + k] = new Vector4(i * .137f + k * .05f, i * .071f + (k == 2 ? .05f : 0), 0, 0); }
                var from = (mid[i] - hit); vel[i] = (from.normalized * 2.2f - d * .9f) * R(.6f, 1.5f) * (1 + 2.5f * Mathf.Exp(-from.magnitude * .9f)) + Vector3.up * R(0, 1.4f); axis[i] = new Vector3(R(-1, 1), R(-1, 1), R(-1, 1)) * 420;
            }
            m = new Mesh { name = "Shards" }; m.MarkDynamic(); Move(0); m.SetUVs(0, uv); m.triangles = tri; m.bounds = new Bounds(Vector3.zero, Vector3.one * 16); gameObject.AddComponent<MeshFilter>().sharedMesh = m; r = gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; mp = new MaterialPropertyBlock();
        }
        void Move(float s) { for (var i = 0; i < mid.Length; i++) { var c = mid[i] + vel[i] * ((1 - Mathf.Exp(-1.6f * s)) / 1.6f) + Vector3.down * (3.2f * s * s); var q = Quaternion.Euler(axis[i] * s); var k = Mathf.Clamp01(1.25f - s * .8f); for (var j = i * 3; j < i * 3 + 3; j++) { v[j] = c + q * a[j] * k; } } m.vertices = v; m.normals = n; }
        void Update()
        {
            t += Time.deltaTime; if (t > 1.5f) { Destroy(gameObject); return; } Move(t); var f = (1 - t / 1.5f) * (1 - t / 1.5f); mp.Clear(); mp.SetFloat("_Show", 1); mp.SetVector("_Hit", new Vector4(0, -99, 0, 90)); mp.SetColor("_BaseColor", col * (2.6f * f)); mp.SetFloat("_Crack", 0); r.SetPropertyBlock(mp);
        }
        void OnDestroy() { if (m) Destroy(m); }
    }
}
