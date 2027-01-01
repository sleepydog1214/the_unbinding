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
        Assert.False(ChapterLaunch.WantsChapter3(_ => null));
        Assert.False(ChapterLaunch.ShouldLaunchChapter3FromMain(_ => null));
        Assert.False(ChapterLaunch.IsChapter3VerifyRequested(_ => null));
        Assert.False(ChapterLaunch.CommandLineWantsChapter3(null));
        Assert.False(ChapterLaunch.CommandLineWantsChapter3(["--headless"]));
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

    [Theory]
    [InlineData("UNBINDING_CHAPTER3")]
    [InlineData("UNBINDING_START_CH3")]
    [InlineData("UNBINDING_VERIFY_CH3")]
    public void Chapter3_launch_flags_are_recognized(string flag)
    {
        string? Env(string name) => name == flag ? "1" : null;
        Assert.True(ChapterLaunch.WantsChapter3(Env));
        Assert.True(ChapterLaunch.ShouldLaunchChapter3FromMain(Env));
        Assert.False(ChapterLaunch.ShouldLaunchChapter2FromMain(Env));
    }

    [Fact]
    public void Chapter_select_three_launches_chapter3()
    {
        string? Env(string name) => name == "UNBINDING_CHAPTER" ? "3" : null;
        Assert.True(ChapterLaunch.WantsChapter3(Env));
        Assert.True(ChapterLaunch.ShouldLaunchChapter3FromMain(Env));
        Assert.False(ChapterLaunch.ShouldLaunchChapter2FromMain(Env));
    }

    [Fact]
    public void Chapter1_verify_flags_keep_the_sky_port_even_if_chapter3_is_requested()
    {
        string? Env(string name) => name is "UNBINDING_VERIFY_SCENE5" or "UNBINDING_CHAPTER3" or "UNBINDING_VERIFY_CH3"
            ? "1"
            : null;
        Assert.True(VerifyOptions.IsEnabled(Env));
        Assert.True(ChapterLaunch.WantsChapter3(Env));
        Assert.False(ChapterLaunch.ShouldLaunchChapter3FromMain(Env));
        Assert.False(ChapterLaunch.ShouldLaunchChapter3FromMain(Env, ["--chapter3"]));
        Assert.False(ChapterLaunch.ShouldLaunchChapter2FromMain(Env, ["--chapter3"]));
    }

    [Theory]
    [InlineData("--chapter3")]
    [InlineData("--chapter-3")]
    [InlineData("--CHAPTER3")]
    public void Command_line_can_request_chapter3(string arg)
    {
        Assert.True(ChapterLaunch.CommandLineWantsChapter3([arg]));
        Assert.True(ChapterLaunch.ShouldLaunchChapter3FromMain(_ => null, [arg]));
        Assert.False(ChapterLaunch.ShouldLaunchChapter2FromMain(_ => null, [arg]));
    }

    [Fact]
    public void Chapter3_launch_wins_over_chapter2_when_both_are_requested()
    {
        string? Env(string name) => name is "UNBINDING_CHAPTER2" or "UNBINDING_CHAPTER3" ? "1" : null;
        Assert.True(ChapterLaunch.ShouldLaunchChapter3FromMain(Env));
        Assert.False(ChapterLaunch.ShouldLaunchChapter2FromMain(Env));
        Assert.True(ChapterLaunch.ShouldLaunchChapter3FromMain(_ => null, ["--chapter2", "--chapter3"]));
        Assert.False(ChapterLaunch.ShouldLaunchChapter2FromMain(_ => null, ["--chapter2", "--chapter3"]));
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    public void Heading_enters_chapter3_only_in_normal_play(bool locked, bool chapter2Verify, bool expected)
    {
        Assert.Equal(expected, ChapterLaunch.ShouldEnterChapter3AfterHeading(locked, chapter2Verify));
        Assert.Equal(expected, Chapter2StoryRules.ShouldEnterChapter3AfterHeading(locked, chapter2Verify));
    }

    [Theory]
    [InlineData(null, 1)]
    [InlineData("0", 0)]
    [InlineData("2", 2)]
    [InlineData("9", 2)]
    [InlineData("nope", 1)]
    public void Chapter3_choice_defaults_to_curious_explorer(string? raw, int expected)
    {
        Assert.Equal(expected, ChapterLaunch.ParseChapter3Choice(raw));
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("1", 1)]
    [InlineData("8", 1)]
    public void Chapter3_hint_defaults_to_no_hint(string? raw, int expected)
    {
        Assert.Equal(expected, ChapterLaunch.ParseChapter3Hint(raw));
    }

    [Fact]
    public void Scene_paths_point_at_the_chapter_greyboxes()
    {
        Assert.Equal("res://scenes/chapter_01/sky_port_greybox.tscn", ChapterLaunch.Chapter1ScenePath);
        Assert.Equal("res://scenes/chapter_02/sunken_library_greybox.tscn", ChapterLaunch.Chapter2ScenePath);
        Assert.Equal("res://scenes/chapter_03/twilight_bazaar_greybox.tscn", ChapterLaunch.Chapter3ScenePath);
        Assert.Equal("res://scenes/chapter_04/glass_garden_greybox.tscn", ChapterLaunch.Chapter4ScenePath);
        Assert.Equal("res://scenes/chapter_05/clockwork_foundry_greybox.tscn", ChapterLaunch.Chapter5ScenePath);
        Assert.Equal("res://scenes/chapter_06/mirror_coast_greybox.tscn", ChapterLaunch.Chapter6ScenePath);
        Assert.Equal("res://scenes/chapter_07/tollstone_greybox.tscn", ChapterLaunch.Chapter7ScenePath);
        Assert.Equal("res://scenes/chapter_08/gilded_anchorage_greybox.tscn", ChapterLaunch.Chapter8ScenePath);
    }

    [Fact]
    public void Chapter3_to_4_verify_runs_the_handoff_and_keeps_both_chapter_watchdogs()
    {
        string? Env(string name) => name == ChapterLaunch.Chapter3ToChapter4VerifyEnvVar ? "1" : null;

        Assert.True(ChapterLaunch.IsChapter3ToChapter4VerifyRequested(Env));
        Assert.True(ChapterLaunch.IsChapter3VerifyRequested(Env));
        Assert.True(ChapterLaunch.IsChapter4VerifyRequested(Env));
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    public void Heading_enters_chapter4_only_in_normal_play(bool locked, bool chapter3Verify, bool expected)
    {
        Assert.Equal(expected, ChapterLaunch.ShouldEnterChapter4AfterHeading(locked, chapter3Verify));
    }

    [Fact]
    public void Chapter4_to_5_verify_runs_both_chapters_and_is_separate_from_regular_chapter4_verify()
    {
        string? Env(string name) => name == ChapterLaunch.Chapter4ToChapter5VerifyEnvVar ? "1" : null;

        Assert.True(ChapterLaunch.IsChapter4ToChapter5VerifyRequested(Env));
        Assert.True(ChapterLaunch.IsChapter4VerifyRequested(Env));
        Assert.True(ChapterLaunch.IsChapter5VerifyRequested(Env));
        Assert.False(ChapterLaunch.IsChapter5HintRequested(Env));
    }

    [Fact]
    public void Regular_chapter4_verify_does_not_run_chapter5()
    {
        string? Env(string name) => name == ChapterLaunch.Chapter4VerifyEnvVar ? "1" : null;

        Assert.True(ChapterLaunch.IsChapter4VerifyRequested(Env));
        Assert.False(ChapterLaunch.IsChapter4ToChapter5VerifyRequested(Env));
        Assert.False(ChapterLaunch.IsChapter5VerifyRequested(Env));
    }

    [Fact]
    public void Chapter5_to_6_verify_runs_both_chapters_and_is_separate_from_regular_chapter5_verify()
    {
        string? Env(string name) => name == ChapterLaunch.Chapter5ToChapter6VerifyEnvVar ? "1" : null;

        Assert.True(ChapterLaunch.IsChapter5ToChapter6VerifyRequested(Env));
        Assert.True(ChapterLaunch.IsChapter5VerifyRequested(Env));
        Assert.True(ChapterLaunch.IsChapter6VerifyRequested(Env));
        Assert.False(ChapterLaunch.IsChapter6HintRequested(Env));
    }

    [Fact]
    public void Regular_chapter5_verify_does_not_run_chapter6()
    {
        string? Env(string name) => name == ChapterLaunch.Chapter5VerifyEnvVar ? "1" : null;

        Assert.True(ChapterLaunch.IsChapter5VerifyRequested(Env));
        Assert.False(ChapterLaunch.IsChapter5ToChapter6VerifyRequested(Env));
        Assert.False(ChapterLaunch.IsChapter6VerifyRequested(Env));
    }


    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    public void Heading_enters_chapter5_only_in_normal_play(bool locked, bool chapter4Verify, bool expected)
    {
        Assert.Equal(expected, ChapterLaunch.ShouldEnterChapter5AfterHeading(locked, chapter4Verify));
        Assert.Equal(expected, Chapter4StoryRules.ShouldEnterChapter5AfterHeading(locked, chapter4Verify));
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    public void Heading_enters_chapter6_only_in_normal_play(bool locked, bool chapter5Verify, bool expected)
    {
        Assert.Equal(expected, ChapterLaunch.ShouldEnterChapter6AfterHeading(locked, chapter5Verify));
        Assert.Equal(expected, Chapter5StoryRules.ShouldEnterChapter6AfterHeading(locked, chapter5Verify));
    }

    [Fact]
    public void Chapter6_to_7_verify_runs_both_chapters_and_is_separate_from_regular_chapter6_verify()
    {
        string? Env(string name) => name == ChapterLaunch.Chapter6ToChapter7VerifyEnvVar ? "1" : null;

        Assert.True(ChapterLaunch.IsChapter6ToChapter7VerifyRequested(Env));
        Assert.True(ChapterLaunch.IsChapter6VerifyRequested(Env));
        Assert.True(ChapterLaunch.IsChapter7VerifyRequested(Env));
        Assert.False(ChapterLaunch.IsChapter7HintRequested(Env));
    }

    [Fact]
    public void Regular_chapter6_verify_does_not_run_chapter7()
    {
        string? Env(string name) => name == ChapterLaunch.Chapter6VerifyEnvVar ? "1" : null;

        Assert.True(ChapterLaunch.IsChapter6VerifyRequested(Env));
        Assert.False(ChapterLaunch.IsChapter6ToChapter7VerifyRequested(Env));
        Assert.False(ChapterLaunch.IsChapter7VerifyRequested(Env));
    }

    [Fact]
    public void Chapter5_to_6_verify_does_not_run_chapter7()
    {
        string? Env(string name) => name == ChapterLaunch.Chapter5ToChapter6VerifyEnvVar ? "1" : null;

        Assert.True(ChapterLaunch.IsChapter6VerifyRequested(Env));
        Assert.False(ChapterLaunch.IsChapter6ToChapter7VerifyRequested(Env));
        Assert.False(ChapterLaunch.IsChapter7VerifyRequested(Env));
    }

    [Fact]
    public void Chapter7_verify_and_hint_flags_are_read_on_their_own()
    {
        string? Env(string name) => name switch
        {
            ChapterLaunch.Chapter7VerifyEnvVar => "1",
            ChapterLaunch.Chapter7HintEnvVar => "1",
            _ => null
        };

        Assert.True(ChapterLaunch.IsChapter7VerifyRequested(Env));
        Assert.True(ChapterLaunch.IsChapter7HintRequested(Env));
        Assert.False(ChapterLaunch.IsChapter6VerifyRequested(Env));
    }

    [Theory]
    [InlineData(null, 1)]
    [InlineData("", 1)]
    [InlineData("x", 1)]
    [InlineData("0", 0)]
    [InlineData("2", 2)]
    [InlineData("-3", 0)]
    [InlineData("8", 2)]
    public void Chapter7_choice_defaults_to_curious_and_is_clamped(string? raw, int expected)
    {
        Assert.Equal(expected, ChapterLaunch.ParseChapter7Choice(raw));
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    public void Heading_enters_chapter7_only_in_normal_play(bool locked, bool chapter6Verify, bool expected)
    {
        Assert.Equal(expected, ChapterLaunch.ShouldEnterChapter7AfterHeading(locked, chapter6Verify));
        Assert.Equal(expected, Chapter6StoryRules.ShouldEnterChapter7AfterHeading(locked, chapter6Verify));
    }

    [Fact]
    public void Chapter7_to_8_verify_runs_both_chapters_and_is_separate_from_regular_chapter7_verify()
    {
        string? Env(string name) => name == ChapterLaunch.Chapter7ToChapter8VerifyEnvVar ? "1" : null;

        Assert.True(ChapterLaunch.IsChapter7ToChapter8VerifyRequested(Env));
        Assert.True(ChapterLaunch.IsChapter7VerifyRequested(Env));
        Assert.True(ChapterLaunch.IsChapter8VerifyRequested(Env));
        Assert.False(ChapterLaunch.IsChapter8HintRequested(Env));
    }

    [Fact]
    public void Regular_chapter7_verify_and_the_chapter6_handoff_do_not_run_chapter8()
    {
        string? Chapter7(string name) => name == ChapterLaunch.Chapter7VerifyEnvVar ? "1" : null;
        string? Handoff(string name) => name == ChapterLaunch.Chapter6ToChapter7VerifyEnvVar ? "1" : null;

        Assert.False(ChapterLaunch.IsChapter8VerifyRequested(Chapter7));
        Assert.False(ChapterLaunch.IsChapter7ToChapter8VerifyRequested(Chapter7));
        Assert.False(ChapterLaunch.IsChapter8VerifyRequested(Handoff));
    }

    [Theory]
    [InlineData(null, 1)]
    [InlineData("0", 0)]
    [InlineData("2", 2)]
    [InlineData("7", 2)]
    public void Chapter8_choice_defaults_to_curious_and_is_clamped(string? raw, int expected)
    {
        Assert.Equal(expected, ChapterLaunch.ParseChapter8Choice(raw));
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    public void Toll_barge_enters_chapter8_only_in_normal_play(bool boarded, bool chapter7Verify, bool expected)
    {
        Assert.Equal(expected, ChapterLaunch.ShouldEnterChapter8AfterBarge(boarded, chapter7Verify));
        Assert.Equal(expected, Chapter7StoryRules.ShouldEnterChapter8AfterBarge(boarded, chapter7Verify));
    }
}
