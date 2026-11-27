using AdventOfCode.Solutions.Core;

namespace AdventOfCode.Solutions.Y2015.Day01;

[Year(2015), Day(1)]
public class Day01 : ISolution
{
    public SolveResult SolvePart1(string input, IProgress<string>? progress = null)
    {
        string trimmed = input.Trim();
        progress?.Report($"Parsing {trimmed.Length} characters...");

        int floor = 0;
        foreach (char c in trimmed)
            floor += c == '(' ? 1 : -1;

        progress?.Report($"Final floor: {floor}");
        return new SolveResult(floor.ToString());
    }

    public SolveResult SolvePart2(string input, IProgress<string>? progress = null)
    {
        string trimmed = input.Trim();
        progress?.Report($"Searching for first basement entry in {trimmed.Length} characters...");

        int floor = 0;
        for (int i = 0; i < trimmed.Length; i++)
        {
            floor += trimmed[i] == '(' ? 1 : -1;
            if (floor == -1)
            {
                progress?.Report($"Entered basement at position {i + 1}");
                return new SolveResult((i + 1).ToString());
            }
        }

        return new SolveResult("Never entered basement..");
    }
}
