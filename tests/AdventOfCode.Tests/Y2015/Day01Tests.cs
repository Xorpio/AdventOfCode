using AdventOfCode.Solutions.Core;
using AdventOfCode.Solutions.Y2015.Day01;
using Xunit;

namespace AdventOfCode.Tests.Y2015;

public class Day01Tests
{
    private readonly ISolution _sut = new Day01();

    [Theory]
    [InlineData("(())", "0")]
    [InlineData("()()", "0")]
    [InlineData("(((", "3")]
    [InlineData("(()(()(", "3")]
    [InlineData("))(((((", "3")]
    [InlineData("())", "-1")]
    [InlineData("))(", "-1")]
    [InlineData(")))", "-3")]
    [InlineData(")())())", "-3")]
    public void Part1_Returns_Correct_Floor(string input, string expected)
    {
        var result = _sut.SolvePart1(input);
        Assert.Equal(expected, result.Answer);
    }

    [Theory]
    [InlineData(")", "1")]
    [InlineData("()())", "5")]
    public void Part2_Returns_First_Basement_Position(string input, string expected)
    {
        var result = _sut.SolvePart2(input);
        Assert.Equal(expected, result.Answer);
    }

    [Fact]
    public void Part1_Reports_Progress()
    {
        var messages = new List<string>();
        // Use a synchronous IProgress implementation — Progress<T> dispatches via SynchronizationContext,
        // which is null in xUnit runners, so callbacks would fire on a thread pool after the method returns.
        _sut.SolvePart1("(())", new SyncProgress<string>(msg => messages.Add(msg)));
        Assert.NotEmpty(messages);
    }

    private sealed class SyncProgress<T>(Action<T> callback) : IProgress<T>
    {
        public void Report(T value) => callback(value);
    }
}
