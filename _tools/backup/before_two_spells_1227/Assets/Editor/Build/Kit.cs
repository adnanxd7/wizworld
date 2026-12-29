using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Academy.EditorTools
{
    /// <summary>Places modelled and scanned pieces, lights and fog in a scene.</summary>
    public static class Kit
    {
        public static AMeshSet Set(string n) => People.Set(n);
        public static Material[] Mats(AMeshSet.Piece p) => Array.ConvertAll(p.slots, People.MatOf);
        public static GameObject Piece(AMeshSet.Piece p, Transform parent, bool collide = true, ShadowCastingMode shadows = ShadowCastingMode.On)
        {
            var g = new GameObject(p.name); if (parent) g.transform.SetParent(parent, false); g.AddComponent<MeshFilter>().sharedMesh = p.mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = Mats(p); r.shadowCastingMode = shadows; if (collide) g.AddComponent<MeshCollider>().sharedMesh = p.mesh; return g;
        }
        public static GameObject Piece(string set, string name, Transform parent, Vector3 pos, Quaternion rot, float scale = 1, bool collide = true) { var p = Set(set).Find(name); if (p == null) { Debug.LogError("no piece " + set + "/" + name); return null; } var g = Piece(p, parent, collide); g.transform.localPosition = pos; g.transform.localRotation = rot; g.transform.localScale = Vector3.one * scale; return g; }
        /// <summary>Every piece in a file, in place.</summary>
        public static GameObject All(string set, Transform parent, bool collide = true, ShadowCastingMode shadows = ShadowCastingMode.On) { var root = new GameObject(set); if (parent) root.transform.SetParent(parent, false); foreach (var p in Set(set).pieces) if (!p.name.Contains("@")) Piece(p, root.transform, collide, shadows); return root; }

        /// <summary>A scanned rock, statue or plant, with a simpler version for far away.</summary>
        public static GameObject Scan(string id, Transform parent, Vector3 pos, Vector3 euler, float scale = 1, string piece = null, bool collide = true, float far = .012f, bool shadows = true)
        {
            var set = Set(id); var root = new GameObject(piece ?? id); if (parent) root.transform.SetParent(parent, false); root.transform.localPosition = pos; root.transform.localEulerAngles = euler; root.transform.localScale = Vector3.one * scale; var hi = new List<Renderer>(); var lo = new List<Renderer>();
            foreach (var p in set.pieces)
            {
                var low = p.name.EndsWith("@1"); var nm = low ? p.name.Substring(0, p.name.Length - 2) : p.name; if (piece != null && nm != piece) continue; var g = new GameObject(low ? "far" : "near"); g.transform.SetParent(root.transform, false); g.AddComponent<MeshFilter>().sharedMesh = p.mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = Mats(p); r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off; (low ? lo : hi).Add(r); if (low && collide) root.AddComponent<MeshCollider>().sharedMesh = p.mesh;
            }
            if (hi.Count == 0) { Debug.LogError("nothing called " + piece + " in " + id + ": " + string.Join(",", set.pieces.Select(q => q.name))); return root; }
            if (lo.Count > 0) { var lod = root.AddComponent<LODGroup>(); lod.SetLODs(new[] { new LOD(.22f, hi.ToArray()), new LOD(far, lo.ToArray()) }); lod.RecalculateBounds(); } else if (collide) foreach (var h in hi) h.gameObject.AddComponent<MeshCollider>().sharedMesh = h.GetComponent<MeshFilter>().sharedMesh; return root;
        }
        public static string Names(string id) => string.Join(", ", Set(id).pieces.Where(p => !p.name.Contains("@")).Select(p => p.name + " " + p.mesh.bounds.size.ToString("F2")));

        public static Light Lamp(string n, Transform parent, Vector3 pos, Color c, float power, float range, bool shadows = false, float fog = 1)
        {
            var l = new GameObject(n).AddComponent<Light>(); l.transform.SetParent(parent, false); l.transform.localPosition = pos; l.type = LightType.Point; l.color = c; l.intensity = power; l.range = range; l.shadows = shadows ? LightShadows.Soft : LightShadows.None; Fog(l, fog); return l;
        }
        public static Light Spot(string n, Transform parent, Vector3 pos, Vector3 at, Color c, float power, float range, float angle, float inner = .6f, bool shadows = true, float fog = 1)
        {
            var l = Lamp(n, parent, pos, c, power, range, shadows, fog); l.type = LightType.Spot; l.spotAngle = angle; l.innerSpotAngle = angle * inner; l.transform.rotation = Quaternion.LookRotation((parent ? parent.TransformPoint(at) : at) - l.transform.position); return l;
        }
#if VOLUMETRIC_FOG
        public static void Fog(Light l, float k) { var d = l.gameObject.GetComponent<UniversalAdditionalLightData>(); if (!d) d = l.gameObject.AddComponent<UniversalAdditionalLightData>(); d.affectsVolumetricFog = k > 0; d.volumetricMultiplier = Mathf.Max(k, 0); }
#else
        public static void Fog(Light l, float k) { }      // browsers have no such fog
#endif
        public static Color C(float r, float g, float b, float a = 1) => new Color(r, g, b, a);
        public static Transform Group(string n, Transform parent = null, Vector3? pos = null) { var g = new GameObject(n); if (parent) g.transform.SetParent(parent, false); if (pos != null) g.transform.localPosition = pos.Value; return g.transform; }
        /// <summary>Height of the first solid thing below a point.</summary>
        public static float Ground(float x, float z, float from = 6) => Physics.Raycast(new Vector3(x, from, z), Vector3.down, out var h, 60, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) ? h.point.y : 0;
        public static void Static(GameObject g) { foreach (var t in g.GetComponentsInChildren<Transform>(true)) GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic); }
    }
}
