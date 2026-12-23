using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Root of the Chapter 3 greybox scene. Arms the Chapter 3 verify watchdog when asked.
/// </summary>
public partial class TwilightBazaarGreybox : Node3D
{
    public override void _Ready()
    {
        InputActions.EnsureDefaults();
        GD.Print("The Unbinding — Chapter 3 greybox: The Twilight Bazaar");
        StartVerifyWatchdog();
    }

    /// <summary>
    /// In headless Chapter 3 verify runs, quit with exit code 2 if the director has not
    /// finished in time. Normal play is unaffected.
    /// </summary>
    private void StartVerifyWatchdog()
    {
        if (!ChapterLaunch.IsChapter3VerifyRequested(OS.GetEnvironment))
        {
            return;
        }

        var seconds = VerifyOptions.ParseTimeoutSeconds(OS.GetEnvironment("UNBINDING_VERIFY_TIMEOUT"));
        GetTree().CreateTimer(seconds, processAlways: true).Timeout += () =>
        {
            GD.PrintErr($"The Unbinding: Chapter 3 verify timed out after {seconds:0} seconds without finishing.");
            GetTree().Quit(VerifyOptions.TimeoutExitCode);
        };
        GD.Print($"The Unbinding: Chapter 3 verify watchdog armed for {seconds:0} seconds.");
    }
}
