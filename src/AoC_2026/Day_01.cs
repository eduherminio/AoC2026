namespace AoC_2026;

public class Day_01 : BaseDay
{
    private readonly List<int> _input;

    public Day_01()
    {
        _input = ParseInput().ToList();
    }

    public override ValueTask<string> Solve_1()
    {
        var frequencyGroups = _input
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .ToList();

        var result = frequencyGroups[0].Key * frequencyGroups[1].Key * frequencyGroups[2].Key;

        return new(result.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var frequencyGroups = _input
            .GroupBy(x => x)
            .OrderBy(g => g.Count())
            .ToList();

        var result = frequencyGroups[0].Key * frequencyGroups[1].Key * frequencyGroups[2].Key;

        return new(result.ToString());
    }

    private IEnumerable<int> ParseInput()
    {
        var file = new ParsedFile(InputFilePath);

        while (!file.Empty)
        {
            var line = file.NextLine();

            yield return line.NextElement<int>();

            if (!line.Empty)
            {
                throw new();
            }
        }
    }
}
