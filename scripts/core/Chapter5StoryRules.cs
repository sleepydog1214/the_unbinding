namespace TheUnbinding.Core;

public static class Chapter5StoryRules
{
    public static string ArrivalText =>
        "The Lantern settles beside the Clockwork Foundry. A quiet ledger and three patient mechanisms wait inside.";

    public static string ExploreText =>
        "Follow the brass walkway. Read the old-network ledger first, then divert steam before releasing the flywheel.";

    public static string LedgerFeedback =>
        "The ledger records the old network’s cost: every realm’s light was drawn from another place. The foundry can be opened without repeating that harm.";

    public static string SteamPrompt => "Divert steam to the quiet return pipe";

    public static string SteamNeedsLedgerFeedback =>
        "The valve stays still. Read the ledger first to understand where the old network sent its steam.";

    public static string SteamDivertedFeedback =>
        "The steam turns into the quiet return pipe. The foundry settles, and the flywheel is safe to release.";

    public static string FlywheelPrompt => "Release the settled flywheel";

    public static string FlywheelNeedsSteamFeedback =>
        "The flywheel waits without resisting. Divert the steam to the quiet return pipe first.";

    public static string CompletionFeedback =>
        "The flywheel turns freely. The foundry’s old network rests without drawing power from another realm.";

    public static string MechanismHint(Chapter5Mechanism mechanism)
    {
        if (!mechanism.LedgerRead)
        {
            return "Hint: begin with the ledger. It explains why the foundry’s steam must be handled differently.";
        }

        if (!mechanism.SteamDiverted)
        {
            return "Hint: after reading the ledger, turn the steam valve toward the quiet return pipe.";
        }

        return mechanism.IsComplete
            ? "Hint: the flywheel is already released; the foundry milestone is complete."
            : "Hint: the steam is safe. You can now release the flywheel.";
    }

    public static bool MechanismHasFailState => false;

    public static bool OptionalHintAdvancesMechanism => false;

    public static string[] Chapter6HeadingLines()
    {
        return
        [
            "The released flywheel turns toward the coast. A new heading writes itself in brass: the Mirror Coast.",
            "Vesper: “The shore keeps its own rhythm. We can follow the reflected light without forcing the tide.”",
            "The Clockwork Foundry milestone rests here. The Lantern, Bramble, Orin, and Vesper are ready for the next realm."
        ];
    }

    public static bool CanReadChapter6Heading(bool foundryComplete)
    {
        return foundryComplete;
    }

    public static string Chapter6HeadingPrompt(bool alreadyRead)
    {
        return alreadyRead
            ? "Lock in the Mirror Coast heading"
            : "Read the Mirror Coast heading";
    }

    public static bool ShouldEnterChapter6AfterHeading(bool headingLocked, bool chapter5Verify)
    {
        return ChapterLaunch.ShouldEnterChapter6AfterHeading(headingLocked, chapter5Verify);
    }
}