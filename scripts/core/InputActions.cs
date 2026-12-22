using Godot;

namespace TheUnbinding.Core;

/// <summary>
/// Ensures the greybox movement actions exist even if project.godot is edited by hand.
/// </summary>
public static class InputActions
{
    public static void EnsureDefaults()
    {
        AddKey("move_forward", Key.W, Key.Up);
        AddKey("move_back", Key.S, Key.Down);
        AddKey("move_left", Key.A, Key.Left);
        AddKey("move_right", Key.D, Key.Right);
        AddKey("jump", Key.Space);
        AddKey("sprint", Key.Shift);
    }

    private static void AddKey(string action, params Key[] keys)
    {
        if (!InputMap.HasAction(action))
        {
            InputMap.AddAction(action, 0.2f);
        }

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
}
