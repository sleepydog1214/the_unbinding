using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class Chapter8StoryRulesTests
{
    [Fact]
    public void Anchorage_requires_the_ledger_then_three_clamps_then_the_helm()
    {
        var mechanism = new Chapter8Mechanism();

        Assert.False(mechanism.ReleaseClamp(0));
        Assert.False(mechanism.TakeHelm());
        Assert.True(mechanism.ReadLedger());
        Assert.False(mechanism.TakeHelm());
        Assert.True(mechanism.ReleaseClamp(0));
        Assert.True(mechanism.ReleaseClamp(1));
        Assert.False(mechanism.LanternFree);
        Assert.False(mechanism.TakeHelm());
        Assert.True(mechanism.ReleaseClamp(2));
        Assert.True(mechanism.LanternFree);
        Assert.True(mechanism.TakeHelm());
        Assert.True(mechanism.IsComplete);
    }

    [Fact]
    public void Snare_clamps_open_in_any_order_and_ignore_repeats()
    {
        var mechanism = new Chapter8Mechanism();
        Assert.True(mechanism.ReadLedger());

        Assert.True(mechanism.ReleaseClamp(2));
        Assert.False(mechanism.ReleaseClamp(2));
        Assert.False(mechanism.ReleaseClamp(-1));
        Assert.False(mechanism.ReleaseClamp(Chapter8Mechanism.ClampCount));
        Assert.True(mechanism.ReleaseClamp(1));
        Assert.True(mechanism.ReleaseClamp(0));

        Assert.Equal(Chapter8Mechanism.ClampCount, mechanism.ClampsReleased);
        Assert.True(mechanism.IsClampReleased(0));
        Assert.False(mechanism.IsClampReleased(Chapter8Mechanism.ClampCount));
        Assert.True(mechanism.TakeHelm());
        Assert.False(mechanism.TakeHelm());
        Assert.False(mechanism.ReadLedger());
    }

    [Fact]
    public void Optional_anchorage_hint_tracks_progress_without_advancing_it()
    {
        var mechanism = new Chapter8Mechanism();
        Assert.Contains("ledger", Chapter8StoryRules.MechanismHint(mechanism));
        Assert.False(mechanism.LedgerRead);

        Assert.True(mechanism.ReadLedger());
        Assert.Contains("0/3", Chapter8StoryRules.MechanismHint(mechanism));
        Assert.True(mechanism.ReleaseClamp(0));
        Assert.Contains("1/3", Chapter8StoryRules.MechanismHint(mechanism));
        Assert.True(mechanism.ReleaseClamp(1));
        Assert.True(mechanism.ReleaseClamp(2));
        Assert.Contains("helm", Chapter8StoryRules.MechanismHint(mechanism));
        Assert.False(mechanism.IsComplete);
        Assert.True(mechanism.TakeHelm());
        Assert.Contains("complete", Chapter8StoryRules.MechanismHint(mechanism));

        Assert.False(Chapter8StoryRules.MechanismHasFailState);
        Assert.False(Chapter8StoryRules.OptionalHintAdvancesMechanism);
    }

    [Fact]
    public void Marrow_offers_three_voices_and_every_one_continues()
    {
        Assert.Equal(3, Chapter8StoryRules.ChoiceLabels.Length);
        Assert.StartsWith("Dashing Swashbuckler", Chapter8StoryRules.ChoiceLabels[0]);
        Assert.StartsWith("Curious Explorer", Chapter8StoryRules.ChoiceLabels[1]);
        Assert.StartsWith("Direct & Pragmatic", Chapter8StoryRules.ChoiceLabels[2]);
        Assert.False(Chapter8StoryRules.MarrowIsHostile);

        foreach (var choice in new[]
                 {
                     Chapter8StoryRules.MarrowChoice.DashingSwashbuckler,
                     Chapter8StoryRules.MarrowChoice.CuriousExplorer,
                     Chapter8StoryRules.MarrowChoice.DirectPragmatic
                 })
        {
            Assert.True(Chapter8StoryRules.ChoiceContinues(choice));
            var lines = Chapter8StoryRules.ResultLines(choice);
            Assert.Equal(3, lines.Length);
            Assert.Equal("Captain", Chapter8StoryRules.ResultSpeaker(choice, 0));
            Assert.Equal("Marrow", Chapter8StoryRules.ResultSpeaker(choice, 1));
            Assert.Contains("pier to The Lantern is open", lines[2]);
        }
    }

    [Theory]
    [InlineData(-2, Chapter8StoryRules.MarrowChoice.DashingSwashbuckler)]
    [InlineData(1, Chapter8StoryRules.MarrowChoice.CuriousExplorer)]
    [InlineData(5, Chapter8StoryRules.MarrowChoice.DirectPragmatic)]
    public void Marrow_choice_index_is_clamped(int index, Chapter8StoryRules.MarrowChoice expected)
    {
        Assert.Equal(expected, Chapter8StoryRules.ClampChoice(index));
    }

    [Fact]
    public void Only_the_curious_voice_adds_the_council_journal_note()
    {
        Assert.True(Chapter8StoryRules.ChoiceAddsJournal(Chapter8StoryRules.MarrowChoice.CuriousExplorer));
        Assert.False(Chapter8StoryRules.ChoiceAddsJournal(Chapter8StoryRules.MarrowChoice.DashingSwashbuckler));
        Assert.False(Chapter8StoryRules.ChoiceAddsJournal(Chapter8StoryRules.MarrowChoice.DirectPragmatic));
        Assert.Contains("council", Chapter8StoryRules.CuriousJournalNote);
    }

    [Fact]
    public void Meeting_names_the_narrator_then_Marrow()
    {
        Assert.Equal(2, Chapter8StoryRules.MeetingLines().Length);
        Assert.Equal("The Gilded Anchorage", Chapter8StoryRules.MeetingSpeaker(0));
        Assert.Equal("Marrow", Chapter8StoryRules.MeetingSpeaker(1));
    }

    [Theory]
    [InlineData(0, false, "Release the bow clamp")]
    [InlineData(1, false, "Release the midships clamp")]
    [InlineData(2, true, "Stern clamp is open")]
    [InlineData(9, false, "Release the stern clamp")]
    public void Clamp_prompts_name_each_clamp(int index, bool released, string expected)
    {
        Assert.Equal(expected, Chapter8StoryRules.ClampPrompt(index, released));
    }

    [Fact]
    public void Clamp_and_helm_feedback_report_progress()
    {
        Assert.Contains("One snare clamp", Chapter8StoryRules.ClampFeedback(1));
        Assert.Contains("Two clamps", Chapter8StoryRules.ClampFeedback(2));
        Assert.Contains("last clamp", Chapter8StoryRules.ClampFeedback(Chapter8Mechanism.ClampCount));
        Assert.Contains("(1/3)", Chapter8StoryRules.HelmNeedsClampsFeedback(1));
    }

    [Fact]
    public void The_breakout_recovers_the_Lantern_and_chapter9_is_not_started()
    {
        Assert.True(Chapter8StoryRules.CrewRecoversTheLantern);
        Assert.False(Chapter8StoryRules.Chapter9StartsFromBreakout);
        Assert.Contains("Lantern", Chapter8StoryRules.BreakoutText);
    }
}
