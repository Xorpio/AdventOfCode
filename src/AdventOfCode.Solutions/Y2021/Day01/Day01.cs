using System.Configuration.Assemblies;
using System.Security.Cryptography;
using AdventOfCode.Solutions.Core;

namespace AdventOfCode.Solutions.Y2021.Day01;

[Year(2021), Day(1)]
public class Day01 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var nums = input.Split(Environment.NewLine)
        .Select(int.Parse)
        .ToArray();

        var ans = nums.Zip(nums.Skip(1), (current, next) => (current, next))
        .Count(t => t.current < t.next);

        var size = 3;
        var windows = Enumerable.Range(0, nums.Length - size + 1)
            .Select(i => nums[i..(i + size)])
            .Select(a => a.Sum());

        var ans2 = windows.Zip(windows.Skip(1), (current, next) => (current, next))
            .Count(t => t.current < t.next);

        yield return new SolveResult(ans.ToString()); // Part 1
        yield return new SolveResult(ans2.ToString()); // Part 1
    }
}
