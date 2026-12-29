using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
#if WIZWORLD_CINEMACHINE
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
#endif

namespace WizWorld.EditorTools
{
    /// <summary>
    /// Adds the menu WizWorld > Build First Level.
    /// It makes a new scene from basic shapes and connects everything.
    /// Building again replaces the scene, but keeps your LevelText and your material colours.
    /// </summary>
    public static class BuildFirstLevel
    {
        const string Root = "Assets/WizWorld";
        const string ScenePath = Root + "/Scenes/ForestAndBridge.unity";
        const string TextPath = Root + "/LevelText.asset";

        const float ForestStart = -44f;
        const float SlabWidth = 4f;
        const float LedgeDrop = 1.2f;
        const float FarSide = 20f; // how much ground there is past the bridge

        static readonly Color Mist = new Color(0.34f, 0.42f, 0.48f);

        static Material ground, bark, rock, water, cloth, coat, skin, grey, wood, paper;
        static Material stoneAsleep, stoneAwake, stoneChosen, stoneCracked;

        [MenuItem("WizWorld/Build First Level", false, 0)]
        static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("WizWorld", "Stop the game first (press the Play button again), then build the level.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("WizWorld",
                    "This replaces the ForestAndBridge scene. Anything you moved or added in that scene by hand will be lost. Your LevelText stays.",
                    "Replace it", "Cancel")) return;

            string problem = BuildScene();
            if (problem != null) EditorUtility.DisplayDialog("WizWorld", problem, "OK");
        }

        /// <summary>Builds without asking anything, for Unity's -executeMethod command line option.</summary>
        public static void BuildFromCommandLine()
        {
            string problem = BuildScene();
            if (problem != null) throw new System.InvalidOperationException("WizWorld: " + problem);
        }

        /// <summary>Makes and saves the level. Returns what went wrong, or null if all is well.</summary>
        static string BuildScene()
        {
            MakeFolder(Root + "/Scenes");
            MakeFolder(Root + "/Materials");
            LevelText text = LoadOrMakeText();
            if (text.stones.Count < 2) return "LevelText needs at least 2 bridge stones.";
            MakeMaterials();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            float gorge = text.stones.Count * SlabWidth;

            MakeLight();
            MakeGround(gorge);
            MakeForest(gorge);
            MakeCarriageWreck();
            MakeHollow();
            MakeHale();

            PlayerMover player = MakePlayer();
            CameraTarget target = MakeCameraTarget(player, gorge);
            Camera view = MakeCamera(target);

            GameObject level = new GameObject("Level");
            LevelScreen screen = level.AddComponent<LevelScreen>();
            screen.text = text;
            screen.player = player;
            screen.view = view;
            screen.finishLine = gorge + 13f;

            MakePuzzle(text, player, target, screen, gorge);

            EditorSceneManager.MarkSceneDirty(scene);
            bool saved = EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuild();
            AssetDatabase.SaveAssets();

            if (!saved) return "The level was built but could not be saved to " + ScenePath;
            Debug.Log("WizWorld: the level is ready. Press Play, then click inside the Game view.");
            return null;
        }

        [MenuItem("WizWorld/Edit Level Text", false, 1)]
        static void EditText()
        {
            LevelText text = LoadOrMakeText();
            Selection.activeObject = text;
            EditorGUIUtility.PingObject(text);
        }

        // ---- World -----------------------------------------------------------------------

        static void MakeLight()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.2f, 0.25f, 0.31f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = Mist;
            RenderSettings.fogStartDistance = 13f;
            RenderSettings.fogEndDistance = 52f;

            Light dawn = new GameObject("Dawn Light").AddComponent<Light>();
            dawn.type = LightType.Directional;
            dawn.color = new Color(0.8f, 0.86f, 1f);
            dawn.intensity = 0.9f;
            dawn.shadows = LightShadows.Soft;
            dawn.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
        }

        static void MakeGround(float gorge)
        {
            Transform parent = new GameObject("Ground").transform;

            // The two cliffs. Their tops are at height 0 and the player walks along z = 0.
            float left = ForestStart - 30f;
            Block(parent, "Forest floor", new Vector3(left / 2f, -10f, 14f), new Vector3(-left, 20f, 34f), ground);
            float right = FarSide + 30f;
            Block(parent, "Far side", new Vector3(gorge + right / 2f, -10f, 14f), new Vector3(right, 20f, 34f), ground);

            // Invisible walls at both ends of the level.
            Wall(parent, "Start wall", ForestStart - 0.5f);
            Wall(parent, "End wall", gorge + FarSide + 0.5f);

            // Things to jump over in the forest.
            Block(parent, "Rock", new Vector3(-31f, 0.45f, 0f), new Vector3(1.6f, 0.9f, 2.4f), rock);
            Block(parent, "Rock step", new Vector3(-20f, 0.5f, 0f), new Vector3(2f, 1f, 2.6f), rock);
            Block(parent, "Rock top", new Vector3(-17.5f, 1.1f, 0f), new Vector3(3f, 2.2f, 2.8f), rock);

            GameObject log = Shape(PrimitiveType.Cylinder, parent, "Fallen trunk", new Vector3(-26f, 0.6f, 0.4f), new Vector3(1.2f, 3f, 1.2f), bark, true);
            log.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            GameObject river = Block(parent, "River", new Vector3(gorge / 2f, -12f, 10f), new Vector3(gorge, 0.2f, 60f), water);
            Object.DestroyImmediate(river.GetComponent<Collider>());

            // An old archway marks the way on.
            float arch = gorge + 13f;
            Block(parent, "Arch left", new Vector3(arch, 2.2f, 2.4f), new Vector3(1f, 4.4f, 1f), rock);
            Block(parent, "Arch right", new Vector3(arch, 2.2f, -2.4f), new Vector3(1f, 4.4f, 1f), rock);
            Block(parent, "Arch top", new Vector3(arch, 4.8f, 0f), new Vector3(1.3f, 0.8f, 6.4f), rock);
        }

        static void MakeForest(float gorge)
        {
            Transform parent = new GameObject("Trees").transform;
            System.Random dice = new System.Random(7); // the same forest every time

            for (float x = ForestStart - 14f; x < gorge + FarSide + 14f; x += 1.7f)
            {
                float tx = x + Range(dice, -0.7f, 0.7f);
                float z = Range(dice, 4f, 27f);
                if (tx > -1.5f && tx < gorge + 1.5f) continue; // nothing grows in the gorge
                Tree(parent, dice, tx, z);
            }

            // A few dark trunks close to the camera give the picture depth.
            foreach (float x in new[] { -39f, -28.5f, -13f, gorge + 6f })
                Shape(PrimitiveType.Cylinder, parent, "Near trunk", new Vector3(x, 7f, -2.6f), new Vector3(0.5f, 8f, 0.5f), bark, false);
        }

        static void Tree(Transform parent, System.Random dice, float x, float z)
        {
            float thick = Range(dice, 0.45f, 1.1f);
            GameObject trunk = Shape(PrimitiveType.Cylinder, parent, "Tree", new Vector3(x, 8f, z), new Vector3(thick, 9f, thick), bark, false);
            trunk.transform.rotation = Quaternion.Euler(Range(dice, -3f, 3f), 0f, Range(dice, -3f, 3f));

            for (int i = 0; i < 3; i++)
            {
                float side = dice.Next(2) == 0 ? -1f : 1f;
                float length = Range(dice, 0.8f, 1.8f);
                Vector3 place = new Vector3(x + side * length * 0.8f, Range(dice, 3.5f, 9f), z);
                GameObject branch = Shape(PrimitiveType.Cylinder, parent, "Branch", place, new Vector3(0.13f, length, 0.13f), bark, false);
                branch.transform.rotation = Quaternion.Euler(0f, 0f, -side * Range(dice, 50f, 75f));
            }
        }

        static void MakeCarriageWreck()
        {
            Transform parent = new GameObject("Carriage wreck").transform;
            GameObject cabin = Shape(PrimitiveType.Cube, parent, "Cabin", new Vector3(-42f, 0.8f, 3f), new Vector3(3f, 2f, 1.8f), wood, false);
            cabin.transform.rotation = Quaternion.Euler(0f, 20f, 24f);
            GameObject wheel = Shape(PrimitiveType.Cylinder, parent, "Wheel", new Vector3(-39f, 0.8f, 2.4f), new Vector3(1.6f, 0.08f, 1.6f), wood, false);
            wheel.transform.rotation = Quaternion.Euler(75f, 0f, 0f);
            GameObject door = Shape(PrimitiveType.Cube, parent, "Door in the branches", new Vector3(-35.5f, 5.5f, 4f), new Vector3(1f, 1.6f, 0.12f), wood, false);
            door.transform.rotation = Quaternion.Euler(10f, 15f, 35f);
        }

        static void MakeHollow()
        {
            Transform parent = new GameObject("The Hollow (background figures)").transform;
            float[,] places = { { -23f, 7f }, { -19.5f, 10f }, { -15f, 6.5f }, { -11.5f, 11f }, { -33f, 12f } };
            for (int i = 0; i < places.GetLength(0); i++)
                Person(parent, "Hollow", new Vector3(places[i, 0], 0f, places[i, 1]), grey, grey, 1.05f);
        }

        static void MakeHale()
        {
            GameObject hale = Person(null, "Professor Hale", new Vector3(-4.5f, 0f, 1.7f), coat, skin, 1.08f);
            Shape(PrimitiveType.Sphere, hale.transform, "Beard", new Vector3(0.14f, 1.42f, -0.08f), new Vector3(0.3f, 0.36f, 0.3f), grey, false);
        }

        static GameObject Person(Transform parent, string name, Vector3 place, Material clothes, Material head, float size)
        {
            GameObject person = new GameObject(name);
            person.transform.SetParent(parent, false);
            Shape(PrimitiveType.Capsule, person.transform, "Body", new Vector3(0f, 0.7f, 0f), new Vector3(0.6f, 0.7f, 0.5f), clothes, false);
            Shape(PrimitiveType.Sphere, person.transform, "Head", new Vector3(0.03f, 1.58f, 0f), new Vector3(0.42f, 0.46f, 0.42f), head, false);
            person.transform.localPosition = place;
            person.transform.localScale = Vector3.one * size;
            return person;
        }

        // ---- Player and camera -----------------------------------------------------------

        static PlayerMover MakePlayer()
        {
            GameObject player = new GameObject("Copyist (player)");
            player.tag = "Player";
            player.transform.position = new Vector3(-37f, 0.1f, 0f);

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.32f;
            controller.center = new Vector3(0f, 0.92f, 0f);
            controller.stepOffset = 0.3f;

            GameObject body = Person(player.transform, "Body", Vector3.zero, cloth, skin, 1f);
            Shape(PrimitiveType.Cube, body.transform, "Satchel", new Vector3(-0.12f, 0.72f, -0.3f), new Vector3(0.36f, 0.3f, 0.14f), wood, false);
            Shape(PrimitiveType.Cube, body.transform, "The page", new Vector3(0.42f, 0.98f, -0.1f), new Vector3(0.05f, 0.3f, 0.22f), paper, false);

            Light glow = new GameObject("Page light").AddComponent<Light>();
            glow.transform.SetParent(body.transform, false);
            glow.transform.localPosition = new Vector3(0.9f, 1.4f, -1f);
            glow.type = LightType.Point;
            glow.color = new Color(1f, 0.78f, 0.45f);
            glow.intensity = 5f;
            glow.range = 9f;

            PlayerMover mover = player.AddComponent<PlayerMover>();
            mover.body = body.transform;
            return mover;
        }

        static CameraTarget MakeCameraTarget(PlayerMover player, float gorge)
        {
            CameraTarget target = new GameObject("Camera target").AddComponent<CameraTarget>();
            target.player = player.transform;
            // Far enough back to see every stone, however many there are.
            target.bridgeView = new Vector3(gorge / 2f - 1.5f, -2f, -0.45f * gorge);
            target.transform.position = player.transform.position + Vector3.right * target.lookAhead;
            return target;
        }

        static Camera MakeCamera(CameraTarget target)
        {
            Vector3 offset = new Vector3(0f, 2.4f, -13f);
            Quaternion tilt = Quaternion.Euler(4f, 0f, 0f);

            GameObject holder = new GameObject("Main Camera");
            holder.tag = "MainCamera";
            holder.transform.SetPositionAndRotation(target.transform.position + offset, tilt);
            Camera view = holder.AddComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Mist;
            view.fieldOfView = 40f;
            view.nearClipPlane = 0.1f;
            view.farClipPlane = 120f;
            holder.AddComponent<AudioListener>();

#if WIZWORLD_CINEMACHINE
            holder.AddComponent<CinemachineBrain>();

            GameObject rig = new GameObject("Side camera (Cinemachine)");
            rig.transform.SetPositionAndRotation(target.transform.position + offset, tilt);
            CinemachineCamera side = rig.AddComponent<CinemachineCamera>();
            side.Follow = target.transform;
            side.Lens.FieldOfView = 40f;
            side.Lens.NearClipPlane = 0.1f;
            side.Lens.FarClipPlane = 120f;

            CinemachineFollow follow = rig.AddComponent<CinemachineFollow>();
            follow.FollowOffset = offset;
            follow.TrackerSettings.BindingMode = BindingMode.WorldSpace;
            follow.TrackerSettings.PositionDamping = new Vector3(0.4f, 0.4f, 0.4f);
#else
            SimpleSideCamera side = holder.AddComponent<SimpleSideCamera>();
            side.target = target.transform;
            side.offset = offset;
            Debug.LogWarning("WizWorld: Cinemachine isn't installed, so a simple camera is used instead. The level still works.");
#endif
            return view;
        }

        // ---- The Restora puzzle ----------------------------------------------------------

        static void MakePuzzle(LevelText text, PlayerMover player, CameraTarget target, LevelScreen screen, float gorge)
        {
            GameObject holder = new GameObject("Restora bridge");
            RestoraBridge puzzle = holder.AddComponent<RestoraBridge>();
            int count = text.stones.Count;
            int[] mixed = MixedOrder(count);

            puzzle.text = text;
            puzzle.player = player;
            puzzle.cameraTarget = target;
            puzzle.screen = screen;
            puzzle.sounds = holder.AddComponent<SpellSounds>();
            puzzle.stones = new BridgeStone[count];
            puzzle.slots = new Vector3[count];

            for (int i = 0; i < count; i++)
            {
                float x = (i + 0.5f) * SlabWidth;
                float top = -LedgeDrop * (i + 1);

                // A ledge to stand on, lower each time.
                Block(holder.transform, "Ledge " + (i + 1), new Vector3(x, top - 7f, 0.6f), new Vector3(SlabWidth, 14f, 3.6f), rock);

                GameObject tablet = Shape(PrimitiveType.Cube, holder.transform, "Carved stone " + (i + 1),
                    new Vector3(x, top + 0.75f, 1.5f), new Vector3(1.3f, 1.5f, 0.4f), stoneAsleep, true);
                tablet.transform.rotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? 7f : -6f);

                BridgeStone stone = tablet.AddComponent<BridgeStone>();
                stone.line = mixed[i];
                stone.bridgeSize = new Vector3(SlabWidth, 0.6f, 3f);
                stone.stoneRenderer = tablet.GetComponent<Renderer>();
                stone.stoneCollider = tablet.GetComponent<Collider>();
                stone.asleep = stoneAsleep;
                stone.awake = stoneAwake;
                stone.chosen = stoneChosen;
                stone.cracked = stoneCracked;

                puzzle.stones[i] = stone;
                puzzle.slots[i] = new Vector3(x, -0.3f, 0f); // the top of the finished bridge is level with the ground
            }

            GameObject barrier = new GameObject("Edge barrier (only while casting)");
            barrier.transform.SetParent(holder.transform, false);
            barrier.transform.position = new Vector3(0.5f, 4f, 0f);
            barrier.AddComponent<BoxCollider>().size = new Vector3(1f, 12f, 6f);
            puzzle.edgeBarrier = barrier;

            Light river = new GameObject("River light").AddComponent<Light>();
            river.transform.SetParent(holder.transform, false);
            river.transform.position = new Vector3(gorge / 2f, -2f, -3.5f);
            river.type = LightType.Point;
            river.color = new Color(0.25f, 0.95f, 0.8f);
            river.range = gorge * 1.2f;
            river.intensity = 0f;
            puzzle.riverLight = river;
        }

        /// <summary>A fixed mixed-up order, for example 3, 0, 4, 1, 2 for five stones.</summary>
        static int[] MixedOrder(int count)
        {
            if (count == 5) return new[] { 3, 0, 4, 1, 2 };
            int[] order = new int[count];
            int next = 0;
            for (int i = 1; i < count; i += 2) order[next++] = i;
            for (int i = 0; i < count; i += 2) order[next++] = i;
            return order;
        }

        // ---- Assets ----------------------------------------------------------------------

        static LevelText LoadOrMakeText()
        {
            LevelText text = AssetDatabase.LoadAssetAtPath<LevelText>(TextPath);
            if (text != null) return text;
            MakeFolder(Root);
            text = ScriptableObject.CreateInstance<LevelText>();
            AssetDatabase.CreateAsset(text, TextPath);
            AssetDatabase.SaveAssets();
            return text;
        }

        static void MakeMaterials()
        {
            Color none = Color.black;
            ground = Paint("Ground", new Color(0.13f, 0.16f, 0.15f), none);
            bark = Paint("Bark", new Color(0.05f, 0.06f, 0.07f), none);
            rock = Paint("Rock", new Color(0.2f, 0.23f, 0.25f), none);
            water = Paint("River", new Color(0.05f, 0.16f, 0.18f), new Color(0.02f, 0.1f, 0.1f));
            cloth = Paint("Copyist", new Color(0.42f, 0.2f, 0.16f), none);
            coat = Paint("Hale coat", new Color(0.12f, 0.2f, 0.42f), none);
            skin = Paint("Skin", new Color(0.62f, 0.45f, 0.36f), none);
            grey = Paint("Hollow", new Color(0.5f, 0.52f, 0.54f), none);
            wood = Paint("Wood", new Color(0.24f, 0.15f, 0.09f), none);
            paper = Paint("Glowing page", new Color(1f, 0.93f, 0.75f), new Color(1.6f, 1.2f, 0.6f));
            stoneAsleep = Paint("Stone asleep", new Color(0.34f, 0.37f, 0.38f), new Color(0.01f, 0.03f, 0.03f));
            stoneAwake = Paint("Stone awake", new Color(0.35f, 0.48f, 0.47f), new Color(0.05f, 0.35f, 0.3f));
            stoneChosen = Paint("Stone chosen", new Color(0.75f, 0.65f, 0.4f), new Color(0.8f, 0.55f, 0.15f));
            stoneCracked = Paint("Stone cracked", new Color(0.7f, 0.3f, 0.25f), new Color(1.2f, 0.25f, 0.12f));
        }

        static Material Paint(string name, Color color, Color glow)
        {
            string path = Root + "/Materials/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material; // keep any changes made by hand

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            material = new Material(shader);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.15f);
            if (glow.maxColorComponent > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", glow);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        static void MakeFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            MakeFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        /// <summary>Puts this level first in the list of scenes that go into a web build.</summary>
        static void AddToBuild()
        {
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == ScenePath);
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ---- Shapes ----------------------------------------------------------------------

        static GameObject Block(Transform parent, string name, Vector3 place, Vector3 size, Material material)
        {
            return Shape(PrimitiveType.Cube, parent, name, place, size, material, true);
        }

        static void Wall(Transform parent, string name, float x)
        {
            GameObject wall = new GameObject(name + " (invisible)");
            wall.transform.SetParent(parent, false);
            wall.transform.position = new Vector3(x, 10f, 0f);
            wall.AddComponent<BoxCollider>().size = new Vector3(1f, 24f, 8f);
        }

        /// <summary>Place and size are measured from the parent.</summary>
        static GameObject Shape(PrimitiveType type, Transform parent, string name, Vector3 place, Vector3 size, Material material, bool solid)
        {
            GameObject shape = GameObject.CreatePrimitive(type);
            shape.name = name;
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = place;
            shape.transform.localScale = size;
            shape.GetComponent<Renderer>().sharedMaterial = material;
            if (!solid) Object.DestroyImmediate(shape.GetComponent<Collider>());
            return shape;
        }

        static float Range(System.Random dice, float low, float high)
        {
            return low + (float)dice.NextDouble() * (high - low);
        }
    }
}
