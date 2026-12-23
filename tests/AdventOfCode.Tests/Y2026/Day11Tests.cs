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
    [InlineData(31, 33, "acc = acc + -5")]
    [InlineData(21, 23, "acc = acc - -5")]
    [InlineData(21, 23, "acc = acc + 5")]
    [InlineData(31, 33, "acc = acc - 5")]
    [InlineData(31, 33, "acc = -5 + acc")]
    [InlineData(-33, -31, "acc = -5 - acc")]
    [InlineData(21, 23, "acc = 5 + acc")]
    [InlineData(-23, -21, "acc = 5 - acc")]
    public void Part2(decimal expectedFrom, decimal expectedTo, string line)
    {
        var words = line.Split();

        var nums = Regex.Matches(line, @"-?\d+")
            .SelectMany(m => m.Captures.Select(c => c.Value))
            .Select(decimal.Parse)
            .ToArray();

        var ans = _sut.AdjustRange((26,28), words, nums);

        ans.from.Should().Be(expectedFrom);
        ans.to.Should().Be(expectedTo);
    }

    [Fact]
    public void OptimizeRangesTest()
    {

        _sut.OptimizeRanges([]).Should().HaveCount(0);
        _sut.OptimizeRanges([(1,1)]).Should().HaveCount(1);
        _sut.OptimizeRanges([(1,1), (2,2)]).Should().HaveCount(1);
        _sut.OptimizeRanges([(1,1), (2,2)]).Should().BeEquivalentTo([(1,2)]);
        _sut.OptimizeRanges([(1,2), (2,2)]).Should().BeEquivalentTo([(1,2)]);
        _sut.OptimizeRanges([(1,5), (2,2)]).Should().BeEquivalentTo([(1,5)]);
        _sut.OptimizeRanges([(1,5), (3,3), (5,5)]).Should().BeEquivalentTo([(1,5)]);
        _sut.OptimizeRanges([(1,5), (5,5), (3,3)]).Should().BeEquivalentTo([(1,5)]);
        _sut.OptimizeRanges([(1,5), (6,8), (3,3)]).Should().BeEquivalentTo([(1,8)]);
        _sut.OptimizeRanges([(1,5), (7,8), (3,3)]).Should().BeEquivalentTo([(1,5),(7,8)]);
    }

    [Fact]
    public void newRangeCalc()
    {
        var line = "acc = 4769 - acc if acc < 2385";
        var words = line.Split();

        var nums = Regex.Matches(line, @"-?\d+")
            .SelectMany(m => m.Captures.Select(c => c.Value))
            .Select(decimal.Parse)
            .ToArray();
        (decimal from, decimal to) input = (2380,2390);
        IEnumerable<(decimal from, decimal to)> ans = _sut.CalcNewRanges(input, words, nums);

        IEnumerable<(decimal from, decimal to)> expected = [(2379,2384),(2385,2390)];
        ans.Should().BeEquivalentTo(expected);
        /*
        acc = 4769 - acc if acc < 2385
        newrange => 2379, 2389
        (2379,2384),(2385,2390)

        out => ()
        */
    }
    [Fact]
    public void newRangeCalc2()
    {
        // a = b + 1 if b > 2380
        // a - 1 = b + 1 - 1
        // b = a - 1 

        var line = "acc = acc + 1 if acc > 2380";
        var words = line.Split();

        var nums = Regex.Matches(line, @"-?\d+")
            .SelectMany(m => m.Captures.Select(c => c.Value))
            .Select(decimal.Parse)
            .ToArray();
        (decimal from, decimal to) input = (2384,2385);
        IEnumerable<(decimal from, decimal to)> ans = _sut.CalcNewRanges(input, words, nums);

        IEnumerable<(decimal from, decimal to)> expected = [(2380, 2380)];
        ans.Should().BeEquivalentTo(expected);

        /*
        acc = 4769 - acc if acc < 2385
        newrange => 2379, 2389
        (2379,2384),(2385,2390)

        out => ()
        */
    }
}
