using UnityEngine;

namespace Academy
{
    /// <summary>Tells every surface where the water is, so moving light patterns fall under it and on the rock beside it.</summary>
    [ExecuteAlways]
    public class Ripples : MonoBehaviour
    {
        [System.Serializable] public struct Pool { public Vector3 centre; public Vector2 half; public Color light; public float strength, reach, scale; }
        public Pool[] pools; static readonly Vector4[] a = new Vector4[2], b = new Vector4[2], c = new Vector4[2];
        void OnEnable() => Send(); void OnValidate() => Send(); void Start() => Send();
        void OnDisable() { for (var i = 0; i < 2; i++) b[i] = Vector4.zero; Shader.SetGlobalVectorArray("_ACausticB", b); }
        float next; void Update() { if (pools == null || pools.Length < 3 || Time.unscaledTime < next) return; next = Time.unscaledTime + .5f; var c = CamRig.I && CamRig.I.cam ? CamRig.I.cam : Camera.main; if (!c) return; var z = c.transform.position.z; System.Array.Sort(pools, (p, q) => Mathf.Abs(p.centre.z - z).CompareTo(Mathf.Abs(q.centre.z - z))); Send(); }      // only the two nearest matter
        void Send() { if (pools == null) return; for (var i = 0; i < 2; i++) { if (i >= pools.Length) { a[i] = b[i] = c[i] = Vector4.zero; continue; } var p = pools[i]; a[i] = new Vector4(p.centre.x, p.centre.z, p.half.x, p.half.y); b[i] = new Vector4(p.centre.y, p.strength, p.reach, p.scale); c[i] = p.light.linear; } Shader.SetGlobalVectorArray("_ACausticA", a); Shader.SetGlobalVectorArray("_ACausticB", b); Shader.SetGlobalVectorArray("_ACausticC", c); }
    }
}
