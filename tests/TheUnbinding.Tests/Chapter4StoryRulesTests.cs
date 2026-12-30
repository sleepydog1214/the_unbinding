using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class Chapter4StoryRulesTests
{
    [Fact]
    public void Garden_mechanism_advances_through_three_gentle_beats()
    {
        var mechanism = new Chapter4Mechanism();

        Assert.Equal(0, mechanism.Progress);
        Assert.False(mechanism.IsComplete);
        Assert.True(mechanism.Advance());
        Assert.Equal(1, mechanism.Progress);
        Assert.True(mechanism.Advance());
        Assert.Equal(2, mechanism.Progress);
        Assert.True(mechanism.Advance());
        Assert.Equal(3, mechanism.Progress);
        Assert.True(mechanism.IsComplete);
    }

    [Fact]
    public void Completed_garden_mechanism_ignores_repeat_interactions()
    {
        var mechanism = new Chapter4Mechanism();
        mechanism.Advance();
        mechanism.Advance();
        mechanism.Advance();

        Assert.False(mechanism.Advance());
        Assert.False(mechanism.Advance());
        Assert.Equal(Chapter4Mechanism.RequiredBeats, mechanism.Progress);
    }

    [Fact]
    public void Optional_garden_hint_does_not_advance_the_mechanism()
    {
        var mechanism = new Chapter4Mechanism();
        mechanism.Advance();

        var hint = Chapter4StoryRules.MechanismHint(mechanism.Progress);

        Assert.Equal(1, mechanism.Progress);
        Assert.Contains("three", hint);
        Assert.Contains("one quiet pulse at a time", hint);
        Assert.False(mechanism.IsComplete);
    }
}