using System.Text;

namespace AoC_2026;

public class Day_02 : BaseDay
{
    private static readonly string Sequence = "roygbv";

    private static readonly int SequenceLength = Sequence.Length;

    private readonly string _input;

    public Day_02()
    {
        _input = ParseInput();
    }

    public override ValueTask<string> Solve_1()
    {
        var result = CalculateDistance(_input);

        return new(result.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        StringBuilder newInput = new(_input.Length);

        var sortedInput = _input
            .GroupBy(ch => ch)
            .OrderByDescending(g => Sequence.IndexOf(g.Key))
            .ToList();

        // Always bl...red, always red!
        foreach (var ch in sortedInput.Last())
        {
            newInput.Append(ch);
        }

        // sortedInput.Count instead of Sequence.Length due to potentially missing colors
        foreach (var col in sortedInput.Take((sortedInput.Count - 1)))
        {
            foreach (var ch in col)
            {
                newInput.Append(ch);
            }
        }

        var result = CalculateDistance(newInput.ToString());

        return new(result.ToString());
    }

    private int CalculateDistance(string input)
    {
        int result = 0;
        var currentIndex = 0;

        foreach (var ch in input)
        {
            var nextIndex = Sequence.IndexOf(ch);

            if (nextIndex > currentIndex)
            {
                result += nextIndex - currentIndex;
            }
            else
            {
                result += (SequenceLength - currentIndex);
                result += nextIndex;
            }

            currentIndex = nextIndex;
        }

        return result;
    }

    private string ParseInput()
    {
        var file = new ParsedFile(InputFilePath);

        return file.ToSingleString();
    }
}
