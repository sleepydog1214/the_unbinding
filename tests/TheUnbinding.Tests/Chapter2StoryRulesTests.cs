using TheUnbinding.Core;
using static TheUnbinding.Core.Chapter2StoryRules;

namespace TheUnbinding.Tests;

public class Chapter2StoryRulesTests
{
    [Theory]
    [InlineData(0, OrinChoice.DashingSwashbuckler)]
    [InlineData(1, OrinChoice.CuriousExplorer)]
    [InlineData(2, OrinChoice.DirectPragmatic)]
    [InlineData(-4, OrinChoice.DashingSwashbuckler)]
    [InlineData(9, OrinChoice.DirectPragmatic)]
    public void Orin_choice_clamps_to_the_three_voices(int index, OrinChoice expected)
    {
        Assert.Equal(expected, ClampOrinChoice(index));
    }

    [Theory]
    [InlineData(OrinChoice.DashingSwashbuckler)]
    [InlineData(OrinChoice.CuriousExplorer)]
    [InlineData(OrinChoice.DirectPragmatic)]
    public void Every_orin_choice_continues_to_the_lenses(OrinChoice choice)
    {
        Assert.True(OrinChoiceContinues(choice));
        Assert.Contains("Three lenses wait beside the sleeping waystone.", OrinResultLines(choice)[2]);
        Assert.Equal(3, OrinResultLines(choice).Length);
    }

    [Fact]
    public void Orin_flavour_is_optional_and_never_the_only_path()
    {
        Assert.True(OrinAddsJournal(OrinChoice.CuriousExplorer));
        Assert.False(OrinAddsJournal(OrinChoice.DashingSwashbuckler));
        Assert.False(OrinAddsJournal(OrinChoice.DirectPragmatic));
        Assert.True(OffersImmediateLensWork(OrinChoice.DirectPragmatic));
        Assert.False(OffersImmediateLensWork(OrinChoice.CuriousExplorer));
        Assert.Equal(3, OrinChoiceLabels.Length);
        Assert.All(OrinChoiceLabels, label => Assert.False(string.IsNullOrWhiteSpace(label)));
        Assert.Equal(2, OrinGreetingLines().Length);
        Assert.Contains("Orin", OrinGreetingLines()[1]);
    }

    [Theory]
    [InlineData(OrinChoice.CuriousExplorer, 0, "Captain")]
    [InlineData(OrinChoice.CuriousExplorer, 1, "Orin")]
    [InlineData(OrinChoice.DashingSwashbuckler, 0, "Captain")]
    [InlineData(OrinChoice.DirectPragmatic, 2, "Sunken Library")]
    public void Orin_result_speakers_follow_the_chosen_voice(OrinChoice choice, int line, string speaker)
    {
        Assert.Equal(speaker, OrinResultSpeaker(choice, line));
    }

    [Fact]
    public void First_chapter2_hint_does_not_solve_a_lens()
    {
        Assert.False(FirstHintSolvesLens);
        Assert.False(HintNudgesLens(1));
        Assert.False(HintNudgesLens(2));
        Assert.True(HintNudgesLens(3));
        Assert.Contains("same symbol as the glowing ring", HintLevel1);
        Assert.False(PuzzleHasFailState);
    }

    [Fact]
    public void Later_hints_name_the_lens_then_offer_a_gentle_turn()
    {
        var named = HintLevel2("The tide lens", "Codex", "Tide", "Tide ring");
        Assert.Contains("The tide lens", named);
        Assert.Contains("Tide", named);
        Assert.Contains("Tide ring", named);

        var nudge = HintNudge("The waystone lens", "Codex");
        Assert.Contains("gentle turn", nudge);
        Assert.Contains("Codex", nudge);
    }

    [Theory]
    [InlineData("ArchiveLensA", "The tide lens")]
    [InlineData("ArchiveLensB", "The codex lens")]
    [InlineData("ArchiveLensC", "The waystone lens")]
    public void Lens_titles_match_the_three_archive_lenses(string name, string title)
    {
        Assert.Equal(title, LensTitle(name));
    }

    [Fact]
    public void Lore_plaques_and_unlock_flavour_never_block_progress()
    {
        Assert.NotNull(LorePlaqueJournal("LorePlaqueStacks", true));
        Assert.Null(LorePlaqueJournal("LorePlaqueStacks", false));
        Assert.Contains("bound realm", LorePlaqueFeedback("LorePlaqueStacks", true));
        Assert.Contains("librarian", LorePlaqueFeedback("LorePlaqueBeacon", true));
        Assert.Contains("Twilight Bazaar", LorePlaqueFeedback("LorePlaqueWaystone", true));
        Assert.Contains("Walk the gallery", UnlockFeedback(true));
        Assert.Contains("gallery gate", UnlockFeedback(false));
        Assert.False(OptionalFlavourBlocksEnding);
    }

    [Fact]
    public void Join_and_chapter3_heading_keep_the_milestone_open()
    {
        Assert.True(OrinJoinsAfterPuzzle);
        Assert.True(Chapter3StartsFromWaystone);
        Assert.Equal(3, JoinLines().Length);
        Assert.Contains("follow", JoinLines()[1]);
        Assert.Contains("Bramble", JoinLines()[2]);
        Assert.Equal(3, Chapter3HeadingLines().Length);
        Assert.Contains(TwilightHeading, Chapter3HeadingLines()[0]);
        Assert.Contains(NextCompanion, Chapter3HeadingLines()[1]);
        Assert.Contains("Lock the heading", Chapter3HeadingLines()[1]);
        Assert.Contains("milestone rests here", Chapter3HeadingLines()[2]);
        Assert.False(HeadingLocksOnUse(false));
        Assert.True(HeadingLocksOnUse(true));
        Assert.Contains("Read", HeadingPrompt(false));
        Assert.Contains("Lock", HeadingPrompt(true));
        Assert.True(ShouldEnterChapter3AfterHeading(true, false));
        Assert.False(ShouldEnterChapter3AfterHeading(true, true));
    }
}
