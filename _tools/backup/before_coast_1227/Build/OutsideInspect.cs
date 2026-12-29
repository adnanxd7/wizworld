using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor.SceneManagement;

namespace Academy.EditorTools
{
    public static partial class OutsideBuild
    {
        // Read-only diagnostics for the editor bridge. Counts exclude occlusion,
        // and use screen height to select just one LOD per group.
        public static string Inspect(string views)
        {
            var o = Object.FindFirstObjectByType<Outside>(FindObjectsInactive.Include);
            var land = o.transform.Find("Hillside");
            var hall = o.transform.Find("Golden hall");
            var sc = EditorSceneManager.GetActiveScene();
            var report = sc.path + " dirty " + sc.isDirty + "\n";
            foreach(var path in new[]{"Fx/BlackGlass","Stone/Ridge","Stone/Serpentine","Prop/AmberGlass"})
            {
                var shader=Setup.Get(path).shader;
                report+=$"{path}: {shader.name}, shader errors {UnityEditor.ShaderUtil.ShaderHasError(shader)}\n";
            }
            var gate=o.glassBlock.bounds;
            report+=$"Glass collider: {gate.size:F2}, centre {gate.center:F2}. ";
            report+=$"Approach ledges: {land.GetComponentsInChildren<Collider>(true).Count(q=>q.name=="Ledge")}. ";
            report+=$"Glass bank guards: {land.GetComponentsInChildren<Collider>(true).Count(q=>q.name=="Glass bank")}.\n";
            var pieces = o.shards;
            var bb = pieces[0].GetComponent<Renderer>().bounds;
            foreach (var p in pieces) bb.Encapsulate(p.GetComponent<Renderer>().bounds);
            report += $"Glass: {pieces.Distinct().Count()} separate shards, bounds {bb.size:F2}, at {o.glassAt}, block {o.glassBlock.enabled}, glow {o.glassGlow != null}\n";
            report += $"Panel {o.panel != null}, closed {o.panelBlock.enabled}, guide {o.way.Length} + {o.hallWay.Length}, stops {o.glassStop}/{o.wallStop}\n";
            foreach (var root in new[]{land,hall})
            {
                var filters = root.GetComponentsInChildren<MeshFilter>(true);
                var lods = root.GetComponentsInChildren<LODGroup>(true);
                var grouped = new HashSet<Renderer>(lods.SelectMany(l => l.GetLODs()).SelectMany(l => l.renderers));
                var free = filters.Select(f=>f.GetComponent<Renderer>()).Where(q=>q && !grouped.Contains(q)).ToArray();
                int Tris(Renderer r)
                {
                    var m = r.GetComponent<MeshFilter>().sharedMesh; int n=0;
                    for(int i=0; i<m.subMeshCount; i++) n+=(int)m.GetIndexCount(i)/3;
                    return n;
                }
                report += $"{root.name}: {root.GetComponentsInChildren<Light>(true).Length} lamps, {filters.Length} meshes, {lods.Length} LODs, fixed {free.Sum(Tris)} tris, bias {QualitySettings.lodBias}\n";
                foreach (var view in views.Split(';'))
                {
                    var f = System.Array.ConvertAll(view.Split(','),q=>float.Parse(q,System.Globalization.CultureInfo.InvariantCulture));
                    var eye=X(f[0],f[1],f[2]); var forward=X(f[3],f[4],f[5])-eye;
                    if ((eye.z >= Outside.Door) != (root == hall)) continue;
                    var frustum=GeometryUtility.CalculateFrustumPlanes(Matrix4x4.Perspective(f[6],16f/9,.04f,1500)*Matrix4x4.Scale(X(1,1,-1))*Matrix4x4.TRS(eye,Quaternion.LookRotation(forward),Vector3.one).inverse);
                    var set = new List<Renderer>(free);
                    foreach(var l in lods)
                    {
                        var s=l.transform.lossyScale;
                        float h=l.size*Mathf.Max(s.x,Mathf.Max(s.y,s.z))*QualitySettings.lodBias / (2*Mathf.Tan(f[6]*Mathf.Deg2Rad*.5f)*Vector3.Distance(eye,l.transform.TransformPoint(l.localReferencePoint)));
                        foreach(var level in l.GetLODs()) if(h>=level.screenRelativeTransitionHeight) { set.AddRange(level.renderers); break; }
                    }
                    var visible = set.Where(q=>q.enabled && GeometryUtility.TestPlanesAABB(frustum,q.bounds)).ToArray();
                    report += $"{eye}: {visible.Sum(Tris)} triangles, {visible.Length} renderers. " + string.Join(", ", visible.GroupBy(q=>q.GetComponent<MeshFilter>().sharedMesh.name.Split('_')[0]).OrderByDescending(group=>group.Sum(Tris)).Take(6).Select(group=>group.Key+" "+group.Sum(Tris)))+"\n";
                }
            }
            return report;
        }
    }
}
