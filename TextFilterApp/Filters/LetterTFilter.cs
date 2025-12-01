using System;

namespace TextFilterApp.Filters;

public class LetterTFilter : ITextFilter
{
    public bool ShouldFilter(string word)
    {
        return word.IndexOf('t', StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
