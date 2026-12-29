using UnityEditor;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Puts the student and professor together: body, face, wand, lantern, bag.</summary>
    public static class People
    {
        const string P = "Assets/Academy/Prefabs/";
        public const int Body = 8;     // layer for people, so their own bodies do not block them or the camera
        public static AMeshSet Set(string n) { var s = AssetDatabase.LoadAssetAtPath<AMeshSet>("Assets/Academy/Art/Models/" + n + ".amesh"); if (!s) Debug.LogError("no model set " + n); return s; }
        public static Material MatOf(string slot) { if (slot == "Glass" || slot.EndsWith("_glass")) return Setup.Get("Fx/LanternGlass"); if (slot.EndsWith("_bulb") || slot.EndsWith("_flame") || slot.StartsWith("lamps_")) return Setup.Mat("Fx/Bulb", "Universal Render Pipeline/Unlit", "_BaseColor", new Color(5.5f, 3.2f, 1.3f)); var m = slot.Contains("/") ? Setup.Get(slot) : Setup.Get("Scan/" + slot); if (!m) m = Setup.Get("Prop/" + slot); if (!m) Debug.LogWarning("no material " + slot); return m; }
        public static GameObject Mesh(string set, string piece, Transform parent, string name = null)
        {
            var p = Set(set).Find(piece); if (p == null) { Debug.LogError("no piece " + piece + " in " + set); return new GameObject("missing " + piece); } var g = new GameObject(name ?? piece); if (parent) { g.transform.SetParent(parent, false); g.layer = parent.gameObject.layer; }
            g.AddComponent<MeshFilter>().sharedMesh = p.mesh; g.AddComponent<MeshRenderer>().sharedMaterials = System.Array.ConvertAll(p.slots, MatOf); return g;
        }
        static GameObject Bodyof(string who, Transform root)
        {
            var g = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Academy/Characters/" + who + ".fbx")); g.name = "Body"; g.transform.SetParent(root, false);
            foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>()) { var ms = r.sharedMaterials; for (var i = 0; i < ms.Length; i++) { var m = Setup.Get("Char/" + (ms[i] ? ms[i].name : "")); if (m) ms[i] = m; } r.sharedMaterials = ms; r.updateWhenOffscreen = true; r.skinnedMotionVectors = true; r.quality = SkinQuality.Bone4; }
            return g;
        }
        static void Layer(GameObject g) { foreach (var t in g.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Body; }
        static Transform Deep(Transform t, string n) => t.Deep(n);

        static Wand AddWand(Transform body)
        {
            var hand = Deep(body, "Bip01 R Hand"); var grip = new GameObject("WandGrip").transform; grip.SetParent(hand, false); var w = new GameObject("Wand").AddComponent<Wand>(); w.transform.SetParent(grip, false); var m = Mesh("props_hand", "Wand", w.transform); m.transform.localRotation = Quaternion.Euler(90, 0, 0); m.transform.localScale = new Vector3(1.45f, 1.22f, 1.45f);
            var tip = new GameObject("Tip").transform; tip.SetParent(w.transform, false); tip.localPosition = new Vector3(0, 0, .337f); w.tip = tip; var l = new GameObject("Glow").AddComponent<Light>(); l.transform.SetParent(tip, false); l.type = LightType.Point; l.range = 6; l.intensity = 0; l.shadows = LightShadows.None; w.glow = l;
            var tr = new GameObject("Trail").AddComponent<TrailRenderer>(); tr.transform.SetParent(tip, false); tr.time = .42f; tr.widthCurve = new AnimationCurve(new Keyframe(0, .055f), new Keyframe(1, .004f)); tr.minVertexDistance = .008f; tr.sharedMaterial = Setup.Get("Fx/Ribbon"); tr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; tr.numCapVertices = 2; tr.colorGradient = Grad(); tr.emitting = false; w.trail = tr;
            var s = FxMaker.Sys("Sparks", tip, Setup.Get("Fx/Spark"), true, 3, FxMaker.R(.3f, .9f), FxMaker.R(.05f, .5f), FxMaker.R(.006f, .018f), .15f, 90); FxMaker.Emit(s, 60); FxMaker.Shape(s, ParticleSystemShapeType.Sphere, .02f); FxMaker.Size(s, (0, 1), (1, 0)); FxMaker.Curl(s, .4f, 1.5f); w.sparks = s;
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Star"; Object.DestroyImmediate(q.GetComponent<Collider>()); q.transform.SetParent(tip, false); q.GetComponent<MeshRenderer>().sharedMaterial = Setup.Get("Fx/Star"); q.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; w.star = q.GetComponent<Renderer>(); w.star.enabled = false; return w;
        }
        static Gradient Grad() { var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.5f, .4f), new GradientAlphaKey(0, 1) }); return g; }

        public static GameObject LanternModel(Transform parent, out Light lamp, out Renderer flame)
        {
            var g = Mesh("props_hand", "Lantern", parent, "LanternModel"); var f = GameObject.CreatePrimitive(PrimitiveType.Quad); f.name = "Flame"; Object.DestroyImmediate(f.GetComponent<Collider>()); f.transform.SetParent(g.transform, false); f.transform.localPosition = new Vector3(0, -.182f, 0); var mesh = FlameMesh(); f.GetComponent<MeshFilter>().sharedMesh = mesh; flame = f.GetComponent<MeshRenderer>(); flame.sharedMaterial = Setup.Get("Fx/Flame"); flame.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var h = Mesh("props_hand", "LanternGlass", g.transform); h.GetComponent<MeshRenderer>().sharedMaterial = FxMaker.Glow("LanternGlass", 0, new Color(.05f, .03f, .012f), 0); h.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lamp = new GameObject("Lamp").AddComponent<Light>(); lamp.transform.SetParent(g.transform, false); lamp.transform.localPosition = new Vector3(0, -.165f, 0); lamp.type = LightType.Point; lamp.range = 17; lamp.color = new Color(1, .68f, .36f); lamp.intensity = 13; lamp.shadows = LightShadows.Soft; lamp.shadowNearPlane = .14f; lamp.shadowStrength = .9f; lamp.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>(); g.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return g;
        }
        /// <summary>Three crossed upright cards, bottom at the origin, for small flames.</summary>
        static Mesh FlameMesh()
        {
            var p = "Assets/Academy/Art/Fx/FlameCards.asset"; var m = AssetDatabase.LoadAssetAtPath<Mesh>(p); if (m) return m; m = new Mesh { name = "FlameCards" }; var v = new System.Collections.Generic.List<Vector3>(); var u = new System.Collections.Generic.List<Vector2>(); var t = new System.Collections.Generic.List<int>(); var n = new System.Collections.Generic.List<Vector3>(); var c = new System.Collections.Generic.List<Color>();
            for (var i = 0; i < 3; i++) { var a = i * Mathf.PI / 3; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * .017f; var b = v.Count; v.Add(-d); v.Add(d); v.Add(d + Vector3.up * .062f); v.Add(-d + Vector3.up * .062f); u.Add(new Vector2(0, 0)); u.Add(new Vector2(1, 0)); u.Add(new Vector2(1, 1)); u.Add(new Vector2(0, 1)); for (var k = 0; k < 4; k++) { n.Add(Vector3.up); c.Add(new Color(i * .33f, 1, 1, .5f)); } t.AddRange(new[] { b, b + 1, b + 2, b, b + 2, b + 3 }); }
            m.SetVertices(v); m.SetUVs(0, u); m.SetNormals(n); m.SetColors(c); m.SetTriangles(t, 0); AssetDatabase.CreateAsset(m, p); return m;
        }

        public static string Build()
        {
            Setup.CharacterMats(); FxMaker.Build(); FxMaker.Glow("LanternGlass", 0, new Color(.05f, .03f, .012f), 0); LayerNames();
            // ---- student
            var root = new GameObject("Student"); var body = Bodyof("Student", root.transform); StrapMaker.Make(body, Setup.Get("Char/Satchel")); var cc = root.AddComponent<CharacterController>(); cc.radius = .28f; cc.height = 1.76f; cc.center = new Vector3(0, .92f, 0); cc.slopeLimit = 52; cc.stepOffset = .34f; cc.skinWidth = .035f; var ac = body.AddComponent<Actor>(); ac.ground = ~(1 << Body | 1 << 2); body.AddComponent<Face>(); var wand = AddWand(body.transform); var cs = body.AddComponent<Caster>(); cs.actor = ac; cs.wand = wand; cs.isPlayer = true; var pl = root.AddComponent<Player>();
            // bag on the left hip
            var hips = Deep(body.transform, "Bip01 Pelvis"); var bag = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Academy/Characters/Satchel.fbx")); bag.name = "Bag"; foreach (var r in bag.GetComponentsInChildren<Renderer>()) { var ms = r.sharedMaterials; for (var i = 0; i < ms.Length; i++) ms[i] = Setup.Get("Prop/" + ms[i].name); r.sharedMaterials = ms; }
            var hang = new GameObject("BagSwing"); hang.transform.SetParent(root.transform, false); bag.transform.SetParent(hang.transform, false); var hp = root.transform.TransformPoint(new Vector3(-.222f, .985f, -.010f)); var sw = hang.AddComponent<Swing>(); sw.anchor = hips; sw.offset = hips.InverseTransformPoint(hp); sw.length = .16f; sw.damping = 7; sw.maxAngle = 13; sw.gravity = 14; sw.yawFrom = body.transform; hang.transform.position = hp;
            // lantern in the left hand
            var lh = Deep(body.transform, "Bip01 L Hand"); var lg = new GameObject("LanternGrip").transform; lg.SetParent(lh, false); var lan = new GameObject("Lantern"); lan.transform.SetParent(root.transform, false); var model = LanternModel(lan.transform, out var lamp, out var fl); var ls = lan.AddComponent<Swing>(); ls.anchor = lg; ls.length = .22f; ls.damping = 1.6f; ls.maxAngle = 38; ls.yawFrom = body.transform; var la = lan.AddComponent<Lantern>(); la.lamp = lamp; la.flame = fl; la.holder = ac; la.model = model; pl.lantern = la;
            Layer(root); PrefabUtility.SaveAsPrefabAsset(root, P + "Student.prefab"); Object.DestroyImmediate(root);
            // ---- professor
            root = new GameObject("Professor"); body = Bodyof("Professor", root.transform); { var wrap = Deep(body.transform, "Professor_Wrap"); if (wrap) Object.DestroyImmediate(wrap.gameObject); } cc = root.AddComponent<CharacterController>(); cc.radius = .28f; cc.height = 1.76f; cc.center = new Vector3(0, .92f, 0); cc.slopeLimit = 55; cc.stepOffset = .36f; cc.skinWidth = .035f; ac = body.AddComponent<Actor>(); ac.ground = ~(1 << Body | 1 << 2); body.AddComponent<Face>(); wand = AddWand(body.transform); cs = body.AddComponent<Caster>(); cs.actor = ac; cs.wand = wand; Layer(root); PrefabUtility.SaveAsPrefabAsset(root, P + "Professor.prefab"); Object.DestroyImmediate(root);
            Pell(); AssetDatabase.SaveAssets(); return "people ready";
        }
        /// <summary>Mr. Pell, who only travels.</summary>
        public static string Pell() { var root = new GameObject("Pell"); var body = Bodyof("Pell", root.transform); var ac = body.AddComponent<Actor>(); ac.ground = ~(1 << Body | 1 << 2); body.AddComponent<Face>(); Layer(root); PrefabUtility.SaveAsPrefabAsset(root, P + "Pell.prefab"); Object.DestroyImmediate(root); return "Mr. Pell ready"; }
        static void LayerNames() { var o = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]); var l = o.FindProperty("layers"); l.GetArrayElementAtIndex(8).stringValue = "People"; if (l.GetArrayElementAtIndex(9).stringValue == "") l.GetArrayElementAtIndex(9).stringValue = "NoCamera"; o.ApplyModifiedPropertiesWithoutUndo(); }
    }
}
