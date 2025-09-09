using CAXPerts_CodingChallenge.Interfaces;

namespace CAXPerts_CodingChallenge.Modules;

public class NumberParser : INumberParser
{
    private const byte LINE_HEIGHT = 4;

    /// <summary>
    /// Reads in a txt file containing number patterns. Analyzes it and prints the recognized numbers in console.
    /// </summary>
    /// <param name="fileName">The fileName of the txt file</param>
    public async Task ParseNumberFile(string fileName)
    {
        var numbers = await ReadLinesIntoMatrix(fileName);
        for (int i = 0; i < numbers.GetLength(0); i++)
        {
            var whitespaces = FindWhitespaces(numbers, i);
            var cuttingPoints = FindCuttingPoints(whitespaces);
            var numberSegments = CreateNumberSegments(numbers, i, cuttingPoints);
            var trimmedNumberSegments = TrimWhitespace(numberSegments);
            
            NumberAnalyzer analyzer = new NumberAnalyzer();
            var numberResults = analyzer.AnalyzeSegments(trimmedNumberSegments);

            Console.WriteLine(string.Join(", ",  numberResults));
        }
    }
    
    /// <summary>
    /// Converts all lines from the txt file into a matrix, with LINE_HEIGHT as divider between dimensions.
    /// </summary>
    /// <param name="inputFile">The input file to read text from.</param>
    /// <returns>A string matrix with the appropriate dimensions.</returns>
    private async Task<string[,]> ReadLinesIntoMatrix(string inputFile)
    {
        var lines = await File.ReadAllLinesAsync(inputFile);
        var numberLines = (lines.Length / LINE_HEIGHT);
        string[,] numbers = new string[numberLines, LINE_HEIGHT];

        for (int i = 0; i < numberLines; i++)
        {
            for (int j = 0; j < LINE_HEIGHT; j++)
            {
                numbers[i, j] = lines[j + (i * LINE_HEIGHT)];
            }
        }
        
        return numbers;
    }

    /// <summary>
    /// Trims whitespace from number segments, so different whitespace numbers won't matter.
    /// </summary>
    /// <param name="numberSegments">The available number segments over a unit of the defined LINE_HEIGHT.</param>
    /// <returns>The trimmed version of the number segments.</returns>
    private string[] TrimWhitespace(string[] numberSegments)
    {
        var trimmedNumberSegments = new string[numberSegments.Length];

        for (var i = 0; i < numberSegments.Length; i++)
        {
            var segment = numberSegments[i];
            var whitespaceLength = segment.Length - segment.TrimStart(' ').Length;
            if (whitespaceLength > 0)
            {
                var segmentToTrim = segment.Split("\n").Select(s => s.Length > whitespaceLength ? s.Substring(whitespaceLength) : s);
                trimmedNumberSegments[i] = string.Join("\n", segmentToTrim);
            }
            else 
            {
                trimmedNumberSegments[i] = segment;
            }
        }

        return trimmedNumberSegments;
    }

    /// <summary>
    /// Cuts out each number into its own string.
    /// </summary>
    /// <param name="numbers">The matrix of numbers separated by segment lines.</param>
    /// <param name="lineNumber">The current line number to evaluate.</param>
    /// <param name="cuttingPoints">The indices at where to cut.</param>
    /// <returns>An array of strings containing number segments.</returns>
    private string[] CreateNumberSegments(string[,] numbers, int lineNumber, List<int> cuttingPoints)
    {
        string[] numberSegments = new string[cuttingPoints.Count + 1];

        for (int i = 0; i < cuttingPoints.Count + 1; i++)
        {
            string segment = "";
            int currentCuttingPoint;
            int length;
            
            // special cases 0 and end cut
            if (i == 0)
            {
                currentCuttingPoint = 0;
                length = cuttingPoints[i];
            }

            else if (i == cuttingPoints.Count)
            {
                currentCuttingPoint = cuttingPoints[i  - 1];
                length = -1;
            }

            else
            {
                currentCuttingPoint = cuttingPoints[i - 1];
                length = cuttingPoints[i] - currentCuttingPoint;
            }

            for (int j = 0; j < LINE_HEIGHT; j++)
            {
                var line = numbers[lineNumber, j];

                if (length == -1)
                {
                    segment += line.Substring(currentCuttingPoint, line.Length - currentCuttingPoint) + "\n";
                }

                else
                {
                    segment += line.Substring(currentCuttingPoint, length) + "\n";
                }
            }
            
            numberSegments[i] = segment;
        }
        
        return numberSegments;
    }
    
    /// <summary>
    /// Search for whitespaces to later find a cutting point for each number.
    /// </summary>
    /// <param name="numbers">The matrix of numbers separated by segment lines.</param>
    /// <param name="lineNumber">The current line number to evaluate.</param>
    /// <returns>A dictionary containing a list of whitespace indices for each line.</returns>
    private Dictionary<int, List<int>> FindWhitespaces(string[,] numbers, int lineNumber)
    {
        Dictionary<int, List<int>> whiteSpaceIndices = new Dictionary<int, List<int>>();
        
        // go through line by line and find whitespaces
        for (int i = 0; i < LINE_HEIGHT; i++)
        {
            var line =  numbers[lineNumber, i];
            for (int j = 0; j < line.Length; j++)
            {
                if (line[j] != ' ') continue;
                if (!whiteSpaceIndices.ContainsKey(i))
                {
                    whiteSpaceIndices.Add(i, new List<int>());
                }
                whiteSpaceIndices[i].Add(j);
            }
        }
        return whiteSpaceIndices;
    }

    private List<int> FindCuttingPoints(Dictionary<int, List<int>> whitespaceIndices)
    {
        List<int> potentialCuttingPoints = new List<int>();
        whitespaceIndices[0].ForEach(w => potentialCuttingPoints.Add(w));
        
        // find out which whitespaces exist across the given number height
        for (int i = 1; i < whitespaceIndices.Keys.Count; i++)
        { 
            var whitespaces = whitespaceIndices[i]; 
            potentialCuttingPoints = potentialCuttingPoints.Intersect(whitespaces).ToList();
        }
        
        // reduce cuttingPoints to one per number
        List<int> cuttingPoints = new List<int>();
        
        for (int i = 0; i < potentialCuttingPoints.Count; i++)
        {
            // Add the last point always
            if (i + 1 == potentialCuttingPoints.Count)
            {
               cuttingPoints.Add(potentialCuttingPoints[i]);
               break;
            }
            if (potentialCuttingPoints[i + 1] - potentialCuttingPoints[i] != 1)
            {
                cuttingPoints.Add(potentialCuttingPoints[i]);
            }             
        }
        return cuttingPoints;
    }
}