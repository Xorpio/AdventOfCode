using AdventOfCode.Solutions.YYEAR.DayNN;
using Xunit;

namespace AdventOfCode.Tests.YYEAR;

public class DayNNTests
{
    private readonly DayNN _sut = new();

    private const string Example = """

        """;

    [Fact]
    public void Part1()
    {
        Assert.Equal("", _sut.SolvePart1(Example).Answer);
    }

    [Fact]
    public void Part2()
    {
        Assert.Equal("", _sut.SolvePart2(Example).Answer);
    }
}
