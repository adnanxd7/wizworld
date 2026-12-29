using UnityEngine;

namespace Academy
{
    /// <summary>The sound of feet, chosen by what they stand on.</summary>
    public class Footfalls : MonoBehaviour
    {
        public float volume = 1; Actor actor; int mask;
        void Start() { actor = GetComponentInChildren<Actor>(); mask = ~(1 << 8 | 1 << 9 | 1 << 2 | 1 << 4 | 1 << gameObject.layer); if (actor) actor.Step += Step; }
        void OnDestroy() { if (actor) actor.Step -= Step; }
        void Step(int foot, float hard) { var p = transform.position; Sfx.Play(Under(p), p, volume * Mathf.Lerp(.5f, 1, hard), Mathf.Lerp(.95f, 1.06f, hard)); }
        string Under(Vector3 p)
        {
            var a = Ambience.I; if (a) foreach (var w in a.waters) if (p.y < w.centre.y + .05f && Mathf.Abs(p.x - w.centre.x) < w.half.x && Mathf.Abs(p.z - w.centre.z) < w.half.y) return "step_water";
            var n = Physics.Raycast(p + Vector3.up * .5f, Vector3.down, out var h, 1.4f, mask, QueryTriggerInteraction.Ignore) ? h.collider.name : ""; if (p.z < Outside.To) return p.z > Outside.Door || n != "Ground" ? "step_stone" : a && a.OnPath(p) ? "step_gravel" : "step_grass"; var out_ = p.z > 81.5f; if (out_) return (a && a.OnPath(p)) || n.StartsWith("walk") || n.StartsWith("fix") || n.StartsWith("front") || n.StartsWith("nave") ? "step_stone" : "step_grass"; return p.z > 28.3f || n.StartsWith("gate") ? "step_stone" : "step_gravel";
        }
    }
}
