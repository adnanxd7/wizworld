using System.Collections.Generic; using System.Linq; using UnityEditor; using UnityEngine;
namespace Academy.EditorTools
{
    /// <summary>Walks the real player body from the start to every place it can reach, and lists the places it cannot leave again.</summary>
    public static class Traps
    {
        static readonly Vector3[] D = Enumerable.Range(0, 12).Select(i => Quaternion.Euler(0, i * 30, 0) * Vector3.forward).ToArray();
        static Vector3 Go(CharacterController c, Transform t, Vector3 from, Vector3 dir, float len)
        {
            c.enabled = false; t.position = from; c.enabled = true; const float dt = 1 / 60f; var v = 3.5f; for (var s = 0f; s < len; s += v * dt) c.Move((dir * v + Vector3.down * 3.5f) * dt); return t.position;
        }
        public static string Find(string box)
        {
            if (!EditorApplication.isPlaying) return "not playing"; var b = box.Split(',').Select(x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); var p = Player.I; var c = p.GetComponent<CharacterController>(); var t = p.transform; var home = t.position; p.enabled = false; Level.I.enabled = false; Physics.SyncTransforms();
            var seen = new Dictionary<(int, int, int), Vector3>(); var back = new Dictionary<(int, int, int), List<(int, int, int)>>(); (int, int, int) K(Vector3 q) => (Mathf.RoundToInt(q.x / .5f), Mathf.RoundToInt(q.y / .8f), Mathf.RoundToInt(q.z / .5f));
            var todo = new Queue<Vector3>(); var start = new Vector3(b[0], b[1], b[2]); start = Go(c, t, start, Vector3.zero, .5f); todo.Enqueue(start); seen[K(start)] = start; var outs = new Dictionary<(int, int, int), int>(); var t0 = EditorApplication.timeSinceStartup;
            while (todo.Count > 0 && EditorApplication.timeSinceStartup - t0 < 45)
            {
                var q = todo.Dequeue(); var k = K(q); var n = 0; foreach (var d in D) { var e = Go(c, t, q, d, .7f); var m = e - q; m.y = 0; if (m.magnitude > .35f) n++; if (e.z < b[3] || e.z > b[4] || e.y < -9) continue; var ke = K(e); if (ke == k) continue; if (!back.TryGetValue(ke, out var l)) back[ke] = l = new List<(int, int, int)>(); l.Add(k); if (!seen.ContainsKey(ke)) { seen[ke] = e; todo.Enqueue(e); } } outs[k] = n;
            }
            // which places lead back to the start
            var good = new HashSet<(int, int, int)> { K(start) }; var w = new Queue<(int, int, int)>(good); while (w.Count > 0) { var k = w.Dequeue(); if (back.TryGetValue(k, out var l)) foreach (var x in l) if (good.Add(x)) w.Enqueue(x); }
            var bad = seen.Where(e => outs.ContainsKey(e.Key) && !good.Contains(e.Key)).ToList(); var tight = seen.Where(e => outs.TryGetValue(e.Key, out var n) && n <= 2).ToList();
            c.enabled = false; t.position = home; c.enabled = true; p.enabled = true; Level.I.enabled = true;
            return $"{seen.Count} places, {todo.Count} left, z {seen.Values.Min(v => v.z):F1}..{seen.Values.Max(v => v.z):F1}, y {seen.Values.Min(v => v.y):F1}..{seen.Values.Max(v => v.y):F1}\nno way back: {bad.Count}: " + string.Join("  ", bad.Take(50).Select(e => $"{e.Value:F1}/{outs[e.Key]}")) + $"\nnearly closed in: {tight.Count}: " + string.Join("  ", tight.Take(50).Select(e => $"{e.Value:F1}/{outs[e.Key]}"));
        }
    }
}
