using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Root of the Chapter 1 greybox scene. Keeps a spawn point for later companion and dialogue work.
/// </summary>
public partial class SkyPortGreybox : Node3D
{
    public override void _Ready()
    {
        InputActions.EnsureDefaults();
        GD.Print("The Unbinding — Chapter 1 greybox: Sky-Port Escape");
        PrintControlBindings();
    }

    private void PrintControlBindings()
    {
        string[] actions =
        [
            "move_forward", "move_back", "move_left", "move_right",
            "jump", "sprint", "interact", "confirm",
            "look_left", "look_right", "look_up", "look_down"
        ];

        foreach (var action in actions)
        {
            if (!InputMap.HasAction(action))
            {
                GD.PrintErr($"The Unbinding: missing input action '{action}'.");
                continue;
            }

            var events = InputMap.ActionGetEvents(action);
            GD.Print($"The Unbinding: action '{action}' deadzone={InputMap.ActionGetDeadzone(action):0.00} events={events.Count}");
        }

        var plaque = GetTree().GetFirstNodeInGroup("interactable");
        GD.Print(plaque != null
            ? $"The Unbinding: interactable ready ({plaque.Name})."
            : "The Unbinding: no interactable found.");
    }
}
