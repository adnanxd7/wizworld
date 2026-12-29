using System.Collections;
using UnityEngine;

namespace WizWorld
{
    /// <summary>
    /// The Restora puzzle. Wake every stone on the ledges, go back to the edge,
    /// then raise the stones in the order that tells the story.
    /// </summary>
    public class RestoraBridge : MonoBehaviour
    {
        enum Stage { FindStones, GoBackUp, Cast, Done }

        [Header("Feel")]
        public float raiseTime = 1.4f;
        public float reach = 1.7f;

        [Header("Set by the level builder")]
        public LevelText text;
        public PlayerMover player;
        public CameraTarget cameraTarget;
        public LevelScreen screen;
        public SpellSounds sounds;
        public Light riverLight;
        public GameObject edgeBarrier;
        public BridgeStone[] stones;
        public Vector3[] slots;
        [Tooltip("The player must stand between these two points to cast.")]
        public float castFrom = -6f;
        public float castTo = 0f;

        Stage stage = Stage.FindStones;
        int selected;
        int placed;
        float raised;
        bool busy;
        bool pressStarted;

        void Start()
        {
            edgeBarrier.SetActive(false);
            riverLight.intensity = 0f;
            if (text.stones.Count != stones.Length)
            {
                Debug.LogError("WizWorld: LevelText has a different number of stones than this scene. Choose WizWorld > Build First Level again.");
                enabled = false;
            }
        }

        void Update()
        {
            switch (stage)
            {
                case Stage.FindStones: FindStones(); break;
                case Stage.GoBackUp: GoBackUp(); break;
                case Stage.Cast: Cast(); break;
            }

            float glow = stage == Stage.Cast ? 8f + raised * 40f : 0f;
            riverLight.intensity = Mathf.Lerp(riverLight.intensity, glow, 1f - Mathf.Exp(-4f * Time.deltaTime));
        }

        // ---- 1. Find and wake the stones -------------------------------------------------

        void FindStones()
        {
            int awake = 0;
            BridgeStone near = null;
            foreach (BridgeStone stone in stones)
            {
                if (stone.IsAwake) { awake++; continue; }
                Vector3 gap = stone.transform.position - player.transform.position;
                if (Mathf.Abs(gap.x) < reach && Mathf.Abs(gap.y) < 1.6f) near = stone;
            }

            if (near != null && WizInput.MagicPressed)
            {
                near.Wake();
                sounds.PlayNote(awake, 0.35f);
                awake++;
                near = null;
            }

            if (awake == stones.Length)
            {
                stage = Stage.GoBackUp;
                screen.Say(text.bridgeSpeaker, text.allStonesFound);
                return;
            }

            if (near != null) screen.Prompt = text.wakePrompt;
            else if (player.transform.position.x > castFrom)
                screen.Prompt = string.Format(text.findPrompt, awake, stones.Length);
            else screen.Prompt = "";
        }

        // ---- 2. Climb back to the edge ---------------------------------------------------

        void GoBackUp()
        {
            screen.Prompt = text.returnPrompt;
            Vector3 p = player.transform.position;
            if (p.x < castTo - 0.8f && p.y > -0.5f && player.Grounded)
            {
                // From here nobody can walk onto a half-built bridge.
                edgeBarrier.SetActive(true);
                stage = Stage.Cast;
                screen.Say(text.bridgeSpeaker, text.startCasting);
                Choose(0);
            }
        }

        // ---- 3. Raise the stones in order ------------------------------------------------

        void Cast()
        {
            float x = player.transform.position.x;
            bool inPlace = x > castFrom && x < castTo + 0.5f;
            cameraTarget.ShowBridge = inPlace || busy;
            if (busy) { screen.Prompt = ""; return; }

            screen.Prompt = inPlace ? text.castPrompt : text.returnPrompt;

            if (inPlace && raised <= 0f && WizInput.NextPressed) Choose(selected + 1);

            if (inPlace && WizInput.MagicPressed && player.Grounded) pressStarted = true;
            if (!WizInput.MagicHeld) pressStarted = false;

            BridgeStone stone = stones[selected];
            player.Locked = pressStarted;
            if (pressStarted) raised += Time.deltaTime / raiseTime;
            else raised -= Time.deltaTime / 0.5f; // let go early and it sinks back
            raised = Mathf.Clamp01(raised);
            stone.Lift(raised, slots[placed]);
            sounds.Hum(raised);

            if (raised >= 1f) StartCoroutine(Judge(stone));
        }

        IEnumerator Judge(BridgeStone stone)
        {
            busy = true;
            pressStarted = false;
            sounds.Hum(0f);

            // Compare the words, so two stones with the same carving are both accepted.
            bool holds = text.stones[stone.line].carving == text.stones[placed].carving;
            if (holds)
            {
                sounds.PlayNote(placed, 0.6f);
                yield return stone.LockInto(slots[placed]);
                placed++;
                screen.Silence();
            }
            else
            {
                sounds.PlaySour();
                screen.Say("", text.stones[placed].hint);
                yield return stone.CrackAndFall();
            }

            raised = 0f;
            player.Locked = false;

            if (placed == stones.Length)
            {
                stage = Stage.Done;
                screen.Prompt = "";
                screen.Say(text.bridgeSpeaker, text.bridgeComplete);
                yield return new WaitForSeconds(1.5f);
                edgeBarrier.SetActive(false);
                cameraTarget.ShowBridge = false;
            }
            else
            {
                Choose(holds ? selected + 1 : selected);
            }
            busy = false;
        }

        void Choose(int wanted)
        {
            for (int i = 0; i < stones.Length; i++)
            {
                int candidate = (wanted + i) % stones.Length;
                if (stones[candidate].Placed) continue;
                selected = candidate;
                break;
            }
            for (int i = 0; i < stones.Length; i++) stones[i].ShowChosen(i == selected);
        }

        // ---- The carved words, drawn beside each stone -----------------------------------

        void OnGUI()
        {
            if (!enabled || screen.Finished) return;
            foreach (BridgeStone stone in stones)
            {
                if (!stone.IsAwake) continue;
                bool isChosen = stage == Stage.Cast && !busy && stone == stones[selected];
                Vector3 above = stone.transform.position + Vector3.up * (stone.Placed ? 2.5f : 1.1f);
                screen.DrawLabel(above, text.stones[stone.line].carving, isChosen, stone.Placed);
            }
        }
    }
}
