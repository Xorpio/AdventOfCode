using AdventOfCode.Solutions.Core;
using Xunit;

namespace AdventOfCode.Tests;

public class SolveTimerTests
{
    [Fact]
    public void Measure_Reports_Around_Operation_And_Returns_Result()
    {
        var messages = new List<string>();
        var progress = new SyncProgress(messages.Add);

        int result = SolveTimer.Measure(() =>
        {
            progress.Report("Working");
            return 42;
        }, progress);

        Assert.Equal(42, result);
        Assert.Equal(3, messages.Count);
        Assert.Equal("Solving started.", messages[0]);
        Assert.Equal("Working", messages[1]);
        Assert.StartsWith("Solving elapsed: ", messages[2]);
    }

    [Fact]
    public void Measure_Reports_Elapsed_When_Operation_Throws()
    {
        var messages = new List<string>();
        var progress = new SyncProgress(messages.Add);

        Assert.Throws<InvalidOperationException>(() =>
            SolveTimer.Measure<int>(() => throw new InvalidOperationException(), progress));

        Assert.Equal(2, messages.Count);
        Assert.Equal("Solving started.", messages[0]);
        Assert.StartsWith("Solving elapsed: ", messages[1]);
    }

    private sealed class SyncProgress(Action<string> callback) : IProgress<string>
    {
        public void Report(string value) => callback(value);
    }
}
