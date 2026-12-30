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

    public static string[] Chapter5HeadingLines()
    {
        return
        [
            "The garden heart turns toward a distant rhythm. A new heading writes itself in brass: the Clockwork Foundry.",
            "Orin: “The old network left a cost in every realm. We can learn what happened before we touch its machinery.”",
            "The Glass Garden milestone rests here. The Lantern, Bramble, Orin, and Vesper are ready for the next realm."
        ];
    }

    public static bool HeadingLocksOnUse(bool alreadyRead)
    {
        return alreadyRead;
    }

    public static bool CanReadChapter5Heading(bool gardenHeartComplete)
    {
        return gardenHeartComplete;
    }

    public static string HeadingPrompt(bool alreadyRead)
    {
        return alreadyRead
            ? "Lock in the Clockwork Foundry heading"
            : "Read the Clockwork Foundry heading";
    }

    public static bool ShouldEnterChapter5AfterHeading(bool headingLocked, bool chapter4Verify)
    {
        return ChapterLaunch.ShouldEnterChapter5AfterHeading(headingLocked, chapter4Verify);
    }
}