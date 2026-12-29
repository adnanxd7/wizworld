using System;
using System.Collections.Generic;
using UnityEngine;

namespace WizWorld
{
    /// <summary>
    /// Every word the player reads, in one asset (Assets/WizWorld/LevelText).
    /// Click that asset in Unity and edit the text in the Inspector. No code needed.
    /// </summary>
    [CreateAssetMenu(menuName = "WizWorld/Level Text", fileName = "LevelText")]
    public class LevelText : ScriptableObject
    {
        [Serializable]
        public class StoneLine
        {
            [TextArea] public string carving;
            [Tooltip("Shown when the player puts a different stone in this place.")]
            [TextArea] public string hint;
        }

        [Serializable]
        public class StoryLine
        {
            [Tooltip("The line shows when the player walks past this distance along the level.")]
            public float distance;
            public string speaker;
            [TextArea] public string words;
        }

        [Header("The bridge stones, in the CORRECT order")]
        [Tooltip("You can reword these at any time. If you add or remove one, build the level again.")]
        public List<StoneLine> stones = new List<StoneLine>
        {
            new StoneLine { carving = "The river took our ferry",
                            hint = "Start where the trouble started. What went wrong?" },
            new StoneLine { carving = "Twelve families were cut off all winter",
                            hint = "Something went wrong. Who did it hurt?" },
            new StoneLine { carving = "We chose stone, so it could not wash away",
                            hint = "Now we know why it matters. What did they decide to do?" },
            new StoneLine { carving = "Forty of us built it over two summers",
                            hint = "They had an idea. How did it become real?" },
            new StoneLine { carving = "Nobody has been cut off since",
                            hint = "The work is done. What changed because of it?" },
        };

        [Header("Lines spoken along the way")]
        public List<StoryLine> story = new List<StoryLine>
        {
            new StoryLine { distance = -100f, speaker = "",
                            words = "Hollin Wood. The carriage is in pieces, and the page is still glowing." },
            new StoryLine { distance = -24f, speaker = "",
                            words = "Grey figures stand between the trees. They are watching the light." },
            new StoryLine { distance = -9f, speaker = "Professor Hale",
                            words = "My wand arm is broken, so this one is yours. The bridge fell, but its stones are on the ledges below." },
        };

        [Header("During the bridge spell")]
        public string bridgeSpeaker = "Professor Hale";
        [TextArea] public string allStonesFound =
            "Pieces aren't enough. They need a reason to stand next to each other. Come back up to the edge.";
        [TextArea] public string startCasting =
            "Together the stones tell why this bridge was built. Raise them in the order the story happened.";
        [TextArea] public string bridgeComplete =
            "It holds. You understood it, so it holds. Go on, I'll follow.";

        [Header("Button prompts")]
        public string controls = "A / D to walk     Space to jump";
        public string wakePrompt = "E   Wake the stone";
        public string findPrompt = "Stones woken: {0} of {1}";
        public string returnPrompt = "Climb back up to Hale at the edge";
        public string castPrompt = "Q   Next stone          Hold E   Raise it";

        [Header("The end")]
        public string endTitle = "THE ACADEMY";
        public string endWords = "End of the first test level.   Press R to play again";
    }
}
