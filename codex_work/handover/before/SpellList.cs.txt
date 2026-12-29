using System;
using UnityEngine;

namespace Academy
{
    /// <summary>The four spells as the round display and the spell menu see them. The game fills in what is unlocked and chosen.</summary>
    public static class SpellList
    {
        public enum Kind { Mending, Opening, Force, Protection }
        public class Entry { public string name; public Kind kind; public Color colour; public string what, how; public bool unlocked; [NonSerialized] public float readyIn; }
        public static readonly Entry[] All =
        {
            new Entry { name = "Restora", kind = Kind.Mending,    colour = new Color(1f, .66f, .24f),  what = "Puts broken things back together.",          how = "Answer the question of the broken bridge." },
            new Entry { name = "Aperis",  kind = Kind.Opening,    colour = new Color(.28f, .82f, 1f),  what = "Opens what is sealed or locked.",             how = "Finish the inscription in the Sunken Hall." },
            new Entry { name = "Impulsa", kind = Kind.Force,      colour = new Color(.95f, .36f, .26f), what = "Pushes, lifts and shatters heavy things.",   how = "Still hidden. The ruins will ask for it." },
            new Entry { name = "Aegira",  kind = Kind.Protection, colour = new Color(.55f, .95f, .72f), what = "Raises a shield against fire and falling stone.", how = "Still hidden. You will need it when the dragon returns." },
        };
        /// <summary>Which of the four is in the hand now.</summary>
        public static int Chosen; 
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { foreach (var e in All) { e.unlocked = false; e.readyIn = 0; } Chosen = 0; Picked = Refused = Unlocked = null; }
        /// <summary>Called by the display or the menu when the player picks a spell (0 to 3). Locked ones are refused.</summary>
        public static Action<int> Picked, Refused; public static Action<int> Unlocked;
        public static bool Pick(int i) { if (i < 0 || i >= All.Length) return false; if (!All[i].unlocked) { Refused?.Invoke(i); return false; } Chosen = i; Picked?.Invoke(i); return true; }
        public static void Unlock(int i) { if (All[i].unlocked) return; All[i].unlocked = true; Unlocked?.Invoke(i); }
    }
}
