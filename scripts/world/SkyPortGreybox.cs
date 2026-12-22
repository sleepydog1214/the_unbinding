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
        StartVerifyWatchdog();
    }

    /// <summary>
    /// In headless verify runs (UNBINDING_VERIFY_SCENE1..5), quit with exit code 2 if no scene
    /// director has finished the run in time, so a stalled beat fails instead of hanging forever.
    /// UNBINDING_VERIFY_TIMEOUT overrides the limit in seconds. Normal play is unaffected.
    /// </summary>
    private void StartVerifyWatchdog()
    {
        var verifying = false;
        for (var scene = 1; scene <= 5; scene++)
        {
            verifying |= OS.GetEnvironment($"UNBINDING_VERIFY_SCENE{scene}") == "1";
        }

        if (!verifying)
        {
            return;
        }

        var seconds = 300.0;
        if (double.TryParse(
                OS.GetEnvironment("UNBINDING_VERIFY_TIMEOUT"),
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out var custom)
            && custom > 0.0)
        {
            seconds = custom;
        }

        GetTree().CreateTimer(seconds, processAlways: true).Timeout += () =>
        {
            GD.PrintErr($"The Unbinding: verify timed out after {seconds:0} seconds without finishing.");
            GetTree().Quit(2);
        };
        GD.Print($"The Unbinding: verify watchdog armed for {seconds:0} seconds.");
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
