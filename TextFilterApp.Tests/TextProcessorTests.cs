using System.Collections.Generic;
using TextFilterApp.Filters;
using Xunit;

namespace TextFilterApp.Tests;

public class TextProcessorTests
{
    [Theory]
    [InlineData("abc apple", "abc apple")]
    [InlineData("four five ten set ", "    ")]
    public void ProcessText_ShouldReturnExpectedResult(string input, string expected)
    {
        var filters = new List<ITextFilter>
        {
            new VowelMiddleFilter(),
            new LengthFilter(),
            new LetterTFilter(),
        };
        var processor = new TextProcessor(filters);

        string result = processor.ProcessText(input);

        Assert.Equal(expected, result);
    }
}
