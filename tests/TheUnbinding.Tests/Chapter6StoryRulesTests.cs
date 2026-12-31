using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class Chapter6StoryRulesTests
{
    [Fact]
    public void Coast_requires_the_tide_marker_then_three_mirror_turns_then_crossing_stabilization()
    {
        var mechanism = new Chapter6Mechanism();

        Assert.False(mechanism.TurnMirror());
        Assert.False(mechanism.StabilizeCrossing());
        Assert.True(mechanism.ReadTideMarker());
        Assert.False(mechanism.StabilizeCrossing());
        Assert.True(mechanism.TurnMirror());
        Assert.False(mechanism.MirrorAligned);
        Assert.True(mechanism.TurnMirror());
        Assert.False(mechanism.MirrorAligned);
        Assert.True(mechanism.TurnMirror());
        Assert.True(mechanism.MirrorAligned);
        Assert.True(mechanism.StabilizeCrossing());
        Assert.True(mechanism.IsComplete);
    }

    [Fact]
    public void Repeated_coast_interactions_do_not_repeat_completed_steps()
    {
        var mechanism = new Chapter6Mechanism();
        Assert.True(mechanism.ReadTideMarker());
        Assert.True(mechanism.TurnMirror());
        Assert.True(mechanism.TurnMirror());
        Assert.True(mechanism.TurnMirror());
        Assert.True(mechanism.StabilizeCrossing());

        Assert.False(mechanism.ReadTideMarker());
        Assert.False(mechanism.TurnMirror());
        Assert.False(mechanism.StabilizeCrossing());
        Assert.Equal(Chapter6Mechanism.RequiredMirrorTurns, mechanism.MirrorTurns);
        Assert.True(mechanism.IsComplete);
    }

    [Fact]
    public void Optional_coast_hint_does_not_advance_the_mechanism()
    {
        var mechanism = new Chapter6Mechanism();
        var hint = Chapter6StoryRules.MechanismHint(mechanism);

        Assert.Contains("tide marker", hint);
        Assert.False(mechanism.TideMarkerRead);
        Assert.Equal(0, mechanism.MirrorTurns);
        Assert.False(mechanism.IsComplete);
        Assert.False(Chapter6StoryRules.MechanismHasFailState);
        Assert.False(Chapter6StoryRules.OptionalHintAdvancesMechanism);
    }

    [Fact]
    public void Coast_hint_tracks_mirror_alignment_and_stabilization_without_advancing_it()
    {
        var mechanism = new Chapter6Mechanism();
        Assert.True(mechanism.ReadTideMarker());
        Assert.Contains("0/3", Chapter6StoryRules.MechanismHint(mechanism));

        Assert.True(mechanism.TurnMirror());
        Assert.Contains("1/3", Chapter6StoryRules.MechanismHint(mechanism));
        Assert.True(mechanism.TurnMirror());
        Assert.Contains("2/3", Chapter6StoryRules.MechanismHint(mechanism));
        Assert.True(mechanism.TurnMirror());
        Assert.Contains("stabilize", Chapter6StoryRules.MechanismHint(mechanism));
        Assert.False(mechanism.IsComplete);
    }

    [Fact]
    public void Tollstone_heading_waits_for_the_crossing_and_reads_before_it_locks()
    {
        Assert.False(Chapter6StoryRules.CanReadChapter7Heading(false));
        Assert.True(Chapter6StoryRules.CanReadChapter7Heading(true));
        Assert.Equal("Read the Tollstone heading", Chapter6StoryRules.Chapter7HeadingPrompt(false));
        Assert.Equal("Lock in the Tollstone heading", Chapter6StoryRules.Chapter7HeadingPrompt(true));
        Assert.Equal(3, Chapter6StoryRules.Chapter7HeadingLines().Length);
        Assert.Contains("Tollstone", Chapter6StoryRules.Chapter7HeadingLines()[0]);
    }
}
