using UnityEngine;
using UnityEngine.SceneManagement;

namespace WizWorld
{
    /// <summary>Draws the words on screen, plays the story lines and shows the ending.</summary>
    public class LevelScreen : MonoBehaviour
    {
        [Header("Set by the level builder")]
        public LevelText text;
        public PlayerMover player;
        public Camera view;
        public float finishLine = 34f;

        public string Prompt { get; set; }
        public bool Finished { get; private set; }

        const float Tall = 720f; // everything is laid out as if the screen were 720 high

        string speaker = "";
        string words = "";
        float wordsLeft;
        int nextStory;
        float endFade;
        float controlsLeft = 12f;
        GUIStyle style;

        public void Say(string who, string line)
        {
            speaker = who;
            words = line;
            wordsLeft = 4f + line.Length * 0.05f;
        }

        public void Silence() { wordsLeft = 0f; }

        void Update()
        {
            float x = player.transform.position.x;
            while (nextStory < text.story.Count && x >= text.story[nextStory].distance)
            {
                Say(text.story[nextStory].speaker, text.story[nextStory].words);
                nextStory++;
            }

            wordsLeft -= Time.deltaTime;
            controlsLeft -= Time.deltaTime;

            if (!Finished && x > finishLine)
            {
                Finished = true;
                player.Locked = true;
            }
            if (Finished)
            {
                endFade = Mathf.MoveTowards(endFade, 1f, Time.deltaTime / 2f);
                if (endFade >= 1f && WizInput.RestartPressed)
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            float wide = Begin();

            if (Finished)
            {
                Box(new Rect(0f, 0f, wide, Tall), new Color(0f, 0f, 0f, endFade));
                Words(new Rect(0f, 270f, wide, 90f), text.endTitle, 64, FontStyle.Bold, new Color(1f, 0.93f, 0.75f, endFade));
                Words(new Rect(0f, 380f, wide, 40f), text.endWords, 22, FontStyle.Normal, new Color(1f, 1f, 1f, endFade));
                return;
            }

            if (wordsLeft > 0f)
            {
                float alpha = Mathf.Clamp01(wordsLeft);
                float width = Mathf.Min(860f, wide - 40f);
                Rect box = new Rect((wide - width) / 2f, 26f, width, 100f);
                Box(box, new Color(0f, 0f, 0f, 0.6f * alpha));
                bool named = !string.IsNullOrEmpty(speaker);
                if (named)
                    Words(new Rect(box.x, box.y + 8f, box.width, 24f), speaker, 17, FontStyle.Bold, new Color(1f, 0.8f, 0.45f, alpha));
                float top = named ? 30f : 8f;
                Words(new Rect(box.x + 20f, box.y + top, box.width - 40f, box.height - top - 8f), words, 22, FontStyle.Normal, new Color(1f, 1f, 1f, alpha));
            }

            string prompt = string.IsNullOrEmpty(Prompt) && controlsLeft > 0f ? text.controls : Prompt;
            if (!string.IsNullOrEmpty(prompt))
            {
                Rect box = new Rect((wide - 520f) / 2f, Tall - 70f, 520f, 44f);
                Box(box, new Color(0f, 0f, 0f, 0.6f));
                Words(box, prompt, 20, FontStyle.Normal, Color.white);
            }
        }

        /// <summary>Draws a small label at a point in the world.</summary>
        public void DrawLabel(Vector3 worldPoint, string line, bool bright, bool gold)
        {
            if (view == null || Event.current.type != EventType.Repaint) return;
            Vector3 p = view.WorldToScreenPoint(worldPoint);
            if (p.z <= 0f) return;

            Begin();
            float scale = Tall / Screen.height;
            const float Width = 172f, Height = 62f;
            Rect box = new Rect(p.x * scale - Width / 2f, (Screen.height - p.y) * scale - Height, Width, Height);
            Color back = bright ? new Color(0.95f, 0.8f, 0.4f, 0.95f) : new Color(0f, 0f, 0f, 0.7f);
            Color ink = bright ? Color.black : gold ? new Color(1f, 0.85f, 0.5f) : Color.white;
            Box(box, back);
            Words(new Rect(box.x + 6f, box.y + 3f, box.width - 12f, box.height - 6f), line, 15, FontStyle.Normal, ink);
        }

        float Begin()
        {
            float scale = Screen.height / Tall;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            if (style == null)
                style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
            return Screen.width / scale;
        }

        static void Box(Rect area, Color color)
        {
            Color before = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = before;
        }

        void Words(Rect area, string line, int size, FontStyle weight, Color color)
        {
            style.fontSize = size;
            style.fontStyle = weight;
            style.normal.textColor = color;
            GUI.Label(area, line, style);
        }
    }
}
