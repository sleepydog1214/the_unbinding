using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class Chapter5StoryRulesTests
{
    [Fact]
    public void Foundry_requires_the_ledger_then_safe_steam_diversion_then_flywheel_release()
    {
        var mechanism = new Chapter5Mechanism();

        Assert.False(mechanism.DivertSteam());
        Assert.False(mechanism.ReleaseFlywheel());
        Assert.True(mechanism.ReadLedger());
        Assert.False(mechanism.ReleaseFlywheel());
        Assert.True(mechanism.DivertSteam());
        Assert.False(mechanism.IsComplete);
        Assert.True(mechanism.ReleaseFlywheel());
        Assert.True(mechanism.IsComplete);
    }

    [Fact]
    public void Repeated_foundry_interactions_do_not_repeat_completed_steps()
    {
        var mechanism = new Chapter5Mechanism();
        Assert.True(mechanism.ReadLedger());
        Assert.True(mechanism.DivertSteam());
        Assert.True(mechanism.ReleaseFlywheel());

        Assert.False(mechanism.ReadLedger());
        Assert.False(mechanism.DivertSteam());
        Assert.False(mechanism.ReleaseFlywheel());
        Assert.True(mechanism.IsComplete);
    }

    [Fact]
    public void Optional_foundry_hint_does_not_advance_the_mechanism()
    {
        var mechanism = new Chapter5Mechanism();
        var hint = Chapter5StoryRules.MechanismHint(mechanism);

        Assert.Contains("ledger", hint);
        Assert.False(mechanism.LedgerRead);
        Assert.False(mechanism.SteamDiverted);
        Assert.False(mechanism.IsComplete);
    }

    [Fact]
    public void Foundry_hint_tracks_the_next_safe_step_without_advancing_it()
    {
        var mechanism = new Chapter5Mechanism();
        Assert.True(mechanism.ReadLedger());
        var steamHint = Chapter5StoryRules.MechanismHint(mechanism);
        Assert.Contains("quiet return pipe", steamHint);
        Assert.False(mechanism.SteamDiverted);

        Assert.True(mechanism.DivertSteam());
        var flywheelHint = Chapter5StoryRules.MechanismHint(mechanism);
        Assert.Contains("release the flywheel", flywheelHint);
        Assert.False(mechanism.IsComplete);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void Mirror_Coast_heading_is_available_only_after_the_foundry_milestone(bool complete, bool expectedAvailable)
    {
        Assert.Equal(expectedAvailable, Chapter5StoryRules.CanReadChapter6Heading(complete));
    }
}