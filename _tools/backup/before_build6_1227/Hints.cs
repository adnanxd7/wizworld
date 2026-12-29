using UnityEngine;
using UnityEngine.UI;

namespace Academy
{
    /// <summary>Quiet on-screen words: a place name, one hint, and what is within reach.</summary>
    public class Hints : MonoBehaviour
    {
        public Text title, say, near, talk; public Image dot, black; float titleT, sayT, talkT, talkA, blackWant, blackTime = 1; bool holdSay; string next;
        public void Title(string s, float time, float y = .78f) { title.text = s; titleT = time; High(y); }
        /// <summary>A title in the middle of a dark picture, with a smaller line under it.</summary>
        public void Card(string s, string under, float time) { title.text = s + "\n<size=36>" + under + "</size>"; titleT = time; High(.54f); }
        void High(float y) { var r = title.rectTransform; r.anchorMin = r.anchorMax = new Vector2(.5f, y); }
        /// <summary>Shows a hint until the next one, or for a set time.</summary>
        public void Say(string s, float time) { next = s; holdSay = time <= 0; sayT = time; }
        /// <summary>A hint that changes all the time, shown without fading.</summary>
        public void Now(string s) { next = s; say.text = s; holdSay = true; if (s != "") A(say, .96f); }
        /// <summary>What the hand can reach now. Called every frame while it is within reach; the most important one is shown.</summary>
        public void Near(string s, int rank = 0) { if (rank < nearRank) return; nearNext = s; nearRank = rank; }
        /// <summary>A few words about something you looked at.</summary>
        public void Note(string words, float time) { talk.text = "<color=#D8CFBE>" + words + "</color>"; talkT = time; } string nearNext; int nearRank = -1;
        /// <summary>Words that someone speaks.</summary>
        public float Talk(string who, string words, float time) { talk.text = (who == "Student" ? "<color=#A9CBE0>" : who == "The hall" ? "<color=#8FE8DC>" : "<color=#E9C98A>") + who + "</color>   " + words; return talkT = Mathf.Max(time, Voice.Say(words) + .15f); }
        /// <summary>Darkens or clears the whole picture over some seconds.</summary>
        public void Black(float to, float time) { blackWant = to; blackTime = Mathf.Max(time, .01f); if (time <= 0) A(black, to); }
        static void A(Graphic g, float a) { var c = g.color; c.a = a; g.color = c; }
        void Awake() { title.text = say.text = near.text = talk.text = ""; A(title, 0); A(say, 0); A(dot, 0); A(black, 0); }
        void Update()
        {
            near.text = nearRank >= 0 ? nearNext : ""; nearRank = -1;
            var dt = Mathf.Min(Time.unscaledDeltaTime, .05f); A(black, Mathf.MoveTowards(black.color.a, blackWant, dt / blackTime)); black.enabled = black.color.a > .001f; talkT -= dt; talkA = Mathf.MoveTowards(talkA, talkT > 0 ? .97f : 0, dt * 2.6f); talk.enabled = talkA > .001f; talk.canvasRenderer.SetAlpha(talkA); titleT -= dt; A(title, Mathf.MoveTowards(title.color.a, titleT > 0 ? .95f : 0, dt * .9f)); if (!holdSay) { sayT -= dt; if (sayT <= 0) next = ""; }
            if (say.text != next) { A(say, Mathf.MoveTowards(say.color.a, 0, dt * 3)); if (say.color.a <= 0) say.text = next ?? ""; } else A(say, Mathf.MoveTowards(say.color.a, string.IsNullOrEmpty(next) ? 0 : .92f, dt * 1.6f));
            var p = Player.I; var aim = p && p.Aiming; var c = Caster.Tint(p && p.caster ? p.caster.spell : Spell.Restora); var on = p && p.caster && p.caster.target; if (!on) c = Color.Lerp(c, Color.white, .7f); c.a = Mathf.MoveTowards(dot.color.a, aim ? (on ? 1 : .6f) : 0, dt * 5); dot.color = c; dot.rectTransform.localScale = Vector3.one * Mathf.Lerp(dot.rectTransform.localScale.x, on ? 1.7f : 1, 1 - Mathf.Exp(-12 * dt));
        }
    }
}
