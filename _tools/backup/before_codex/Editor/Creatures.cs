using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Academy.EditorTools
{
    /// <summary>Puts the dragon and the guardian together from their modelled parts.</summary>
    public static class Creatures
    {
        /// <summary>Turns a modelled piece with bones into a skinned character. Every bone starts unturned, so rotations are simple.</summary>
        public static GameObject Rigged(string set, string piece, Transform parent)
        {
            var p = Kit.Set(set).Find(piece); var root = new GameObject(piece); if (parent) root.transform.SetParent(parent, false); var b = new Transform[p.bones.Length];
            for (var i = 0; i < b.Length; i++) { b[i] = new GameObject(p.bones[i]).transform; b[i].SetParent(p.parents[i] < 0 ? root.transform : b[p.parents[i]], false); var w = (Vector3)p.rest[i].GetColumn(3); b[i].localPosition = p.parents[i] < 0 ? w : w - (Vector3)p.rest[p.parents[i]].GetColumn(3); }
            var g = new GameObject("Skin"); g.transform.SetParent(root.transform, false); var r = g.AddComponent<SkinnedMeshRenderer>(); r.sharedMesh = p.mesh; r.bones = b; r.rootBone = b[0]; r.sharedMaterials = Kit.Mats(p); r.updateWhenOffscreen = true; r.skinnedMotionVectors = true; r.quality = SkinQuality.Bone4; return root;
        }
        static Mesh Sphere() { foreach (var o in Resources.FindObjectsOfTypeAll<Mesh>()) if (o.name == "Sphere") return o; return Resources.GetBuiltinResource<Mesh>("Sphere.fbx"); }
        static void Eyes(GameObject g, string set, string mat, float turn)
        {
            var s = System.IO.File.ReadAllText("Assets/Academy/Art/Models/" + set + ".json"); var n = new List<float>(); foreach (Match m in Regex.Matches(s, @"-?\d+\.\d+(e-?\d+)?")) n.Add(float.Parse(m.Value, CultureInfo.InvariantCulture)); var head = g.transform.Deep("head");
            for (var i = 0; i < 2; i++) { var e = new GameObject(i == 0 ? "EyeL" : "EyeR"); e.transform.SetParent(head, false); e.transform.position = g.transform.TransformPoint(new Vector3(n[i * 3], n[i * 3 + 1], n[i * 3 + 2])); e.transform.localScale = Vector3.one * n[6] * 2; e.transform.localRotation = Quaternion.Euler(-4, i == 0 ? -turn : turn, 0); e.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx"); var r = e.AddComponent<MeshRenderer>(); r.sharedMaterial = Setup.Get(mat); r.shadowCastingMode = ShadowCastingMode.Off; }
        }
        public static GameObject Dragon(Transform parent = null) { var g = Rigged("dragon", "dragon", parent); Eyes(g, "dragon", "Beast/DragonEye", 62); return g; }
        public static GameObject Guardian(Transform parent = null) { var g = Rigged("guardian", "guardian", parent); Eyes(g, "guardian", "Beast/GuardianEye", 34); return g; }
        public static string Preview() { Shot.Studio(); Setup.BeastMats(); Object.DestroyImmediate(GameObject.Find("Student")); Object.DestroyImmediate(GameObject.Find("Professor")); var d = Dragon(); d.transform.position = new Vector3(0, 3.4f, 14); d.transform.rotation = Quaternion.Euler(0, 180, 0); var g = Guardian(); g.transform.position = new Vector3(-40, 0, 0); g.transform.rotation = Quaternion.Euler(0, 180, 0); var s = Shot.Put("Student", new Vector3(-42f, 0, 0), 180); GameObject.Find("Plane").transform.localScale = Vector3.one * 14; return "creatures"; }
    }
}
