using System.Formats.Asn1;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2024.Day01;

[Year(2024), Day(1)]
public class Day01 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var list1 = new List<int>();
        var list2 = new List<int>();

        foreach (var line in input.Split(Environment.NewLine))
        {
            var words = line.Split();

            list1.Add(int.Parse(words[0]));
            list2.Add(int.Parse(words[^1]));
        }

        var zip = list1
            .Order()
            .Zip(list2.Order())
            .Select(t => Math.Abs(t.First - t.Second))
            .Sum();

        decimal count = 0;
        foreach (var f in list1)
        {
            count += f * list2.Count(i => i == f);
        }

        yield return new SolveResult(zip.ToString()); // Part 1
        yield return new SolveResult(count.ToString()); // Part 2
    }
}
