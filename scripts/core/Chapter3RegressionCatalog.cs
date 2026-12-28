using System.Collections.Generic;

namespace TheUnbinding.Core;

/// <summary>
/// Headless Chapter 3 regression cases. The shell runner mirrors this matrix.
/// </summary>
public static class Chapter3RegressionCatalog
{
    public readonly record struct Case(
        string Name,
        int VesperChoice,
        int Hint);

    public static IReadOnlyList<Case> Cases { get; } =
    [
        new("ch3-swashbuckler-nohint", 0, 0),
        new("ch3-explorer-hint", 1, 1),
        new("ch3-pragmatic-nohint", 2, 0),
        new("ch3-explorer-nohint", 1, 0),
        new("ch3-swashbuckler-hint", 0, 1),
        new("ch3-pragmatic-hint", 2, 1)
    ];
}
