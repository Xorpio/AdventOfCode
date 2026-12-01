using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2019.Day01;

[Year(2019), Day(1)]
public class Day01 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        decimal count = 0;
        decimal count2 = 0;
        foreach (var line in input.Split(Environment.NewLine))
        {
            var num = decimal.Parse(line);
            count += Math.Floor(num / 3) - 2;

            do
            {
                num = Math.Floor(num / 3) - 2;
                if (num > 0)
                    count2 += num;
            } while (num > 0);
        }

        yield return new SolveResult(count.ToString()); // Part 1
        yield return new SolveResult(count2.ToString()); // Part 2
    }
}
