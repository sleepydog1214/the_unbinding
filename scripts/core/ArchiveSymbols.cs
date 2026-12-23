namespace TheUnbinding.Core;

/// <summary>
/// Shared Tide / Codex / Waystone dial math for the Chapter 2 archive lenses.
/// </summary>
public static class ArchiveSymbols
{
    public static readonly string[] Names = ["Tide", "Codex", "Waystone"];

    public static int Count => Names.Length;

    public static int Wrap(int symbol)
    {
        var count = Names.Length;
        return ((symbol % count) + count) % count;
    }

    public static string Name(int symbol)
    {
        return Names[Wrap(symbol)];
    }

    public static int Next(int symbol)
    {
        return Wrap(symbol + 1);
    }

    public static bool Matches(int current, int target)
    {
        return Wrap(current) == Wrap(target);
    }

    /// <summary>
    /// Number of single-step turns needed to reach <paramref name="target"/> from
    /// <paramref name="start"/>. A lens already on its target needs zero turns.
    /// </summary>
    public static int TurnsToMatch(int start, int target)
    {
        var current = Wrap(start);
        var goal = Wrap(target);
        var turns = 0;
        while (current != goal)
        {
            current = Next(current);
            turns++;
            if (turns > Count)
            {
                break;
            }
        }

        return turns;
    }
}
