using System.Collections.Generic; using System.Linq; using UnityEngine; using UnityEngine.Rendering;
namespace Academy.EditorTools
{
    /// <summary>Counts what is drawn into the shadow maps, by name.</summary>
    public static class Casters
    {
        public static string Count()
        {
            var d = new Dictionary<string, (int n, long t)>();
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude))
            {
                if (r.shadowCastingMode == ShadowCastingMode.Off || !r.enabled) continue; var f = r.GetComponent<MeshFilter>(); if (!f || !f.sharedMesh) continue; long t = 0; for (var i = 0; i < f.sharedMesh.subMeshCount; i++) t += f.sharedMesh.GetIndexCount(i) / 3;
                var k = f.sharedMesh.name; d.TryGetValue(k, out var v); d[k] = (v.n + 1, v.t + t);
            }
            return d.Values.Sum(v => v.n) + " casters, " + d.Values.Sum(v => v.t) + " triangles\n" + string.Join("\n", d.OrderByDescending(e => e.Value.t).Take(28).Select(e => e.Key + ": " + e.Value.n + " x, " + e.Value.t));
        }
    }
}
