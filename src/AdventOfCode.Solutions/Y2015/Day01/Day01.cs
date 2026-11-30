using AdventOfCode.Solutions.Core;

namespace AdventOfCode.Solutions.Y2015.Day01;

[Year(2015), Day(1)]
public class Day01 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        string trimmed = input.Trim();
        progress?.Report($"Parsing {trimmed.Length} characters...");

        int floor = 0;
        int basementPosition = -1;

        for (int i = 0; i < trimmed.Length; i++)
        {
            floor += trimmed[i] == '(' ? 1 : -1;
            if (floor == -1 && basementPosition == -1)
            {
                basementPosition = i + 1;
                progress?.Report($"Entered basement at position {basementPosition}");
            }
        }

        progress?.Report($"Final floor: {floor}");

        yield return new SolveResult(basementPosition == -1 ? "Never entered basement.." : basementPosition.ToString(), Part: 2);
        yield return new SolveResult(floor.ToString(), Part: 1);
        yield return new SolveResult("Jaja part 3", Part: 3);
    }
}
