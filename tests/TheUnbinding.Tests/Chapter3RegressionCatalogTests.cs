using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class Chapter3RegressionCatalogTests
{
    [Fact]
    public void Catalog_covers_the_three_voices_and_optional_hints()
    {
        var cases = Chapter3RegressionCatalog.Cases;
        Assert.Equal(6, cases.Count);
        Assert.Equal(cases.Count, cases.Select(c => c.Name).Distinct().Count());
        Assert.Contains(cases, c => c.VesperChoice == 0 && c.Hint == 0);
        Assert.Contains(cases, c => c.VesperChoice == 1 && c.Hint == 1);
        Assert.Contains(cases, c => c.VesperChoice == 2 && c.Hint == 0);
        Assert.Contains(cases, c => c.VesperChoice == 0 && c.Hint == 1);
        Assert.Contains(cases, c => c.VesperChoice == 1 && c.Hint == 0);
        Assert.Contains(cases, c => c.VesperChoice == 2 && c.Hint == 1);
    }
}
