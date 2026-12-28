using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class Chapter1StateTests
{
    [Fact]
    public void A_fresh_chapter_has_no_voice_and_no_progress()
    {
        var state = new Chapter1State();

        Assert.Null(state.Scene1Choice);
        Assert.Null(state.Scene4Choice);
        Assert.False(state.IsCuriousExplorer);
        Assert.False(state.IsDirectPragmatic);
        Assert.Equal(VerifyOptions.DefaultRoute, state.BerthRoute);
        Assert.False(state.LogbookRead || state.ChartRoomInspected || state.BeaconRead || state.BeaconLocked);
    }

    [Theory]
    [InlineData(Chapter1StoryRules.Scene1Choice.DashingSwashbuckler, false, false)]
    [InlineData(Chapter1StoryRules.Scene1Choice.CuriousExplorer, true, false)]
    [InlineData(Chapter1StoryRules.Scene1Choice.DirectPragmatic, false, true)]
    public void Later_scenes_read_the_scene_1_voice(Chapter1StoryRules.Scene1Choice choice, bool explorer, bool pragmatic)
    {
        var state = new Chapter1State { Scene1Choice = choice };

        Assert.Equal(explorer, state.IsCuriousExplorer);
        Assert.Equal(pragmatic, state.IsDirectPragmatic);
    }

    [Fact]
    public void The_scene_4_voice_does_not_replace_the_scene_1_voice()
    {
        var state = new Chapter1State
        {
            Scene1Choice = Chapter1StoryRules.Scene1Choice.DirectPragmatic,
            Scene4Choice = Chapter1StoryRules.Scene4Choice.CuriousExplorer
        };

        Assert.True(state.IsDirectPragmatic);
        Assert.False(state.IsCuriousExplorer);
    }
}
