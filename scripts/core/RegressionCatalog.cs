using System.Collections.Generic;

namespace TheUnbinding.Core;

/// <summary>
/// Headless Chapter 1 regression cases. The shell runner mirrors this matrix.
/// </summary>
public static class RegressionCatalog
{
    public readonly record struct Case(
        string Name,
        int StopAfterScene,
        int Scene1Choice,
        string Route,
        int Scene4Choice,
        int Scene5Flavour);

    public static IReadOnlyList<Case> Cases { get; } =
    [
        new("scene1-swashbuckler", 1, 0, VerifyOptions.DefaultRoute, 0, 0),
        new("scene1-explorer", 1, 1, VerifyOptions.DefaultRoute, 0, 0),
        new("scene1-pragmatic", 1, 2, VerifyOptions.DefaultRoute, 0, 0),
        new("scene2-trolley", 2, 1, VerifyOptions.DefaultRoute, 0, 0),
        new("scene2-drawbridge", 2, 1, VerifyOptions.DrawbridgeRoute, 0, 0),
        new("scene3-trolley-explorer", 3, 1, VerifyOptions.DefaultRoute, 0, 0),
        new("scene3-drawbridge-pragmatic", 3, 2, VerifyOptions.DrawbridgeRoute, 0, 0),
        new("scene4-explorer", 4, 1, VerifyOptions.DefaultRoute, 0, 0),
        new("scene4-swashbuckler", 4, 0, VerifyOptions.DefaultRoute, 1, 0),
        new("scene5-explorer-chart", 5, 1, VerifyOptions.DefaultRoute, 0, 0),
        new("scene5-pragmatic-beacon", 5, 2, VerifyOptions.DrawbridgeRoute, 1, 1),
        new("scene5-swash-read-then-lock", 5, 0, VerifyOptions.DefaultRoute, 1, 0),
        new("scene5-explorer-lock", 5, 1, VerifyOptions.DrawbridgeRoute, 0, 1),
        new("scene5-pragmatic-chart", 5, 2, VerifyOptions.DefaultRoute, 0, 0)
    ];
}
