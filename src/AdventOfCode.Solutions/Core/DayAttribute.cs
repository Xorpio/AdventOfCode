namespace AdventOfCode.Solutions.Core;

[AttributeUsage(AttributeTargets.Class)]
public sealed class DayAttribute(int day) : Attribute
{
    public int Day { get; } = day;
}
