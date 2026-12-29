using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Gives every heavy shape in the open scene simpler versions for the distance (Unity's own Mesh LOD). They share the points of the full shape, so that only lists of triangles are added. How soon the simpler ones are taken is QualitySettings.meshLodThreshold, see Level.Set.</summary>
    public static class Simpler
    {
        const string OUT = "Assets/Academy/Art/Models/Simpler/"; static long Tris(Mesh m, int lod = 0) { long n = 0; for (var i = 0; i < m.subMeshCount; i++) n += m.GetIndexCount(i, lod) / 3; return n; }
        /// <summary>whole: beginnings of names that stay as they are, for shapes of many small loose pieces (a tree would lose all its leaves).</summary>
        public static string Make(int from, params string[] whole)
        {
            Directory.CreateDirectory(OUT); var map = new Dictionary<Mesh, Mesh>(); var used = new HashSet<string>(); int made = 0, fresh = 0, kept = 0; long full = 0, least = 0;
            Mesh Of(Mesh m, bool bones)
            {
                if (!m) return m; if (map.TryGetValue(m, out var r)) return r; if (AssetDatabase.GetAssetPath(m).StartsWith(OUT)) return map[m] = m; r = m; var ok = Tris(m) >= from && !whole.Any(m.name.StartsWith); for (var i = 0; i < m.subMeshCount; i++) if (m.GetTopology(i) != MeshTopology.Triangles) ok = false;
                if (ok)
                {
                    // the name holds what the shape was made from, so a finished one is used again and never written over (Unity crashes on writing over a shape with bones)
                    var h = new Hash128(); using (var d = MeshUtility.AcquireReadOnlyMeshData(m)) { for (var i = 0; i < d[0].vertexBufferCount; i++) h.Append(d[0].GetVertexData<byte>(i)); h.Append(d[0].GetIndexData<byte>()); } AssetDatabase.TryGetGUIDAndLocalFileIdentifier(m, out var guid, out long id); h.Append(guid + id + (bones ? AssetDatabase.GetAssetDependencyHash(AssetDatabase.GetAssetPath(m)).ToString() : ""));
                    var n = new string(m.name.Select(q => char.IsLetterOrDigit(q) ? q : '_').ToArray()) + "_" + h.ToString().Substring(0, 12); var p = OUT + n + ".asset"; var c = AssetDatabase.LoadAssetAtPath<Mesh>(p); if (!c)
                    {
                        c = Object.Instantiate(m); c.name = n; MeshLodUtility.GenerateMeshLods(c, MeshLodUtility.LodGenerationFlags.DiscardOddLevels, -1); if (c.lodCount < 2) { Object.DestroyImmediate(c); kept++; return map[m] = m; }
                        MeshUtility.SetMeshCompression(c, bones ? ModelImporterMeshCompression.Low : ModelImporterMeshCompression.Medium); AssetDatabase.CreateAsset(c, p); fresh++;
                    }
                    used.Add(n + ".asset"); made++; full += Tris(c); least += Tris(c, c.lodCount - 1); r = c;
                }
                return map[m] = r;
            }
            AssetDatabase.StartAssetEditing(); try {
            foreach (var f in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include)) if (!f.GetComponentInParent<LODGroup>(true) && f.GetComponent<MeshRenderer>()) Of(f.sharedMesh, false);
            foreach (var q in Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsInactive.Include)) Of(q.sharedMesh, true);
            } finally { AssetDatabase.StopAssetEditing(); }
            foreach (var c in Object.FindObjectsByType<Component>(FindObjectsInactive.Include)) if (c && !(c is Transform))      // whoever holds the full shape gets the new one: drawing, colliders and our own scripts, so that the full one is not packed as well
            {
                var o = new SerializedObject(c); var q = o.GetIterator(); var changed = false; while (q.Next(true)) if (q.propertyType == SerializedPropertyType.ObjectReference && q.objectReferenceValue is Mesh m && map.TryGetValue(m, out var r) && r != m) { q.objectReferenceValue = r; changed = true; } if (changed) o.ApplyModifiedPropertiesWithoutUndo();
            }
            foreach (var f in Directory.GetFiles(OUT, "*.asset")) if (!used.Contains(Path.GetFileName(f))) AssetDatabase.DeleteAsset(f.Replace('\\', '/')); AssetDatabase.SaveAssets(); return $"simpler versions for {made} shapes, {fresh} of them new ({full / 1000} thousand triangles, at the least {least / 1000}), {kept} could not get simpler";
        }
    }
}
