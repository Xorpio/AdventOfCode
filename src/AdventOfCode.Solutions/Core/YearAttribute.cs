namespace AdventOfCode.Solutions.Core;

[AttributeUsage(AttributeTargets.Class)]
public sealed class YearAttribute(int year) : Attribute
{
    public int Year { get; } = year;
}
