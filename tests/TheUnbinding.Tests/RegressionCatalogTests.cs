using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class RegressionCatalogTests
{
    [Fact]
    public void Catalog_covers_every_scene_and_the_supported_variations()
    {
        var cases = RegressionCatalog.Cases;
        Assert.Equal(14, cases.Count);
        Assert.Equal(cases.Count, cases.Select(c => c.Name).Distinct().Count());

        for (var scene = 1; scene <= 5; scene++)
        {
            Assert.Contains(cases, c => c.StopAfterScene == scene);
        }

        Assert.Contains(cases, c => c.StopAfterScene == 1 && c.Scene1Choice == 0);
        Assert.Contains(cases, c => c.StopAfterScene == 1 && c.Scene1Choice == 1);
        Assert.Contains(cases, c => c.StopAfterScene == 1 && c.Scene1Choice == 2);
        Assert.Contains(cases, c => c.Route == VerifyOptions.DefaultRoute);
        Assert.Contains(cases, c => c.Route == VerifyOptions.DrawbridgeRoute);
        Assert.Contains(cases, c => c.StopAfterScene >= 4 && c.Scene4Choice == 0);
        Assert.Contains(cases, c => c.StopAfterScene >= 4 && c.Scene4Choice == 1);
        Assert.Contains(cases, c => c.StopAfterScene == 5 && c.Scene5Flavour == 0);
        Assert.Contains(cases, c => c.StopAfterScene == 5 && c.Scene5Flavour == 1);
        Assert.Contains(cases, c => c.StopAfterScene == 5 && c.Scene1Choice == 0);
        Assert.Contains(cases, c => c.StopAfterScene == 5 && c.Scene1Choice == 1);
        Assert.Contains(cases, c => c.StopAfterScene == 5 && c.Scene1Choice == 2);
    }

    [Fact]
    public void Scene5_cases_include_chart_room_and_beacon_lock_paths()
    {
        var scene5 = RegressionCatalog.Cases.Where(c => c.StopAfterScene == 5).ToArray();
        Assert.True(scene5.Length >= 4);
        Assert.Contains(scene5, c => c.Scene5Flavour == 0 && c.Scene1Choice == 1);
        Assert.Contains(scene5, c => c.Scene5Flavour == 1 && c.Scene1Choice == 2);
        Assert.Contains(scene5, c => c.Route == VerifyOptions.DrawbridgeRoute);
        Assert.Contains(scene5, c => c.Scene4Choice == 1);
    }
}
