using System;

namespace TheUnbinding.Core;

/// <summary>
/// Chapter 3 dialogue voices, bazaar encounter hints, and companion rules.
/// Every Vesper choice continues the visit; flavour never locks later beats.
/// </summary>
public static class Chapter3StoryRules
{
    public enum VesperChoice
    {
        DashingSwashbuckler = 0,
        CuriousExplorer = 1,
        DirectPragmatic = 2
    }

    public const string VesperChoicePrompt = "Pick a greeting. Every choice lets Vesper walk you to the broker vault.";
    public const string CuriousJournalNote = "Journal: Vesper kept a Twilight Bazaar stall after the Unbinding. The broker vault still holds a Glass Garden heading.";
    public const string HintLevel1 =
        "Hint: each broker shutter must show the same lantern as the glowing stall ring beside it. Press E or X once to turn a shutter one step.";
    public const string GlassGardenHeading = "Glass Garden";
    public const string NextCompanion = "Vesper";
    public const int RuffianCount = 3;
    public const int ShutterCount = 3;

    public static readonly string[] VesperChoiceLabels =
    [
        "Dashing Swashbuckler  —  “A twilight market and a locked vault? Sounds like my kind of evening.”",
        "Curious Explorer  —  “Who shuttered the broker vault, and why is the bazaar so quiet?”",
        "Direct & Pragmatic  —  “Ruffians on the lane. Vault behind them. What do you need?”"
    ];

    public static VesperChoice ClampVesperChoice(int index)
    {
        return (VesperChoice)Math.Clamp(index, 0, 2);
    }

    public static bool VesperChoiceContinues(VesperChoice choice)
    {
        return choice is VesperChoice.DashingSwashbuckler
            or VesperChoice.CuriousExplorer
            or VesperChoice.DirectPragmatic;
    }

    public static bool VesperAddsJournal(VesperChoice choice)
    {
        return choice == VesperChoice.CuriousExplorer;
    }

    public static bool OffersImmediateVaultWork(VesperChoice choice)
    {
        return choice == VesperChoice.DirectPragmatic;
    }

    public static string[] VesperGreetingLines()
    {
        return
        [
            "A duelist in a dusk-red coat leans on a shuttered stall. Lanterns paint the lane gold.",
            "You followed the heading. Good. I am Vesper. The Twilight Bazaar still trades in quiet favours, if we can open the broker vault."
        ];
    }

    public static string[] VesperResultLines(VesperChoice choice)
    {
        return choice switch
        {
            VesperChoice.DashingSwashbuckler =>
            [
                "“A twilight market and a locked vault? Sounds like my kind of evening.”",
                "Vesper’s smile is a blade. “Save the bow for after. First the ruffians, then the shutters.”",
                "The vault lane opens. Three shutters wait beside the sleeping signal arch."
            ],
            VesperChoice.CuriousExplorer =>
            [
                "“Who shuttered the broker vault, and why is the bazaar so quiet?”",
                "Vesper taps the stall. “The Syndicate bought the night watch. I kept the stall. The heading inside still points to the Glass Garden.”",
                "The vault lane opens. Three shutters wait beside the sleeping signal arch."
            ],
            _ =>
            [
                "“Ruffians on the lane. Vault behind them. What do you need?”",
                "Vesper nods once. “Drive them off, then match the three shutters. I will take the flourish.”",
                "The vault lane opens. Three shutters wait beside the sleeping signal arch."
            ]
        };
    }

    public static string VesperResultSpeaker(VesperChoice choice, int lineIndex)
    {
        if (lineIndex == 0)
        {
            return "Captain";
        }

        if (lineIndex == 1)
        {
            return "Vesper";
        }

        return "Twilight Bazaar";
    }

    public static bool FirstHintSolvesShutter => false;

    public static bool HintNudgesShutter(int hintLevel)
    {
        return hintLevel >= 3;
    }

    public static string HintLevel2(string shutterTitle, string currentSymbol, string targetSymbol, string ringName)
    {
        return $"Hint: {shutterTitle} still shows {currentSymbol}. Turn it until it shows {targetSymbol}, the same as {ringName}.";
    }

    public static string HintNudge(string shutterTitle, string currentSymbol)
    {
        return $"A gentle turn: {shutterTitle} now shows {currentSymbol}. Ask again if you want another step.";
    }

    public static string ShutterTitle(string shutterName)
    {
        return shutterName switch
        {
            "BazaarShutterA" => "The dawn shutter",
            "BazaarShutterB" => "The dusk shutter",
            _ => "The twilight shutter"
        };
    }

    public static string LorePlaqueFeedback(string plaqueName, bool curiousExplorer)
    {
        return plaqueName switch
        {
            "LorePlaqueStalls" => curiousExplorer
                ? "Plaque: These stalls once sold charts for every bound realm. Curious hands still find dusk-ink under the lanterns."
                : "Plaque: The Twilight Bazaar stayed open after the Unbinding. The walkways stayed lit.",
            "LorePlaqueWatch" => curiousExplorer
                ? "Plaque: The Syndicate hired the night watch. Vesper kept a stall and a clean blade."
                : "Plaque: Bazaar ruffians linger near the broker vault.",
            _ => curiousExplorer
                ? "Plaque: The signal arch is a small planar lantern. When the shutters agree, it can point toward the Glass Garden."
                : "Plaque: The sleeping signal arch waits behind the broker vault."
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
            "LorePlaqueStalls" => "Codex: The Twilight Bazaar sold charts for the old network. The stalls stayed lit after the Unbinding.",
            "LorePlaqueWatch" => "Codex: The Syndicate hired the bazaar night watch. Vesper kept a stall and a clean blade.",
            _ => "Codex: The broker signal arch can point toward the Glass Garden once the shutters agree."
        };
    }

    public static string RuffianFlourishFeedback(bool dashingSwashbuckler)
    {
        return dashingSwashbuckler
            ? "Vesper’s flourish sends the ruffians harmlessly into the spice sacks. The vault lane is clear."
            : "Vesper steps in. The ruffians stumble into spice sacks and leave the vault lane open.";
    }

    public static string UnlockFeedback(bool directPragmatic)
    {
        return directPragmatic
            ? "The last shutter clicks. The signal arch lights. Walk the vault — Vesper is ready to come aboard."
            : "The last shutter clicks. The broker vault opens, and the signal arch wakes.";
    }

    public static string[] JoinLines()
    {
        return
        [
            "Vesper sheathes the dusk-red blade and steps onto the open vault lane.",
            "If you will have me, Captain, I can follow, keep the lane clear, and take the flourish when a stall goes quiet.",
            "Orin closes the folio. Bramble inclines his porcelain head. “A duelist aboard The Lantern. I shall mind the varnish.”"
        ];
    }

    public static string[] Chapter4HeadingLines()
    {
        return
        [
            "The signal arch turns, slow as dusk. A new heading writes itself in gold: the Glass Garden.",
            "Orin: “The next realm is quiet and fragile. Chapter 4 can wait until you are ready.”",
            "The Twilight Bazaar milestone rests here. The Lantern, Bramble, Orin, and Vesper are ready for the next realm."
        ];
    }

    public static bool OptionalFlavourBlocksEnding => false;

    public static bool EncounterHasFailState => false;

    public static bool PuzzleHasFailState => false;

    public static bool VesperJoinsAfterEncounter => true;

    public static bool Chapter4StartsFromSignalArch => true;

    public static bool ShouldEnterChapter4AfterHeading(bool headingLocked, bool chapter3Verify)
    {
        return ChapterLaunch.ShouldEnterChapter4AfterHeading(headingLocked, chapter3Verify);
    }

    public static bool RuffiansDriveOffOnSinglePress => true;

    public static bool HeadingLocksOnUse(bool alreadyRead)
    {
        return alreadyRead;
    }

    public static string HeadingPrompt(bool alreadyRead)
    {
        return alreadyRead
            ? "Lock in the Glass Garden heading"
            : "Read the Glass Garden heading";
    }
}
