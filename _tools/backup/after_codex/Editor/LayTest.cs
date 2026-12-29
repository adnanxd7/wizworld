using System.Linq;
using System.Text;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Puts the student into the getting-up movement in the open level without playing, measures how much of the body is under the ground, and takes pictures. fit 0 shows the old way.</summary>
    public static class LayTest
    {
        public static string At(float share, int fit, string file)
        {
            var src = Object.FindAnyObjectByType<Player>(); var go = Object.Instantiate(src.gameObject); go.hideFlags = HideFlags.DontSave; src.gameObject.SetActive(false); var o = new StringBuilder();
            try
            {
                var an = go.GetComponentInChildren<Animator>(); var clip = ClipBank.Get["q_LayToIdle"].clip; var root = an.transform; Vector3 lp = root.localPosition; var lr = root.localRotation; clip.SampleAnimation(an.gameObject, share * clip.length); root.localPosition = lp; root.localRotation = lr; Physics.SyncTransforms();
                var ac = go.GetComponentInChildren<Actor>(); foreach (var c in go.GetComponentsInChildren<Collider>()) c.enabled = false; Physics.SyncTransforms(); foreach (var b in new[] { HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest }) an.GetBoneTransform(b).rotation = Quaternion.AngleAxis(-1, go.transform.right) * an.GetBoneTransform(b).rotation; if (fit > 0) Lying.Fit(an, an.GetBoneTransform(HumanBodyBones.Hips), go.transform.position, ac.ground, 1 - U.Smooth(.42f, .80f, share), 1 - U.Smooth(.01f, .10f, share));
                int n = 0, under = 0; var worst = 0f; var low = 9f; var name = ""; foreach (var s in go.GetComponentsInChildren<SkinnedMeshRenderer>()) { if (!s.enabled) continue; var m = new Mesh(); s.BakeMesh(m, true); var v = m.vertices; for (var i = 0; i < v.Length; i += 5) { var p = s.transform.TransformPoint(v[i]); if (!Physics.Raycast(new Vector3(p.x, go.transform.position.y + .9f, p.z), Vector3.down, out var h, 3, ac.ground, QueryTriggerInteraction.Ignore)) continue; var d = h.point.y - p.y; n++; if (d > .015f) under++; if (d > worst) { worst = d; name = s.name; } low = Mathf.Min(low, -d); } Object.DestroyImmediate(m); }
                o.Append($"share {share} fit {fit}: {100f * under / n:F1}% under the ground, deepest {worst * 100:F1} cm ({name}), lowest point {low * 100:F1} cm above");
                var t = go.transform; Vector3 W(float x, float y, float z) => t.TransformPoint(new Vector3(x, y, z)); var c0 = W(-1.9f, .75f, 1.35f); var l0 = Vector3.Lerp(an.GetBoneTransform(HumanBodyBones.Head).position, W(0, .3f, -.1f), .5f); if (file != "") Shot.Look(file, c0.x, c0.y, c0.z, l0.x, l0.y, l0.z, 46, 960, 540);
                if (file != "") { c0 = an.GetBoneTransform(HumanBodyBones.Head).position + t.right * -.80f + Vector3.up * .34f + t.forward * .3f; l0 = an.GetBoneTransform(HumanBodyBones.Head).position + Vector3.up * .03f; Shot.Look(file.Replace(".jpg", "b.jpg"), c0.x, c0.y, c0.z, l0.x, l0.y, l0.z, 40, 960, 540); }
            }
            finally { Object.DestroyImmediate(go); src.gameObject.SetActive(true); }
            return o.ToString();
        }
        public static string All() => string.Join("\n", new[] { 0f, .1f, .3f, .42f, .55f, .62f, .8f }.SelectMany(s => new[] { At(s, 0, ""), At(s, 1, "") }));
    }
}
