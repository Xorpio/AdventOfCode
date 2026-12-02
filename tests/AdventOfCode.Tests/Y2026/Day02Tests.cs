using AdventOfCode.Solutions.Core;
using AdventOfCode.Solutions.Y2026.Day02;
using FluentAssertions;
using Xunit;

namespace AdventOfCode.Tests.Y2026;

public class Day02Tests
{
    private readonly Day02 _sut = new();

    private const string Example = """

        """;

    [Theory]
    [InlineData("roygbv", "11")]
    [InlineData("vbgyor", "30")]
    [InlineData("vvvvvv", "35")]
    public void Part1(string input, string output)
    {
        ((ISolution)_sut).SolvePart1(input).Answer.Should().Be(output);
    }

    [Theory]
    [InlineData("rybryb", "32")]
    [InlineData("vrvbvg", "33")]
    [InlineData("groovyyoyo", "55")]
    [InlineData("roygbvroygbvroygbv", "103")]
    public void Part2(string input, string output)
    {
        ((ISolution)_sut).SolvePart2(input).Answer.Should().Be(output);
    }
}
