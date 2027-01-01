using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Root of the Chapter 6 greybox. Arms the Chapter 6 verify watchdog when requested.
/// </summary>
public partial class MirrorCoastGreybox : Node3D
{
    public override void _Ready()
    {
        InputActions.EnsureDefaults();
        GD.Print("The Unbinding — Chapter 6 greybox: The Mirror Coast");
        StartVerifyWatchdog();
    }

    private void StartVerifyWatchdog()
    {
        if (!ChapterLaunch.IsChapter6VerifyRequested(OS.GetEnvironment))
        {
            return;
        }

        var seconds = VerifyOptions.ParseTimeoutSeconds(OS.GetEnvironment("UNBINDING_VERIFY_TIMEOUT"));
        GetTree().CreateTimer(seconds, processAlways: true).Timeout += () =>
        {
            GD.PrintErr($"The Unbinding: Chapter 6 verify timed out after {seconds:0} seconds without finishing.");
            GetTree().Quit(VerifyOptions.TimeoutExitCode);
        };
        GD.Print($"The Unbinding: Chapter 6 verify watchdog armed for {seconds:0} seconds.");
    }
}