using TextFilterApp.Filters;
using Xunit;

namespace TextFilterApp.Tests.Filters;

public class VowelMiddleFilterTests
{
    [Theory]
    [InlineData("clean", true)]
    [InlineData("what", true)]
    [InlineData("currently", true)]
    [InlineData("the", false)]
    [InlineData("rather", false)]
    [InlineData("a", true)]
    [InlineData("ab", true)]
    [InlineData("z", false)]
    public void ShouldFilter_Correctly(string word, bool expected)
    {
        var filter = new VowelMiddleFilter();
        var result = filter.ShouldFilter(word);

        Assert.Equal(expected, result);
    }
}
