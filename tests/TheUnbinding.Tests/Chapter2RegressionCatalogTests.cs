using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class Chapter2RegressionCatalogTests
{
    [Fact]
    public void Catalog_covers_the_three_voices_and_optional_hints()
    {
        var cases = Chapter2RegressionCatalog.Cases;
        Assert.Equal(6, cases.Count);
        Assert.Equal(cases.Count, cases.Select(c => c.Name).Distinct().Count());
        Assert.Contains(cases, c => c.OrinChoice == 0 && c.Hint == 0);
        Assert.Contains(cases, c => c.OrinChoice == 1 && c.Hint == 1);
        Assert.Contains(cases, c => c.OrinChoice == 2 && c.Hint == 0);
        Assert.Contains(cases, c => c.OrinChoice == 0 && c.Hint == 1);
        Assert.Contains(cases, c => c.OrinChoice == 1 && c.Hint == 0);
        Assert.Contains(cases, c => c.OrinChoice == 2 && c.Hint == 1);
    }
}
