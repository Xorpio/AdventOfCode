using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2015.Day05;

[Year(2015), Day(5)]
public class Day05 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var part1 = 0;
        var part2 = 0;
        foreach (var line in input.Split(Environment.NewLine))
        {
            var vowels = Regex.Count(line, "[aeiou]");
            var doubles = Regex.Count(line, "(.)\\1");
            var forbidden = Regex.Count(line, "(ab|cd|pq|xy)");

            var pairs = Regex.Count(line, @"(..).*\1");
            var one = Regex.Count(line, @"(.).\1");

            if (vowels > 2 && doubles > 0 && forbidden == 0)
                part1++;
            if (pairs > 0 && one > 0)
                part2++;
        }

        yield return new SolveResult(part1.ToString()); // Part 1
        yield return new SolveResult(part2.ToString()); // Part 1
    }
}
