using System.Formats.Asn1;
using System.Security;
using System.Text.RegularExpressions;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2026.Day08;

[Year(2026), Day(8)]
public class Day08 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var lines = input.Lines();

        var seed = lines[0].Split()[1].Dump();

        decimal start = int.Parse(lines[1].Split()[2]) - 1;
        var length = int.Parse(lines[2].Split()[2]);

        string password = "";
        for(decimal i = start; i < start + length; i++)
        {
            password += FindValue(i + 1, seed);
        }
        yield return new SolveResult(password); // Part 2

        password = "";
        start = start + 100000000000000;
        for(decimal i = start ; i < start + length; i++)
        {
            password += FindValue(i + 1, seed);
        }
        yield return new SolveResult(password); // Part 2
    }

    private static Dictionary<decimal, char> _mem = [];

    private char FindValue(decimal index, string seed)
    {
        if (_mem.ContainsKey(index))
            return _mem[index];

        if (index <= seed.Length)
        {
            _mem[index] = seed[(int)index - 1];
            return _mem[index];
        }

        decimal rounds = (decimal)Math.Ceiling((Math.Sqrt((double)(1 + 8 * (index - seed.Length))) - 1) / 2);
        decimal lenght = seed.Length + (rounds * (rounds + 1) / 2);
        decimal newIndex = lenght - index + rounds;

        _mem[index] = FindValue(newIndex, seed);
        return _mem[index];
    }
}