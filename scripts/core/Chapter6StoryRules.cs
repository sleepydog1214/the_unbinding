namespace TheUnbinding.Core;

public static class Chapter6StoryRules
{
    public static string ArrivalText =>
        "The Lantern finds a quiet inlet on the Mirror Coast. Tide marks and reflected paths shimmer across the shore.";

    public static string ExploreText =>
        "Read the tide marker, turn the shore mirror past its misleading reflections, then stabilize the crossing.";

    public static string TideMarkerFeedback =>
        "The tide marker traces the safe waterline and explains the mirror’s three reflections. The crossing can be opened without rushing the tide.";

    public static string MirrorPrompt(int turns)
    {
        return turns >= Chapter6Mechanism.RequiredMirrorTurns
            ? "Listen to the aligned shore mirror"
            : "Turn the shore mirror";
    }

    public static string MirrorFeedback(int turns)
    {
        return turns switch
        {
            1 => "A bright reflection points back along the shore. It is only the first misleading angle; turn the mirror again.",
            2 => "The reflection crosses the tide marks, but the path is not settled yet. One more careful turn will align it.",
            >= Chapter6Mechanism.RequiredMirrorTurns => "The mirror catches the quiet shore-light and reveals a steady path across the inlet.",
            _ => "The mirror waits for the tide marker’s guidance."
        };
    }

    public static string MirrorNeedsMarkerFeedback =>
        "The mirror shows only a shifting glare. Read the tide marker first to learn how the reflections line up.";

    public static string CrossingPrompt => "Stabilize the reflected shore crossing";

    public static string CrossingNeedsMirrorFeedback =>
        "The crossing is still a shimmer. Align the shore mirror before stabilizing the path.";

    public static string CompletionFeedback =>
        "The reflected crossing settles into a calm ribbon of light. The Mirror Coast’s path is safe, and the tide keeps its own rhythm.";

    public static string MechanismHint(Chapter6Mechanism mechanism)
    {
        if (!mechanism.TideMarkerRead)
        {
            return "Hint: begin with the tide marker. It explains the reflections and the safe waterline.";
        }

        if (!mechanism.MirrorAligned)
        {
            return $"Hint: turn the shore mirror through its reflections until it aligns ({mechanism.MirrorTurns}/{Chapter6Mechanism.RequiredMirrorTurns}).";
        }

        return mechanism.IsComplete
            ? "Hint: the reflected crossing is already stable; the coast milestone is complete."
            : "Hint: the mirror has aligned. You can now stabilize the reflected shore crossing.";
    }

    public static bool MechanismHasFailState => false;

    public static bool OptionalHintAdvancesMechanism => false;

    public static string[] Chapter7HeadingLines()
    {
        return
        [
            "The steady crossing points past the coast to a toll-light at the edge of the Drift: the Tollstone waystation.",
            "Orin: “Every Wayfarer route once paid its toll there. If the network is waking, the Tollstone will know.”",
            "The Mirror Coast milestone rests here. The Lantern, Bramble, Orin, and Vesper are ready to sail for the Drift."
        ];
    }

    public static bool CanReadChapter7Heading(bool coastComplete)
    {
        return coastComplete;
    }

    public static string Chapter7HeadingPrompt(bool alreadyRead)
    {
        return alreadyRead
            ? "Lock in the Tollstone heading"
            : "Read the Tollstone heading";
    }

    public static string Chapter7HeadingWaitsFeedback =>
        "The heading is only a faint glimmer. Stabilize the shore crossing first.";

    public static bool ShouldEnterChapter7AfterHeading(bool headingLocked, bool chapter6Verify)
    {
        return ChapterLaunch.ShouldEnterChapter7AfterHeading(headingLocked, chapter6Verify);
    }
}