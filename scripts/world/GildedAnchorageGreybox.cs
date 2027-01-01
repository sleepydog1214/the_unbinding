using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Root of the Chapter 8 greybox. Arms the Chapter 8 verify watchdog when requested.
/// </summary>
public partial class GildedAnchorageGreybox : Node3D
{
    public override void _Ready()
    {
        InputActions.EnsureDefaults();
        GD.Print("The Unbinding — Chapter 8 greybox: The Drift Breakout");
        StartVerifyWatchdog();
    }

    private void StartVerifyWatchdog()
    {
        if (!ChapterLaunch.IsChapter8VerifyRequested(OS.GetEnvironment))
        {
            return;
        }

        var seconds = VerifyOptions.ParseTimeoutSeconds(OS.GetEnvironment("UNBINDING_VERIFY_TIMEOUT"));
        var tree = GetTree();
        tree.CreateTimer(seconds, processAlways: true).Timeout += () =>
        {
            if (!IsInstanceValid(this) || !IsInsideTree())
            {
                return;
            }

            GD.PrintErr($"The Unbinding: Chapter 8 verify timed out after {seconds:0} seconds without finishing.");
            tree.Quit(VerifyOptions.TimeoutExitCode);
        };
        GD.Print($"The Unbinding: Chapter 8 verify watchdog armed for {seconds:0} seconds.");
    }
}
