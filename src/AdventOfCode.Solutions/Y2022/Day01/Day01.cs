using AdventOfCode.Solutions.Core;

namespace AdventOfCode.Solutions.Y2022.Day01;

[Year(2022), Day(1)]
public class Day01 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        decimal count = 0;
        var counts = new List<decimal>();
        foreach (var line in input.Split(Environment.NewLine))
        {
            if (string.IsNullOrEmpty(line))
            {
                counts.Add(count);

                count = 0;
            }
            else
            {
                var num = int.Parse(line);
                count += num;
            }
        }
        counts = counts.OrderDescending().ToList();
        yield return new SolveResult(counts.Max().ToString()); // Part 1
        yield return new SolveResult(counts.Take(3).Sum().ToString()); // Part 2
    }
}
