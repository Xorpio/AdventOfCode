namespace AdventOfCode.Solutions.Core;

/// <summary>
/// Base class for single-pass solutions. Override <see cref="Solve"/> and yield results.
/// Set <see cref="SolveResult.Part"/> on each result when yielding out of order.
/// </summary>
public abstract class Solution : ISolution
{
    public abstract IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null);

    SolveResult ISolution.SolvePart1(string input, IProgress<string>? progress)
    {
        var results = Solve(input, progress).ToArray();
        return results.FirstOrDefault(r => r.Part == 1) ?? results[0];
    }

    SolveResult ISolution.SolvePart2(string input, IProgress<string>? progress)
    {
        var results = Solve(input, progress).ToArray();
        return results.FirstOrDefault(r => r.Part == 2) ?? results[1];
    }
}
