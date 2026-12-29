using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Lays the satchel strap over the coat the way a tight strap really sits: around the outside of the body as he stands.</summary>
    public static class StrapMaker
    {
        static readonly string[] Torso = { "Bip01 Pelvis", "Bip01 Spine", "Bip01 Spine1", "Bip01 Spine2", "Bip01 R Clavicle", "Bip01 L Clavicle", "Bip01 Neck", "Bip01 L Thigh", "Bip01 R Thigh" };
        static readonly string[] Hold = { "Bip01 Pelvis", "Bip01 Spine", "Bip01 Spine1", "Bip01 Spine2", "Bip01 R Clavicle" };

        public static void Make(GameObject body, Material mat, float width = .042f)
        {
            foreach (var r in body.GetComponentsInChildren<SkinnedMeshRenderer>()) if (r.name.Contains("Strap")) Object.DestroyImmediate(r.gameObject);
            var smr = body.GetComponentsInChildren<SkinnedMeshRenderer>().OrderByDescending(r => r.sharedMesh.blendShapeCount).First(); var m = smr.sharedMesh; var bones = smr.bones; ClipBank.Get["m_idle_neutral_01"].clip.SampleAnimation(body, .4f);
            var bp = m.bindposes; var root = body.transform.worldToLocalMatrix; var mats = bones.Select((b, i) => root * b.localToWorldMatrix * bp[i]).ToArray(); var v0 = m.vertices; var bw = m.boneWeights; var P = new Vector3[v0.Length]; var tor = new HashSet<int>(); var hold = new Dictionary<int, bool>(); for (var i = 0; i < bones.Length; i++) { if (Torso.Contains(bones[i].name)) tor.Add(i); hold[i] = Hold.Contains(bones[i].name); }
            Matrix4x4 Blend(BoneWeight b) { var q = new Matrix4x4(); for (var k = 0; k < 16; k++) q[k] = mats[b.boneIndex0][k] * b.weight0 + mats[b.boneIndex1][k] * b.weight1 + mats[b.boneIndex2][k] * b.weight2 + mats[b.boneIndex3][k] * b.weight3; return q; }
            for (var i = 0; i < P.Length; i++) P[i] = Blend(bw[i]).MultiplyPoint3x4(v0[i]);
            // the slanted plane of the strap, right shoulder to left hip
            Vector3 a = new Vector3(.112f, 1.45f, -.01f), c = new Vector3(-.205f, .985f, -.012f), o = (a + c) / 2, u = (c - a).normalized, v = Vector3.forward, n = Vector3.Cross(u, v).normalized; var tris = m.triangles; const int N = 110; var ks = new[] { -.5f, -.18f, .18f, .5f }; var R = new float[4, N];
            for (var j = 0; j < 4; j++)
            {
                var off = ks[j] * width; var pts = new List<Vector2>();
                for (var t = 0; t < tris.Length; t += 3)
                {
                    int i0 = tris[t], i1 = tris[t + 1], i2 = tris[t + 2]; if (!tor.Contains(bw[i0].boneIndex0) || !tor.Contains(bw[i1].boneIndex0) || !tor.Contains(bw[i2].boneIndex0)) continue;
                    void Cut(int x, int y) { float dx = Vector3.Dot(P[x] - o, n) - off, dy = Vector3.Dot(P[y] - o, n) - off; if (dx * dy >= 0) return; var q = Vector3.Lerp(P[x], P[y], dx / (dx - dy)) - o; pts.Add(new Vector2(Vector3.Dot(q, u), Vector3.Dot(q, v))); }
                    Cut(i0, i1); Cut(i1, i2); Cut(i2, i0);
                }
                pts.RemoveAll(q => q.x > .36f || q.x < -.36f); var h = Hull(pts); for (var i = 0; i < N; i++) { var an = 2 * Mathf.PI * i / N; R[j, i] = Ray(h, new Vector2(Mathf.Cos(an), Mathf.Sin(an))); }
            }
            for (var j = 0; j < 4; j++) { var s = new float[N]; for (var i = 0; i < N; i++) { float sum = 0, w = 0; for (var k = -4; k <= 4; k++) { var g = Mathf.Exp(-k * k / 6f); sum += R[j, (i + k + N) % N] * g; w += g; } s[i] = Mathf.Max(R[j, i], sum / w); } for (var i = 0; i < N; i++) R[j, i] = s[i]; }
            Vector3 At(int i, int j, float lift) { var an = 2 * Mathf.PI * (i % N) / N; return o + n * (ks[j] * width) + (u * Mathf.Cos(an) + v * Mathf.Sin(an)) * (R[j, i % N] + lift); }
            // weights along the strap from the coat below it
            var rows = new Dictionary<int, float>[N]; var cand = Enumerable.Range(0, P.Length).Where(i => tor.Contains(bw[i].boneIndex0)).ToArray();
            for (var i = 0; i < N; i++) { var p = (At(i, 1, 0) + At(i, 2, 0)) / 2; var near = cand.OrderBy(k => (P[k] - p).sqrMagnitude).Take(14); var d = new Dictionary<int, float>(); foreach (var k in near) { var b = bw[k]; foreach (var (x, w) in new[] { (b.boneIndex0, b.weight0), (b.boneIndex1, b.weight1), (b.boneIndex2, b.weight2), (b.boneIndex3, b.weight3) }) if (w > 0 && hold[x]) { d.TryGetValue(x, out var old); d[x] = old + w; } } if (d.Count == 0) d[System.Array.FindIndex(bones, b => b.name == "Bip01 Pelvis")] = 1; rows[i] = d; }
            BoneWeight W(int i) { var d = new Dictionary<int, float>(); for (var k = -7; k <= 7; k++) { var g = Mathf.Exp(-k * k / 18f); var r = rows[(i + k + N) % N]; var s = r.Values.Sum(); foreach (var e in r) { d.TryGetValue(e.Key, out var old); d[e.Key] = old + e.Value / s * g; } } var top = d.OrderByDescending(e => e.Value).Take(4).ToList(); var sum = top.Sum(e => e.Value); var b = new BoneWeight(); for (var k = 0; k < top.Count; k++) { var w = top[k].Value / sum; if (k == 0) { b.boneIndex0 = top[k].Key; b.weight0 = w; } else if (k == 1) { b.boneIndex1 = top[k].Key; b.weight1 = w; } else if (k == 2) { b.boneIndex2 = top[k].Key; b.weight2 = w; } else { b.boneIndex3 = top[k].Key; b.weight3 = w; } } return b; }
            var V = new List<Vector3>(); var Nn = new List<Vector3>(); var UV = new List<Vector2>(); var Bw = new List<BoneWeight>(); var T = new List<int>(); var len = 0f; var along = new float[N + 1]; for (var i = 0; i < N; i++) { len += (At(i + 1, 1, .004f) - At(i, 1, .004f)).magnitude; along[i + 1] = len / width; }
            // strips: outside face, two edges, inside face
            void Strip((int j, float lift, float ux)[] prof, System.Func<int, int, Vector3> nor) { var b0 = V.Count; for (var i = 0; i <= N; i++) { var w = W(i % N); var inv = Blend(w).inverse; for (var k = 0; k < prof.Length; k++) { V.Add(inv.MultiplyPoint3x4(At(i, prof[k].j, prof[k].lift))); Nn.Add(inv.MultiplyVector(nor(i, k)).normalized); UV.Add(new Vector2(prof[k].ux, along[i])); Bw.Add(w); } } var q = prof.Length; for (var i = 0; i < N; i++) for (var k = 0; k < q - 1; k++) { int x = b0 + i * q + k; T.AddRange(new[] { x, x + q, x + 1, x + 1, x + q, x + q + 1 }); } }
            Vector3 Out(int i) { var t = (At(i + 1, 1, 0) - At(i + N - 1, 1, 0)).normalized; return Vector3.Cross(n, t).normalized * 1f; } var sign = Mathf.Sign(Vector3.Dot(Out(0), u)); const float lo = .0015f, hi = .0052f;
            Strip(new[] { (0, hi, .02f), (1, hi + .0008f, .32f), (2, hi + .0008f, .68f), (3, hi, .98f) }, (i, k) => (Out(i) * sign + n * (k - 1.5f) * .16f).normalized); Strip(new[] { (0, lo, .0f), (0, hi, .02f) }, (i, k) => -n); Strip(new[] { (3, hi, .98f), (3, lo, 1f) }, (i, k) => n); Strip(new[] { (3, lo, .98f), (0, lo, .02f) }, (i, k) => -Out(i) * sign);
            // make every triangle face the way its normal points
            for (var t = 0; t < T.Count; t += 3) { var g = Vector3.Cross(V[T[t + 1]] - V[T[t]], V[T[t + 2]] - V[T[t]]); if (Vector3.Dot(g, Nn[T[t]] + Nn[T[t + 1]] + Nn[T[t + 2]]) < 0) { var x = T[t + 1]; T[t + 1] = T[t + 2]; T[t + 2] = x; } }
            var me = new Mesh { name = "StudentStrap" }; me.SetVertices(V); me.SetNormals(Nn); me.SetUVs(0, UV); me.SetTriangles(T, 0); me.boneWeights = Bw.ToArray(); me.bindposes = bp; me.RecalculateTangents(); me.RecalculateBounds(); const string path = "Assets/Academy/Characters/StudentStrap.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(me, path);
            var gobj = new GameObject("Student_Strap"); gobj.transform.SetParent(smr.transform.parent, false); gobj.transform.localPosition = smr.transform.localPosition; gobj.transform.localRotation = smr.transform.localRotation; gobj.transform.localScale = smr.transform.localScale; var sr = gobj.AddComponent<SkinnedMeshRenderer>(); sr.sharedMesh = me; sr.bones = bones; sr.rootBone = smr.rootBone; sr.sharedMaterial = mat; sr.updateWhenOffscreen = true; sr.localBounds = smr.localBounds;
        }
        static List<Vector2> Hull(List<Vector2> p)
        {
            p = p.OrderBy(q => q.x).ThenBy(q => q.y).ToList(); var h = new List<Vector2>(); float X(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            foreach (var q in p) { while (h.Count > 1 && X(h[h.Count - 2], h[h.Count - 1], q) <= 0) h.RemoveAt(h.Count - 1); h.Add(q); } var lo = h.Count + 1; for (var i = p.Count - 2; i >= 0; i--) { while (h.Count >= lo && X(h[h.Count - 2], h[h.Count - 1], p[i]) <= 0) h.RemoveAt(h.Count - 1); h.Add(p[i]); } h.RemoveAt(h.Count - 1); return h;
        }
        static float Ray(List<Vector2> h, Vector2 d) { var best = 0f; for (var i = 0; i < h.Count; i++) { Vector2 a = h[i], b = h[(i + 1) % h.Count], e = b - a; var det = d.x * -e.y + d.y * e.x; if (Mathf.Abs(det) < 1e-9f) continue; var t = (a.x * -e.y + a.y * e.x) / det; var s = (d.x * a.y - d.y * a.x) / det; if (t > 0 && s >= -.001f && s <= 1.001f) best = Mathf.Max(best, t); } return best; }
    }
}
