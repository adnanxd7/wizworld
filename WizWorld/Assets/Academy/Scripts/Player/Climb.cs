using UnityEngine;

namespace Academy
{
    /// <summary>Getting up on a ledge between knee and chest height: hands on the edge, a pull, a step over. Used by the student and by the professor.</summary>
    public class Climb
    {
        public const string Move = "q_ClimbUp_1m_RM"; const float Clip = .667f, Low = .62f, High = 1.85f;
        /// <summary>The movement itself carries the body this far up and forward; that part is taken away again, because the body is led by the path below.</summary>
        static readonly Vector3 Own = new Vector3(0, 1f, 1.68f);
        public Vector3 from, wall, to, dir; public float height, time; float t;
        public bool Done => t >= time; public float Share => Mathf.Clamp01(t / time); public float Speed => Clip / time;

        /// <summary>Set indoors, where everything of that height is a table or a pedestal.</summary>
        public static bool Off;
        /// <summary>Is there an edge right in front that can be climbed?</summary>
        public static Climb Find(Vector3 pos, Vector3 way, float reach, int mask)
        {
            way = U.Flat(way); if (Off || way.sqrMagnitude < .01f) return null; way.Normalize(); const QueryTriggerInteraction no = QueryTriggerInteraction.Ignore; RaycastHit hit = default; var found = false;
            foreach (var h in new[] { .45f, .75f, .3f }) if (Physics.Raycast(pos + Vector3.up * h, way, out hit, reach, mask, no) && hit.normal.y < .55f) { found = true; break; }
            if (!found) return null; var into = U.Flat(-hit.normal); into = into.sqrMagnitude > .01f ? into.normalized : way; if (Vector3.Dot(into, way) < .5f) return null;      // only when really walking against it
            foreach (var deep in new[] { .3f, .45f, .62f })
            {
                var over = U.Flat(hit.point) + into * deep; if (!Physics.Raycast(new Vector3(over.x, pos.y + High + .25f, over.z), Vector3.down, out var top, High, mask, no)) continue; var h = top.point.y - pos.y; if (h < Low || h > High || top.normal.y < .74f) continue;
                if (Physics.CheckCapsule(top.point + Vector3.up * .42f, top.point + Vector3.up * 1.5f, .22f, mask, no) || Physics.Raycast(pos + Vector3.up * 1.2f, Vector3.up, h + .5f, mask, no)) continue;
                return new Climb { from = pos, wall = hit.point, to = top.point + Vector3.up * .02f, dir = into, height = h, time = Mathf.Lerp(.72f, 1.12f, Mathf.InverseLerp(Low, High, h)) };
            }
            return null;
        }
        /// <summary>Moves on by dt and says where the feet are now. First close to the wall, then up, then over the edge.</summary>
        public Vector3 Step(float dt)
        {
            t += dt; var u = Share; var near = wall - dir * .34f; var p = Vector3.Lerp(from, near, U.Smooth(0, .22f, u)); p = Vector3.Lerp(p, to, U.Smooth(.42f, 1, u)); p.y = Mathf.Lerp(from.y, to.y, U.Smooth(.06f, .74f, u)); return p;
        }
        /// <summary>What has to be added to the body so that its own movement does not count twice.</summary>
        public Vector3 Body(bool ledByClip) => ledByClip ? -Own * Share : Vector3.zero;
    }
}
