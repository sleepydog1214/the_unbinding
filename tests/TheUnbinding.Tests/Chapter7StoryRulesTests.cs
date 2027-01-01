using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class Chapter7StoryRulesTests
{
    [Fact]
    public void Tollstone_requires_the_drift_log_then_three_anchors_then_the_beacon()
    {
        var mechanism = new Chapter7Mechanism();

        Assert.False(mechanism.SetAnchor(0));
        Assert.False(mechanism.LightBeacon());
        Assert.True(mechanism.ReadDriftLog());
        Assert.False(mechanism.LightBeacon());
        Assert.True(mechanism.SetAnchor(0));
        Assert.True(mechanism.SetAnchor(1));
        Assert.False(mechanism.AnchorsHolding);
        Assert.False(mechanism.LightBeacon());
        Assert.True(mechanism.SetAnchor(2));
        Assert.True(mechanism.AnchorsHolding);
        Assert.True(mechanism.LightBeacon());
        Assert.True(mechanism.IsComplete);
    }

    [Fact]
    public void Drift_anchors_can_be_set_in_any_order()
    {
        var mechanism = new Chapter7Mechanism();
        Assert.True(mechanism.ReadDriftLog());

        Assert.True(mechanism.SetAnchor(2));
        Assert.True(mechanism.SetAnchor(0));
        Assert.True(mechanism.SetAnchor(1));

        Assert.Equal(Chapter7Mechanism.AnchorCount, mechanism.AnchorsSet);
        Assert.True(mechanism.IsAnchorSet(0));
        Assert.True(mechanism.IsAnchorSet(1));
        Assert.True(mechanism.IsAnchorSet(2));
    }

    [Fact]
    public void Repeated_and_out_of_range_tollstone_interactions_do_not_change_progress()
    {
        var mechanism = new Chapter7Mechanism();
        Assert.True(mechanism.ReadDriftLog());
        Assert.True(mechanism.SetAnchor(1));

        Assert.False(mechanism.SetAnchor(1));
        Assert.False(mechanism.SetAnchor(-1));
        Assert.False(mechanism.SetAnchor(Chapter7Mechanism.AnchorCount));
        Assert.False(mechanism.IsAnchorSet(-1));
        Assert.False(mechanism.IsAnchorSet(Chapter7Mechanism.AnchorCount));
        Assert.Equal(1, mechanism.AnchorsSet);

        Assert.True(mechanism.SetAnchor(0));
        Assert.True(mechanism.SetAnchor(2));
        Assert.True(mechanism.LightBeacon());

        Assert.False(mechanism.ReadDriftLog());
        Assert.False(mechanism.SetAnchor(0));
        Assert.False(mechanism.LightBeacon());
        Assert.Equal(Chapter7Mechanism.AnchorCount, mechanism.AnchorsSet);
        Assert.True(mechanism.IsComplete);
    }

    [Fact]
    public void Optional_drift_hint_does_not_advance_the_mechanism()
    {
        var mechanism = new Chapter7Mechanism();
        var hint = Chapter7StoryRules.MechanismHint(mechanism);

        Assert.Contains("drift log", hint);
        Assert.False(mechanism.DriftLogRead);
        Assert.Equal(0, mechanism.AnchorsSet);
        Assert.False(mechanism.IsComplete);
        Assert.False(Chapter7StoryRules.MechanismHasFailState);
        Assert.False(Chapter7StoryRules.OptionalHintAdvancesMechanism);
    }

    [Fact]
    public void Drift_hint_tracks_anchor_progress_and_the_beacon()
    {
        var mechanism = new Chapter7Mechanism();
        Assert.True(mechanism.ReadDriftLog());
        Assert.Contains("0/3", Chapter7StoryRules.MechanismHint(mechanism));

        Assert.True(mechanism.SetAnchor(0));
        Assert.Contains("1/3", Chapter7StoryRules.MechanismHint(mechanism));
        Assert.True(mechanism.SetAnchor(1));
        Assert.Contains("2/3", Chapter7StoryRules.MechanismHint(mechanism));
        Assert.True(mechanism.SetAnchor(2));
        Assert.Contains("beacon", Chapter7StoryRules.MechanismHint(mechanism));
        Assert.False(mechanism.IsComplete);

        Assert.True(mechanism.LightBeacon());
        Assert.Contains("complete", Chapter7StoryRules.MechanismHint(mechanism));
    }

    [Fact]
    public void Vane_offers_three_voices_and_every_one_continues()
    {
        Assert.Equal(3, Chapter7StoryRules.ChoiceLabels.Length);
        Assert.StartsWith("Dashing Swashbuckler", Chapter7StoryRules.ChoiceLabels[0]);
        Assert.StartsWith("Curious Explorer", Chapter7StoryRules.ChoiceLabels[1]);
        Assert.StartsWith("Direct & Pragmatic", Chapter7StoryRules.ChoiceLabels[2]);

        foreach (var choice in new[]
                 {
                     Chapter7StoryRules.VaneChoice.DashingSwashbuckler,
                     Chapter7StoryRules.VaneChoice.CuriousExplorer,
                     Chapter7StoryRules.VaneChoice.DirectPragmatic
                 })
        {
            Assert.True(Chapter7StoryRules.ChoiceContinues(choice));
            var lines = Chapter7StoryRules.ResultLines(choice);
            Assert.Equal(3, lines.Length);
            Assert.Equal("Captain", Chapter7StoryRules.ResultSpeaker(choice, 0));
            Assert.Equal("Captain Vane", Chapter7StoryRules.ResultSpeaker(choice, 1));
            Assert.Contains("boarders", lines[2]);
        }
    }

    [Theory]
    [InlineData(-4, Chapter7StoryRules.VaneChoice.DashingSwashbuckler)]
    [InlineData(0, Chapter7StoryRules.VaneChoice.DashingSwashbuckler)]
    [InlineData(1, Chapter7StoryRules.VaneChoice.CuriousExplorer)]
    [InlineData(2, Chapter7StoryRules.VaneChoice.DirectPragmatic)]
    [InlineData(9, Chapter7StoryRules.VaneChoice.DirectPragmatic)]
    public void Vane_choice_index_is_clamped(int index, Chapter7StoryRules.VaneChoice expected)
    {
        Assert.Equal(expected, Chapter7StoryRules.ClampChoice(index));
    }

    [Fact]
    public void Only_the_curious_voice_adds_the_shard_journal_note()
    {
        Assert.True(Chapter7StoryRules.ChoiceAddsJournal(Chapter7StoryRules.VaneChoice.CuriousExplorer));
        Assert.False(Chapter7StoryRules.ChoiceAddsJournal(Chapter7StoryRules.VaneChoice.DashingSwashbuckler));
        Assert.False(Chapter7StoryRules.ChoiceAddsJournal(Chapter7StoryRules.VaneChoice.DirectPragmatic));
        Assert.Contains("shard", Chapter7StoryRules.CuriousJournalNote);
    }

    [Fact]
    public void Hail_names_the_narrator_then_Vane()
    {
        var lines = Chapter7StoryRules.HailLines();

        Assert.Equal(2, lines.Length);
        Assert.Equal("The Tollstone", Chapter7StoryRules.HailSpeaker(0));
        Assert.Equal("Captain Vane", Chapter7StoryRules.HailSpeaker(1));
    }

    [Fact]
    public void The_ambush_is_forgiving_takes_the_Lantern_and_keeps_the_crew_together()
    {
        Assert.False(Chapter7StoryRules.RepelHasFailState);
        Assert.True(Chapter7StoryRules.RepelTakesOnePress);
        Assert.True(Chapter7StoryRules.VaneTakesTheLantern);
        Assert.True(Chapter7StoryRules.CrewStaysTogether);
        Assert.True(Chapter7StoryRules.Chapter8StartsFromBeacon);
        Assert.Contains("Lantern", Chapter7StoryRules.AmbushText);
    }

    [Fact]
    public void Repel_feedback_has_a_swashbuckler_flourish_and_a_default()
    {
        var flourish = Chapter7StoryRules.RepelFeedback(Chapter7StoryRules.VaneChoice.DashingSwashbuckler);
        var plain = Chapter7StoryRules.RepelFeedback(null);

        Assert.Contains("bows", flourish);
        Assert.NotEqual(flourish, plain);
        Assert.Equal(plain, Chapter7StoryRules.RepelFeedback(Chapter7StoryRules.VaneChoice.DirectPragmatic));
    }

    [Theory]
    [InlineData(0, false, "Set the bow anchor")]
    [InlineData(1, false, "Set the keel anchor")]
    [InlineData(2, true, "Stern anchor is holding")]
    [InlineData(7, false, "Set the stern anchor")]
    public void Anchor_prompts_name_each_anchor(int index, bool set, string expected)
    {
        Assert.Equal(expected, Chapter7StoryRules.AnchorPrompt(index, set));
    }

    [Fact]
    public void Anchor_and_beacon_feedback_report_progress()
    {
        Assert.Contains("One anchor", Chapter7StoryRules.AnchorFeedback(1));
        Assert.Contains("Two anchors", Chapter7StoryRules.AnchorFeedback(2));
        Assert.Contains("All three", Chapter7StoryRules.AnchorFeedback(Chapter7Mechanism.AnchorCount));
        Assert.Contains("(2/3)", Chapter7StoryRules.BeaconNeedsAnchorsFeedback(2));
    }

    [Fact]
    public void Toll_barge_waits_for_the_beacon_and_reads_before_it_casts_off()
    {
        Assert.False(Chapter7StoryRules.CanBoardTollBarge(false));
        Assert.True(Chapter7StoryRules.CanBoardTollBarge(true));
        Assert.Equal("Look over the toll-barge", Chapter7StoryRules.TollBargePrompt(false));
        Assert.Equal("Cast off in the toll-barge", Chapter7StoryRules.TollBargePrompt(true));
        Assert.Equal(3, Chapter7StoryRules.TollBargeLines().Length);
        Assert.Contains("beacon", Chapter7StoryRules.TollBargeWaitsFeedback);
    }
}
