using System.IO;
using System.Text;
using Unity.Collections;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    /// <summary>Reads the .amesh files written by the modelling scripts.</summary>
    [ScriptedImporter(3, "amesh")]
    public class AMeshImporter : ScriptedImporter
    {
        static string Str(BinaryReader r) { var n = r.ReadInt32(); return Encoding.UTF8.GetString(r.ReadBytes(n)); }
        static T[] Arr<T>(BinaryReader r, int n) where T : struct
        {
            var b = r.ReadBytes(n * System.Runtime.InteropServices.Marshal.SizeOf<T>());
            using (var na = new NativeArray<byte>(b, Allocator.Temp)) return na.Reinterpret<T>(1).ToArray();
        }
        public override void OnImportAsset(AssetImportContext ctx)
        {
            var set = ScriptableObject.CreateInstance<AMeshSet>();
            set.name = Path.GetFileNameWithoutExtension(ctx.assetPath);
            using (var r = new BinaryReader(File.OpenRead(ctx.assetPath)))
            {
                if (Encoding.ASCII.GetString(r.ReadBytes(4)) != "AMS2") { ctx.LogImportError("not an amesh file"); return; }
                var count = r.ReadInt32();
                for (var i = 0; i < count; i++)
                {
                    var p = new AMeshSet.Piece { name = Str(r) };
                    var nv = r.ReadInt32(); var fl = r.ReadInt32();
                    var m = new Mesh { name = p.name, indexFormat = nv > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                    m.SetVertices(Arr<Vector3>(r, nv));
                    if ((fl & 1) != 0) m.SetNormals(Arr<Vector3>(r, nv));
                    if ((fl & 2) != 0) m.SetColors(Arr<Color32>(r, nv));
                    if ((fl & 4) != 0) m.SetUVs(0, Arr<Vector2>(r, nv));
                    if ((fl & 8) != 0) m.SetUVs(1, Arr<Vector4>(r, nv));
                    if ((fl & 16) != 0)
                    {
                        var nb = r.ReadInt32(); p.bones = new string[nb]; p.parents = new int[nb]; p.rest = new Matrix4x4[nb]; var bind = new Matrix4x4[nb];
                        for (var b = 0; b < nb; b++)
                        {
                            p.bones[b] = Str(r); p.parents[b] = r.ReadInt32(); var f = Arr<float>(r, 16); var mt = new Matrix4x4();
                            for (var q = 0; q < 16; q++) mt[q / 4, q % 4] = f[q];
                            p.rest[b] = mt; bind[b] = mt.inverse;
                        }
                        var w = Arr<float>(r, nv * 4); var id = Arr<int>(r, nv * 4); var bw = new BoneWeight[nv];
                        for (var v = 0; v < nv; v++) bw[v] = new BoneWeight { weight0 = w[v * 4], weight1 = w[v * 4 + 1], weight2 = w[v * 4 + 2], weight3 = w[v * 4 + 3], boneIndex0 = id[v * 4], boneIndex1 = id[v * 4 + 1], boneIndex2 = id[v * 4 + 2], boneIndex3 = id[v * 4 + 3] };
                        m.boneWeights = bw; m.bindposes = bind;
                    }
                    var ns = r.ReadInt32(); m.subMeshCount = ns; p.slots = new string[ns];
                    for (var s = 0; s < ns; s++) { p.slots[s] = Str(r); var ni = r.ReadInt32(); m.SetIndices(Arr<int>(r, ni), MeshTopology.Triangles, s, false); }
                    if ((fl & 1) == 0) m.RecalculateNormals();
                    if ((fl & 4) != 0) m.RecalculateTangents();
                    m.RecalculateBounds(); m.Optimize(); if (ctx.selectedBuildTarget == UnityEditor.BuildTarget.WebGL) UnityEditor.MeshUtility.SetMeshCompression(m, (fl & 16) != 0 ? UnityEditor.ModelImporterMeshCompression.Low : UnityEditor.ModelImporterMeshCompression.Medium);      // a browser has to download it all
                    m.UploadMeshData(false);
                    p.mesh = m; set.pieces.Add(p); ctx.AddObjectToAsset(p.name, m);
                }
            }
            ctx.AddObjectToAsset("set", set); ctx.SetMainObject(set);
        }
    }
}
