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
        var result = _input
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Aggregate(1, (acc, g) => acc * g.Key);

        return new(result.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var result = _input
            .GroupBy(x => x)
            .OrderBy(g => g.Count())
            .Take(3)
            .Aggregate(1, (acc, g) => acc * g.Key);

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
