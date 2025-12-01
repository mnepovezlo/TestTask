using System.Collections.Generic;
using System.Text;

namespace TextFilterApp;

public class TextProcessor
{
    private readonly IEnumerable<ITextFilter> _filters;

    public TextProcessor(IEnumerable<ITextFilter> filters)
    {
        _filters = filters;
    }

    public string ProcessText(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        var outputBuilder = new StringBuilder();
        var currentSequenceBuilder = new StringBuilder();
        bool isCurrentSequenceWord = IsWordChar(text[0]);

        foreach (char c in text)
        {
            bool isCurrentCharWord = IsWordChar(c);

            if (isCurrentCharWord == isCurrentSequenceWord)
            {
                currentSequenceBuilder.Append(c);
            }
            else
            {
                AppendSequence(outputBuilder, currentSequenceBuilder.ToString(), isCurrentSequenceWord);

                currentSequenceBuilder.Clear();
                currentSequenceBuilder.Append(c);
                isCurrentSequenceWord = isCurrentCharWord;
            }
        }

        if (currentSequenceBuilder.Length > 0)
        {
            AppendSequence(outputBuilder, currentSequenceBuilder.ToString(), isCurrentSequenceWord);
        }

        return outputBuilder.ToString();
    }

    private void AppendSequence(StringBuilder builder, string sequence, bool isWord)
    {
        if (isWord)
        {
            if (!ShouldFilter(sequence))
                builder.Append(sequence);
        }
        else
        {
            builder.Append(sequence);
        }
    }

    private bool IsWordChar(char c)
    {
        return char.IsLetterOrDigit(c);
    }

    private bool ShouldFilter(string word)
    {
        foreach (var filter in _filters)
        {
            if (filter.ShouldFilter(word))
                return true;
        }

        return false;
    }
}
