using System;

namespace TheUnbinding.Core;

/// <summary>
/// How Chapter 2 can start: from Chapter 1’s locked beacon, a direct scene, or a launch flag.
/// Chapter 1 headless verify never leaves the Sky-Port greybox.
/// </summary>
public static class ChapterLaunch
{
    public const string Chapter1ScenePath = "res://scenes/chapter_01/sky_port_greybox.tscn";
    public const string Chapter2ScenePath = "res://scenes/chapter_02/sunken_library_greybox.tscn";
    public const string Chapter2EnvVar = "UNBINDING_CHAPTER2";
    public const string Chapter2StartEnvVar = "UNBINDING_START_CH2";
    public const string ChapterSelectEnvVar = "UNBINDING_CHAPTER";
    public const string Chapter2VerifyEnvVar = "UNBINDING_VERIFY_CH2";
    public const string Chapter2ChoiceEnvVar = "UNBINDING_VERIFY_CH2_CHOICE";
    public const string Chapter2HintEnvVar = "UNBINDING_VERIFY_CH2_HINT";
    public const int DefaultChapter2Choice = 1;
    public const int DefaultChapter2Hint = 0;

    public static bool WantsChapter2(Func<string, string?> getEnv)
    {
        if (getEnv(Chapter2EnvVar) == "1" || getEnv(Chapter2StartEnvVar) == "1")
        {
            return true;
        }

        if (string.Equals(getEnv(ChapterSelectEnvVar), "2", StringComparison.Ordinal))
        {
            return true;
        }

        return IsChapter2VerifyRequested(getEnv);
    }

    public static bool IsChapter2VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter2VerifyEnvVar) == "1";
    }

    /// <summary>
    /// Direct Chapter 2 launch from the default Chapter 1 main scene.
    /// Chapter 1 verify flags win so the 14 Scene 1–5 regression cases stay on the Sky-Port.
    /// </summary>
    public static bool ShouldLaunchChapter2FromMain(Func<string, string?> getEnv)
    {
        return WantsChapter2(getEnv) && !VerifyOptions.IsEnabled(getEnv);
    }

    public static bool CommandLineWantsChapter2(string[]? args)
    {
        if (args == null)
        {
            return false;
        }

        foreach (var arg in args)
        {
            if (string.Equals(arg, "--chapter2", StringComparison.OrdinalIgnoreCase)
                || string.Equals(arg, "--chapter-2", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    public static bool ShouldLaunchChapter2FromMain(Func<string, string?> getEnv, string[]? args)
    {
        if (VerifyOptions.IsEnabled(getEnv))
        {
            return false;
        }

        return WantsChapter2(getEnv) || CommandLineWantsChapter2(args);
    }

    /// <summary>
    /// Normal play enters Chapter 2 after the distress beacon is locked.
    /// Scene 5 verify still ends Chapter 1 on the quiet deck.
    /// </summary>
    public static bool ShouldEnterChapter2AfterBeacon(bool beaconLocked, bool scene5Verify)
    {
        return beaconLocked && !scene5Verify;
    }

    public static int ParseChapter2Choice(string? raw)
    {
        return ParseClampedInt(raw, DefaultChapter2Choice, 0, 2);
    }

    public static int ParseChapter2Hint(string? raw)
    {
        return ParseClampedInt(raw, DefaultChapter2Hint, 0, 1);
    }

    private static int ParseClampedInt(string? raw, int fallback, int min, int max)
    {
        if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var value))
        {
            return Math.Clamp(value, min, max);
        }

        return fallback;
    }
}
