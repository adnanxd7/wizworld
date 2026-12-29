using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Copies the clips out of the model files, makes right-handed versions, and measures the walking and running loops.</summary>
    public static class BankMaker
    {
        const string OUT = "Assets/Academy/Characters/Clips/";
        static readonly Dictionary<string, float> Speed = new Dictionary<string, float> { ["m_walk_slow_01"] = .821f, ["m_walk_neutral"] = 1.402f, ["m_walk_neutral_02"] = 1.348f, ["m_walk_fast_01"] = 1.495f, ["m_walk_bruised"] = .713f, ["m_run_slow_01"] = 2.411f, ["m_run_neutral"] = 3.075f, ["m_run_injured"] = 3.452f, ["m_run_fast_01"] = 5.839f };
        static readonly string[] Mirror = { "q_Spell_Simple_Enter", "q_Spell_Simple_Exit", "q_Spell_Simple_Idle_Loop", "q_Spell_Simple_Shoot", "q_Idle_Lantern_Loop", "q_Interact", "q_PickUp_Table", "q_Chest_Open", "q_Shield_OneShot", "q_Idle_Shield_Loop" };

        public static string Build()
        {
            var bank = AssetDatabase.LoadAssetAtPath<ClipBank>("Assets/Academy/Resources/ClipBank.asset"); if (!bank) { bank = ScriptableObject.CreateInstance<ClipBank>(); AssetDatabase.CreateAsset(bank, "Assets/Academy/Resources/ClipBank.asset"); }
            var src = new List<AnimationClip>();
            foreach (var f in Directory.GetFiles("Assets/Academy/Characters/Anim", "*.fbx")) foreach (var a in AssetDatabase.LoadAllAssetsAtPath(f.Replace('\\', '/'))) if (a is AnimationClip c && !c.name.StartsWith("__")) src.Add(c);
            bank.items.Clear(); AssetDatabase.StartAssetEditing(); var made = new List<(string, AnimationClip)>();
            try
            {
                foreach (var c in src)
                {
                    made.Add((c.name, Save(Object.Instantiate(c), c.name)));
                    if (Mirror.Contains(c.name)) made.Add((c.name + "_M", Save(Mirrored(c), c.name + "_M")));
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            var go = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Academy/Characters/Student.fbx")); var an = go.GetComponent<Animator>(); var o = "";
            foreach (var (n, c) in made)
            {
                var it = new ClipBank.Entry { name = n, clip = c, loop = AnimationUtility.GetAnimationClipSettings(c).loopTime };
                if (Speed.TryGetValue(n, out var sp))
                {
                    it.speed = sp; double s = 0, k = 0; const int N = 64;
                    for (var i = 0; i < N; i++) { go.transform.position = Vector3.zero; go.transform.rotation = Quaternion.identity; c.SampleAnimation(go, i / (float)N * c.length); var z = an.GetBoneTransform(HumanBodyBones.LeftFoot).position.z - an.GetBoneTransform(HumanBodyBones.RightFoot).position.z; var a = 2 * Mathf.PI * i / N; s += z * Mathf.Sin(a); k += z * Mathf.Cos(a); }
                    it.phase = Mathf.Repeat(Mathf.Atan2((float)s, (float)k) / (2 * Mathf.PI), 1); o += n + " phase " + it.phase.ToString("F2") + "  ";
                }
                bank.items.Add(it);
            }
            Object.DestroyImmediate(go);
            bank.upper = Mask("Upper", AvatarMaskBodyPart.Body, AvatarMaskBodyPart.Head, AvatarMaskBodyPart.LeftArm, AvatarMaskBodyPart.RightArm, AvatarMaskBodyPart.LeftFingers, AvatarMaskBodyPart.RightFingers);
            bank.rightArm = Mask("RightArm", AvatarMaskBodyPart.RightArm, AvatarMaskBodyPart.RightFingers); bank.leftArm = Mask("LeftArm", AvatarMaskBodyPart.LeftArm, AvatarMaskBodyPart.LeftFingers);
            bank.rightFingers = Mask("RightFingers", AvatarMaskBodyPart.RightFingers); bank.leftFingers = Mask("LeftFingers", AvatarMaskBodyPart.LeftFingers);
            EditorUtility.SetDirty(bank); AssetDatabase.SaveAssets(); return made.Count + " clips  " + o;
        }
        static AvatarMask Mask(string n, params AvatarMaskBodyPart[] on)
        {
            var p = OUT + "Mask_" + n + ".mask"; var m = AssetDatabase.LoadAssetAtPath<AvatarMask>(p); if (!m) { m = new AvatarMask(); AssetDatabase.CreateAsset(m, p); }
            for (var i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++) m.SetHumanoidBodyPartActive((AvatarMaskBodyPart)i, on.Contains((AvatarMaskBodyPart)i)); EditorUtility.SetDirty(m); return m;
        }
        static AnimationClip Save(AnimationClip c, string n)
        {
            c.name = n; var p = OUT + n + ".anim"; var old = AssetDatabase.LoadAssetAtPath<AnimationClip>(p); if (old) { EditorUtility.CopySerialized(c, old); return old; } AssetDatabase.CreateAsset(c, p); return c;
        }
        /// <summary>A left-right mirrored copy of a humanoid clip.</summary>
        static AnimationClip Mirrored(AnimationClip c)
        {
            var o = new AnimationClip { frameRate = c.frameRate }; var st = AnimationUtility.GetAnimationClipSettings(c);
            foreach (var b in AnimationUtility.GetCurveBindings(c))
            {
                var k = AnimationUtility.GetEditorCurve(c, b); var n = b.propertyName; var q = b;
                if (n.StartsWith("Left")) q.propertyName = "Right" + n.Substring(4); else if (n.StartsWith("Right")) q.propertyName = "Left" + n.Substring(5);
                var goal = n.Contains("T.") || n.Contains("Q."); bool neg;
                if (goal && (n.EndsWith("T.x") || n.EndsWith("Q.y") || n.EndsWith("Q.z"))) neg = true;
                else neg = !goal && !n.StartsWith("Left") && !n.StartsWith("Right") && n.EndsWith("Left-Right");
                if (neg) { var ks = k.keys; for (var i = 0; i < ks.Length; i++) { ks[i].value = -ks[i].value; ks[i].inTangent = -ks[i].inTangent; ks[i].outTangent = -ks[i].outTangent; } k = new AnimationCurve(ks); }
                AnimationUtility.SetEditorCurve(o, q, k);
            }
            AnimationUtility.SetAnimationClipSettings(o, st); return o;
        }
    }
}
