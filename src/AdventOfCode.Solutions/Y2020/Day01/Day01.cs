using AdventOfCode.Solutions.Core;

namespace AdventOfCode.Solutions.Y2020.Day01;

[Year(2020), Day(1)]
public class Day01 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var lines = input.Split(Environment.NewLine)
            .Select(int.Parse)
            .ToArray();
        for (int i = 0; i < lines.Length; i++)
            for (int ii = i + 1; ii < lines.Length; ii++)
            {
                if (lines[i] + lines[ii] == 2020)
                    yield return new SolveResult((lines[i] * lines[ii]).ToString(), null, 1); // Part 1
                for (int iii = ii + 1; iii < lines.Length; iii++)
                {
                    if (lines[i] + lines[ii] + lines[iii] == 2020)
                        yield return new SolveResult((lines[i] * lines[ii] * lines[iii]).ToString(), null, 2); // Part 1
                }
            }
    }
}
