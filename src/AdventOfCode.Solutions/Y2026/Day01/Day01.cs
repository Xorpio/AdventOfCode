using System.Diagnostics.SymbolStore;
using AdventOfCode.Solutions.Core;

namespace AdventOfCode.Solutions.Y2026.Day01;

[Year(2026), Day(1)]
public class Day01 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var dict = new Dictionary<string,int>();
        foreach(var line in input.Split(Environment.NewLine))
        {
            if(string.IsNullOrEmpty(line))
                continue;
            if (!dict.ContainsKey(line))
            {
                dict[line] = 0;
            }

            dict[line]++;
        }

        var ans1 = dict.OrderByDescending(kv => kv.Value)
        .Take(3)
        .Select(kv => int.Parse(kv.Key)).ToArray();
        var ans2 = dict.OrderByDescending(kv => kv.Value)
        .Take(3)
        .Select(kv => int.Parse(kv.Key)).ToArray();
        yield return new SolveResult((ans1[0] * ans1[1] * ans1[2]).ToString()); // Part 1
        yield return new SolveResult((ans2[0] * ans2[1] * ans2[2]).ToString()); // Part 1
    }
}
