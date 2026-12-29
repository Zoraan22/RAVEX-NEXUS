using Ravex.Nexus.Core;
using Xunit;

namespace Ravex.Nexus.Tests;

public class UrlUtilitiesTests
{
    [Theory]
    [InlineData("github.com", "https://github.com")]
    [InlineData("localhost", "https://localhost")]
    [InlineData("localhost:8080", "https://localhost:8080")]
    [InlineData("https://example.com/path", "https://example.com/path")]
    [InlineData("ravex://newtab", "ravex://newtab")]
    public void Normalize_ReturnsExpectedAddress(string input, string expected)
    {
        Assert.Equal(expected, UrlUtilities.Normalize(input));
    }

    [Fact]
    public void Normalize_SearchesPlainText()
    {
        var result = UrlUtilities.Normalize("chromium web browser");
        Assert.StartsWith("https://www.google.com/search?q=", result);
    }
}
