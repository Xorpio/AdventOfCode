namespace AdventOfCode.Solutions.Core;

public interface ISolution
{
    SolveResult SolvePart1(string input, IProgress<string>? progress = null);
    SolveResult SolvePart2(string input, IProgress<string>? progress = null);

    // Returns [part1, part2]. Override in Solution for a single-pass implementation.
    IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        yield return SolvePart1(input, progress);
        yield return SolvePart2(input, progress);
    }
}
