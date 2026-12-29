using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Import rules for everything under Assets/Academy.</summary>
    public class AcademyImport : AssetPostprocessor
    {
        bool Mine => assetPath.StartsWith("Assets/Academy/");
        public override uint GetVersion() => 7;

        void OnPreprocessTexture()
        {
            if (!Mine) return;
            var t = (TextureImporter)assetImporter; if (!t.importSettingsMissing && t.userData == "v7") return;
            var n = Path.GetFileNameWithoutExtension(assetPath).ToLowerInvariant();
            bool nor = n.Contains("_nor") || n.EndsWith("normal"), lin = n.Contains("_arm") || n.EndsWith("_mask") || n.Contains("_disp") || n.EndsWith("_data") || n.Contains("_rough") || n.Contains("_ao");
            t.textureType = nor ? TextureImporterType.NormalMap : TextureImporterType.Default;
            t.sRGBTexture = !(nor || lin); t.mipmapEnabled = true; t.streamingMipmaps = true; t.anisoLevel = 6; t.filterMode = FilterMode.Trilinear;
            t.maxTextureSize = 2048; t.textureCompression = TextureImporterCompression.Compressed;
            if (assetPath.Contains("/Characters/")) t.textureCompression = TextureImporterCompression.CompressedHQ;
            if (assetPath.EndsWith(".hdr") || assetPath.EndsWith(".exr")) { t.maxTextureSize = 4096; t.mipmapEnabled = true; t.wrapModeU = TextureWrapMode.Repeat; t.wrapModeV = TextureWrapMode.Clamp; t.sRGBTexture = false; t.streamingMipmaps = false; }
            if (assetPath.Contains("/UI/")) { t.textureType = TextureImporterType.Sprite; t.sRGBTexture = true; t.mipmapEnabled = true; t.alphaIsTransparency = true; t.textureCompression = TextureImporterCompression.CompressedHQ; t.streamingMipmaps = false; t.npotScale = TextureImporterNPOTScale.None; t.wrapMode = TextureWrapMode.Clamp; }
            if (n.Contains("hair") || n.Contains("locks") || n.Contains("leaf") || n.Contains("alpha")) { t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = .45f; t.alphaIsTransparency = !lin && !nor; }
            t.userData = "v7";
        }

        void OnPreprocessModel()
        {
            if (!Mine) return;
            var m = (ModelImporter)assetImporter;
            m.useFileScale = true; m.importCameras = false; m.importLights = false; m.materialImportMode = ModelImporterMaterialImportMode.None; m.isReadable = false; m.addCollider = false;
            m.meshCompression = ModelImporterMeshCompression.Off; m.generateSecondaryUV = false; m.preserveHierarchy = true;
            if (assetPath.Contains("/Characters/Anim/")) { m.importBlendShapes = false; }
            else if (assetPath.Contains("/Characters/")) { m.importBlendShapes = true; m.importNormals = ModelImporterNormals.Import; m.importTangents = ModelImporterTangents.CalculateMikk; m.importBlendShapeNormals = ModelImporterNormals.Calculate; m.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; m.animationType = assetPath.Contains("Satchel") ? ModelImporterAnimationType.None : ModelImporterAnimationType.Human; m.importAnimation = false; }
            else { m.animationType = ModelImporterAnimationType.None; m.importAnimation = false; m.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; }
        }

        void OnPreprocessAudio()
        {
            if (!Mine) return;
            var a = (AudioImporter)assetImporter; var s = a.defaultSampleSettings; var big = new FileInfo(assetPath).Length > 1500000;
            var raw = assetPath.Contains("/SoundRaw/"); s.loadType = big && !raw ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad; s.compressionFormat = raw ? AudioCompressionFormat.PCM : AudioCompressionFormat.Vorbis; s.quality = .75f; a.defaultSampleSettings = s;
            a.forceToMono = assetPath.Contains("/Voice/") || assetPath.Contains("/SFX3D/");
        }
    }

    public static class Rigs
    {
        static readonly (HumanBodyBones h, string rb, string q1, string q2)[] Map =
        {
            (HumanBodyBones.Hips,"Bip01 Pelvis","DEF-hips","pelvis"),(HumanBodyBones.Spine,"Bip01 Spine","DEF-spine.001","spine_01"),(HumanBodyBones.Chest,"Bip01 Spine1","DEF-spine.002","spine_02"),(HumanBodyBones.UpperChest,"Bip01 Spine2","DEF-spine.003","spine_03"),
            (HumanBodyBones.Neck,"Bip01 Neck","DEF-neck","neck_01"),(HumanBodyBones.Head,"Bip01 Head","DEF-head","Head"),(HumanBodyBones.LeftEye,"Bip01 LEye",null,null),(HumanBodyBones.RightEye,"Bip01 REye",null,null),(HumanBodyBones.Jaw,"Bip01 MJaw",null,null),
            (HumanBodyBones.LeftShoulder,"Bip01 L Clavicle","DEF-shoulder.L","clavicle_l"),(HumanBodyBones.LeftUpperArm,"Bip01 L UpperArm","DEF-upper_arm.L","upperarm_l"),(HumanBodyBones.LeftLowerArm,"Bip01 L Forearm","DEF-forearm.L","lowerarm_l"),(HumanBodyBones.LeftHand,"Bip01 L Hand","DEF-hand.L","hand_l"),
            (HumanBodyBones.RightShoulder,"Bip01 R Clavicle","DEF-shoulder.R","clavicle_r"),(HumanBodyBones.RightUpperArm,"Bip01 R UpperArm","DEF-upper_arm.R","upperarm_r"),(HumanBodyBones.RightLowerArm,"Bip01 R Forearm","DEF-forearm.R","lowerarm_r"),(HumanBodyBones.RightHand,"Bip01 R Hand","DEF-hand.R","hand_r"),
            (HumanBodyBones.LeftUpperLeg,"Bip01 L Thigh","DEF-thigh.L","thigh_l"),(HumanBodyBones.LeftLowerLeg,"Bip01 L Calf","DEF-shin.L","calf_l"),(HumanBodyBones.LeftFoot,"Bip01 L Foot","DEF-foot.L","foot_l"),(HumanBodyBones.LeftToes,"Bip01 L Toe0","DEF-toe.L","ball_l"),
            (HumanBodyBones.RightUpperLeg,"Bip01 R Thigh","DEF-thigh.R","thigh_r"),(HumanBodyBones.RightLowerLeg,"Bip01 R Calf","DEF-shin.R","calf_r"),(HumanBodyBones.RightFoot,"Bip01 R Foot","DEF-foot.R","foot_r"),(HumanBodyBones.RightToes,"Bip01 R Toe0","DEF-toe.R","ball_r"),
        };
        static readonly string[] F = { "Thumb", "Index", "Middle", "Ring", "Little" }, Q1F = { "thumb", "f_index", "f_middle", "f_ring", "f_pinky" }, Q2F = { "thumb", "index", "middle", "ring", "pinky" }, Seg = { "Proximal", "Intermediate", "Distal" };

        static Dictionary<HumanBodyBones, string> Names(int kind)
        {
            var d = new Dictionary<HumanBodyBones, string>();
            foreach (var m in Map) { var n = kind == 0 ? m.rb : kind == 1 ? m.q1 : m.q2; if (n != null) d[m.h] = n; }
            foreach (var side in new[] { "Left", "Right" })
                for (var f = 0; f < 5; f++) for (var s = 0; s < 3; s++)
                    {
                        var h = (HumanBodyBones)System.Enum.Parse(typeof(HumanBodyBones), side + F[f] + Seg[s]); var c = side == "Left" ? "L" : "R";
                        d[h] = kind == 0 ? "Bip01 " + c + " Finger" + f + (s == 0 ? "" : s.ToString()) : kind == 1 ? "DEF-" + Q1F[f] + ".0" + (s + 1) + "." + c : Q2F[f] + "_0" + (s + 1) + "_" + c.ToLower();
                    }
            return d;
        }

        /// <summary>Puts the rig in an exact T-pose and writes it into the importer's human description.</summary>
        public static string Humanoid(string path, int kind)
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(path); mi.animationType = ModelImporterAnimationType.Generic; mi.avatarSetup = ModelImporterAvatarSetup.NoAvatar; mi.SaveAndReimport();
            var go = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            var all = go.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First()); var nm = Names(kind);
            Transform B(HumanBodyBones h) => nm.TryGetValue(h, out var n) && all.TryGetValue(n, out var t) ? t : null;
            void Aim(Transform a, Transform b, Vector3 dir) { if (a && b) a.rotation = Quaternion.FromToRotation(b.position - a.position, dir) * a.rotation; }
            var across = B(HumanBodyBones.RightUpperLeg).position - B(HumanBodyBones.LeftUpperLeg).position; var turned = across.x < 0;
            if (turned) foreach (Transform t in go.transform) { t.localPosition = Quaternion.Euler(0, 180, 0) * t.localPosition; t.localRotation = Quaternion.Euler(0, 180, 0) * t.localRotation; }
            foreach (var side in new[] { "Left", "Right" })
            {
                HumanBodyBones H(string s) => (HumanBodyBones)System.Enum.Parse(typeof(HumanBodyBones), side + s); var X = side == "Left" ? Vector3.left : Vector3.right;
                Aim(B(H("UpperArm")), B(H("LowerArm")), X); Aim(B(H("LowerArm")), B(H("Hand")), X); Aim(B(H("Hand")), B(H("MiddleProximal")), X);
                var hand = B(H("Hand")); var kn = B(H("IndexProximal")).position - B(H("LittleProximal")).position; kn = Vector3.ProjectOnPlane(kn, X); hand.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(kn, Vector3.forward, X), X) * hand.rotation;
                for (var f = 0; f < 5; f++)
                {
                    var dir = f == 0 ? (X + Vector3.forward).normalized : X;
                    Transform a = B(H(F[f] + "Proximal")), b = B(H(F[f] + "Intermediate")), c = B(H(F[f] + "Distal")); Aim(a, b, dir); Aim(b, c, dir); if (c && c.childCount > 0) Aim(c, c.GetChild(0), dir); else if (c) c.rotation = Quaternion.LookRotation(b.forward, b.up);
                }
                Aim(B(H("UpperLeg")), B(H("LowerLeg")), Vector3.down); Aim(B(H("LowerLeg")), B(H("Foot")), Vector3.down);
            }
            var hd = mi.humanDescription; hd.upperArmTwist = .5f; hd.lowerArmTwist = .5f; hd.upperLegTwist = .5f; hd.lowerLegTwist = .5f; hd.armStretch = .05f; hd.legStretch = .05f; hd.feetSpacing = 0; hd.hasTranslationDoF = false;
            hd.human = nm.Where(k => all.ContainsKey(k.Value)).Select(k => new HumanBone { humanName = HumanTrait.BoneName[(int)k.Key], boneName = k.Value, limit = new HumanLimit { useDefaultValues = true } }).ToArray();
            hd.skeleton = go.GetComponentsInChildren<Transform>(true).Where(t => !t.GetComponent<SkinnedMeshRenderer>()).Select(t => new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale }).ToArray();
            Object.DestroyImmediate(go);
            mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; mi.humanDescription = hd; mi.SaveAndReimport();
            var av = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
            return path + " avatar " + (av ? "valid=" + av.isValid + " human=" + av.isHuman : "none") + " mapped " + hd.human.Length + " turned " + turned;
        }

        public static string SetupAll()
        {
            var o = Humanoid("Assets/Academy/Characters/Student.fbx", 0) + "\n" + Humanoid("Assets/Academy/Characters/Professor.fbx", 0) + "\n" + Humanoid("Assets/Academy/Characters/Pell.fbx", 0) + "\n";
            return o + Clips("Assets/Academy/Characters/Student.fbx");
        }

        static readonly string[] Loops = { "m_walk", "m_run", "m_idle_breathe", "m_idle_neutral", "m_idle_nervous", "m_crouch_idle", "m_sit_chair", "talk", "listen_neutral", "Loop", "thoughtful" };
        static readonly string[] Once = { "start", "stop", "_to_", "_in", "_out", "Enter", "Exit" };

        public static string Clips(string avatarFrom)
        {
            var av = AssetDatabase.LoadAllAssetsAtPath(avatarFrom).OfType<Avatar>().First(); var n = 0;
            foreach (var f in Directory.GetFiles("Assets/Academy/Characters/Anim", "m_*.fbx"))
            {
                var p = f.Replace('\\', '/'); var mi = (ModelImporter)AssetImporter.GetAtPath(p); var nm = Path.GetFileNameWithoutExtension(p);
                mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CopyFromOther; mi.sourceAvatar = av; mi.importAnimation = true; mi.animationCompression = ModelImporterAnimationCompression.Optimal; mi.animationRotationError = .25f; mi.animationPositionError = .25f;
                Set(mi, _ => nm); mi.SaveAndReimport(); n++;
            }
            return n + " clips";
        }

        static readonly string[] Mirrored = { "q_none" };
        public static void Set(ModelImporter mi, System.Func<string, string> name, System.Func<string, bool> keep = null, float turn = 0)
        {
            var c = mi.defaultClipAnimations; var L = new List<ModelImporterClipAnimation>();
            foreach (var a in c)
            {
                var nm = name(a.takeName); if (keep != null && !keep(nm)) continue; a.name = nm;
                a.loopTime = Loops.Any(nm.Contains) && !Once.Any(nm.Contains); a.loopPose = false; a.rotationOffset = turn; a.mirror = Mirrored.Any(nm.StartsWith);
                a.lockRootRotation = true; a.keepOriginalOrientation = true; a.lockRootHeightY = true; a.keepOriginalPositionY = true; a.lockRootPositionXZ = true; a.keepOriginalPositionXZ = true; L.Add(a);
            }
            mi.clipAnimations = L.ToArray();
        }

        static readonly string[] QKeep = { "Spell_Simple_Enter", "Spell_Simple_Exit", "Spell_Simple_Idle_Loop", "Spell_Simple_Shoot", "Roll", "Jump_Start", "Jump_Loop", "Jump_Land", "Hit_Chest", "Hit_Head", "Fixing_Kneeling", "Interact", "PickUp_Table", "Push_Loop", "Idle_Torch_Loop", "Idle_Loop", "Jog_Fwd_Loop", "Sprint_Loop", "Walk_Loop", "Crouch_Idle_Loop", "Crouch_Fwd_Loop", "Sitting_Idle_Loop", "Sitting_Talking_Loop",
            "LayToIdle", "Idle_Lantern_Loop", "Idle_Shield_Loop", "Idle_Shield_Break", "Hit_Knockback", "ClimbUp_1m_RM", "Chest_Open", "Idle_FoldArms_Loop", "Yes", "Idle_No_Loop", "Shield_OneShot", "Consume", "OverhandThrow" };
        public static string Quaternius()
        {
            var o = "";
            foreach (var (p, k) in new[] { ("Assets/Academy/Characters/Anim/Q1.fbx", 1), ("Assets/Academy/Characters/Anim/Q2.fbx", 2) })
            {
                o += Humanoid(p, k) + "\n"; var mi = (ModelImporter)AssetImporter.GetAtPath(p); mi.importAnimation = true; mi.animationCompression = ModelImporterAnimationCompression.Optimal;
                Set(mi, t => "q_" + t.Substring(t.LastIndexOf('|') + 1), n => QKeep.Contains(n.Substring(2)), 180); mi.SaveAndReimport();
                o += string.Join(",", AssetDatabase.LoadAllAssetsAtPath(p).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__")).Select(c => c.name + ":" + c.length.ToString("0.00") + (c.isHumanMotion ? "h" : "!"))) + "\n";
            }
            return o;
        }
    }
}
