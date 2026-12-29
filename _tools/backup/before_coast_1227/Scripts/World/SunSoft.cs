using UnityEngine;

namespace Academy
{
    /// <summary>How soft the sun's shadows grow with distance.</summary>
    [ExecuteAlways]
    public class SunSoft : MonoBehaviour
    {
        public float width = .055f, widest = .42f; void OnEnable() => Set(); void OnValidate() => Set(); void Set() => Shader.SetGlobalVector("_ASunSoft", new Vector4(width, widest, enabled ? 1 : 0, 0)); void OnDisable() => Shader.SetGlobalVector("_ASunSoft", Vector4.zero);
    }
}
