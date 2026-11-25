namespace AdventOfCode.Solutions.Core;

public interface ISolution
{
    SolveResult SolvePart1(string input, IProgress<string>? progress = null);
    SolveResult SolvePart2(string input, IProgress<string>? progress = null);
}
