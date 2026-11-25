namespace AdventOfCode.Solutions.Core;

public static partial class SolutionRegistry
{
    private static readonly Dictionary<(int Year, int Day), Func<ISolution>> _registry = [];

    private static void Register(int year, int day, Func<ISolution> factory)
        => _registry[(year, day)] = factory;

    public static ISolution? Get(int year, int day)
        => _registry.TryGetValue((year, day), out var f) ? f() : null;

    public static IEnumerable<(int Year, int Day)> All
        => _registry.Keys.OrderBy(k => k.Year).ThenBy(k => k.Day);

    public static IEnumerable<int> Years
        => _registry.Keys.Select(k => k.Year).Distinct().OrderBy(y => y);

    public static IEnumerable<int> DaysForYear(int year)
        => _registry.Keys.Where(k => k.Year == year).Select(k => k.Day).OrderBy(d => d);
}
