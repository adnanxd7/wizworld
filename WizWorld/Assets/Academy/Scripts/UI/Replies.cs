using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Academy
{
    /// <summary>What the student can answer: three spoken replies. One that was tried stays there, but dimmed.</summary>
    public class Replies : MonoBehaviour
    {
        /// <summary>Tests: which one is chosen by itself, or -1.</summary>
        public static int Auto = -1; public static bool Open => me && me.group.alpha > .5f; static Replies me; CanvasGroup group; Text asked; Image slab; readonly Row[] rows = new Row[3];
        class Row { public RectTransform box; public Image back, mark; public Text key, words; public float lit; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { me = null; Auto = -1; }
        static Replies Make(Hints h)
        {
            var g = new GameObject("Replies", typeof(RectTransform)); g.transform.SetParent(h.transform, false); var r = (RectTransform)g.transform; r.anchorMin = r.anchorMax = new Vector2(.5f, 0); r.anchoredPosition = new Vector2(0, 195); r.sizeDelta = new Vector2(820, 210); var m = g.AddComponent<Replies>(); m.group = g.AddComponent<CanvasGroup>(); m.group.alpha = 0;
            var tx = new Texture2D(64, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (var i = 0; i < 64; i++) tx.SetPixel(i, 0, new Color(1, 1, 1, Mathf.SmoothStep(0, 1, Mathf.Min(1, (63 - i) / 34f)) * Mathf.SmoothStep(0, 1, Mathf.Min(1, i / 5f)))); tx.Apply(); var fade = Sprite.Create(tx, new Rect(0, 0, 64, 1), Vector2.one * .5f);
            Image Img(Transform p, Vector2 at, Vector2 size, Sprite s) { var o = new GameObject("Image").AddComponent<Image>(); o.transform.SetParent(p, false); o.sprite = s; o.raycastTarget = false; o.rectTransform.anchorMin = o.rectTransform.anchorMax = new Vector2(0, .5f); o.rectTransform.pivot = new Vector2(0, .5f); o.rectTransform.anchoredPosition = at; o.rectTransform.sizeDelta = size; return o; }
            for (var i = 0; i < 3; i++)
            {
                var q = m.rows[i] = new Row();
                q.box = new GameObject("Reply " + (i + 1), typeof(RectTransform)).GetComponent<RectTransform>(); q.box.SetParent(g.transform, false); q.box.anchorMin = q.box.anchorMax = new Vector2(.5f, 1); q.box.pivot = new Vector2(.5f, 1); q.box.sizeDelta = new Vector2(820, 60); q.back = Img(q.box, Vector2.zero, new Vector2(820, 60), fade); q.mark = Img(q.box, new Vector2(0, 0), new Vector2(4, 60), null);
                Text T(Font f, int size, float x, float w, TextAnchor a) { var t = Instantiate(h.say, q.box); t.name = "Text"; t.font = f; t.fontSize = size; t.alignment = a; t.canvasRenderer.SetAlpha(1); var b = t.rectTransform; b.anchorMin = b.anchorMax = new Vector2(0, .5f); b.pivot = new Vector2(0, .5f); b.anchoredPosition = new Vector2(x, 0); b.sizeDelta = new Vector2(w, 60); return t; } q.key = T(h.title.font, 26, 22, 40, TextAnchor.MiddleCenter); q.words = T(h.say.font, 34, 78, 720, TextAnchor.MiddleLeft);
            }
            m.slab = Img(g.transform, Vector2.zero, Vector2.zero, fade); m.slab.color = new Color(.02f, .03f, .045f, .58f); m.asked = Instantiate(h.talk, m.slab.transform); m.asked.name = "What was asked"; m.asked.enabled = true; m.asked.alignment = TextAnchor.MiddleLeft; m.asked.canvasRenderer.SetAlpha(1); var k = m.asked.rectTransform; k.anchorMin = Vector2.zero; k.anchorMax = Vector2.one; k.offsetMin = new Vector2(24, 0); k.offsetMax = new Vector2(-40, 0);
            return m;
        }
        public static IEnumerator Ask(Hints h, string[] words, bool[] tried, Action<int> done)
        {
            if (!me) me = Make(h); var m = me; m.asked.text = h.talk.text; h.Hush(); m.slab.rectTransform.sizeDelta = new Vector2(820, 0); var high = m.asked.preferredHeight + 24; m.slab.rectTransform.sizeDelta = new Vector2(820, high); m.slab.rectTransform.anchoredPosition = new Vector2(0, 113 + high / 2);      // the last words stay in sight, for whoever did not catch them
            var pad = Controls.PadInUse; for (var i = 0; i < 3; i++) { m.rows[i].words.text = words[i]; m.rows[i].key.text = pad ? Controls.Button(i) : (i + 1).ToString(); m.rows[i].lit = 0; } var at = 0; while (tried[at]) at++; float show = 0, pull = 0, wait = .35f, moved = 0; var pick = -1; Sfx.Flat("ui_spell", .25f, 1.3f);
            while (pick < 0)
            {
                var dt = Time.unscaledDeltaTime; show = Mathf.MoveTowards(show, 1, dt * 4); wait -= dt; moved -= dt; var was = at; pull += Controls.Look.y; var up = Controls.Move.y + (Mathf.Abs(pull) > 7 ? Mathf.Sign(pull) : 0); if (Mathf.Abs(up) < .4f) moved = 0; else if (moved <= 0) { var d = up > 0 ? -1 : 1; for (var i = at + d; i >= 0 && i < 3; i += d) if (!tried[i]) { at = i; break; } moved = .28f; pull = 0; } if (at != was) Sfx.Flat("ui_spell", .18f, 1.6f);
                if (wait < 0) { var k = Controls.Answer; if (k >= 0 && k < 3 && !tried[k]) pick = at = k; else if (Controls.Confirm) pick = at; if (Auto >= 0 && wait < -.5f) pick = at = Auto; } m.Draw(show, at, tried, dt); yield return null;
            }
            Sfx.Flat("ui_spell", .4f); for (var t = 0f; t < .22f; t += Time.unscaledDeltaTime) { m.Draw(1 - t / .22f, at, tried, Time.unscaledDeltaTime); yield return null; } m.group.alpha = 0; done(pick);
        }
        void Draw(float show, int at, bool[] tried, float dt)
        {
            group.alpha = U.Ease(show); for (var i = 0; i < 3; i++) { var q = rows[i]; var on = i == at; q.lit = Mathf.MoveTowards(q.lit, on ? 1 : 0, dt * 7); q.box.anchoredPosition = new Vector2(-26 * (1 - U.Ease(Mathf.Clamp01(show * 1.4f - i * .15f))) + 8 * q.lit, -i * 68); q.back.color = Color.Lerp(new Color(.02f, .03f, .045f, .58f), new Color(.20f, .13f, .045f, .82f), q.lit); q.mark.color = new Color(1, .80f, .45f, .25f + .75f * q.lit); var c = Color.Lerp(new Color(.92f, .92f, .90f), new Color(1, .90f, .68f), q.lit); if (tried[i]) c.a = .32f; q.words.color = c; q.key.color = new Color(1, .80f, .45f, tried[i] ? .3f : .9f); }
        }
    }
}
