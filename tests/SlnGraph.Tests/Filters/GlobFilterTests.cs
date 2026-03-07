using FluentAssertions;
using SlnGraph.Filters;
using Xunit;

namespace SlnGraph.Tests.Filters;

public class GlobFilterTests
{
    [Fact]
    public void MatchesExactString()
    {
        GlobFilter.Matches("MyApp.Core", "MyApp.Core").Should().BeTrue();
    }

    [Fact]
    public void MatchesSingleWildcard()
    {
        GlobFilter.Matches("MyApp.Core", "MyApp.*").Should().BeTrue();
        GlobFilter.Matches("MyApp.Api", "MyApp.*").Should().BeTrue();
        GlobFilter.Matches("OtherApp.Core", "MyApp.*").Should().BeFalse();
    }

    [Fact]
    public void MatchesDoubleWildcard()
    {
        GlobFilter.Matches("src/MyApp.Tests", "**/*.Tests").Should().BeTrue();
        GlobFilter.Matches("tests/unit/MyApp.Tests", "**/*.Tests").Should().BeTrue();
    }

    [Fact]
    public void DoesNotMatchNonMatching()
    {
        GlobFilter.Matches("MyApp.Core", "OtherApp.*").Should().BeFalse();
        GlobFilter.Matches("Something.Else", "MyApp.*").Should().BeFalse();
    }

    [Fact]
    public void MatchesWithoutPattern()
    {
        // Empty or null pattern should match everything or be handled gracefully
        GlobFilter.Matches("MyApp.Core", "").Should().BeTrue();
        GlobFilter.Matches("MyApp.Core", "*").Should().BeTrue();
    }
}
