using System.Security.Cryptography;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2015.Day09;

[Year(2015), Day(9)]
public class Day09 : Solution
{
    private static Dictionary<string, int> map = new();
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var citHashMap = new HashSet<string>();
        foreach (var line in input.Split(Environment.NewLine))
        {
            var parts = line.Split(" = ");
            var cs = parts[0].Split();
            citHashMap.Add(cs[0]);
            citHashMap.Add(cs[2]);
            map[parts[0]] = int.Parse(parts[1]);
            map[$"{cs[2]} to {cs[0]}"] = int.Parse(parts[1]);
        }

        map.Dump();
        citHashMap.Dump();

        var cities = citHashMap.ToArray();

        for (int i = 0; i < cities.Length; i++)
        {
            string? c2 = cities[i];
        }

        progress?.Report("Solving part 1");
        var ans = SolveMin(cities, [], 0);
        yield return new SolveResult(ans.ToString());

        _mem.Clear();
        progress?.Report("Solving part 2");
        var ans2 = SolveMax(cities, [], 0);

        yield return new SolveResult(ans2.ToString());
    }

    Dictionary<int[], int> _mem = new Dictionary<int[], int>();

    private int SolveMin(string[] cities, int[] used, int score)
    {
        if (_mem.ContainsKey(used))
            return _mem[used];

        var scores = new List<int>();
        for (int i = 0; i < cities.Length; i++)
        {
            if (used.Contains(i))
                continue;

            var newUsed = used.Append(i).ToArray();
            var _s = (newUsed.Length > 1) ? map[$"{cities[newUsed[^2]]} to {cities[newUsed[^1]]}"] : 0;

            if (newUsed.Length == cities.Length)
                scores.Add(_s);
            else
                scores.Add(_s + SolveMin(cities, newUsed, score + _s));
        }

        _mem[used] = scores.Min();
        return scores.Min();
    }

    private int SolveMax(string[] cities, int[] used, int score)
    {
        if (_mem.ContainsKey(used))
            return _mem[used];

        var scores = new List<int>();
        for (int i = 0; i < cities.Length; i++)
        {
            if (used.Contains(i))
                continue;

            var newUsed = used.Append(i).ToArray();
            var _s = (newUsed.Length > 1) ? map[$"{cities[newUsed[^2]]} to {cities[newUsed[^1]]}"] : 0;

            if (newUsed.Length == cities.Length)
                scores.Add(_s);
            else
                scores.Add(_s + SolveMax(cities, newUsed, score + _s));
        }

        _mem[used] = scores.Max();
        return scores.Max();
    }
}
