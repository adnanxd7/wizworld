using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Academy.EditorTools
{
    /// <summary>Leaves the editor the way someone who only wants to play should find it: the level open, the Game view in front and filling the window during play, sound on.</summary>
    public static class Ready
    {
        const string Level = "Assets/Academy/Scenes/ForgottenPassage.unity";
        [MenuItem("Academy/Open the game", priority = 0)] static void Menu() => Open();
        public static string Open()
        {
            if (EditorApplication.isPlaying) return "playing"; var s = EditorSceneManager.GetActiveScene(); var o = "";
            if (s.path != Level) { if (s.isDirty && s.path != "" && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return "not opened"; EditorSceneManager.OpenScene(Level); o += "opened; "; }
            Selection.activeObject = null; EditorUtility.audioMasterMute = false; var t = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"); var w = EditorWindow.GetWindow(t, false, null, true);
            var p = t.GetProperty("enterPlayModeBehavior", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy); if (p != null) { var names = Enum.GetNames(p.PropertyType); o += "was " + p.GetValue(w) + " of " + string.Join("/", names) + "; "; var big = names.FirstOrDefault(n => n.Contains("Maximized")); if (big != null) p.SetValue(w, Enum.Parse(p.PropertyType, big)); o += "now " + p.GetValue(w); } else o += "no play behaviour setting";
            w.Repaint(); return o + $"; view {w.position.width:F0}x{w.position.height:F0}, muted {EditorUtility.audioMasterMute}, dirty {EditorSceneManager.GetActiveScene().isDirty}";
        }
    }
}
