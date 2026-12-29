using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace Academy
{
    /// <summary>Scene-local book. The input owner calls SpellBook.Open() or SpellBook.Close().</summary>
    public sealed class SpellBook : MonoBehaviour
    {
        public Font title, text;

        const int Count = SpellList.Shown, Back = Count, Choose = Count + 1;
        static readonly Color Leather = new Color32(22, 39, 57, 255);
        static readonly Color Bronze = new Color32(123, 83, 38, 255);
        static readonly Color FaintGold = SpellUI.Alpha(SpellUI.Gold, .38f);
        static SpellBook instance;
        public static bool IsOpen => instance && instance.open;

        // Keep the closing frame even for a click that was already released in ReadInput.
        // The latch also survives a Close followed by disabling the scene component.
        const int MouseLeft = 1;
        static int heldFrame = -1, heldButtons;

        /// <summary>Check before polling gameplay, pause or camera input, in any Update order.</summary>
        public static bool Holds
        {
            get
            {
                if (IsOpen || heldFrame == Time.frameCount) return true;
                ReleaseButtons();
                // The input owner may run before CheckCapture sees this click.
                return heldButtons != 0 || (instance && instance.pendingLock && CaptureClick());
            }
        }

        static bool Down(ButtonControl button, bool continuing)
        {
            // A release and a fresh press can arrive in the same input update.
            return button.isPressed && (!continuing || !button.wasReleasedThisFrame);
        }

        static int ButtonsDown(bool continuing)
        {
            var mouse = Mouse.current;
            var keys = Keyboard.current;
            var pad = Gamepad.current;
            int buttons = 0;
            if (mouse != null && Down(mouse.leftButton, continuing)) buttons |= MouseLeft;
            if (keys != null)
            {
                if (Down(keys.escapeKey, continuing)) buttons |= 2;
                if (Down(keys.enterKey, continuing)) buttons |= 4;
                if (Down(keys.numpadEnterKey, continuing)) buttons |= 8;
            }
            if (pad != null)
            {
                if (Down(pad.buttonSouth, continuing)) buttons |= 16;
                if (Down(pad.buttonEast, continuing)) buttons |= 32;
            }
            return buttons;
        }

        static void ReleaseButtons()
        {
            // Only buttons down at handoff can prolong the hold.
            if (heldButtons == 0 || heldFrame == Time.frameCount) return;
            heldButtons &= ButtonsDown(true);
            if (heldButtons != 0) heldFrame = Time.frameCount;
        }

        sealed class Page
        {
            public RectTransform row, leaf;
            public Image wash, smallSign, largeSign, glow;
            public CanvasGroup selected, lockedMark, learnedMark, inHand;
            public CanvasGroup content, instructions, effect;
            public bool learned;
            public Color colour;
        }

        readonly Page[] pages = new Page[Count];
        SpellUI ui;
        CanvasGroup overlay, available, unavailable;
        CanvasGroup keyHints, padHints, captureHint;
        RectTransform cover, closeButton, actionButton;
        Image closeFill, actionFill;
        bool open, backFocused, previousVisibility;
        bool rehearsing, usingPad, stickHeld, pendingLock;
        CursorLockMode previousLock;
        float previousScale, fade, turn, refusal;
        int page, hover, pressed, openedFrame, lastChoice;
        Vector2 lastPointer;

        public static void Open()
        {
            if (instance) instance.Show();
        }

        public static void Close()
        {
            if (instance) instance.Hide();
        }

        /// <summary>Submit all pages and both input guides without opening the book.</summary>
        public static void Rehearse(bool on)
        {
            if (instance) instance.SetRehearsal(on);
        }

        void SetRehearsal(bool on)
        {
            if (rehearsing == on) return;
            rehearsing = on;
            overlay.blocksRaycasts = !on && open;
            overlay.alpha = on ? SpellUI.RehearsalAlpha : Mathf.SmoothStep(0, 1, fade);
            captureHint.alpha = on ? SpellUI.RehearsalAlpha : 0;
            DisplayHints();
            DisplayPage();
        }

        void OnEnable()
        {
            if (instance && instance != this) instance.Hide();
            instance = this;
        }

        void OnDisable()
        {
            Hide();
            if (pendingLock) Cursor.visible = previousVisibility;
            if (instance == this) instance = null;
            rehearsing = pendingLock = false;
            fade = 0;
            if (overlay) overlay.alpha = 0;
            if (captureHint) captureHint.alpha = 0;
        }

        void OnDestroy()
        {
            Hide();
            ui?.Dispose();
        }

        void Show()
        {
            // Only the first open owns the snapshot, including a genuine pre-existing pause.
            if (open || rehearsing) return;
            previousScale = Time.timeScale;
            if (!pendingLock)
            {
                previousLock = Cursor.lockState;
                previousVisibility = Cursor.visible;
            }
            pendingLock = false;
            captureHint.alpha = 0;
            var pad = Gamepad.current;
            var mouse = Mouse.current;
            var keys = Keyboard.current;
            usingPad = pad != null && pad.lastUpdateTime > 0 &&
                       (keys == null || pad.lastUpdateTime > keys.lastUpdateTime) &&
                       (mouse == null || pad.lastUpdateTime > mouse.lastUpdateTime);
            stickHeld = pad != null && pad.leftStick.ReadValue().sqrMagnitude > .09f;
            DisplayHints();
            open = true;
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            overlay.blocksRaycasts = true;
            openedFrame = Time.frameCount;
            page = Mathf.Clamp(SpellList.Chosen, 0, Count - 1);
            backFocused = false;
            hover = pressed = -1;
            lastPointer = mouse != null ? mouse.position.ReadValue() : Vector2.zero;
            turn = refusal = 0;
            DisplayPage();
        }

        void Hide(bool escape = false)
        {
            if (!open) return;
            heldFrame = Time.frameCount;
            heldButtons = ButtonsDown(false);
            open = false;
            overlay.blocksRaycasts = false;
            // Always put back the snapshot, even if another writer changed the scale.
            Time.timeScale = previousScale;
            if (previousLock == CursorLockMode.Locked && Application.platform == RuntimePlatform.WebGLPlayer)
            {
                // Escape is the browser's unlock gesture. Never try to undo it in that frame.
                // Other close paths can request capture now, but the browser may decline.
                pendingLock = true;
                if (!escape) Cursor.lockState = CursorLockMode.Locked;
                return;
            }
            Cursor.lockState = previousLock;
            Cursor.visible = previousVisibility;
        }

        static bool CanCapture()
        {
            var player = Player.I;
            return Application.isFocused && player && player.control && Time.timeScale > 0;
        }

        static bool CaptureClick()
        {
            var mouse = Mouse.current;
            return mouse != null && mouse.leftButton.wasPressedThisFrame && CanCapture();
        }

        void CheckCapture()
        {
            bool clicked = CaptureClick();
            if (clicked)
            {
                heldFrame = Time.frameCount;
                if (Mouse.current.leftButton.isPressed) heldButtons |= MouseLeft;
            }
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                pendingLock = false;
                captureHint.alpha = 0;
                Cursor.visible = previousVisibility;
                return;
            }

            float alpha = CanCapture() ? 1 : 0;
            if (captureHint.alpha != alpha) captureHint.alpha = alpha;
            if (clicked) Cursor.lockState = CursorLockMode.Locked;
        }

        void Awake()
        {
            ui = new SpellUI(transform, "Spellbook", 100, title, text);
            ui.screen.gameObject.AddComponent<GraphicRaycaster>();
            var veil = ui.Box(ui.screen, 0, 0, 0, 0, new Color(.012f, .025f, .058f, .83f));
            veil.rectTransform.anchorMin = Vector2.zero;
            veil.rectTransform.anchorMax = Vector2.one;
            veil.raycastTarget = true;
            overlay = veil.gameObject.AddComponent<CanvasGroup>();
            overlay.alpha = 0;
            overlay.blocksRaycasts = false;

            cover = SpellUI.Rect(veil.rectTransform, "Binding", 0, 24, 1420, 840);
            ui.Box(cover, 0, -12, 1464, 884, new Color(0, 0, 0, .38f));
            // A location prompt can remain visible while time is paused.
            // Give both input guides a shared opaque strip below the binding.
            ui.Box(cover, 0, -480, 1456, 92, SpellUI.Ink);
            ui.Box(cover, 0, -518, 1438, 1.5f, FaintGold);
            ui.Box(cover, 0, 0, 1456, 876, SpellUI.Ink);
            Frame(cover, 1438, 858, 2, SpellUI.Gold);
            ui.Box(cover, 3, -4, 1422, 840, Bronze);
            ui.Box(cover, 2, -2, 1420, 840, SpellUI.Gold);
            var index = SpellUI.Rect(cover, "Index", -405, 0, 610, 840);
            var paper = SpellUI.Rect(cover, "Leaves", 305, 0, 810, 840);
            ui.Box(index, 0, 0, 610, 840, Leather);
            ui.Paint(paper, ui.art.paper, 0, 0, 810, 840, new Color32(255, 239, 204, 255));
            ui.Box(cover, -104, 0, 9, 840, SpellUI.Ink);
            ui.Box(cover, -104, 0, 2, 840, SpellUI.Gold);
            Frame(index, 564, 796, 1.6f, FaintGold);
            Frame(paper, 748, 778, 2, Bronze);
            Frame(paper, 734, 764, 1.4f, SpellUI.Alpha(Bronze, .55f));
            for (int side = -1; side <= 1; side += 2)
            {
                ui.Diamond(index, side * 282, 398, 9, SpellUI.Gold);
                ui.Diamond(index, side * 282, -398, 9, SpellUI.Gold);
                ui.Diamond(paper, side * 370, 385, 12, Bronze);
                ui.Diamond(paper, side * 370, -385, 12, Bronze);
                ui.Box(index, side * 118, 224, 186, 1.6f, FaintGold);
                ui.Box(paper, side * 218, 313, 132, 1.7f, Bronze);
                ui.Diamond(paper, side * 150, 313, 7, Bronze);
                var sprig = ui.Paint(paper, ui.art.spray, side * 160, 107, 116, 73, Bronze);
                sprig.rectTransform.localScale = new Vector3(side, 1, 1);
            }
            ui.Label(index, "Spellbook", true, 60, 0, 304, 500, 92, SpellUI.Pale);
            ui.Diamond(index, 0, 224, 11, SpellUI.Gold);
            for (int i = 0; i < Count; i++) pages[i] = MakePage(index, paper, i);
            MakeButtons(index, paper);
            keyHints = Layer(cover, "Keyboard");
            KeyHint(keyHints, -280, 152, "Arrow keys", "Browse");
            KeyHint(keyHints, -5, 100, "Enter", "Select");
            KeyHint(keyHints, 226, 84, "Esc", "Close");
            padHints = Layer(cover, "Gamepad");
            KeyHint(padHints, -308, 224, "D-pad / Left stick", "Browse");
            KeyHint(padHints, 16, 132, "South", "Select", Vector2.down);
            KeyHint(padHints, 274, 116, "East", "Close", Vector2.right);
            DisplayHints();

            var tip = SpellUI.Rect(ui.screen, "Mouse look", 0, 78, 390, 54);
            tip.anchorMin = tip.anchorMax = new Vector2(.5f, 0);
            captureHint = tip.gameObject.AddComponent<CanvasGroup>();
            captureHint.alpha = 0;
            captureHint.blocksRaycasts = false;
            ui.Box(tip, 0, 0, 390, 54, SpellUI.Ink);
            Frame(tip, 390, 54, 1.5f, SpellUI.Gold);
            ui.Label(tip, "Click to resume mouse look", false, 29, 0, 0, 376, 50, SpellUI.Pale);
        }

        void KeyHint(CanvasGroup group, float x, float w, string key, string action, Vector2 button = default)
        {
            var cap = SpellUI.Rect(group.transform, key, x, -482, w, 46);
            ui.Box(cap, 0, 0, w, 46, SpellUI.Ink);
            Frame(cap, w, 46, 1.5f, SpellUI.Gold);
            // Show the physical face button, independent of controller lettering.
            bool face = button != Vector2.zero;
            if (face)
            {
                float left = -w / 2 + 27;
                for (int i = 0; i < 4; i++)
                {
                    Vector2 side = i == 0 ? Vector2.up : i == 1 ? Vector2.right :
                                   i == 2 ? Vector2.down : Vector2.left;
                    float size = side == button ? 13 : 8;
                    ui.Paint(cap, ui.art.disc, left + side.x * 12, side.y * 12,
                             size, size, side == button ? SpellUI.Pale : SpellUI.Muted);
                }
            }
            ui.Label(cap, key, false, 27, face ? 21 : 0, 0, face ? w - 46 : w, 44, SpellUI.Pale);
            ui.Label(cap, action, false, 29, w / 2 + 82, 0, 130, 50, SpellUI.Pale, TextAnchor.MiddleLeft);
        }

        void DisplayHints()
        {
            keyHints.alpha = rehearsing || !usingPad ? 1 : 0;
            padHints.alpha = rehearsing || usingPad ? 1 : 0;
        }

        void UsePad(bool pad)
        {
            if (usingPad == pad) return;
            usingPad = pad;
            DisplayHints();
        }

        void Frame(Transform parent, float w, float h, float line, Color colour)
        {
            ui.Box(parent, 0, h / 2, w, line, colour);
            ui.Box(parent, 0, -h / 2, w, line, colour);
            ui.Box(parent, w / 2, 0, line, h, colour);
            ui.Box(parent, -w / 2, 0, line, h, colour);
        }

        static CanvasGroup Layer(Transform parent, string name)
        {
            return SpellUI.Rect(parent, name, 0, 0, 0, 0).gameObject.AddComponent<CanvasGroup>();
        }

        Page MakePage(Transform index, Transform paper, int i)
        {
            var entry = SpellList.All[i];
            string kind = entry.kind.ToString();
            var p = new Page();
            var art = ui.art;
            var row = p.row = SpellUI.Rect(index, kind, 0, 148 - i * 115, 510, 104);
            p.wash = ui.Box(row, 0, 0, 510, 104, SpellUI.Ink);
            p.selected = Layer(row, "Bookmark");
            Frame(p.selected.transform, 510, 104, 2, SpellUI.Gold);
            ui.Diamond(p.selected.transform, -255, 0, 12, SpellUI.Gold);
            ui.Paint(row, art.disc, -196, 0, 80, 80, SpellUI.Ink);
            ui.Paint(row, art.rim, -196, 0, 80, 80, SpellUI.Gold);
            p.smallSign = ui.Paint(row, art.Glyph(entry.kind), -196, 0, 56, 56, entry.colour);
            ui.Label(row, kind, true, 33, -2, 16, 270, 50, SpellUI.Pale, TextAnchor.MiddleLeft);
            ui.Label(row, entry.name, false, 28, -2, -21, 270, 41, SpellUI.Gold, TextAnchor.MiddleLeft);
            p.lockedMark = Layer(row, "Locked");
            ui.Paint(p.lockedMark.transform, art.padlock, 198, 0, 37, 37, SpellUI.Pale);
            p.learnedMark = Layer(row, "Learned");
            ui.Paint(p.learnedMark.transform, art.check, 198, 0, 35, 35, SpellUI.Gold);
            p.inHand = Layer(row, "In hand");
            ui.Label(p.inHand.transform, "In hand", false, 26, 189, 0, 112, 46, SpellUI.Pale);

            p.leaf = SpellUI.Rect(paper, entry.name, 0, 0, 810, 840);
            p.content = p.leaf.gameObject.AddComponent<CanvasGroup>();
            ui.Label(p.leaf, kind, true, 33, 0, 313, 292, 58, Bronze);
            var seal = SpellUI.Rect(p.leaf, "Seal", 0, 145, 236, 236);
            ui.Round(seal, art.disc, 238, SpellUI.Ink);
            p.glow = ui.Round(seal, art.glow, 226, entry.colour);
            ui.Round(seal, art.dial, 236, SpellUI.Gold);
            p.largeSign = ui.Round(seal, art.Glyph(entry.kind), 154, entry.colour);
            ui.Label(p.leaf, entry.name, true, 65, 0, -31, 690, 92, SpellUI.Ink);

            p.instructions = Layer(p.leaf, "Locked");
            var locked = p.instructions.transform;
            ui.Paint(locked, art.disc, 86, 71, 69, 69, SpellUI.Ink);
            ui.Paint(locked, art.rim, 86, 71, 69, 69, SpellUI.Gold);
            ui.Paint(locked, art.padlock, 86, 71, 48, 48, SpellUI.Pale);
            ui.Label(locked, "How to learn", true, 27, 0, -109, 580, 46, Bronze);
            ui.Label(locked, entry.how, false, 34, 0, -187, 684, 110, SpellUI.Ink);
            p.effect = Layer(p.leaf, "Learned");
            ui.Label(p.effect.transform, "Effect", true, 27, 0, -109, 580, 46, Bronze);
            ui.Label(p.effect.transform, entry.what, false, 34, 0, -187, 684, 110, SpellUI.Ink);
            return p;
        }

        void MakeButtons(Transform index, Transform paper)
        {
            closeButton = SpellUI.Rect(index, "Back", 0, -315, 342, 74);
            closeFill = ui.Box(closeButton, 0, 0, 342, 74, SpellUI.Ink);
            Frame(closeButton, 342, 74, 2, SpellUI.Gold);
            ui.Label(closeButton, "Close book", true, 28, 0, 0, 310, 56, SpellUI.Pale);

            actionButton = SpellUI.Rect(paper, "Action", 0, -305, 398, 86);
            available = Layer(actionButton, "Select");
            actionFill = ui.Box(available.transform, 0, 0, 398, 86, SpellUI.Ink);
            Frame(available.transform, 384, 72, 1.6f, SpellUI.Gold);
            ui.Label(available.transform, "Choose spell", true, 29, 0, 0, 356, 60, SpellUI.Pale);
            unavailable = Layer(actionButton, "Locked");
            Frame(unavailable.transform, 398, 86, 2, Bronze);
            ui.Paint(unavailable.transform, ui.art.padlock, -80, 0, 37, 37, Bronze);
            ui.Label(unavailable.transform, "Locked", true, 29, 22, 0, 190, 60, Bronze);
        }

        void Update()
        {
            ReleaseButtons();
            if (rehearsing) return;
            if (pendingLock) CheckCapture();
            if (!open && fade <= 0) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
            int oldHover = hover;
            bool wasBack = backFocused;
            if (open && Application.isFocused && openedFrame != Time.frameCount) ReadInput();
            float target = open ? 1 : 0;
            if (fade != target)
            {
                fade = Mathf.MoveTowards(fade, target, dt / .18f);
                float opacity = Mathf.SmoothStep(0, 1, fade);
                overlay.alpha = opacity;
                cover.anchoredPosition = new Vector2(0, 24 - 20 * (1 - opacity));
            }
            if (!open || (turn == 0 && refusal == 0 && oldHover == hover &&
                          wasBack == backFocused && !SpellsChanged())) return;
            turn = Mathf.Max(0, turn - dt / .16f);
            refusal = Mathf.Max(0, refusal - dt / .32f);
            DisplayPage();
        }

        bool SpellsChanged()
        {
            if (lastChoice != SpellList.Chosen) return true;
            for (int i = 0; i < Count; i++)
            {
                var entry = SpellList.All[i];
                if (pages[i].learned != entry.unlocked || pages[i].colour != entry.colour) return true;
            }
            return false;
        }

        void ReadInput()
        {
            var keys = Keyboard.current;
            var pad = Gamepad.current;
            var mouse = Mouse.current;
            Vector2 pointer = mouse != null ? mouse.position.ReadValue() : Vector2.zero;
            bool moved = pointer != lastPointer;
            lastPointer = pointer;

            if (keys != null && (keys.escapeKey.wasPressedThisFrame || keys.tKey.wasPressedThisFrame))
            {
                UsePad(false);
                Hide(keys.escapeKey.wasPressedThisFrame);
                return;
            }
            if (pad != null)
            {
                if (pad.buttonEast.wasPressedThisFrame)
                {
                    UsePad(true);
                    Hide();
                    return;
                }
                if (pad.buttonSouth.wasPressedThisFrame)
                {
                    UsePad(true);
                    Confirm();
                    return;
                }
                int step = PadStep(pad);
                if (step != 0)
                {
                    UsePad(true);
                    Focus((page + step + Count) % Count);
                    return;
                }
            }
            else
            {
                stickHeld = false;
                UsePad(false);
            }

            if (keys != null)
            {
                int direction = keys.upArrowKey.wasPressedThisFrame ? -1 :
                                keys.downArrowKey.wasPressedThisFrame ? 1 : 0;
                if (direction != 0)
                {
                    UsePad(false);
                    int current = backFocused ? Back : page;
                    Focus((current + direction + Count + 1) % (Count + 1));
                    return;
                }
                direction = keys.leftArrowKey.wasPressedThisFrame ? -1 :
                            keys.rightArrowKey.wasPressedThisFrame ? 1 : 0;
                if (direction != 0)
                {
                    UsePad(false);
                    Focus((page + direction + Count) % Count);
                    return;
                }
                if (keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame)
                {
                    UsePad(false);
                    Confirm();
                    return;
                }
            }

            if (mouse == null) return;
            bool down = mouse.leftButton.wasPressedThisFrame;
            bool up = mouse.leftButton.wasReleasedThisFrame;
            if (down || up || moved)
            {
                // Unlocking the pointer can warp it without any mouse input.
                if (!down && !up && mouse.delta.ReadValue() == Vector2.zero) return;
                UsePad(false);
                hover = HitTest(pointer);
            }
            // Act on release, and only inside the original target.
            if (down) pressed = hover;
            if (!up) return;
            int hit = pressed;
            pressed = -1;
            if (hit < 0 || hit != hover) return;
            if (hit == Back) Hide();
            else if (hit == Choose) SelectSpell();
            else Focus(hit);
        }

        int PadStep(Gamepad pad)
        {
            // One page per tilt. Use the dominant axis and re-arm only near the centre.
            Vector2 stick = pad.leftStick.ReadValue();
            bool step = !stickHeld && stick.sqrMagnitude >= .36f;
            if (stick.sqrMagnitude <= .09f) stickHeld = false;
            else if (step) stickHeld = true;
            var dpad = pad.dpad;
            if (dpad.up.wasPressedThisFrame || dpad.left.wasPressedThisFrame) return -1;
            if (dpad.down.wasPressedThisFrame || dpad.right.wasPressedThisFrame) return 1;
            if (!step) return 0;
            float axis = Mathf.Abs(stick.x) > Mathf.Abs(stick.y) ? stick.x : -stick.y;
            return axis > 0 ? 1 : -1;
        }

        int HitTest(Vector2 point)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(actionButton, point)) return Choose;
            if (RectTransformUtility.RectangleContainsScreenPoint(closeButton, point)) return Back;
            for (int i = 0; i < Count; i++)
                if (RectTransformUtility.RectangleContainsScreenPoint(pages[i].row, point)) return i;
            return -1;
        }

        void Focus(int index)
        {
            hover = pressed = -1;
            backFocused = index == Back;
            if (backFocused || index == page) return;
            page = index;
            turn = 1;
            refusal = 0;
        }

        void Confirm()
        {
            hover = pressed = -1;
            if (backFocused) Hide();
            else SelectSpell();
        }

        void SelectSpell()
        {
            if (SpellList.Pick(page)) Hide();
            else refusal = 1;
        }

        void DisplayPage()
        {
            lastChoice = SpellList.Chosen;
            bool ready = SpellList.All[page].unlocked;
            available.alpha = rehearsing || ready ? 1 : 0;
            unavailable.alpha = rehearsing || !ready ? 1 : 0;
            actionButton.anchoredPosition = new Vector2(8 * refusal * Mathf.Sin(refusal * 6 * Mathf.PI), -305);
            actionFill.color = hover == Choose ? new Color32(41, 67, 84, 255) : SpellUI.Ink;
            closeFill.color = backFocused || hover == Back ? Bronze : SpellUI.Ink;
            for (int i = 0; i < Count; i++)
            {
                var p = pages[i];
                var entry = SpellList.All[i];
                bool selected = i == page && !backFocused;
                bool learned = p.learned = entry.unlocked;
                p.colour = entry.colour;
                bool equipped = learned && lastChoice == i;
                p.selected.alpha = rehearsing || selected ? 1 : 0;
                p.wash.color = selected ? new Color32(48, 65, 79, 255) :
                               hover == i ? new Color32(36, 55, 73, 255) : SpellUI.Ink;
                p.smallSign.color = rehearsing || learned ? entry.colour : SpellUI.Muted;
                p.lockedMark.alpha = rehearsing || !learned ? 1 : 0;
                p.learnedMark.alpha = rehearsing || (learned && !equipped) ? 1 : 0;
                p.inHand.alpha = rehearsing || equipped ? 1 : 0;
                p.content.alpha = rehearsing ? 1 : i == page ? 1 - .7f * turn : 0;
                if (!rehearsing && i != page) continue;
                p.leaf.anchoredPosition = new Vector2(16 * turn * turn, 0);
                p.instructions.alpha = rehearsing || !learned ? 1 : 0;
                p.effect.alpha = rehearsing || learned ? 1 : 0;
                p.largeSign.color = rehearsing || learned ? entry.colour : SpellUI.Muted;
                p.glow.color = SpellUI.Alpha(entry.colour, rehearsing ? 1 : learned ? .22f : 0);
            }
        }
    }
}
