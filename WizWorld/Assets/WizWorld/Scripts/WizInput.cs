using UnityEngine;
using UnityEngine.InputSystem;

namespace WizWorld
{
    /// <summary>
    /// The one place that reads the keyboard and gamepad.
    /// Change a key here and it changes everywhere.
    /// </summary>
    public static class WizInput
    {
        /// <summary>-1 is left, +1 is right, 0 is standing still.</summary>
        public static float Move
        {
            get
            {
                float move = 0f;
                Keyboard keys = Keyboard.current;
                if (keys != null)
                {
                    if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) move -= 1f;
                    if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) move += 1f;
                }

                Gamepad pad = Gamepad.current;
                if (pad != null)
                {
                    float stick = pad.leftStick.ReadValue().x;
                    if (Mathf.Abs(stick) > 0.2f) move += stick;
                }

                return Mathf.Clamp(move, -1f, 1f);
            }
        }

        public static bool JumpPressed
        {
            get
            {
                Keyboard keys = Keyboard.current;
                Gamepad pad = Gamepad.current;
                return (keys != null && (keys.spaceKey.wasPressedThisFrame
                                         || keys.wKey.wasPressedThisFrame
                                         || keys.upArrowKey.wasPressedThisFrame))
                    || (pad != null && pad.buttonSouth.wasPressedThisFrame);
            }
        }

        /// <summary>E: wake a stone, or start raising one.</summary>
        public static bool MagicPressed
        {
            get
            {
                Keyboard keys = Keyboard.current;
                Gamepad pad = Gamepad.current;
                return (keys != null && keys.eKey.wasPressedThisFrame)
                    || (pad != null && pad.buttonWest.wasPressedThisFrame);
            }
        }

        public static bool MagicHeld
        {
            get
            {
                Keyboard keys = Keyboard.current;
                Gamepad pad = Gamepad.current;
                return (keys != null && keys.eKey.isPressed)
                    || (pad != null && pad.buttonWest.isPressed);
            }
        }

        /// <summary>Q: choose the next stone.</summary>
        public static bool NextPressed
        {
            get
            {
                Keyboard keys = Keyboard.current;
                Gamepad pad = Gamepad.current;
                return (keys != null && keys.qKey.wasPressedThisFrame)
                    || (pad != null && pad.buttonNorth.wasPressedThisFrame);
            }
        }

        public static bool RestartPressed
        {
            get
            {
                Keyboard keys = Keyboard.current;
                Gamepad pad = Gamepad.current;
                return (keys != null && keys.rKey.wasPressedThisFrame)
                    || (pad != null && pad.startButton.wasPressedThisFrame);
            }
        }
    }
}
