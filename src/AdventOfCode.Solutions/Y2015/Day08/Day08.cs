using System.Text.RegularExpressions;
using AdventOfCode.Solutions.Core;
using Dumpify;
using Microsoft.VisualBasic;

namespace AdventOfCode.Solutions.Y2015.Day08;

[Year(2015), Day(8)]
public class Day08 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        decimal len = 0;
        decimal mem = 0;
        decimal enc = 0;

        foreach (var line in input.Split(Environment.NewLine))
        {
            string s = line;
            var l = s.Length;
            len += l;
            if (l > 2)
                s = s[1..^1];
            else
                s = "";

            s = s.Replace("\\\"", "\"");
            s = s.Replace("\\\\", "\\");
            s = Regex.Replace(s, @"\\x([0-9a-f]){2}", "'");
            mem += s.Length;

            s = line;
            s = s.Replace("\\", "\\\\");
            s = s.Replace("\"", "\\\"");
            s = $"\"{s}\"";
            enc += s.Length;
        }

        yield return new SolveResult((len - mem).ToString()); // Part 1
        yield return new SolveResult((enc - len).ToString()); // Part 2
    }
}
