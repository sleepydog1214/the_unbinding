using System;

namespace TheUnbinding.Core;

/// <summary>
/// How later chapters can start: from the previous heading, a direct scene, or a launch flag.
/// Chapter 1 headless verify never leaves the Sky-Port greybox.
/// Chapter 2 headless verify never leaves the Sunken Library greybox.
/// Later chapters hand off to the next one only in normal play or a dedicated handoff verify.
/// </summary>
public static class ChapterLaunch
{
    public const string Chapter1ScenePath = "res://scenes/chapter_01/sky_port_greybox.tscn";
    public const string Chapter2ScenePath = "res://scenes/chapter_02/sunken_library_greybox.tscn";
    public const string Chapter3ScenePath = "res://scenes/chapter_03/twilight_bazaar_greybox.tscn";
    public const string Chapter4ScenePath = "res://scenes/chapter_04/glass_garden_greybox.tscn";
    public const string Chapter5ScenePath = "res://scenes/chapter_05/clockwork_foundry_greybox.tscn";
    public const string Chapter6ScenePath = "res://scenes/chapter_06/mirror_coast_greybox.tscn";
    public const string Chapter7ScenePath = "res://scenes/chapter_07/tollstone_greybox.tscn";
    public const string Chapter8ScenePath = "res://scenes/chapter_08/gilded_anchorage_greybox.tscn";
    public const string Chapter2EnvVar = "UNBINDING_CHAPTER2";
    public const string Chapter2StartEnvVar = "UNBINDING_START_CH2";
    public const string Chapter3EnvVar = "UNBINDING_CHAPTER3";
    public const string Chapter3StartEnvVar = "UNBINDING_START_CH3";
    public const string ChapterSelectEnvVar = "UNBINDING_CHAPTER";
    public const string Chapter2VerifyEnvVar = "UNBINDING_VERIFY_CH2";
    public const string Chapter2ChoiceEnvVar = "UNBINDING_VERIFY_CH2_CHOICE";
    public const string Chapter2HintEnvVar = "UNBINDING_VERIFY_CH2_HINT";
    public const string Chapter3VerifyEnvVar = "UNBINDING_VERIFY_CH3";
    public const string Chapter3ToChapter4VerifyEnvVar = "UNBINDING_VERIFY_CH3_TO_CH4";
    public const string Chapter3ChoiceEnvVar = "UNBINDING_VERIFY_CH3_CHOICE";
    public const string Chapter3HintEnvVar = "UNBINDING_VERIFY_CH3_HINT";
    public const string Chapter4VerifyEnvVar = "UNBINDING_VERIFY_CH4";
    public const string Chapter4HintEnvVar = "UNBINDING_VERIFY_CH4_HINT";
    public const string Chapter4ToChapter5VerifyEnvVar = "UNBINDING_VERIFY_CH4_TO_CH5";
    public const string Chapter5VerifyEnvVar = "UNBINDING_VERIFY_CH5";
    public const string Chapter5HintEnvVar = "UNBINDING_VERIFY_CH5_HINT";
    public const string Chapter5ToChapter6VerifyEnvVar = "UNBINDING_VERIFY_CH5_TO_CH6";
    public const string Chapter6VerifyEnvVar = "UNBINDING_VERIFY_CH6";
    public const string Chapter6HintEnvVar = "UNBINDING_VERIFY_CH6_HINT";
    public const string Chapter6ToChapter7VerifyEnvVar = "UNBINDING_VERIFY_CH6_TO_CH7";
    public const string Chapter7VerifyEnvVar = "UNBINDING_VERIFY_CH7";
    public const string Chapter7ChoiceEnvVar = "UNBINDING_VERIFY_CH7_CHOICE";
    public const string Chapter7HintEnvVar = "UNBINDING_VERIFY_CH7_HINT";
    public const string Chapter7ToChapter8VerifyEnvVar = "UNBINDING_VERIFY_CH7_TO_CH8";
    public const string Chapter8VerifyEnvVar = "UNBINDING_VERIFY_CH8";
    public const string Chapter8ChoiceEnvVar = "UNBINDING_VERIFY_CH8_CHOICE";
    public const string Chapter8HintEnvVar = "UNBINDING_VERIFY_CH8_HINT";
    public const int DefaultChapter2Choice = 1;
    public const int DefaultChapter2Hint = 0;
    public const int DefaultChapter3Choice = 1;
    public const int DefaultChapter3Hint = 0;
    public const int DefaultChapter7Choice = 1;
    public const int DefaultChapter8Choice = 1;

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

    public static bool WantsChapter3(Func<string, string?> getEnv)
    {
        if (getEnv(Chapter3EnvVar) == "1" || getEnv(Chapter3StartEnvVar) == "1")
        {
            return true;
        }

        if (string.Equals(getEnv(ChapterSelectEnvVar), "3", StringComparison.Ordinal))
        {
            return true;
        }

        return IsChapter3VerifyRequested(getEnv);
    }

    public static bool IsChapter2VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter2VerifyEnvVar) == "1";
    }

    public static bool IsChapter3VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter3VerifyEnvVar) == "1" || IsChapter3ToChapter4VerifyRequested(getEnv);
    }

    public static bool IsChapter3ToChapter4VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter3ToChapter4VerifyEnvVar) == "1";
    }

    public static bool IsChapter4VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter4VerifyEnvVar) == "1"
            || IsChapter3ToChapter4VerifyRequested(getEnv)
            || IsChapter4ToChapter5VerifyRequested(getEnv);
    }

    public static bool IsChapter4ToChapter5VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter4ToChapter5VerifyEnvVar) == "1";
    }

    public static bool IsChapter5VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter5VerifyEnvVar) == "1"
            || IsChapter4ToChapter5VerifyRequested(getEnv)
            || IsChapter5ToChapter6VerifyRequested(getEnv);
    }

    public static bool IsChapter5ToChapter6VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter5ToChapter6VerifyEnvVar) == "1";
    }

    public static bool IsChapter6VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter6VerifyEnvVar) == "1"
            || IsChapter5ToChapter6VerifyRequested(getEnv)
            || IsChapter6ToChapter7VerifyRequested(getEnv);
    }

    public static bool IsChapter6ToChapter7VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter6ToChapter7VerifyEnvVar) == "1";
    }

    public static bool IsChapter7VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter7VerifyEnvVar) == "1"
            || IsChapter6ToChapter7VerifyRequested(getEnv)
            || IsChapter7ToChapter8VerifyRequested(getEnv);
    }

    public static bool IsChapter7ToChapter8VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter7ToChapter8VerifyEnvVar) == "1";
    }

    public static bool IsChapter8VerifyRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter8VerifyEnvVar) == "1" || IsChapter7ToChapter8VerifyRequested(getEnv);
    }

    public static bool IsChapter8HintRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter8HintEnvVar) == "1";
    }

    public static bool IsChapter7HintRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter7HintEnvVar) == "1";
    }

    public static bool IsChapter6HintRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter6HintEnvVar) == "1";
    }

    public static bool IsChapter5HintRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter5HintEnvVar) == "1";
    }


    public static bool IsChapter4HintRequested(Func<string, string?> getEnv)
    {
        return getEnv(Chapter4HintEnvVar) == "1";
    }

    /// <summary>
    /// Direct Chapter 2 launch from the default Chapter 1 main scene.
    /// Chapter 1 verify flags win so the 14 Scene 1–5 regression cases stay on the Sky-Port.
    /// Chapter 3 launch flags win over Chapter 2 so a later-chapter request is honoured.
    /// </summary>
    public static bool ShouldLaunchChapter2FromMain(Func<string, string?> getEnv)
    {
        return WantsChapter2(getEnv) && !WantsChapter3(getEnv) && !VerifyOptions.IsEnabled(getEnv);
    }

    /// <summary>
    /// Direct Chapter 3 launch from the default Chapter 1 main scene.
    /// Chapter 1 verify flags win so the Sky-Port regression cases stay put.
    /// </summary>
    public static bool ShouldLaunchChapter3FromMain(Func<string, string?> getEnv)
    {
        return WantsChapter3(getEnv) && !VerifyOptions.IsEnabled(getEnv);
    }

    public static bool CommandLineWantsChapter2(string[]? args)
    {
        return CommandLineHasFlag(args, "--chapter2", "--chapter-2");
    }

    public static bool CommandLineWantsChapter3(string[]? args)
    {
        return CommandLineHasFlag(args, "--chapter3", "--chapter-3");
    }

    public static bool ShouldLaunchChapter2FromMain(Func<string, string?> getEnv, string[]? args)
    {
        if (VerifyOptions.IsEnabled(getEnv) || ShouldLaunchChapter3FromMain(getEnv, args))
        {
            return false;
        }

        return WantsChapter2(getEnv) || CommandLineWantsChapter2(args);
    }

    public static bool ShouldLaunchChapter3FromMain(Func<string, string?> getEnv, string[]? args)
    {
        if (VerifyOptions.IsEnabled(getEnv))
        {
            return false;
        }

        return WantsChapter3(getEnv) || CommandLineWantsChapter3(args);
    }


    /// <summary>
    /// Normal play enters Chapter 2 after the distress beacon is locked.
    /// Scene 5 verify still ends Chapter 1 on the quiet deck.
    /// </summary>
    public static bool ShouldEnterChapter2AfterBeacon(bool beaconLocked, bool scene5Verify)
    {
        return beaconLocked && !scene5Verify;
    }

    /// <summary>
    /// Normal play enters Chapter 3 after the Twilight heading is locked.
    /// Chapter 2 verify still ends on the library waystone.
    /// </summary>
    public static bool ShouldEnterChapter3AfterHeading(bool headingLocked, bool chapter2Verify)
    {
        return headingLocked && !chapter2Verify;
    }

    /// <summary>
    /// Normal play enters Chapter 4 after the Glass Garden heading is locked.
    /// Chapter 3 verify still ends on the Twilight Bazaar signal arch.
    /// </summary>
    public static bool ShouldEnterChapter4AfterHeading(bool headingLocked, bool chapter3Verify)
    {
        return headingLocked && !chapter3Verify;
    }

    /// <summary>
    /// Normal play enters Chapter 5 after the Clockwork Foundry heading is locked.
    /// Chapter 4 verify still ends in the Glass Garden unless the dedicated handoff verify is requested.
    /// </summary>
    public static bool ShouldEnterChapter5AfterHeading(bool headingLocked, bool chapter4Verify)
    {
        return headingLocked && !chapter4Verify;
    }

    /// <summary>
    /// Normal play enters Chapter 6 after the Mirror Coast heading is locked.
    /// Chapter 5 verify stays at the Foundry unless the dedicated handoff verify is requested.
    /// </summary>
    public static bool ShouldEnterChapter6AfterHeading(bool headingLocked, bool chapter5Verify)
    {
        return headingLocked && !chapter5Verify;
    }

    /// <summary>
    /// Normal play enters Chapter 7 after the Tollstone heading is locked.
    /// Chapter 6 verify stays on the Mirror Coast unless the dedicated handoff verify is requested.
    /// </summary>
    public static bool ShouldEnterChapter7AfterHeading(bool headingLocked, bool chapter6Verify)
    {
        return headingLocked && !chapter6Verify;
    }

    public static int ParseChapter7Choice(string? raw)
    {
        return ParseClampedInt(raw, DefaultChapter7Choice, 0, 2);
    }

    /// <summary>
    /// Normal play enters Chapter 8 once the crew boards the toll-barge.
    /// Chapter 7 verify stays on the Tollstone unless the dedicated handoff verify is requested.
    /// </summary>
    public static bool ShouldEnterChapter8AfterBarge(bool bargeBoarded, bool chapter7Verify)
    {
        return bargeBoarded && !chapter7Verify;
    }

    public static int ParseChapter8Choice(string? raw)
    {
        return ParseClampedInt(raw, DefaultChapter8Choice, 0, 2);
    }

    public static int ParseChapter2Choice(string? raw)
    {
        return ParseClampedInt(raw, DefaultChapter2Choice, 0, 2);
    }

    public static int ParseChapter2Hint(string? raw)
    {
        return ParseClampedInt(raw, DefaultChapter2Hint, 0, 1);
    }

    public static int ParseChapter3Choice(string? raw)
    {
        return ParseClampedInt(raw, DefaultChapter3Choice, 0, 2);
    }

    public static int ParseChapter3Hint(string? raw)
    {
        return ParseClampedInt(raw, DefaultChapter3Hint, 0, 1);
    }

    private static bool CommandLineHasFlag(string[]? args, string shortFlag, string dashedFlag)
    {
        if (args == null)
        {
            return false;
        }

        foreach (var arg in args)
        {
            if (string.Equals(arg, shortFlag, StringComparison.OrdinalIgnoreCase)
                || string.Equals(arg, dashedFlag, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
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
