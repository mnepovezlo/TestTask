using System;
using System.Collections.Generic;
using System.IO;
using TextFilterApp.Filters;

namespace TextFilterApp;

class Program
{
    static void Main(string[] args)
    {
        string inputFilePath = "input.txt";

        if (args.Length > 0)
        {
            inputFilePath = args[0];
        }

        if (!File.Exists(inputFilePath))
        {
            Console.WriteLine($"Error: File '{inputFilePath}' not found.");
            return;
        }

        try
        {
            string text = File.ReadAllText(inputFilePath);

            var filters = new List<ITextFilter>
            {
                new VowelMiddleFilter(),
                new LengthFilter(),
                new LetterTFilter(),
            };

            var processor = new TextProcessor(filters);
            string result = processor.ProcessText(text);

            Console.WriteLine(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
