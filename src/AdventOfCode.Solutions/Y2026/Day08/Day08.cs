using System.Formats.Asn1;
using System.Security;
using System.Text.RegularExpressions;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2026.Day08;

[Year(2026), Day(8)]
public class Day08 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var lines = input.Split('\n');
        lines.Dump();

        var seed = lines[0].Split()[1].Dump();

        var start = int.Parse(lines[1].Split()[2]) - 1;
        var length = int.Parse(lines[2].Split()[2]);

        var round = 1;
        do
        {
            var part = new string(seed[(round - 1)..(round + round - 1)].Reverse().ToArray());
            seed += part;
            round++;
        } while(seed.Length <= start + length);

        var password = seed[start..(start + length)];

        yield return new SolveResult(password); // Part 2
    }
}
