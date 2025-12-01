using TextFilterApp.Filters;
using Xunit;

namespace TextFilterApp.Tests.Filters;

public class LengthFilterTests
{
    [Theory]
    [InlineData("a", true)]
    [InlineData("ab", true)]
    [InlineData("abc", false)]
    [InlineData("abcd", false)]
    public void ShouldFilter_Correctly(string word, bool expected)
    {
        var filter = new LengthFilter();
        var result = filter.ShouldFilter(word);

        Assert.Equal(expected, result);
    }
}
