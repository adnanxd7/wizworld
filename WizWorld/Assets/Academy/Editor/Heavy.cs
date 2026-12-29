using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>What costs the most to draw in the open scene.</summary>
    public static class Heavy
    {
        static long Tris(Mesh m) { long n = 0; for (var i = 0; i < m.subMeshCount; i++) n += m.GetIndexCount(i) / 3; return n; }
        /// <summary>What the last picture in Play mode cost, with another threshold for the simpler versions from now on (0 = as it is).</summary>
        public static string Now(float threshold = 0) { var was = $"threshold {QualitySettings.meshLodThreshold}: {UnityEditor.UnityStats.triangles / 1000} thousand triangles, {UnityEditor.UnityStats.drawCalls} draws"; if (threshold > 0) QualitySettings.meshLodThreshold = threshold; return was; }
        /// <summary>What the cameras (also those of the shadows) have just drawn, by group.</summary>
        public static string Seen(int most = 30)
        {
            var d = new Dictionary<string, (int n, int subs, long t)>(); foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude)) { if (!r.enabled || !r.isVisible) continue; var m = r is SkinnedMeshRenderer s ? s.sharedMesh : r.TryGetComponent<MeshFilter>(out var f) ? f.sharedMesh : null; var t = r.transform; var way = t.name; while (t.parent) { t = t.parent; way = t.name + "/" + way; } var a = way.Split('/'); var k = string.Join("/", a.Skip(1).Take(2)); if (k == "") k = way; k = new string(k.Where(c => !char.IsDigit(c)).ToArray()); d.TryGetValue(k, out var e); d[k] = (e.n + 1, e.subs + (m ? m.subMeshCount : 1), e.t + (m ? Tris(m) : 0)); }
            return $"{d.Sum(q => q.Value.n)} things, {d.Sum(q => q.Value.subs)} parts, {d.Sum(q => q.Value.t) / 1000} thousand triangles\n" + string.Join("\n", d.OrderByDescending(q => q.Value.subs * 500 + q.Value.t).Take(most).Select(q => $"{q.Value.n,5} things {q.Value.subs,5} parts {q.Value.t / 1000,6}k  {q.Key}"));
        }
        /// <summary>The lamps that throw shadows now.</summary>
        public static string Lamps() => string.Join("\n", Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude).Where(l => l.enabled && l.intensity > 0).OrderBy(l => l.shadows == LightShadows.None).Select(l => $"{(l.shadows == LightShadows.None ? "no shadow" : "SHADOW   ")} {l.type} {(l.transform.parent ? l.transform.parent.name + "/" : "")}{l.name} range {l.range:F0} power {l.intensity:F1} at {l.transform.position} mode {l.renderMode}"));
        /// <summary>The meshes with the most triangles in all places together. where: only below an object of this name, or empty.</summary>
        public static string List(int most = 30, string where = "")
        {
            var d = new Dictionary<Mesh, (int n, int far, string who)>(); foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
            {
                if (where != "") { var t = r.transform; while (t && t.name != where) t = t.parent; if (!t) continue; } var m = r is SkinnedMeshRenderer s ? s.sharedMesh : r.TryGetComponent<MeshFilter>(out var f) ? f.sharedMesh : null; if (!m) continue;
                d.TryGetValue(m, out var e); var g = r.GetComponentInParent<LODGroup>(); d[m] = (e.n + 1, e.far + (g ? 1 : 0), e.who ?? (r.transform.parent ? r.transform.parent.name + "/" : "") + r.name);
            }
            return $"{d.Sum(q => Tris(q.Key) * q.Value.n) / 1000} thousand triangles in {d.Sum(q => q.Value.n)} things\n" + string.Join("\n", d.OrderByDescending(q => Tris(q.Key) * q.Value.n).Take(most).Select(q => $"{Tris(q.Key) * q.Value.n / 1000,6}k = {q.Value.n,4} x {Tris(q.Key) / 1000f,7:F1}k  {(q.Value.far > 0 ? "far version" : "           ")}  {q.Key.name}  ({q.Value.who})"));
        }
    }
}
