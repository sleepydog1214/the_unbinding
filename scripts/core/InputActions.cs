using Godot;

namespace TheUnbinding.Core;

/// <summary>
/// Ensures movement, look, sprint, and interact actions exist with generous deadzones.
/// Keyboard, mouse, and gamepad bindings are filled in even if project.godot is edited by hand.
/// </summary>
public static class InputActions
{
    public const float StickDeadzone = 0.28f;

    public static void EnsureDefaults()
    {
        AddKey("move_forward", Key.W, Key.Up);
        AddJoyAxis("move_forward", JoyAxis.LeftY, -1f);

        AddKey("move_back", Key.S, Key.Down);
        AddJoyAxis("move_back", JoyAxis.LeftY, 1f);

        AddKey("move_left", Key.A, Key.Left);
        AddJoyAxis("move_left", JoyAxis.LeftX, -1f);

        AddKey("move_right", Key.D, Key.Right);
        AddJoyAxis("move_right", JoyAxis.LeftX, 1f);

        AddKey("jump", Key.Space);
        AddJoyButton("jump", JoyButton.A);

        // Sprint is a toggle in gameplay. Bindings stay on Shift and a single shoulder button.
        AddKey("sprint", Key.Shift);
        AddJoyButton("sprint", JoyButton.LeftShoulder);

        AddKey("interact", Key.E);
        AddJoyButton("interact", JoyButton.X);

        // One comfortable confirm for opening skip and dialogue. No double-tap or hold.
        AddKey("confirm", Key.Space, Key.Enter, Key.E);
        AddJoyButton("confirm", JoyButton.A);
        AddJoyButton("confirm", JoyButton.X);
        AddMouseButton("confirm", MouseButton.Left);

        EnsureAction("look_left");
        AddJoyAxis("look_left", JoyAxis.RightX, -1f);

        EnsureAction("look_right");
        AddJoyAxis("look_right", JoyAxis.RightX, 1f);

        EnsureAction("look_up");
        AddJoyAxis("look_up", JoyAxis.RightY, -1f);

        EnsureAction("look_down");
        AddJoyAxis("look_down", JoyAxis.RightY, 1f);
    }

    private static void EnsureAction(string action)
    {
        if (!InputMap.HasAction(action))
        {
            InputMap.AddAction(action, StickDeadzone);
            return;
        }

        InputMap.ActionSetDeadzone(action, StickDeadzone);
    }

    private static void AddKey(string action, params Key[] keys)
    {
        EnsureAction(action);

        foreach (var key in keys)
        {
            var alreadyBound = false;
            foreach (var existing in InputMap.ActionGetEvents(action))
            {
                if (existing is InputEventKey keyEvent && keyEvent.PhysicalKeycode == key)
                {
                    alreadyBound = true;
                    break;
                }
            }

            if (alreadyBound)
            {
                continue;
            }

            InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = key });
        }
    }

    private static void AddMouseButton(string action, MouseButton button)
    {
        EnsureAction(action);

        foreach (var existing in InputMap.ActionGetEvents(action))
        {
            if (existing is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == button)
            {
                return;
            }
        }

        InputMap.ActionAddEvent(action, new InputEventMouseButton { ButtonIndex = button });
    }

    private static void AddJoyButton(string action, JoyButton button)
    {
        EnsureAction(action);

        foreach (var existing in InputMap.ActionGetEvents(action))
        {
            if (existing is InputEventJoypadButton joyButton && joyButton.ButtonIndex == button)
            {
                return;
            }
        }

        InputMap.ActionAddEvent(action, new InputEventJoypadButton { ButtonIndex = button });
    }

    private static void AddJoyAxis(string action, JoyAxis axis, float axisValue)
    {
        EnsureAction(action);

        foreach (var existing in InputMap.ActionGetEvents(action))
        {
            if (existing is InputEventJoypadMotion motion
                && motion.Axis == axis
                && Mathf.Sign(motion.AxisValue) == Mathf.Sign(axisValue))
            {
                return;
            }
        }

        InputMap.ActionAddEvent(action, new InputEventJoypadMotion
        {
            Axis = axis,
            AxisValue = axisValue
        });
    }
}
