using AdventOfCode.Solutions.Core;

namespace AdventOfCode.Solutions.YYEAR.DayNN;

[Year(YEARNUM), Day(DAYNUM)]
public class DayNN : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        yield return new SolveResult(""); // Part 1
        yield return new SolveResult(""); // Part 2
    }
}
