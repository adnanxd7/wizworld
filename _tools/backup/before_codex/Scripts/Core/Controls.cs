using UnityEngine;
using UnityEngine.InputSystem;

namespace Academy
{
    /// <summary>All player input in one place: keyboard and mouse, or a gamepad. Tests can press buttons through Fake.</summary>
    public static class Controls
    {
        public class Pad { public Vector2 move, look; public bool run, aim, cast, interact, jump, dodge, lantern, spellNext, spell1, spell2, spells, pause, skip, confirm; public float castHeld; }
        public static Pad Fake;
        static InputActionMap m; static InputAction arrows, move, look, lookPad, run, aim, cast, interact, jump, dodge, lantern, next, s1, s2, s3, s4, book, pause, skip, confirm, graphics, any;
        public static float MouseSpeed = 1, StickSpeed = 1; public static bool InvertY; public static bool PadInUse;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { m?.Dispose(); m = null; Fake = null; PadInUse = false; }
        static void Need()
        {
            if (m != null) return; m = new InputActionMap("Academy");
            InputAction B(string n, params string[] b) { var a = m.AddAction(n, InputActionType.Button); foreach (var x in b) a.AddBinding(x); return a; }
            move = m.AddAction("Move", InputActionType.Value); move.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            arrows = m.AddAction("Arrows", InputActionType.Value); arrows.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow"); move.AddBinding("<Gamepad>/leftStick").WithProcessor("stickDeadzone(min=0.15,max=0.95)");
            look = m.AddAction("Look", InputActionType.PassThrough, "<Mouse>/delta"); lookPad = m.AddAction("LookPad", InputActionType.Value, "<Gamepad>/rightStick"); lookPad.ApplyBindingOverride(new InputBinding { overrideProcessors = "stickDeadzone(min=0.12,max=0.95)" });
            run = B("Run", "<Keyboard>/leftShift", "<Gamepad>/leftStickPress"); aim = B("Aim", "<Mouse>/rightButton", "<Gamepad>/leftTrigger"); cast = B("Cast", "<Mouse>/leftButton", "<Gamepad>/rightTrigger"); interact = B("Interact", "<Keyboard>/e", "<Gamepad>/buttonWest");
            jump = B("Jump", "<Keyboard>/space", "<Gamepad>/buttonSouth"); dodge = B("Dodge", "<Keyboard>/leftCtrl", "<Gamepad>/buttonEast"); lantern = B("Lantern", "<Keyboard>/f", "<Gamepad>/dpad/up"); next = B("Next", "<Keyboard>/q", "<Gamepad>/rightShoulder");
            s1 = B("Spell1", "<Keyboard>/1"); s2 = B("Spell2", "<Keyboard>/2"); s3 = B("Spell3", "<Keyboard>/3"); s4 = B("Spell4", "<Keyboard>/4"); book = B("Spells", "<Keyboard>/t", "<Gamepad>/dpad/down"); graphics = B("Graphics", "<Keyboard>/g"); pause = B("Pause", "<Keyboard>/escape", "<Gamepad>/start"); skip = B("Skip", "<Keyboard>/tab", "<Gamepad>/select"); confirm = B("Confirm", "<Keyboard>/enter", "<Keyboard>/space", "<Mouse>/leftButton", "<Gamepad>/buttonSouth"); m.Enable();
        }
        static bool Off => !Application.isFocused && Fake == null;
        public static Vector2 Move { get { if (Fake != null) return Fake.move; Need(); var v = move.ReadValue<Vector2>(); return Vector2.ClampMagnitude(v, 1); } }
        /// <summary>Camera turn this frame, in degrees.</summary>
        public static Vector2 Look
        {
            get
            {
                if (Fake != null) return Fake.look * Time.deltaTime; Need(); if (Off) return Vector2.zero;
                var a = Cursor.lockState == CursorLockMode.Locked ? look.ReadValue<Vector2>() * .085f * MouseSpeed : Vector2.zero; var b = lookPad.ReadValue<Vector2>(); if (b.sqrMagnitude > .02f) PadInUse = true; else if (a.sqrMagnitude > .01f) PadInUse = false;
                a += Vector2.Scale(arrows.ReadValue<Vector2>(), new Vector2(105, 60)) * Time.unscaledDeltaTime; b = b * b.magnitude; a += new Vector2(b.x * 185, b.y * 120) * Time.unscaledDeltaTime * StickSpeed; if (InvertY) a.y = -a.y; return a;
            }
        }
        static bool F(ref bool b) { var r = b; b = false; return r; }
        public static bool Run { get { if (Fake != null) return Fake.run; Need(); return run.IsPressed(); } }
        public static bool Aim { get { if (Fake != null) return Fake.aim; Need(); return aim.IsPressed(); } }
        public static bool CastDown { get { if (Fake != null) return F(ref Fake.cast); Need(); return !SpellBook.Holds && cast.WasPressedThisFrame(); } }
        public static bool Interact { get { if (Fake != null) return F(ref Fake.interact); Need(); return !SpellBook.Holds && interact.WasPressedThisFrame(); } }
        public static bool Jump { get { if (Fake != null) return F(ref Fake.jump); Need(); return jump.WasPressedThisFrame(); } }
        public static bool Dodge { get { if (Fake != null) return F(ref Fake.dodge); Need(); return dodge.WasPressedThisFrame(); } }
        public static bool Lantern { get { if (Fake != null) return F(ref Fake.lantern); Need(); return lantern.WasPressedThisFrame(); } }
        public static bool NextSpell { get { if (Fake != null) return F(ref Fake.spellNext); Need(); return next.WasPressedThisFrame() || (Mouse.current != null && Mathf.Abs(Mouse.current.scroll.ReadValue().y) > .1f && !Off); } }
        public static bool Spell1 { get { if (Fake != null) return F(ref Fake.spell1); Need(); return s1.WasPressedThisFrame(); } }
        public static bool Spell2 { get { if (Fake != null) return F(ref Fake.spell2); Need(); return s2.WasPressedThisFrame(); } }
        /// <summary>Which of the four spell keys was pressed, 0 to 3, or -1.</summary>
        public static int SpellKey { get { if (Fake != null) return F(ref Fake.spell1) ? 0 : F(ref Fake.spell2) ? 1 : -1; Need(); return s1.WasPressedThisFrame() ? 0 : s2.WasPressedThisFrame() ? 1 : s3.WasPressedThisFrame() ? 2 : s4.WasPressedThisFrame() ? 3 : -1; } }
        public static bool Spells { get { if (Fake != null) return F(ref Fake.spells); Need(); return book.WasPressedThisFrame(); } }
        public static bool Pause { get { if (Fake != null) return F(ref Fake.pause); Need(); return pause.WasPressedThisFrame(); } }
        public static bool Graphics { get { if (Fake != null) return false; Need(); return graphics.WasPressedThisFrame(); } }
        public static bool SkipHeld { get { if (Fake != null) return Fake.skip; Need(); return skip.IsPressed(); } }
        public static bool Confirm { get { if (Fake != null) return F(ref Fake.confirm); Need(); return confirm.WasPressedThisFrame(); } }
        /// <summary>The label to show for a button, matching what the player is holding.</summary>
        public static string Key(string action) => PadInUse
            ? action switch { "Interact" => "X", "Aim" => "LT", "Cast" => "RT", "Lantern" => "D-pad up", "Next" => "RB", "Run" => "L3", "Jump" => "A", "Dodge" => "B", "Skip" => "View", "Move" => "Left stick", "Look" => "Right stick", "Confirm" => "A", _ => action }
            : action switch { "Interact" => "E", "Aim" => "Right mouse", "Cast" => "Left mouse", "Lantern" => "F", "Next" => "Q", "Run" => "Shift", "Jump" => "Space", "Dodge" => "Ctrl", "Skip" => "Tab", "Move" => "W A S D", "Look" => "Mouse", "Confirm" => "Enter", _ => action };
    }
}
