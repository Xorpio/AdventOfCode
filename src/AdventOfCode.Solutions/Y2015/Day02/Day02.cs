using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2015.Day02;

[Year(2015), Day(2)]
public class Day02 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        decimal part1 = 0;
        decimal part2 = 0;
        foreach (var line in input.Split(Environment.NewLine))
        {
            var d = line.Split('x').Select(decimal.Parse).ToArray();
            d = d.Order().ToArray();
            decimal[] sides = [d[0] * d[1], d[1] * d[2], d[2] * d[0]];

            part1 += (2 * sides[0]) + (2 * sides[1]) + (2 * sides[2]) + sides.Min();

            part2 += (d.Take(2).Sum() * 2) + d.Aggregate((decimal)1, (x, y) => x * y);
        }

        yield return new SolveResult(part1.ToString()); // Part 1
        yield return new SolveResult(part2.ToString()); // Part 2
    }
}
