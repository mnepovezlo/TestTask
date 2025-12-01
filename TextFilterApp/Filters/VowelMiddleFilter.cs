using System;

namespace TextFilterApp.Filters;

public class VowelMiddleFilter : ITextFilter
{
    private HashSet<char> _vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u' };

    public bool ShouldFilter(string word)
    {
        if (string.IsNullOrEmpty(word))
            return false;

        foreach (var index in GetMiddleIndices(word.Length))
        {
            if (_vowels.Contains(char.ToLowerInvariant(word[index])))
                return true;
        }

        return false;
    }

    private IEnumerable<int> GetMiddleIndices(int length)
    {
        yield return length / 2;

        if (length % 2 == 0)
            yield return (length / 2) - 1;
    }
}
