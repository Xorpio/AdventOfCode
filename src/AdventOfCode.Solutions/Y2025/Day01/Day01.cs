using System.ComponentModel;
using AdventOfCode.Solutions.Core;
using Dumpify;
using Microsoft.Extensions.Caching.Memory;

namespace AdventOfCode.Solutions.Y2025.Day01;

[Year(2025), Day(1)]
public class Day01 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        int part1 = 0;
        int part2 = 0;
        int pos = 50;
        foreach (var line in input.Split(Environment.NewLine))
        {
            var dir = line[0];
            var val = int.Parse(line[1..]);

            if (dir == 'R')
            {
                part2 += (pos + val) / 100;
                pos = (pos + val) % 100;
            }
            else
            {
                var firstZero = pos == 0 ? 100 : pos;
                if (val >= firstZero)
                    part2 += (val - firstZero) / 100 + 1;

                pos = ((pos - val) % 100 + 100) % 100;
            }

            if (pos == 0)
                part1++;
        }

        yield return new SolveResult(part1.ToString()); // Part 1
        yield return new SolveResult(part2.ToString()); // Part 2
    }
}
