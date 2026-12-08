namespace AdventOfCode.Solutions.Core;

public static class StringExtensions
{
    public static string[] Lines(this string input) =>
        input.Split(["\r\n", "\n"], StringSplitOptions.None);
}
