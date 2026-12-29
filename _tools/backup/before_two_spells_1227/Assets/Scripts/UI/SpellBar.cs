using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Academy
{
    /// <summary>The four positions run clockwise from the top, in SpellList order.</summary>
    public sealed class SpellBar : MonoBehaviour
    {
        public Font title, text;

        static SpellBar instance;

        sealed class Seat
        {
            public RectTransform root, padlock;
            public Vector2 axis;
            public Image glow, rim, sign, wave, track, fill;
            public CanvasGroup lockOpacity;
            public float focus, shake, reveal, duration, remaining, finish;
            public bool learned;
            public Color colour;
        }

        readonly Seat[] seats = new Seat[4];
        SpellUI ui;
        CanvasGroup wheel;
        float opacity;
        bool rehearsing;

        /// <summary>Draw even the normally hidden strokes behind the loading screen.</summary>
        public static void Rehearse(bool on)
        {
            if (instance) instance.SetRehearsal(on);
        }

        void SetRehearsal(bool on)
        {
            if (rehearsing == on) return;
            rehearsing = on;
            wheel.alpha = on ? SpellUI.RehearsalAlpha : opacity;
            for (int i = 0; i < seats.Length; i++)
            {
                var s = seats[i];
                if (on)
                {
                    // Show every layer together without advancing any of the timers.
                    s.lockOpacity.alpha = 1;
                    s.padlock.anchoredPosition = new Vector2(32, 27);
                    s.wave.color = SpellUI.Pale;
                    s.glow.color = s.sign.color = s.fill.color = SpellUI.Alpha(s.colour, 1);
                    s.track.color = SpellUI.Ink;
                    s.fill.fillAmount = .875f; // Exercise all four quadrants of Radial360.
                }
                else Draw(s, SpellList.All[i], i, 0, false, true);
            }
        }

        void Awake()
        {
            ui = new SpellUI(transform, "Spell wheel", 40, title, text);
            wheel = ui.screen.gameObject.AddComponent<CanvasGroup>();
            wheel.alpha = 0;
            wheel.blocksRaycasts = false;

            var dial = SpellUI.Rect(ui.screen, "Dial", 0, 0, 360, 360);
            dial.anchorMin = dial.anchorMax = new Vector2(1, 0);
            dial.anchoredPosition = new Vector2(-202, 200);
            var art = ui.art;
            ui.Round(dial, art.glow, 380, new Color(0, .01f, .04f, .9f));
            ui.Round(dial, art.disc, 288, new Color(.025f, .063f, .106f, .77f));
            ui.Round(dial, art.dial, 288, SpellUI.Gold);
            ui.Round(dial, art.rim, 192, SpellUI.Alpha(SpellUI.Gold, .46f));
            ui.Round(dial, art.rim, 48, SpellUI.Gold);
            ui.Round(dial, art.band, 35, SpellUI.Alpha(SpellUI.Gold, .6f));
            ui.Diamond(dial, 0, 0, 10, SpellUI.Pale);

            for (int i = 0; i < seats.Length; i++)
            {
                var entry = SpellList.All[i];
                var seat = seats[i] = new Seat();
                seat.axis = i == 0 ? Vector2.up : i == 1 ? Vector2.right :
                            i == 2 ? Vector2.down : Vector2.left;
                seat.learned = entry.unlocked;
                seat.focus = entry.unlocked && i == SpellList.Chosen ? 1 : 0;
                var root = seat.root = SpellUI.Rect(dial, entry.name, 0, 0, 92, 92);
                seat.glow = ui.Round(root, art.glow, 168, entry.colour);
                seat.wave = ui.Round(root, art.rim, 100, SpellUI.Pale);
                ui.Round(root, art.disc, 95, SpellUI.Ink);
                seat.rim = ui.Round(root, art.rim, 94, SpellUI.Gold);
                ui.Round(root, art.rim, 79, SpellUI.Alpha(SpellUI.Gold, .32f));
                seat.sign = ui.Round(root, art.Glyph(entry.kind), 62, entry.colour);
                // The progress stroke clears the number and the lock for its whole sweep.
                seat.track = ui.Round(root, art.band, 140, SpellUI.Ink);
                seat.fill = ui.Round(root, art.band, 140, entry.colour);
                seat.fill.type = Image.Type.Filled;
                seat.fill.fillMethod = Image.FillMethod.Radial360;
                seat.fill.fillOrigin = (int)Image.Origin360.Top;
                seat.fill.fillClockwise = true;

                var key = SpellUI.Rect(root, "Number", 0, -43, 38, 38);
                ui.Round(key, art.disc, 38, SpellUI.Ink);
                ui.Round(key, art.rim, 38, SpellUI.Gold);
                ui.Label(key, (i + 1).ToString(), false, 30, 0, 1, 40, 40, SpellUI.Pale);
                var badge = seat.padlock = SpellUI.Rect(root, "Lock", 32, 27, 38, 38);
                seat.lockOpacity = badge.gameObject.AddComponent<CanvasGroup>();
                ui.Round(badge, art.disc, 38, SpellUI.Ink);
                ui.Round(badge, art.rim, 38, SpellUI.Gold);
                ui.Round(badge, art.padlock, 30, SpellUI.Pale);
                Draw(seat, entry, i, 0, false, true);
            }
        }

        void OnEnable()
        {
            instance = this;
            SpellList.Refused += Refused;
        }

        void OnDisable()
        {
            SpellList.Refused -= Refused;
            if (instance == this) instance = null;
            opacity = 0;
            if (rehearsing) SetRehearsal(false);
            else if (wheel && wheel.alpha != 0) wheel.alpha = 0;
        }

        void OnDestroy() => ui?.Dispose();

        void Refused(int index)
        {
            if ((uint)index < seats.Length) seats[index].shake = .28f;
        }

        void Update()
        {
            if (rehearsing) return;
            var player = Player.I;
            bool visible = player && player.control && !SpellBook.IsOpen;
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
            float next = Mathf.MoveTowards(opacity, visible ? 1 : 0, dt * 5);
            if (opacity != next) wheel.alpha = opacity = next;
            bool canReveal = visible && opacity > .6f;
            for (int i = 0; i < seats.Length; i++)
                Draw(seats[i], SpellList.All[i], i, dt, canReveal);
        }

        static void Draw(Seat s, SpellList.Entry entry, int index, float dt, bool canReveal, bool force = false)
        {
            float target = entry.unlocked && index == SpellList.Chosen ? 1 : 0;
            bool tinted = s.colour != entry.colour;
            float remaining = Mathf.Max(0, entry.readyIn);
            if (force || tinted || remaining != s.remaining || (remaining == 0 && s.finish > 0))
                Cooldown(s, entry.colour, remaining, dt);

            // Both Unlock() and a loaded save change the flag. A held reveal is a still pose.
            bool changed = entry.unlocked != s.learned;
            if (!force && !changed && !tinted && (dt == 0 ||
                (s.focus == target && s.shake == 0 && (!canReveal || s.reveal == 0)))) return;
            if (changed) s.reveal = entry.unlocked ? 1 : 0;
            s.learned = entry.unlocked;
            s.colour = entry.colour;
            s.focus = Mathf.MoveTowards(s.focus, target, dt / .21f);
            float focus = Mathf.SmoothStep(0, 1, s.focus);
            s.shake = Mathf.Max(0, s.shake - dt);
            float shake = 7 * (s.shake / .28f) * Mathf.Sin(6 * Mathf.PI * s.shake / .28f);
            if (canReveal) s.reveal = Mathf.Max(0, s.reveal - dt / .95f);
            float burst = Mathf.Sin(Mathf.PI * (1 - s.reveal)) * s.reveal;
            Move(s.root, s.axis * (99 + 7 * focus) + Vector2.right * shake);
            Scale(s.root, 1 + .16f * focus + .21f * burst);
            float lift = s.learned ? Mathf.Clamp01(4 * (1 - s.reveal)) : 0;
            Move(s.padlock, new Vector2(32, 27 + 18 * lift));
            if (s.lockOpacity.alpha != 1 - lift) s.lockOpacity.alpha = 1 - lift;
            Scale(s.wave.rectTransform, 1.75f - .75f * s.reveal);
            Tint(s.wave, SpellUI.Alpha(Color.Lerp(s.colour, SpellUI.Pale, .6f), 1.5f * burst));
            Tint(s.glow, SpellUI.Alpha(s.colour, Mathf.Clamp01(.94f * focus + burst)));
            Tint(s.rim, s.learned ? Color.Lerp(SpellUI.Gold, s.colour, focus) : SpellUI.Muted);
            Tint(s.sign, s.learned ? Color.Lerp(s.colour, Color.white, burst) : SpellUI.Muted);
        }

        static void Move(RectTransform rect, Vector2 position)
        {
            if (rect.anchoredPosition != position) rect.anchoredPosition = position;
        }

        static void Scale(RectTransform rect, float size)
        {
            Vector3 scale = Vector3.one * size;
            if (rect.localScale != scale) rect.localScale = scale;
        }

        static void Tint(Image image, Color colour)
        {
            if (image.color != colour) image.color = colour;
        }

        static void Cooldown(Seat s, Color colour, float remaining, float dt)
        {
            // Only the remaining time is supplied. Use the largest value seen in this run.
            s.remaining = remaining;
            float amount = 1;
            if (remaining > 0)
            {
                s.duration = Mathf.Max(s.duration, remaining);
                s.finish = 1;
                amount = Mathf.Max(.02f, 1 - remaining / s.duration);
            }
            else
            {
                s.duration = 0;
                s.finish = Mathf.MoveTowards(s.finish, 0, dt / .18f);
            }
            if (s.fill.fillAmount != amount) s.fill.fillAmount = amount;
            Tint(s.track, SpellUI.Alpha(SpellUI.Ink, .9f * s.finish));
            Tint(s.fill, SpellUI.Alpha(Color.Lerp(colour, Color.white, .25f), s.finish));
        }
    }

    // Shared construction helpers. Both overlays keep their graphics alive when hidden.
    internal sealed class SpellUI
    {
        // Two alpha steps keep even the faintest (.32) rules above half an 8-bit step.
        internal const float RehearsalAlpha = 2f / 255f;
        internal static readonly Color Ink = new Color32(12, 23, 38, 255);
        internal static readonly Color Gold = new Color32(216, 181, 114, 255);
        internal static readonly Color Pale = new Color32(255, 239, 202, 255);
        internal static readonly Color Muted = new Color32(113, 123, 132, 255);
        internal readonly RectTransform screen;
        internal readonly SpellArt art;
        readonly Font title, text;

        internal SpellUI(Transform owner, string name, int order, Font heading, Font body)
        {
            title = heading ? heading : body;
            text = body ? body : heading;
            art = SpellArt.Acquire();
            screen = Rect(owner, name, 0, 0, 1920, 1080);
            var canvas = screen.gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = screen.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }

        internal void Dispose()
        {
            if (screen) Object.Destroy(screen.gameObject);
            art.Release();
        }

        internal static Color Alpha(Color c, float a) { c.a = a; return c; }

        internal static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(w, h);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }

        internal Image Paint(Transform parent, Sprite shape, float x, float y, float w, float h, Color colour)
        {
            var image = Rect(parent, shape.name, x, y, w, h).gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            image.sprite = shape;
            image.color = colour;
            return image;
        }

        internal Image Round(Transform parent, Sprite shape, float size, Color colour) =>
            Paint(parent, shape, 0, 0, size, size, colour);

        internal Image Box(Transform parent, float x, float y, float w, float h, Color colour) =>
            Paint(parent, art.solid, x, y, w, h, colour);

        internal void Diamond(Transform parent, float x, float y, float size, Color colour)
        {
            Box(parent, x, y, size, size, colour).rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
        }

        internal void Label(Transform parent, string words, bool heading, int size,
                            float x, float y, float w, float h, Color colour,
                            TextAnchor align = TextAnchor.MiddleCenter)
        {
            var label = Rect(parent, words, x, y, w, h).gameObject.AddComponent<Text>();
            label.raycastTarget = false;
            label.font = heading ? title : text;
            label.fontSize = size;
            label.alignment = align;
            label.color = colour;
            label.supportRichText = false;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.text = words;
            // Warm even the pages that are initially invisible, at the scaler's pixel size.
            if (label.font && label.font.dynamic)
            {
                float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
                label.font.RequestCharactersInTexture(words, Mathf.Max(1, Mathf.RoundToInt(size * scale)));
            }
        }
    }

    /// <summary>One small atlas for both canvases. All drawing and packing is done in Awake.</summary>
    internal sealed class SpellArt
    {
        const int Size = 1024;
        static SpellArt shared;
        int owners;
        readonly Texture2D atlas;
        readonly List<Sprite> pieces = new List<Sprite>(16);
        readonly Sprite[] glyphs = new Sprite[4];
        internal readonly Sprite solid, disc, glow, rim, band, dial, paper, spray, padlock, check;
        Color32[] pixels;
        int left, bottom, width, height, nextX = 6, rowHeight;

        internal static SpellArt Acquire()
        {
            if (shared == null) shared = new SpellArt();
            shared.owners++;
            return shared;
        }

        internal void Release()
        {
            if (--owners != 0) return;
            foreach (var piece in pieces) Object.Destroy(piece);
            Object.Destroy(atlas);
            shared = null;
        }

        internal Sprite Glyph(SpellList.Kind kind) => glyphs[(int)kind];

        SpellArt()
        {
            atlas = new Texture2D(Size, Size, TextureFormat.RGBA32, true);
            atlas.name = "Spell engravings";
            atlas.wrapMode = TextureWrapMode.Clamp;
            atlas.filterMode = FilterMode.Trilinear;
            pixels = new Color32[Size * Size];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 0);
            bottom = 6;
            dial = Tile("Engraved dial", 384, 384);
            Arc(192, 192, 187, 0, 360, 2.5f);
            Arc(192, 192, 166, 0, 360, 1.8f);
            for (int i = 0; i < 72; i++)
            {
                float a = i * 5 * Mathf.Deg2Rad;
                float x = Mathf.Cos(a), y = Mathf.Sin(a);
                float r = i % 3 == 0 ? 170 : 177;
                Stroke(192 + r * x, 192 + r * y, 192 + 182 * x, 192 + 182 * y, 2);
                if (i % 6 == 3) Dot(192 + 153 * x, 192 + 153 * y, 3);
            }

            paper = Tile("Vellum", 400, 416);
            // A little tooth, a dark fold at the left edge and light towards the centre.
            uint seed = 35;
            for (int y = 0; y < height; y++)
            {
                float v = y * 2f / height - 1;
                for (int x = 0; x < width; x++)
                {
                    seed = unchecked(1664525 * seed + 1013904223);
                    float u = x * 2f / width - 1;
                    byte shade = (byte)(245 - 14 * (u * u + v * v) - 47f / (1 + .18f * x) + (seed >> 29));
                    pixels[(bottom + y) * Size + left + x] = new Color32(shade, shade, shade, 255);
                }
            }
            spray = Tile("Olive branch", 128, 80);
            Curve(6, 8, 69, 9, 114, 62, 3);
            Leaf(26, 11, 13, 42);
            Leaf(47, 17, 40, 56);
            Leaf(70, 27, 69, 65);
            Leaf(83, 36, 118, 34);
            Leaf(56, 21, 92, 12);
            Leaf(94, 44, 122, 72);

            rim = Tile("Hairline", 256, 256);
            Arc(128, 128, 123, 0, 360, 5);
            band = Tile("Progress", 192, 192);
            Arc(96, 96, 90, 0, 360, 9);
            glow = Tile("Halo", 192, 192);
            for (int y = 0; y < 192; y++)
            for (int x = 0; x < 192; x++)
            {
                float dx = x - 95.5f, dy = y - 95.5f;
                float d = Mathf.Sqrt(dx * dx + dy * dy) / 96;
                Put(x, y, Mathf.SmoothStep(1, 0, (d - .44f) / .55f));
            }
            disc = Tile("Seal", 192, 192);
            Dot(96, 96, 94);
            // White padding keeps the thin rules opaque when sampled from a lower mip.
            solid = Tile("Rule", 2, 2);
            for (int y = -5; y < 7; y++)
            for (int x = -5; x < 7; x++) Put(x, y, 1);

            glyphs[(int)SpellList.Kind.Mending] = Tile("Joined halves", 128, 128);
            Arc(57, 64, 44, 90, 270, 9);
            Arc(71, 64, 44, -90, 90, 9);
            Stroke(57, 108, 51, 64, 8);
            Stroke(51, 64, 57, 20, 8);
            Stroke(71, 108, 77, 64, 8);
            Stroke(77, 64, 71, 20, 8);
            Stroke(40, 73, 87, 82, 9);
            Stroke(41, 46, 88, 55, 9);

            glyphs[(int)SpellList.Kind.Opening] = Tile("Broken seal", 128, 128);
            Arc(59, 59, 43, 86, 364, 10);
            Arc(74, 74, 43, 6, 84, 10);
            Dot(59, 59, 9);
            Stroke(59, 59, 82, 82, 8);

            glyphs[(int)SpellList.Kind.Force] = Tile("Outward push", 128, 128);
            Curve(69, 18, 84, 49, 115, 64, 10);
            Curve(115, 64, 84, 79, 69, 110, 10);
            Stroke(45, 33, 72, 64, 9);
            Stroke(72, 64, 45, 95, 9);
            Stroke(12, 64, 65, 64, 10);
            Stroke(21, 44, 29, 44, 7);
            Stroke(21, 84, 29, 84, 7);

            glyphs[(int)SpellList.Kind.Protection] = Tile("Sheltering arc", 128, 128);
            Curve(19, 88, 64, 130, 109, 88, 10);
            Curve(19, 88, 21, 37, 64, 15, 10);
            Curve(109, 88, 107, 37, 64, 15, 10);
            Curve(40, 76, 64, 99, 88, 76, 8);
            Stroke(64, 87, 64, 44, 8);

            padlock = Tile("Padlock", 128, 128);
            Arc(64, 80, 26, 0, 180, 14);
            Stroke(38, 80, 38, 63, 14);
            Stroke(90, 80, 90, 63, 14);
            for (int y = 13; y < 70; y++)
            for (int x = 20; x < 108; x++)
                if ((x - 64) * (x - 64) + (y - 47) * (y - 47) > 100 &&
                    (Mathf.Abs(x - 64) > 5 || y < 25 || y > 47)) Put(x, y, 1);
            check = Tile("Learned", 128, 128);
            Stroke(18, 66, 50, 32, 15);
            Stroke(50, 32, 110, 100, 15);
            atlas.SetPixels32(pixels);
            atlas.Apply(true, true);
            pixels = null;
        }

        Sprite Tile(string name, int w, int h)
        {
            if (nextX + w + 6 > Size)
            {
                bottom += rowHeight + 12;
                nextX = 6;
                rowHeight = 0;
            }
            left = nextX;
            width = w;
            height = h;
            nextX += w + 12;
            rowHeight = Mathf.Max(rowHeight, h);
            var sprite = Sprite.Create(atlas, new Rect(left, bottom, w, h), new Vector2(.5f, .5f),
                                       100, 0, SpriteMeshType.FullRect);
            sprite.name = name;
            pieces.Add(sprite);
            return sprite;
        }

        void Put(int x, int y, float coverage)
        {
            int i = (bottom + y) * Size + left + x;
            byte a = (byte)(255 * Mathf.Clamp01(coverage));
            if (pixels[i].a < a) pixels[i].a = a;
        }

        void Dot(float x, float y, float r) => Stroke(x, y, x, y, 2 * r);

        // Round-ended strokes, with one pixel of coverage at each edge.
        void Stroke(float x, float y, float u, float v, float thickness)
        {
            float dx = u - x, dy = v - y, r = thickness * .5f + .5f;
            float inv = 1 / Mathf.Max(.0001f, dx * dx + dy * dy);
            int x0 = Mathf.Max(0, (int)(Mathf.Min(x, u) - r));
            int y0 = Mathf.Max(0, (int)(Mathf.Min(y, v) - r));
            int x1 = Mathf.Min(width, Mathf.CeilToInt(Mathf.Max(x, u) + r));
            int y1 = Mathf.Min(height, Mathf.CeilToInt(Mathf.Max(y, v) + r));
            for (int j = y0; j < y1; j++)
            for (int i = x0; i < x1; i++)
            {
                float a = i + .5f - x, b = j + .5f - y;
                float t = Mathf.Clamp01((a * dx + b * dy) * inv);
                a -= t * dx;
                b -= t * dy;
                Put(i, j, r - Mathf.Sqrt(a * a + b * b));
            }
        }

        void Arc(float x, float y, float radius, float from, float to, float thickness)
        {
            int steps = Mathf.CeilToInt((to - from) / 5);
            float u = x + radius * Mathf.Cos(from * Mathf.Deg2Rad);
            float v = y + radius * Mathf.Sin(from * Mathf.Deg2Rad);
            for (int i = 1; i <= steps; i++)
            {
                float a = Mathf.Lerp(from, to, (float)i / steps) * Mathf.Deg2Rad;
                float p = x + radius * Mathf.Cos(a), q = y + radius * Mathf.Sin(a);
                Stroke(u, v, p, q, thickness);
                u = p;
                v = q;
            }
        }

        void Curve(float x, float y, float cx, float cy, float u, float v, float thickness)
        {
            float px = x, py = y;
            for (int i = 1; i <= 16; i++)
            {
                float t = i / 16f, s = 1 - t;
                float a = s * s * x + 2 * s * t * cx + t * t * u;
                float b = s * s * y + 2 * s * t * cy + t * t * v;
                Stroke(px, py, a, b, thickness);
                px = a;
                py = b;
            }
        }

        void Leaf(float x, float y, float u, float v)
        {
            for (int i = 0; i <= 16; i++)
            {
                float t = i / 16f;
                Dot(Mathf.Lerp(x, u, t), Mathf.Lerp(y, v, t), 6 * Mathf.Sin(Mathf.PI * t));
            }
        }
    }
}
