using System.Diagnostics;

namespace AdventOfCode.Solutions.Core;

public static class SolveTimer
{
    public static T Measure<T>(Func<T> solve, IProgress<string>? progress = null)
    {
        progress?.Report("Solving started.");
        var stopwatch = Stopwatch.StartNew();
        try
        {
            return solve();
        }
        finally
        {
            stopwatch.Stop();
            progress?.Report($"Solving elapsed: {stopwatch.Elapsed.TotalMilliseconds:F3} ms.");
        }
    }
}
