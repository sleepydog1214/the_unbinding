using System.Collections.Generic;

namespace TheUnbinding.Core;

/// <summary>
/// Headless Chapter 2 regression cases. The shell runner mirrors this matrix.
/// </summary>
public static class Chapter2RegressionCatalog
{
    public readonly record struct Case(
        string Name,
        int OrinChoice,
        int Hint);

    public static IReadOnlyList<Case> Cases { get; } =
    [
        new("ch2-swashbuckler-nohint", 0, 0),
        new("ch2-explorer-hint", 1, 1),
        new("ch2-pragmatic-nohint", 2, 0),
        new("ch2-explorer-nohint", 1, 0),
        new("ch2-swashbuckler-hint", 0, 1),
        new("ch2-pragmatic-hint", 2, 1)
    ];
}
