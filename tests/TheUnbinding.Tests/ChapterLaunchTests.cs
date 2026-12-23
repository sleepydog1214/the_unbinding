using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class ChapterLaunchTests
{
    [Fact]
    public void Chapter2_stays_off_when_no_launch_flag_is_set()
    {
        Assert.False(ChapterLaunch.WantsChapter2(_ => null));
        Assert.False(ChapterLaunch.ShouldLaunchChapter2FromMain(_ => null));
        Assert.False(ChapterLaunch.IsChapter2VerifyRequested(_ => null));
        Assert.False(ChapterLaunch.CommandLineWantsChapter2(null));
        Assert.False(ChapterLaunch.CommandLineWantsChapter2(["--headless"]));
    }

    [Theory]
    [InlineData("UNBINDING_CHAPTER2")]
    [InlineData("UNBINDING_START_CH2")]
    [InlineData("UNBINDING_VERIFY_CH2")]
    public void Chapter2_launch_flags_are_recognized(string flag)
    {
        string? Env(string name) => name == flag ? "1" : null;
        Assert.True(ChapterLaunch.WantsChapter2(Env));
        Assert.True(ChapterLaunch.ShouldLaunchChapter2FromMain(Env));
    }

    [Fact]
    public void Chapter_select_two_launches_chapter2()
    {
        string? Env(string name) => name == "UNBINDING_CHAPTER" ? "2" : null;
        Assert.True(ChapterLaunch.WantsChapter2(Env));
        Assert.True(ChapterLaunch.ShouldLaunchChapter2FromMain(Env));
    }

    [Fact]
    public void Chapter1_verify_flags_keep_the_sky_port_even_if_chapter2_is_requested()
    {
        string? Env(string name) => name is "UNBINDING_VERIFY_SCENE5" or "UNBINDING_CHAPTER2" or "UNBINDING_VERIFY_CH2"
            ? "1"
            : null;
        Assert.True(VerifyOptions.IsEnabled(Env));
        Assert.True(ChapterLaunch.WantsChapter2(Env));
        Assert.False(ChapterLaunch.ShouldLaunchChapter2FromMain(Env));
        Assert.False(ChapterLaunch.ShouldLaunchChapter2FromMain(Env, ["--chapter2"]));
    }

    [Theory]
    [InlineData("--chapter2")]
    [InlineData("--chapter-2")]
    [InlineData("--CHAPTER2")]
    public void Command_line_can_request_chapter2(string arg)
    {
        Assert.True(ChapterLaunch.CommandLineWantsChapter2([arg]));
        Assert.True(ChapterLaunch.ShouldLaunchChapter2FromMain(_ => null, [arg]));
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    public void Beacon_enters_chapter2_only_in_normal_play(bool locked, bool scene5Verify, bool expected)
    {
        Assert.Equal(expected, ChapterLaunch.ShouldEnterChapter2AfterBeacon(locked, scene5Verify));
        Assert.Equal(expected, Chapter1StoryRules.ShouldEnterChapter2AfterBeacon(locked, scene5Verify));
    }

    [Theory]
    [InlineData(null, 1)]
    [InlineData("0", 0)]
    [InlineData("2", 2)]
    [InlineData("9", 2)]
    [InlineData("nope", 1)]
    public void Chapter2_choice_defaults_to_curious_explorer(string? raw, int expected)
    {
        Assert.Equal(expected, ChapterLaunch.ParseChapter2Choice(raw));
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("1", 1)]
    [InlineData("8", 1)]
    public void Chapter2_hint_defaults_to_no_hint(string? raw, int expected)
    {
        Assert.Equal(expected, ChapterLaunch.ParseChapter2Hint(raw));
    }

    [Fact]
    public void Scene_paths_point_at_the_two_greyboxes()
    {
        Assert.Equal("res://scenes/chapter_01/sky_port_greybox.tscn", ChapterLaunch.Chapter1ScenePath);
        Assert.Equal("res://scenes/chapter_02/sunken_library_greybox.tscn", ChapterLaunch.Chapter2ScenePath);
    }
}
