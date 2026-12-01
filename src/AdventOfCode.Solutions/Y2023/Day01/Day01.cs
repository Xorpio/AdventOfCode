using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2023.Day01;

[Year(2023), Day(1)]
public class Day01 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        decimal count = 0;
        decimal part2 = 0;
        foreach (var line in input.Split(Environment.NewLine))
        {
            char[] digits = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '0'];
            // var first = line.FirstOrDefault(l => digits.Contains(l));
            // var last = line.LastOrDefault(l => digits.Contains(l));
            // count += decimal.Parse($"{first}{last}");
            var word = line;

            word = word.Replace("one", "o1e");
            word = word.Replace("two", "t2o");
            word = word.Replace("three", "t3e");
            word = word.Replace("four", "f4r");
            word = word.Replace("five", "f5e");
            word = word.Replace("six", "s6x");
            word = word.Replace("seven", "s7n");
            word = word.Replace("eight", "e8t");
            word = word.Replace("nine", "n9e");

            var first = word.First(l => digits.Contains(l));
            var last = word.Last(l => digits.Contains(l));
            $"{first}{last}".Dump();
            part2 += decimal.Parse($"{first}{last}");
        }

        yield return new SolveResult(count.ToString()); // Part 1
        yield return new SolveResult(part2.ToString()); // Part 2
    }
}
