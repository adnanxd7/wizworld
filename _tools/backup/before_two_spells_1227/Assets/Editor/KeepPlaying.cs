using UnityEditor;

namespace Academy.EditorTools
{
    /// <summary>A script that changes while the game runs in the editor must wait until the game is stopped: reloading in the middle of play empties every object and nothing moves any more.</summary>
    [InitializeOnLoad]
    public static class KeepPlaying
    {
        static bool locked;
        static KeepPlaying() { EditorApplication.playModeStateChanged += s => { if (s == PlayModeStateChange.EnteredPlayMode && !locked) { EditorApplication.LockReloadAssemblies(); locked = true; } else if (s == PlayModeStateChange.EnteredEditMode && locked) { EditorApplication.UnlockReloadAssemblies(); locked = false; } }; }
    }
}
