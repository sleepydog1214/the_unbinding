using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class VerifyOptionsTests
{
    [Fact]
    public void Verify_is_off_when_no_scene_flag_is_set()
    {
        Assert.False(VerifyOptions.IsEnabled(_ => null));
        Assert.False(VerifyOptions.IsEnabled(_ => "0"));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void Any_scene_flag_enables_verify(int scene)
    {
        string? Env(string name) => name == $"UNBINDING_VERIFY_SCENE{scene}" ? "1" : null;
        Assert.True(VerifyOptions.IsEnabled(Env));
        Assert.True(VerifyOptions.IsSceneRequested(Env, scene));
    }

    [Fact]
    public void Later_scene_flags_keep_earlier_directors_from_quitting()
    {
        string? Env(string name) => name == "UNBINDING_VERIFY_SCENE5" ? "1" : null;
        Assert.True(VerifyOptions.ContinuesPast(Env, 1));
        Assert.True(VerifyOptions.ContinuesPast(Env, 4));
        Assert.False(VerifyOptions.ContinuesPast(Env, 5));
    }

    [Theory]
    [InlineData(null, 1)]
    [InlineData("", 1)]
    [InlineData("0", 0)]
    [InlineData("2", 2)]
    [InlineData("9", 2)]
    [InlineData("-3", 0)]
    [InlineData("nope", 1)]
    public void Scene1_choice_defaults_to_curious_explorer(string? raw, int expected)
    {
        Assert.Equal(expected, VerifyOptions.ParseScene1Choice(raw));
    }

    [Theory]
    [InlineData(null, "trolley")]
    [InlineData("", "trolley")]
    [InlineData("drawbridge", "drawbridge")]
    [InlineData("trolley", "trolley")]
    public void Route_defaults_to_trolley_and_accepts_drawbridge(string? raw, string expected)
    {
        Assert.Equal(expected, VerifyOptions.ParseRoute(raw));
        Assert.Equal(expected == "drawbridge", VerifyOptions.IsDrawbridgeRoute(VerifyOptions.ParseRoute(raw)));
    }

    [Fact]
    public void Unknown_route_is_kept_but_does_not_count_as_drawbridge()
    {
        Assert.Equal("zip", VerifyOptions.ParseRoute("zip"));
        Assert.False(VerifyOptions.IsDrawbridgeRoute("zip"));
        Assert.False(VerifyOptions.IsDrawbridgeRoute("Drawbridge"));
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("1", 1)]
    [InlineData("4", 1)]
    public void Scene4_choice_defaults_to_curious_explorer(string? raw, int expected)
    {
        Assert.Equal(expected, VerifyOptions.ParseScene4Choice(raw));
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("1", 1)]
    [InlineData("8", 1)]
    public void Scene5_flavour_defaults_to_chart_room(string? raw, int expected)
    {
        Assert.Equal(expected, VerifyOptions.ParseScene5Flavour(raw));
    }

    [Theory]
    [InlineData(null, 300)]
    [InlineData("", 300)]
    [InlineData("0", 300)]
    [InlineData("-5", 300)]
    [InlineData("12.5", 12.5)]
    [InlineData("90", 90)]
    public void Timeout_defaults_to_five_minutes(string? raw, double expected)
    {
        Assert.Equal(expected, VerifyOptions.ParseTimeoutSeconds(raw));
    }

    [Fact]
    public void Verify_exit_codes_match_the_run_docs()
    {
        Assert.Equal(0, VerifyOptions.SuccessExitCode);
        Assert.Equal(1, VerifyOptions.MissingBeatExitCode);
        Assert.Equal(2, VerifyOptions.TimeoutExitCode);
    }
}
