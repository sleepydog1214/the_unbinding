using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class ArchiveSymbolsTests
{
    [Theory]
    [InlineData(0, "Tide")]
    [InlineData(1, "Codex")]
    [InlineData(2, "Waystone")]
    [InlineData(3, "Tide")]
    [InlineData(-1, "Waystone")]
    [InlineData(-2, "Codex")]
    public void Name_wraps_to_the_three_lens_symbols(int symbol, string expected)
    {
        Assert.Equal(expected, ArchiveSymbols.Name(symbol));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    [InlineData(2, 0)]
    [InlineData(5, 0)]
    public void Next_advances_one_step_and_wraps(int start, int expected)
    {
        Assert.Equal(expected, ArchiveSymbols.Next(start));
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(3, 0, true)]
    [InlineData(1, 2, false)]
    [InlineData(-1, 2, true)]
    public void Matches_compares_wrapped_symbols(int current, int target, bool expected)
    {
        Assert.Equal(expected, ArchiveSymbols.Matches(current, target));
    }

    [Theory]
    [InlineData(1, 0, 2)]
    [InlineData(2, 1, 2)]
    [InlineData(0, 2, 2)]
    [InlineData(0, 0, 0)]
    public void TurnsToMatch_counts_single_step_turns(int start, int target, int expected)
    {
        Assert.Equal(expected, ArchiveSymbols.TurnsToMatch(start, target));
    }

    [Fact]
    public void Chapter_lenses_start_two_turns_from_their_targets()
    {
        Assert.Equal(2, ArchiveSymbols.TurnsToMatch(1, 0));
        Assert.Equal(2, ArchiveSymbols.TurnsToMatch(2, 1));
        Assert.Equal(2, ArchiveSymbols.TurnsToMatch(0, 2));
    }
}
