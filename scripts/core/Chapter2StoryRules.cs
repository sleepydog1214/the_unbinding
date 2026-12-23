using System;

namespace TheUnbinding.Core;

/// <summary>
/// Chapter 2 dialogue voices, archive-lens hints, and companion rules.
/// Every Orin choice continues the library visit; flavour never locks later beats.
/// </summary>
public static class Chapter2StoryRules
{
    public enum OrinChoice
    {
        DashingSwashbuckler = 0,
        CuriousExplorer = 1,
        DirectPragmatic = 2
    }

    public const string OrinChoicePrompt = "Pick a greeting. Every choice lets Orin show you the archive lenses.";
    public const string CuriousJournalNote = "Journal: Orin kept the Sunken Library after the Unbinding. The archive lenses still remember the old network.";
    public const string HintLevel1 =
        "Hint: each archive lens must show the same symbol as the glowing ring on the waystone beside it. Press E or X once to turn a lens one step.";
    public const string TwilightHeading = "Twilight Bazaar";
    public const string NextCompanion = "Vesper";

    public static readonly string[] OrinChoiceLabels =
    [
        "Dashing Swashbuckler  —  “A library underwater? Then let’s make a splash of an entrance.”",
        "Curious Explorer  —  “What happened here? Who sent the distress beacon?”",
        "Direct & Pragmatic  —  “We followed the beacon. What do you need?”"
    ];

    public static OrinChoice ClampOrinChoice(int index)
    {
        return (OrinChoice)Math.Clamp(index, 0, 2);
    }

    public static bool OrinChoiceContinues(OrinChoice choice)
    {
        return choice is OrinChoice.DashingSwashbuckler
            or OrinChoice.CuriousExplorer
            or OrinChoice.DirectPragmatic;
    }

    public static bool OrinAddsJournal(OrinChoice choice)
    {
        return choice == OrinChoice.CuriousExplorer;
    }

    public static bool OffersImmediateLensWork(OrinChoice choice)
    {
        return choice == OrinChoice.DirectPragmatic;
    }

    public static string[] OrinGreetingLines()
    {
        return
        [
            "A tall archivist in ink-dark robes looks up from a floating lectern. Waterlight moves across the stacks.",
            "You followed the beacon. Good. I am Orin. The Sunken Library still remembers the old network, if we can wake its lenses."
        ];
    }

    public static string[] OrinResultLines(OrinChoice choice)
    {
        return choice switch
        {
            OrinChoice.DashingSwashbuckler =>
            [
                "“A library underwater? Then let’s make a splash of an entrance.”",
                "Orin almost smiles. “Theatrics later. First the lenses. Then the waystone.”",
                "The archive gallery opens. Three lenses wait beside the sleeping waystone."
            ],
            OrinChoice.CuriousExplorer =>
            [
                "“What happened here? Who sent the distress beacon?”",
                "Orin taps a wet folio. “The Unbinding drowned the lower stacks. I sent the beacon when the waystone went quiet.”",
                "The archive gallery opens. Three lenses wait beside the sleeping waystone."
            ],
            _ =>
            [
                "“We followed the beacon. What do you need?”",
                "Orin nods once. “Align the three archive lenses. The waystone will do the rest.”",
                "The archive gallery opens. Three lenses wait beside the sleeping waystone."
            ]
        };
    }

    public static string OrinResultSpeaker(OrinChoice choice, int lineIndex)
    {
        if (lineIndex == 0)
        {
            return "Captain";
        }

        if (lineIndex == 1)
        {
            return "Orin";
        }

        return "Sunken Library";
    }

    public static bool FirstHintSolvesLens => false;

    public static bool HintNudgesLens(int hintLevel)
    {
        return hintLevel >= 3;
    }

    public static string HintLevel2(string lensTitle, string currentSymbol, string targetSymbol, string ringName)
    {
        return $"Hint: {lensTitle} still shows {currentSymbol}. Turn it until it shows {targetSymbol}, the same as {ringName}.";
    }

    public static string HintNudge(string lensTitle, string currentSymbol)
    {
        return $"A gentle turn: {lensTitle} now shows {currentSymbol}. Ask again if you want another step.";
    }

    public static string LensTitle(string lensName)
    {
        return lensName switch
        {
            "ArchiveLensA" => "The tide lens",
            "ArchiveLensB" => "The codex lens",
            _ => "The waystone lens"
        };
    }

    public static string LorePlaqueFeedback(string plaqueName, bool curiousExplorer)
    {
        return plaqueName switch
        {
            "LorePlaqueStacks" => curiousExplorer
                ? "Plaque: These stacks once indexed every bound realm. Curious hands still find shelf-marks under the waterline."
                : "Plaque: The lower stacks flooded when the network came apart. The walkways stayed dry.",
            "LorePlaqueBeacon" => curiousExplorer
                ? "Plaque: Orin’s distress beacon is a librarian’s lamp, not a weapon. It calls any Wayfarer still listening."
                : "Plaque: The distress beacon points home to this quay.",
            _ => curiousExplorer
                ? "Plaque: The waystone is a small planar gate. When the lenses agree, it can point toward the Twilight Bazaar."
                : "Plaque: The sleeping waystone waits in the archive gallery."
        };
    }

    public static string? LorePlaqueJournal(string plaqueName, bool curiousExplorer)
    {
        if (!curiousExplorer)
        {
            return null;
        }

        return plaqueName switch
        {
            "LorePlaqueStacks" => "Codex: The Sunken Library indexed the old network. The lower stacks flooded in the Unbinding.",
            "LorePlaqueBeacon" => "Codex: Orin’s beacon is a librarian’s lamp calling any Wayfarer still listening.",
            _ => "Codex: The archive waystone can point toward the Twilight Bazaar once the lenses agree."
        };
    }

    public static string UnlockFeedback(bool directPragmatic)
    {
        return directPragmatic
            ? "The last lens clicks. The waystone lights. Walk the gallery — Orin is ready to come aboard."
            : "The last lens clicks. The archive waystone wakes, and the gallery gate settles open.";
    }

    public static string[] JoinLines()
    {
        return
        [
            "Orin closes the wet folio and steps onto the dry gallery.",
            "If you will have me, Captain, I can follow, keep the lore straight, and offer a hint when a mechanism goes quiet.",
            "Bramble inclines his porcelain head. “A librarian aboard The Lantern. The varnish may yet survive.”"
        ];
    }

    public static string[] Chapter3HeadingLines()
    {
        return
        [
            "The waystone turns, slow as a tide. A new heading writes itself in gold: the Twilight Bazaar.",
            "Orin: “Vesper keeps a stall there, if the stories are still true. Lock the heading when you are ready to set course.”",
            "The Sunken Library milestone rests here. The Lantern, Bramble, and Orin are ready for the next realm."
        ];
    }

    public static bool HeadingLocksOnUse(bool alreadyRead)
    {
        return alreadyRead;
    }

    public static string HeadingPrompt(bool alreadyRead)
    {
        return alreadyRead
            ? "Lock in the Twilight Bazaar heading"
            : "Read the Twilight heading";
    }

    public static bool OptionalFlavourBlocksEnding => false;

    public static bool PuzzleHasFailState => false;

    public static bool OrinJoinsAfterPuzzle => true;

    public static bool Chapter3StartsFromWaystone => true;

    public static bool ShouldEnterChapter3AfterHeading(bool headingLocked, bool chapter2Verify)
    {
        return ChapterLaunch.ShouldEnterChapter3AfterHeading(headingLocked, chapter2Verify);
    }
}
