using AdventOfCode.Solutions.Core;
using Dumpify;
using Spectre.Console;

namespace AdventOfCode.Solutions.Y2017.Day01;

[Year(2017), Day(1)]
public class Day01 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        decimal countPart1 = 0;
        decimal countPart2 = 0;
        int half = (int)Math.Floor((decimal)input.Length / 2);
        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == input[(i + 1) % input.Length])
            {
                countPart1 += decimal.Parse(input[i].ToString());
            }

            if (input[i] == input[(i + half) % input.Length])
            {
                countPart2 += decimal.Parse(input[i].ToString());
            }
        }

        yield return new SolveResult(countPart1.ToString()); // Part 1

        yield return new SolveResult(countPart2.ToString()); // Part 2
    }
}
