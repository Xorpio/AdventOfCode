using AdventOfCode.Solutions.Y2017.Day01;
using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Utilities;
using Xunit;

namespace AdventOfCode.Tests.Y2017;

public class Day01Tests
{
    private readonly Day01 _sut = new();

    private const string Example = """

        """;

    [Theory]
    [InlineData("1122", "3")]
    [InlineData("1111", "4")]
    [InlineData("1234", "0")]
    [InlineData("91212129", "9")]
    public void Part1(string input, string output)
    {
        var answer = _sut.Solve(input);
        answer.First().Answer.Should().Be(output);
    }
}
