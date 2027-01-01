using System;

namespace TheUnbinding.Core;

/// <summary>
/// Chapter 7, the Syndicate Ambush. Captain Vane returns at the Tollstone waystation, takes
/// The Lantern, and leaves the crew adrift. Every voice continues, the repel cannot fail,
/// and the marooned mechanism never resets.
/// </summary>
public static class Chapter7StoryRules
{
    public enum VaneChoice
    {
        DashingSwashbuckler = 0,
        CuriousExplorer = 1,
        DirectPragmatic = 2
    }

    public const string ChoicePrompt = "Answer Vane. Every choice keeps the crew together on the Tollstone.";

    public const string CuriousJournalNote =
        "Journal: Vane steers by a cracked astrolabe shard. Every gate The Lantern opens leaves a wake the shard can follow.";

    public static readonly string[] ChoiceLabels =
    [
        "Dashing Swashbuckler  —  “Captain Vane! You crossed six realms just to say hello?”",
        "Curious Explorer  —  “How does the Syndicate follow a ship that slips between realms?”",
        "Direct & Pragmatic  —  “Say what you want, Vane, then get off our mooring.”"
    ];

    public static readonly string[] AnchorNames = ["Bow anchor", "Keel anchor", "Stern anchor"];

    public static string ArrivalText =>
        "The Lantern ties up at the Tollstone, the old toll-light at the edge of the Drift. Gold sails show in the fog.";

    public static string[] HailLines()
    {
        return
        [
            "A gilded skiff slides out of the fog and hooks the far rail. Its captain does not bother to hide.",
            "“Wayfarer! Six realms of gate wakes, and every one of them led me here. You kept my compass key warm.”"
        ];
    }

    public static string HailSpeaker(int lineIndex)
    {
        return lineIndex == 0 ? "The Tollstone" : "Captain Vane";
    }

    public static VaneChoice ClampChoice(int index)
    {
        return (VaneChoice)Math.Clamp(index, 0, 2);
    }

    public static bool ChoiceContinues(VaneChoice choice)
    {
        return choice is VaneChoice.DashingSwashbuckler
            or VaneChoice.CuriousExplorer
            or VaneChoice.DirectPragmatic;
    }

    public static bool ChoiceAddsJournal(VaneChoice choice)
    {
        return choice == VaneChoice.CuriousExplorer;
    }

    public static string[] ResultLines(VaneChoice choice)
    {
        return choice switch
        {
            VaneChoice.DashingSwashbuckler =>
            [
                "“Captain Vane! You crossed six realms just to say hello?”",
                "Vane sweeps a bow. “Only to collect. Boarders, mind your manners with the duelist.”",
                "Three Syndicate boarders drop onto the Tollstone deck. Vesper is already smiling."
            ],
            VaneChoice.CuriousExplorer =>
            [
                "“How does the Syndicate follow a ship that slips between realms?”",
                "Vane taps a cracked brass shard on a belt chain. “Every gate you open leaves a wake. I read wakes.”",
                "Three Syndicate boarders drop onto the Tollstone deck while Vane talks."
            ],
            _ =>
            [
                "“Say what you want, Vane, then get off our mooring.”",
                "“The Lantern,” Vane says. “I will take it with or without your blessing.”",
                "Three Syndicate boarders drop onto the Tollstone deck. Vesper steps forward."
            ]
        };
    }

    public static string ResultSpeaker(VaneChoice choice, int lineIndex)
    {
        return lineIndex switch
        {
            0 => "Captain",
            1 => "Captain Vane",
            _ => "The Tollstone"
        };
    }

    public static string RepelPrompt => "Back Vesper’s flourish";

    public static string RepelText =>
        "Syndicate boarders are on the deck. Stand with Vesper and press once to send them back to Vane’s skiff.";

    public static string RepelFeedback(VaneChoice? choice)
    {
        return choice == VaneChoice.DashingSwashbuckler
            ? "Vesper twirls a blade and bows. The boarders tumble harmlessly into the skiff’s drift nets."
            : "Vesper steps in and Bramble’s pulse-shield hums. The boarders float safely back onto Vane’s skiff.";
    }

    public static bool RepelHasFailState => false;

    public static bool RepelTakesOnePress => true;

    public static string AmbushText =>
        "While the crew drives off the boarders, Vane’s snare chain bites The Lantern’s bow. The skiff tows her into the fog, and the Tollstone’s moorings snap.";

    public static bool VaneTakesTheLantern => true;

    public static bool CrewStaysTogether => true;

    public static string MaroonedText =>
        "The Lantern is gone and the Tollstone drifts. Read the drift log, set the three drift anchors, then light the distress beacon.";

    public static string DriftLogFeedback =>
        "The drift log explains the Tollstone’s three drift anchors. Set them in any order to stop the spin, then the old beacon can be lit safely.";

    public static string AnchorPrompt(int index, bool set)
    {
        var name = AnchorNames[Math.Clamp(index, 0, AnchorCount - 1)];
        return set ? $"{name} is holding" : $"Set the {name.ToLowerInvariant()}";
    }

    public static string AnchorFeedback(int anchorsSet)
    {
        return anchorsSet switch
        {
            1 => "One anchor bites into the Drift current. The Tollstone’s spin slows.",
            2 => "Two anchors hold. The deck steadies, and the fog stops wheeling past the rail.",
            >= Chapter7Mechanism.AnchorCount => "All three anchors hold. The Tollstone rests in the current, steady enough to light the beacon.",
            _ => "The anchor waits for the drift log’s guidance."
        };
    }

    public static string AnchorNeedsLogFeedback =>
        "The anchor chain is tangled with old toll markers. Read the drift log first to learn how the anchors set.";

    public static string AnchorAlreadySetFeedback => "This anchor is already holding. Try another one.";

    public static string BeaconPrompt => "Light the Tollstone distress beacon";

    public static string BeaconNeedsAnchorsFeedback(int anchorsSet)
    {
        return $"The beacon gutters while the Tollstone spins. Set all three drift anchors first ({anchorsSet}/{AnchorCount}).";
    }

    public static string CompletionFeedback =>
        "The distress beacon blazes gold through the Drift. Somewhere out there The Lantern can still see it, and so can anyone willing to help.";

    public static string CompletionJournalNote =>
        "Chapter 7: Vane has The Lantern. The crew is marooned on the Tollstone, but the distress beacon burns, and something in the Drift has answered.";

    public static string MechanismHint(Chapter7Mechanism mechanism)
    {
        if (!mechanism.DriftLogRead)
        {
            return "Hint: start with the drift log by the toll-light. It explains the three drift anchors.";
        }

        if (!mechanism.AnchorsHolding)
        {
            return $"Hint: set each drift anchor once, in any order ({mechanism.AnchorsSet}/{AnchorCount}).";
        }

        return mechanism.IsComplete
            ? "Hint: the beacon is already burning. The Tollstone milestone is complete."
            : "Hint: the anchors hold. Light the distress beacon at the top of the toll-light.";
    }

    public static bool MechanismHasFailState => false;

    public static bool OptionalHintAdvancesMechanism => false;

    public static bool Chapter8StartsFromBeacon => true;

    public static string TollBargeWaitsFeedback =>
        "A shape rocks under the stern rail, but it is too dark to see. Light the distress beacon first.";

    public static string[] TollBargeLines()
    {
        return
        [
            "The beacon’s light finds an old Wayfarer toll-barge chained under the stern rail, its hull still sound.",
            "Vesper: “The current runs toward the gold lanterns. Vane keeps an anchorage out there. So does The Lantern.”",
            "The Tollstone milestone rests here. Bramble, Orin, and Vesper are ready to take the barge into the Drift."
        ];
    }

    public static bool CanBoardTollBarge(bool beaconLit)
    {
        return beaconLit;
    }

    public static string TollBargePrompt(bool alreadyRead)
    {
        return alreadyRead
            ? "Cast off in the toll-barge"
            : "Look over the toll-barge";
    }

    public static bool ShouldEnterChapter8AfterBarge(bool bargeBoarded, bool chapter7Verify)
    {
        return ChapterLaunch.ShouldEnterChapter8AfterBarge(bargeBoarded, chapter7Verify);
    }

    private const int AnchorCount = Chapter7Mechanism.AnchorCount;
}
