using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Text.Unicode;
using AdventOfCode.Solutions.Y2026.Day11;
using Dumpify;
using FluentAssertions;
using Spectre.Console;
using Xunit;

namespace AdventOfCode.Tests.Y2026;

public class Day11Tests
{
    private readonly Day11 _sut = new();

    private const string Example = """

        """;

    [Theory]
    [InlineData("acc = acc + -5")]
    [InlineData("acc = acc - -5")]
    [InlineData("acc = acc + 5")]
    [InlineData("acc = acc - 5")]
    [InlineData("acc = -5 + acc")]
    [InlineData("acc = -5 - acc")]
    [InlineData("acc = 5 + acc")]
    [InlineData("acc = 5 - acc")]
    public void Part2(string line)
    {
        var words = line.Split();

        var nums = Regex.Matches(line, @"-?\d+")
            .SelectMany(m => m.Captures.Select(c => c.Value))
            .Select(decimal.Parse)
            .ToArray();

        var ans = _sut.AdjustRange((2026,2026), words, nums);

        _sut.Step(line, words, nums, ans.from).Should().Be(2026);
    }

    [Fact]
    public void OptimizeRangesTest()
    {

        _sut.OptimizeRanges([]).Should().HaveCount(0);
        _sut.OptimizeRanges([(1,1)]).Should().HaveCount(1);
        _sut.OptimizeRanges([(1,1), (2,2)]).Should().HaveCount(2);
        _sut.OptimizeRanges([(1,2), (2,2)]).Should().BeEquivalentTo([(1,2)]);
        _sut.OptimizeRanges([(1,5), (2,2)]).Should().BeEquivalentTo([(1,5)]);
        _sut.OptimizeRanges([(1,5), (3,3), (5,5)]).Should().BeEquivalentTo([(1,5)]);
    }

    [Fact]
    public void nerRangeCalc()
    {
        var line = "acc = 4769 - acc if acc < 2385";
        var words = line.Split();

        var nums = Regex.Matches(line, @"-?\d+")
            .SelectMany(m => m.Captures.Select(c => c.Value))
            .Select(decimal.Parse)
            .ToArray();

        IEnumerable<(decimal from, decimal to)> ans = _sut.CalcNewRanges((2380,2390), words, nums);

        IEnumerable<(decimal from, decimal to)> expected = [(2389,2379)];
        ans.Should().BeEquivalentTo(expected);
    }
}
