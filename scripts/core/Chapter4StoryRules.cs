using System;

namespace TheUnbinding.Core;

public static class Chapter4StoryRules
{
    public static string ArrivalText =>
        "The Lantern settles beneath the Glass Garden canopy. Three quiet pulses wait at the garden heart.";

    public static string ExploreText =>
        "Walk the garden path to the heart. Touch it three times, at your own pace, to wake the quiet mechanism.";

    public static string MechanismPrompt(int progress)
    {
        return Math.Clamp(progress, 0, Chapter4Mechanism.RequiredBeats) >= Chapter4Mechanism.RequiredBeats
            ? "Listen to the settled garden heart"
            : "Touch the garden heart";
    }

    public static string MechanismFeedback(int progress)
    {
        return Math.Clamp(progress, 0, Chapter4Mechanism.RequiredBeats) switch
        {
            1 => "A soft green pulse answers. The heart is listening.",
            2 => "A second pulse answers. The glass leaves turn toward the light.",
            >= Chapter4Mechanism.RequiredBeats => CompletionFeedback,
            _ => "The garden heart is quiet."
        };
    }

    public static string MechanismHint(int progress)
    {
        var heard = Math.Clamp(progress, 0, Chapter4Mechanism.RequiredBeats);
        return $"Hint: the garden heart needs three gentle touches. It answers one quiet pulse at a time ({heard}/3 heard); there is no hurry.";
    }

    public static string CompletionFeedback =>
        "The third pulse travels through the garden. The glass canopy blooms, and the mechanism rests in harmony.";

    public static bool MechanismHasFailState => false;

    public static bool OptionalHintAdvancesMechanism => false;
}