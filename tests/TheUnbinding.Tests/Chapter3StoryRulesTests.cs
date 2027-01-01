using TheUnbinding.Core;
using static TheUnbinding.Core.Chapter3StoryRules;

namespace TheUnbinding.Tests;

public class Chapter3StoryRulesTests
{
    [Theory]
    [InlineData(0, VesperChoice.DashingSwashbuckler)]
    [InlineData(1, VesperChoice.CuriousExplorer)]
    [InlineData(2, VesperChoice.DirectPragmatic)]
    [InlineData(-4, VesperChoice.DashingSwashbuckler)]
    [InlineData(9, VesperChoice.DirectPragmatic)]
    public void Vesper_choice_clamps_to_the_three_voices(int index, VesperChoice expected)
    {
        Assert.Equal(expected, ClampVesperChoice(index));
    }

    [Theory]
    [InlineData(VesperChoice.DashingSwashbuckler)]
    [InlineData(VesperChoice.CuriousExplorer)]
    [InlineData(VesperChoice.DirectPragmatic)]
    public void Every_vesper_choice_continues_to_the_vault(VesperChoice choice)
    {
        Assert.True(VesperChoiceContinues(choice));
        Assert.Contains("Three shutters wait beside the sleeping signal arch.", VesperResultLines(choice)[2]);
        Assert.Equal(3, VesperResultLines(choice).Length);
    }

    [Fact]
    public void Vesper_flavour_is_optional_and_never_the_only_path()
    {
        Assert.True(VesperAddsJournal(VesperChoice.CuriousExplorer));
        Assert.False(VesperAddsJournal(VesperChoice.DashingSwashbuckler));
        Assert.False(VesperAddsJournal(VesperChoice.DirectPragmatic));
        Assert.True(OffersImmediateVaultWork(VesperChoice.DirectPragmatic));
        Assert.False(OffersImmediateVaultWork(VesperChoice.CuriousExplorer));
        Assert.Equal(3, VesperChoiceLabels.Length);
        Assert.All(VesperChoiceLabels, label => Assert.False(string.IsNullOrWhiteSpace(label)));
        Assert.Equal(2, VesperGreetingLines().Length);
        Assert.Contains("Vesper", VesperGreetingLines()[1]);
    }

    [Theory]
    [InlineData(VesperChoice.CuriousExplorer, 0, "Captain")]
    [InlineData(VesperChoice.CuriousExplorer, 1, "Vesper")]
    [InlineData(VesperChoice.DashingSwashbuckler, 0, "Captain")]
    [InlineData(VesperChoice.DirectPragmatic, 2, "Twilight Bazaar")]
    public void Vesper_result_speakers_follow_the_chosen_voice(VesperChoice choice, int line, string speaker)
    {
        Assert.Equal(speaker, VesperResultSpeaker(choice, line));
    }

    [Fact]
    public void First_chapter3_hint_does_not_solve_a_shutter()
    {
        Assert.False(FirstHintSolvesShutter);
        Assert.False(HintNudgesShutter(1));
        Assert.False(HintNudgesShutter(2));
        Assert.True(HintNudgesShutter(3));
        Assert.Contains("same lantern as the glowing stall ring", HintLevel1);
        Assert.False(PuzzleHasFailState);
        Assert.False(EncounterHasFailState);
        Assert.True(RuffiansDriveOffOnSinglePress);
        Assert.Equal(3, RuffianCount);
        Assert.Equal(3, ShutterCount);
    }

    [Fact]
    public void Later_hints_name_the_shutter_then_offer_a_gentle_turn()
    {
        var named = HintLevel2("The dawn shutter", "Dusk", "Dawn", "Dawn ring");
        Assert.Contains("The dawn shutter", named);
        Assert.Contains("Dawn", named);
        Assert.Contains("Dawn ring", named);

        var nudge = HintNudge("The twilight shutter", "Dusk");
        Assert.Contains("gentle turn", nudge);
        Assert.Contains("Dusk", nudge);
    }

    [Theory]
    [InlineData("BazaarShutterA", "The dawn shutter")]
    [InlineData("BazaarShutterB", "The dusk shutter")]
    [InlineData("BazaarShutterC", "The twilight shutter")]
    public void Shutter_titles_match_the_three_broker_shutters(string name, string title)
    {
        Assert.Equal(title, ShutterTitle(name));
    }

    [Fact]
    public void Lore_plaques_flourish_and_unlock_flavour_never_block_progress()
    {
        Assert.NotNull(LorePlaqueJournal("LorePlaqueStalls", true));
        Assert.Null(LorePlaqueJournal("LorePlaqueStalls", false));
        Assert.Contains("bound realm", LorePlaqueFeedback("LorePlaqueStalls", true));
        Assert.Contains("Vesper", LorePlaqueFeedback("LorePlaqueWatch", true));
        Assert.Contains("Glass Garden", LorePlaqueFeedback("LorePlaqueArch", true));
        Assert.Contains("spice sacks", RuffianFlourishFeedback(true));
        Assert.Contains("vault lane", RuffianFlourishFeedback(false));
        Assert.Contains("Walk the vault", UnlockFeedback(true));
        Assert.Contains("broker vault", UnlockFeedback(false));
        Assert.False(OptionalFlavourBlocksEnding);
    }

    [Fact]
    public void Join_and_chapter4_heading_keep_the_milestone_open()
    {
        Assert.True(VesperJoinsAfterEncounter);
        Assert.True(Chapter4StartsFromSignalArch);
        Assert.Equal(3, JoinLines().Length);
        Assert.Contains("follow", JoinLines()[1]);
        Assert.Contains("Bramble", JoinLines()[2]);
        Assert.Equal(3, Chapter4HeadingLines().Length);
        Assert.Contains(GlassGardenHeading, Chapter4HeadingLines()[0]);
        Assert.Contains("Chapter 4", Chapter4HeadingLines()[1]);
        Assert.Contains("milestone rests here", Chapter4HeadingLines()[2]);
        Assert.False(HeadingLocksOnUse(false));
        Assert.True(HeadingLocksOnUse(true));
        Assert.Contains("Read", HeadingPrompt(false));
        Assert.Contains("Lock", HeadingPrompt(true));
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    public void Glass_garden_heading_starts_chapter4_only_in_normal_play(bool locked, bool chapter3Verify, bool expected)
    {
        Assert.Equal(expected, Chapter3StoryRules.ShouldEnterChapter4AfterHeading(locked, chapter3Verify));
    }
}
