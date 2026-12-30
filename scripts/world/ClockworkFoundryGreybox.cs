using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Root of the Chapter 5 greybox. Arms the Chapter 5 verify watchdog when requested.
/// </summary>
public partial class ClockworkFoundryGreybox : Node3D
{
    public override void _Ready()
    {
        InputActions.EnsureDefaults();
        GD.Print("The Unbinding — Chapter 5 greybox: The Clockwork Foundry");
        StartVerifyWatchdog();
    }

    private void StartVerifyWatchdog()
    {
        if (!ChapterLaunch.IsChapter5VerifyRequested(OS.GetEnvironment))
        {
            return;
        }

        var seconds = VerifyOptions.ParseTimeoutSeconds(OS.GetEnvironment("UNBINDING_VERIFY_TIMEOUT"));
        GetTree().CreateTimer(seconds, processAlways: true).Timeout += () =>
        {
            GD.PrintErr($"The Unbinding: Chapter 5 verify timed out after {seconds:0} seconds without finishing.");
            GetTree().Quit(VerifyOptions.TimeoutExitCode);
        };
        GD.Print($"The Unbinding: Chapter 5 verify watchdog armed for {seconds:0} seconds.");
    }
}