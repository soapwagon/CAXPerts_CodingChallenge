using CAXPerts_CodingChallenge.Interfaces;

namespace CAXPerts_CodingChallenge.Modules;

/// <summary>
/// This class analyzes all available strings and matches them with the existing number patterns.
/// </summary>
public class NumberAnalyzer : IAnalyzer
{
    private static readonly Dictionary<string, int> NUMBER_STRINGS = new()
    {
        { "| \n| \n| \n| \n", 1 },
        { "---   \n _|   \n|     \n---   \n", 2 },
        { "---  \n /   \n \\   \n--   \n", 3 },
        { "|   |  \n|___|  \n    |  \n    |  \n", 4 },
        { "-----\n|___\n    |\n____|\n", 5 }
    };
    
    /// <summary>
    /// Compare each number with the fixed number of patterns in NUMBER_STRINGS and add them to the result collection.
    /// </summary>
    /// <param name="segments">An array of segmented number strings.</param>
    /// <returns>An integer array of numbers recognized.</returns>
    public int[] AnalyzeSegments(string[] segments)
    {
        var numbers = new int[segments.Length];

        for (var i = 0; i < segments.Length; i++)
        {
            numbers[i] = FindNumber(segments[i]);
        }
        return numbers;
    }

    /// <summary>
    /// Finds the correct number according to the current pattern.
    /// </summary>
    /// <param name="number">The number to compare patterns with.</param>
    /// <returns>The recognized number. -1 if no number has been found.</returns>
    private int FindNumber(string number)
    {
        foreach (var numberString in NUMBER_STRINGS.Keys)
        {
            if (number.Contains(numberString))
            {
                return NUMBER_STRINGS[numberString];
            }
        }
        return -1;
    }
}