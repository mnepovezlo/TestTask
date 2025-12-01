namespace TextFilterApp.Filters;

public class LengthFilter : ITextFilter
{
    public bool ShouldFilter(string word)
    {
        return word.Length < 3;
    }
}
