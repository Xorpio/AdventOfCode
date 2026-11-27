namespace AdventOfCode.Solutions.Core;

/// <summary>
/// Base class for single-pass solutions. Override <see cref="Solve"/> and yield
/// the Part 1 answer first, then Part 2.
/// </summary>
public abstract class Solution : ISolution
{
    public abstract IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null);

    SolveResult ISolution.SolvePart1(string input, IProgress<string>? progress)
        => Solve(input, progress).First();

    SolveResult ISolution.SolvePart2(string input, IProgress<string>? progress)
        => Solve(input, progress).ElementAt(1);
}
