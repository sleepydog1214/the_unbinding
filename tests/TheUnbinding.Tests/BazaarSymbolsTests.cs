using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class BazaarSymbolsTests
{
    [Fact]
    public void Symbols_wrap_and_name_the_three_lanterns()
    {
        Assert.Equal(3, BazaarSymbols.Count);
        Assert.Equal("Dawn", BazaarSymbols.Name(0));
        Assert.Equal("Dusk", BazaarSymbols.Name(1));
        Assert.Equal("Twilight", BazaarSymbols.Name(2));
        Assert.Equal("Dawn", BazaarSymbols.Name(3));
        Assert.Equal("Twilight", BazaarSymbols.Name(-1));
    }

    [Fact]
    public void Next_cycles_through_the_three_lanterns()
    {
        Assert.Equal(1, BazaarSymbols.Next(0));
        Assert.Equal(2, BazaarSymbols.Next(1));
        Assert.Equal(0, BazaarSymbols.Next(2));
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(1, 1, true)]
    [InlineData(2, 2, true)]
    [InlineData(0, 1, false)]
    [InlineData(3, 0, true)]
    public void Matches_compares_wrapped_symbols(int current, int target, bool expected)
    {
        Assert.Equal(expected, BazaarSymbols.Matches(current, target));
    }

    [Theory]
    [InlineData(1, 0, 2)]
    [InlineData(2, 1, 2)]
    [InlineData(0, 2, 2)]
    [InlineData(0, 0, 0)]
    public void Turns_to_match_counts_single_steps(int start, int target, int expected)
    {
        Assert.Equal(expected, BazaarSymbols.TurnsToMatch(start, target));
    }
}
