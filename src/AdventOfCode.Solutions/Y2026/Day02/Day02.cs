using System.Data;
using AdventOfCode.Solutions.Core;
using Dumpify;
using Microsoft.VisualBasic;

namespace AdventOfCode.Solutions.Y2026.Day02;

[Year(2026), Day(2)]
public class Day02 : Solution
{
    private static Dictionary<string, int> _mem = new();
    private static string map = "oygbvr";

    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var part1 = findCount(input);

        yield return new SolveResult(part1.ToString()); // Part 2

        input = new string(input.OrderByDescending(c => map.IndexOf(c)).ToArray());

        var part2 = findCount(input);

        yield return new SolveResult(part2.ToString()); // Part 2
    }

    private int findCount(string input)
    {
        input.Dump();
        var current = 'r';
        var count = 0;
        foreach (var c in input)
        {
            if (_mem.ContainsKey($"{current}{c}"))
            {
                count += _mem[$"{current}{c}"];
                current = c;
                continue;
            }

            var index = map.IndexOf(current);
            var steps = 0;
            do
            {
                steps++;
                index = (index + 1) % map.Length;
            } while (map[index] != c);

            _mem[$"{current}{c}"] = steps;
            count += steps;
            current = c;
        }

        return count;
    }
}
