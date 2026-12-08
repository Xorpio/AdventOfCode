using System.Text.RegularExpressions;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2026.Day07;

[Year(2026), Day(7)]
public class Day07 : Solution
{
    Dictionary<string, string[]> _instructions = new ();
    Dictionary<string, (decimal row, decimal col)> _solved = new Dictionary<string, (decimal row, decimal col)>();

    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        foreach(var line in input.Lines())
        {
            var split = line.Split();
            _instructions[split[0]] = split[1..];
        }

        (decimal row, decimal col) = Find("SHOVEL");

        yield return new SolveResult($"{row},{col}"); // Part 1

        var minRow = _solved.Values.Min(v => v.row).Dump("minmax");
        var maxRow = _solved.Values.Max(v => v.row).Dump("minmax");
        var minCol = _solved.Values.Min(v => v.col).Dump("minmax");
        var maxCol = _solved.Values.Max(v => v.col).Dump("minmax");

        var rules = new Dictionary<string, HashSet<string>>();

        var q = new Stack<string>();
        var seen = new HashSet<string>();
        q.Append("X");
        seen.Add("X");

        while (q.Any())
        {
            var next = q.Pop();

            var lns = new List<(string, string[])>();
            // rules[next] = [];
            foreach(var l in input.Lines())
            {
                var words = Regex.Matches(l, "[A-Z]+")
                    .SelectMany(m => m.Captures.Select(c => c.Value)).ToArray();

                if (words.Contains(next))
                {
                    lns.Add((l,words));
                }

                foreach(var wds in lns)
                {
                    wds.Dump();
                }
            }
        }

        rules.Dump();
    }

    private (decimal row, decimal col) Find(string key)
    {
        if (_solved.ContainsKey(key))
        {
            return _solved[key];
        }

        $"{key} => {string.Join(' ',_instructions[key])}".Dump();
        if (_instructions[key][1] == "at")
        {
            var a = _instructions[key][2];
            decimal row = decimal.Parse(a.Split(',')[0]);
            decimal col = decimal.Parse(a.Split(',')[1]);

            _solved[key] = (row,col);
            return _solved[key];
        }

        if (_instructions[key][2] == "from")
        {
            var a = _instructions[key][1];
            decimal rowa = decimal.Parse(a.Split(',')[0]);
            decimal cola = decimal.Parse(a.Split(',')[1]);

            var b = _instructions[key][3];
            decimal rowb;
            decimal colb;
            if (b.Contains(','))
            {
                rowb = decimal.Parse(b.Split(',')[0]);
                colb = decimal.Parse(b.Split(',')[1]);
            }
            else
            {
                (rowb, colb) = Find(b);
            }

            // (rowa, rowb, cola, colb).Dump();

            _solved[key] = (rowb + rowa, colb + cola);
            return _solved[key];
        }

        if (_instructions[key][1] == "between")
        {
            var a = _instructions[key][2];
            decimal rowa;
            decimal cola;
            if (a.Contains(','))
            {
                rowa = decimal.Parse(a.Split(',')[0]);
                cola = decimal.Parse(a.Split(',')[1]);
            }
            else
            {
                (rowa, cola) = Find(a);
            }

            var b = _instructions[key][4];
            decimal rowb;
            decimal colb;
            if (b.Contains(','))
            {
                rowb = decimal.Parse(b.Split(',')[0]);
                colb = decimal.Parse(b.Split(',')[1]);
            }
            else
            {
                (rowb, colb) = Find(b);
            }

            var row = (rowa + rowb) / 2;
            var col = (cola + colb) / 2;

            // $"""
            // {key} => {string.Join(' ', _instructions[key])}
            // {key} => is between {rowa}, {cola} and {rowb}, {colb}
            // {key} => {row}, {col}
            // """.Dump();

            _solved[key] = (row,col);
            return _solved[key];
        }

        key.Dump();
        _instructions[key].Dump();

        throw new Exception("Not implemented yet");
    }
}
