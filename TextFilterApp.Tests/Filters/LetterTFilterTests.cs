using TextFilterApp.Filters;
using Xunit;

namespace TextFilterApp.Tests.Filters;

public class LetterTFilterTests
{
    [Theory]
    [InlineData("tea", true)]
    [InlineData("eat", true)]
    [InlineData("coFFee", false)]
    [InlineData("Time", true)]
    public void ShouldFilter_Correctly(string word, bool expected)
    {
        var filter = new LetterTFilter();
        var result = filter.ShouldFilter(word);

        Assert.Equal(expected, result);
    }
}
