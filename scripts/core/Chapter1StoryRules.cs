using System;

namespace TheUnbinding.Core;

/// <summary>
/// Chapter 1 dialogue voices and flavour rules. Every Scene 1 and Scene 4 choice
/// continues the escape; flavour never locks later scenes.
/// </summary>
public static class Chapter1StoryRules
{
    public enum Scene1Choice
    {
        DashingSwashbuckler = 0,
        CuriousExplorer = 1,
        DirectPragmatic = 2
    }

    public enum Scene4Choice
    {
        CuriousExplorer = 0,
        DashingSwashbuckler = 1
    }

    public const string Scene1ChoicePrompt = "Pick an opening line. Every choice opens the alley gate.";
    public const string Scene4ChoicePrompt = "Bramble waits for a heading. Both voices keep the escape moving.";
    public const string CuriousJournalNote = "Journal: The Wayfarer key opens the derelict ship in Berth Nine.";
    public const string HintLevel1 =
        "Hint: each bronze winch must show the same symbol as the glowing ring on the hull beside it. Press E or X once to turn a lock one step.";

    public static readonly string[] Scene1ChoiceLabels =
    [
        "Dashing Swashbuckler  —  Toss the key: “Come take it, Captain.”",
        "Curious Explorer  —  “Wait—you called this a Wayfarer key? What does it open?”",
        "Direct & Pragmatic  —  Kick the dye-cask and bolt."
    ];

    public static readonly string[] Scene4ChoiceLabels =
    [
        "Curious Explorer  —  “Glad you’re awake, Bramble—take navigation while I hold the helm.”",
        "Dashing Swashbuckler  —  “Don’t worry about the varnish—let’s see what this ship can really do.”"
    ];

    public static Scene1Choice ClampScene1Choice(int index)
    {
        return (Scene1Choice)Math.Clamp(index, 0, 2);
    }

    public static Scene4Choice ClampScene4Choice(int index)
    {
        return (Scene4Choice)Math.Clamp(index, 0, 1);
    }

    public static bool Scene1OpensAlleyGate(Scene1Choice choice)
    {
        return choice is Scene1Choice.DashingSwashbuckler
            or Scene1Choice.CuriousExplorer
            or Scene1Choice.DirectPragmatic;
    }

    public static bool Scene1AddsJournal(Scene1Choice choice)
    {
        return choice == Scene1Choice.CuriousExplorer;
    }

    public static bool Scene1KicksDyeCask(Scene1Choice choice)
    {
        return choice == Scene1Choice.DirectPragmatic;
    }

    public static string[] Scene1ResultLines(Scene1Choice choice)
    {
        return choice switch
        {
            Scene1Choice.DashingSwashbuckler =>
            [
                "You toss the compass key, catch it, and grin. “Come take it, Captain.”",
                "Vane laughs and orders a chase without drawing heavy weapons. The crew stumbles back.",
                "The alley gate opens toward the catwalks."
            ],
            Scene1Choice.CuriousExplorer =>
            [
                "“Wait—you called this a Wayfarer key? What does it open?”",
                "Vane slips and mentions the derelict ship in Berth Nine. The crew hesitates.",
                "The alley gate opens toward the catwalks."
            ],
            _ =>
            [
                "You kick the dye-cask into the lantern light. Harmless golden smoke fills the alley.",
                "Vane’s crew stumbles back, coughing. You have a clean head start.",
                "The alley gate opens toward the catwalks."
            ]
        };
    }

    public static string Scene1ResultSpeaker(Scene1Choice choice, int lineIndex)
    {
        if (choice == Scene1Choice.CuriousExplorer && lineIndex == 1)
        {
            return "Captain Vane";
        }

        if (choice == Scene1Choice.DashingSwashbuckler && lineIndex == 0)
        {
            return "Captain";
        }

        if (choice == Scene1Choice.DashingSwashbuckler && lineIndex == 1)
        {
            return "Captain Vane";
        }

        if (choice == Scene1Choice.CuriousExplorer && lineIndex == 0)
        {
            return "Captain";
        }

        return "Cloud-Port Alley";
    }

    public static bool Scene4ChoiceContinues(Scene4Choice choice)
    {
        return choice is Scene4Choice.CuriousExplorer or Scene4Choice.DashingSwashbuckler;
    }

    public static string[] Scene4FlourishLines(Scene4Choice choice)
    {
        return choice == Scene4Choice.CuriousExplorer
            ?
            [
                "“Glad you’re awake, Bramble—take navigation while I hold the helm.”",
                "Bramble takes navigation and plots a smooth arc toward open sky."
            ]
            :
            [
                "“Don’t worry about the varnish—let’s see what this ship can really do.”",
                "Dry brace. The Lantern barrel-rolls out of the drydock, varnish intact."
            ];
    }

    public static bool FirstHintSolvesLock => false;

    public static bool HintNudgesLock(int hintLevel)
    {
        return hintLevel >= 3;
    }

    public static string HintLevel2(string lockTitle, string currentSymbol, string targetSymbol, string hullRingName)
    {
        return $"Hint: {lockTitle} still shows {currentSymbol}. Turn it until it shows {targetSymbol}, the same as {hullRingName}.";
    }

    public static string HintNudge(string lockTitle, string currentSymbol)
    {
        return $"A gentle turn: {lockTitle} now shows {currentSymbol}. Ask again if you want another step.";
    }

    public static string LockTitle(string mooringName)
    {
        return mooringName switch
        {
            "MooringLockA" => "The port winch",
            "MooringLockB" => "The starboard winch",
            _ => "The stern winch"
        };
    }

    public static string LogbookFeedback(bool curiousExplorer)
    {
        return curiousExplorer
            ? "Dockmaster’s log: She has been asleep for a hundred years. The ship’s name is The Lantern, and a crewman still sleeps below."
            : "Dockmaster’s log: the sleeping sloop is named The Lantern. A later hand mentions a crewman below decks.";
    }

    public static string? LogbookJournal(bool curiousExplorer)
    {
        return curiousExplorer
            ? "Codex: The sloop is The Lantern. The dockmaster’s log hints at a dormant crewman below."
            : null;
    }

    public static bool BoardsPromptly(bool directPragmatic)
    {
        return directPragmatic;
    }

    public static string UnlockFeedback(bool directPragmatic)
    {
        return directPragmatic
            ? "The last lock releases. Amber lanterns light. Board promptly — Vane’s skiff is closing in."
            : "The last lock releases. Amber deck-lanterns ignite, and the gangplank settles.";
    }

    public static string BoardingCompleteFeedback(bool logRead, bool curiousExplorer)
    {
        var explorerNote = logRead && curiousExplorer
            ? " The log’s dormant crewman can wait below."
            : string.Empty;
        return "The captain stands on The Lantern’s deck. Vane’s skiff approaches. The helm is ahead." + explorerNote;
    }

    public static string[] ChartRoomLines(bool curiousExplorer)
    {
        return curiousExplorer
            ?
            [
                "The Chart Room is small, brass, and still warm from the jump.",
                "The Unbinding was not a storm, Captain. The old network came apart, and the realms drifted.",
                "This table can still find a heading. The Sunken Library is calling, if you wish to listen."
            ]
            :
            [
                "The Chart Table shows a quiet mist and one faint heading.",
                "Bramble taps the glass. The Sunken Library can wait until you are ready."
            ];
    }

    public static string ChartRoomJournal(bool curiousExplorer)
    {
        return curiousExplorer
            ? "Codex: The Unbinding broke the old network. The Chart Table still finds a heading."
            : "Chart Room: a faint heading points toward The Sunken Library.";
    }

    public static bool BeaconLocksOnUse(bool directPragmatic, bool alreadyRead, bool verifyForceLock)
    {
        return directPragmatic || alreadyRead || verifyForceLock;
    }

    public static string BeaconPrompt(bool directPragmatic, bool alreadyRead)
    {
        return directPragmatic || alreadyRead
            ? "Lock in the distress beacon"
            : "Read the distress beacon";
    }

    public static bool OptionalFlavourBlocksEnding => false;

    /// <summary>
    /// Normal play enters Chapter 2 after the distress beacon is locked.
    /// Scene 5 headless verify still ends Chapter 1 on the quiet deck.
    /// </summary>
    public static bool Chapter2StartsFromBeacon => true;

    public static bool ShouldEnterChapter2AfterBeacon(bool beaconLocked, bool scene5Verify)
    {
        return ChapterLaunch.ShouldEnterChapter2AfterBeacon(beaconLocked, scene5Verify);
    }
}
