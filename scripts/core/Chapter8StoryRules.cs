using System;

namespace TheUnbinding.Core;

/// <summary>
/// Chapter 8, the Drift Breakout. The toll-barge reaches Vane's Gilded Anchorage, a tired Syndicate
/// dockhand named Marrow looks the other way, and the crew frees The Lantern and sails her out.
/// Every voice continues and nothing fails.
/// </summary>
public static class Chapter8StoryRules
{
    public enum MarrowChoice
    {
        DashingSwashbuckler = 0,
        CuriousExplorer = 1,
        DirectPragmatic = 2
    }

    public const string ChoicePrompt = "Answer Marrow. Every choice gets the crew to The Lantern.";

    public const string CuriousJournalNote =
        "Journal: Vane sailed on to report to the Syndicate council and left The Lantern under a skeleton watch. Marrow knows others who are tired of the Syndicate.";

    public static readonly string[] ChoiceLabels =
    [
        "Dashing Swashbuckler  —  “We’re here to steal back our ship. Care to watch?”",
        "Curious Explorer  —  “Where did Vane go, and why leave The Lantern so lightly guarded?”",
        "Direct & Pragmatic  —  “We need The Lantern. Will you stand aside?”"
    ];

    public static readonly string[] ClampNames = ["Bow clamp", "Midships clamp", "Stern clamp"];

    public static string ArrivalText =>
        "The toll-barge drifts out of the fog into the Gilded Anchorage. The Lantern sits at the far pier, wrapped in snare chains.";

    public static string[] MeetingLines()
    {
        return
        [
            "A Syndicate dockhand sits on a crate by the ledger stand, lantern unlit, watching the barge tie up.",
            "“You’re the Wayfarers. I’m Marrow. Vane gave me the night watch and no pay. I’m not getting up for this.”"
        ];
    }

    public static string MeetingSpeaker(int lineIndex)
    {
        return lineIndex == 0 ? "The Gilded Anchorage" : "Marrow";
    }

    public static MarrowChoice ClampChoice(int index)
    {
        return (MarrowChoice)Math.Clamp(index, 0, 2);
    }

    public static bool ChoiceContinues(MarrowChoice choice)
    {
        return choice is MarrowChoice.DashingSwashbuckler
            or MarrowChoice.CuriousExplorer
            or MarrowChoice.DirectPragmatic;
    }

    public static bool ChoiceAddsJournal(MarrowChoice choice)
    {
        return choice == MarrowChoice.CuriousExplorer;
    }

    public static string[] ResultLines(MarrowChoice choice)
    {
        return choice switch
        {
            MarrowChoice.DashingSwashbuckler =>
            [
                "“We’re here to steal back our ship. Care to watch?”",
                "Marrow laughs for the first time in a long while. “I’ll watch. The ledger says which clamp is which.”",
                "Marrow settles back on the crate. The pier to The Lantern is open."
            ],
            MarrowChoice.CuriousExplorer =>
            [
                "“Where did Vane go, and why leave The Lantern so lightly guarded?”",
                "“Off to brag to the council. He thinks nobody comes back from the Drift.” Marrow nods at the ledger stand.",
                "Marrow settles back on the crate. The pier to The Lantern is open."
            ],
            _ =>
            [
                "“We need The Lantern. Will you stand aside?”",
                "“I’ll stand wherever keeps me out of it,” Marrow says. “Clamp keys are in the ledger.”",
                "Marrow settles back on the crate. The pier to The Lantern is open."
            ]
        };
    }

    public static string ResultSpeaker(MarrowChoice choice, int lineIndex)
    {
        return lineIndex switch
        {
            0 => "Captain",
            1 => "Marrow",
            _ => "The Gilded Anchorage"
        };
    }

    public static bool MarrowIsHostile => false;

    public static string FreeText =>
        "Read the harbormaster’s ledger, release the three snare clamps in any order, then take The Lantern’s helm.";

    public static string LedgerFeedback =>
        "The harbormaster’s ledger lists three snare clamps on The Lantern: bow, midships, and stern. Each one opens with a single turn of its key.";

    public static string ClampPrompt(int index, bool released)
    {
        var name = ClampNames[Math.Clamp(index, 0, ClampCount - 1)];
        return released ? $"{name} is open" : $"Release the {name.ToLowerInvariant()}";
    }

    public static string ClampFeedback(int clampsReleased)
    {
        return clampsReleased switch
        {
            1 => "One snare clamp falls open. The Lantern shifts against the pier.",
            2 => "Two clamps are open. The Lantern’s brass ribs hum, as if she knows the crew is here.",
            >= Chapter8Mechanism.ClampCount => "The last clamp drops into the water. The Lantern floats free at her mooring.",
            _ => "The clamp waits for its key."
        };
    }

    public static string ClampNeedsLedgerFeedback =>
        "The clamp is locked with a Syndicate key. Read the harbormaster’s ledger first to find which key fits.";

    public static string ClampAlreadyReleasedFeedback => "This clamp is already open. Try another one.";

    public static string HelmPrompt => "Take The Lantern’s helm";

    public static string HelmNeedsClampsFeedback(int clampsReleased)
    {
        return $"The Lantern strains against her chains. Release all three snare clamps first ({clampsReleased}/{ClampCount}).";
    }

    public static string BreakoutText =>
        "Bramble wakes the sails. The Lantern slips her moorings, anchorage bells ring too late, and the Drift fog closes behind her.";

    public static string CompletionFeedback =>
        "The Lantern is yours again. Behind you, one unlit lantern on the pier flickers on: Marrow, waving.";

    public static string CompletionJournalNote =>
        "Chapter 8: The Lantern is back with her crew. Marrow knows others who are tired of the Syndicate. The allies are next.";

    public static string MechanismHint(Chapter8Mechanism mechanism)
    {
        if (!mechanism.LedgerRead)
        {
            return "Hint: start with the harbormaster’s ledger beside Marrow. It names the three snare clamps.";
        }

        if (!mechanism.LanternFree)
        {
            return $"Hint: release each snare clamp once, in any order ({mechanism.ClampsReleased}/{ClampCount}).";
        }

        return mechanism.IsComplete
            ? "Hint: The Lantern is already under way. The anchorage milestone is complete."
            : "Hint: The Lantern floats free. Take the helm at the end of the pier.";
    }

    public static bool MechanismHasFailState => false;

    public static bool OptionalHintAdvancesMechanism => false;

    public static bool CrewRecoversTheLantern => true;

    public static bool Chapter9StartsFromBreakout => false;

    private const int ClampCount = Chapter8Mechanism.ClampCount;
}
