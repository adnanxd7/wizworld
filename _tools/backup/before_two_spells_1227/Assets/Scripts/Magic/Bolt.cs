using System;
using System.Collections;
using UnityEngine;

namespace Academy
{
    /// <summary>The light that leaves the wand: a quick bolt, or a ribbon that stays while stones are being mended.</summary>
    public class Bolt : MonoBehaviour
    {
        LineRenderer[] lr; Transform from; Vector3 to; float grow, life, fade = 1; bool stay, ended; Color col; MaterialPropertyBlock mp; const int N = 28; Action arrive; float dist; Light head; float seed;
        public static void Fire(Transform from, Vector3 to, Color col, Spell s, bool stay, Action arrive, out Bolt beam)
        {
            Bolt b = null; while (Idle.Count > 0 && !b) b = Idle.Pop(); if (!b) b = New(); b.from = from; b.to = to; b.col = col; b.stay = stay; b.arrive = arrive; b.seed = UnityEngine.Random.value * 50; b.dist = Vector3.Distance(from.position, to); b.grow = b.life = 0; b.fade = 1; b.ended = false;
            foreach (var l in b.lr) for (var k = 0; k < N; k++) l.SetPosition(k, from.position); b.head.transform.position = from.position; b.head.color = col; b.head.intensity = 9; b.gameObject.SetActive(true); beam = b; Sfx.Play("bolt_fly", from.position, .6f);
        }
        internal static readonly System.Collections.Generic.Stack<Bolt> Idle = new System.Collections.Generic.Stack<Bolt>();
        public static void Make() => Idle.Push(New());
        static Bolt New()
        {
            var g = new GameObject("Bolt"); g.SetActive(false); var b = g.AddComponent<Bolt>(); b.mp = new MaterialPropertyBlock(); b.lr = new LineRenderer[3];
            for (var i = 0; i < 3; i++) { var l = new GameObject("strand").AddComponent<LineRenderer>(); l.transform.SetParent(g.transform); l.sharedMaterial = Fx.Get.ribbon; l.positionCount = N; l.useWorldSpace = true; l.textureMode = LineTextureMode.Tile; l.alignment = LineAlignment.View; l.numCapVertices = 2; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; b.lr[i] = l; }
            b.head = new GameObject("light").AddComponent<Light>(); b.head.transform.SetParent(g.transform); b.head.type = LightType.Point; b.head.range = 7; return b;
        }
        public void End() { ended = true; }
        void LateUpdate()
        {
            var dt = Time.deltaTime; life += dt; var was = grow; grow = Mathf.Min(1, grow + dt * 34 / Mathf.Max(dist, 2)); if (was < 1 && grow >= 1) { arrive?.Invoke(); arrive = null; if (!stay) ended = true; }
            if (ended) { fade -= dt * (stay ? 1.6f : 4.5f); if (fade <= 0) { gameObject.SetActive(false); arrive = null; Idle.Push(this); return; } }
            var a = from ? from.position : lr[0].GetPosition(0); var d = to - a; var t = Time.time; var side = Vector3.Cross(d, Vector3.up).normalized; var up = Vector3.Cross(side, d).normalized; var tail = stay ? 0 : Mathf.Clamp01(grow - .55f);
            for (var i = 0; i < 3; i++)
            {
                var amp = (.05f + .11f * i) * Mathf.Min(1, dist * .16f); for (var k = 0; k < N; k++) { var u = Mathf.Lerp(tail, grow, k / (N - 1f)); var env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(u)) + .06f; var ph = u * dist * .85f - t * (7 + i) + i * 2.1f + seed; var o = side * (Mathf.Sin(ph) * amp + U.Noise(u * 5 + t * 3, i + seed) * amp) + up * (Mathf.Cos(ph * 1.07f) * amp + U.Noise(u * 5 + t * 3, i + 5 + seed) * amp); lr[i].SetPosition(k, a + d * u + o * env); }
                lr[i].widthMultiplier = (i == 0 ? .085f : .035f) * (.7f + .3f * fade) * (1 + .2f * U.Noise(t * 8, i)); mp.SetColor("_BaseColor", (i == 0 ? Color.Lerp(col, Color.white, .18f) : col) * (i == 0 ? 2.6f : 2.2f) * fade); lr[i].SetPropertyBlock(mp);
            }
            head.transform.position = a + d * Mathf.Min(grow, .97f); head.intensity = 9 * fade;
        }
    }
}
