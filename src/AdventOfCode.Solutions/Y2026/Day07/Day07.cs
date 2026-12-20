using System.Diagnostics;
using System.Diagnostics.SymbolStore;
using System.Text.RegularExpressions;
using AdventOfCode.Solutions.Core;
using Dumpify;
using Spectre.Console;

namespace AdventOfCode.Solutions.Y2026.Day07;

[Year(2026), Day(7)]
public class Day07 : Solution
{
    Dictionary<string, string[]> _instructions = new ();
    Dictionary<string, (decimal row, decimal col)> _solved = new Dictionary<string, (decimal row, decimal col)>();

    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");


        var locations = new List<(string, bool)>();
        var words = Regex.Matches(input, "[A-Z]+")
            .SelectMany(m => m.Captures.Select(c => c.Value)).ToArray();
        foreach(var w in words)
            locations.Add((w, false));

        locations = locations.Distinct().ToList();

        var colls = locations.Count() + 2;

        var matrix = new List<decimal[]>();

        foreach(var line in input.Lines())
        {
            var split = line.Split();
            _instructions[split[0]] = split[1..];

            var equation = GetEquation(line, colls, locations);
            matrix.Add(equation);
        }

        (decimal row, decimal col) = Find("SHOVEL");
        yield return new SolveResult($"{row},{col}"); // Part 1

        matrix.Count().Dump("rows");
        matrix[0].Count().Dump("cols");
    }

    private decimal[] GetEquation(string line, int colls, List<(string name, bool taken)> locations)
    {
        var equation = new decimal[colls];

        var words = Regex.Matches(line, "[A-Z]+")
            .SelectMany(m => m.Captures.Select(c => c.Value)).ToArray();

        foreach(var w in words)
        {
            var index = locations.IndexOf((w, false));
            if (!locations.First(l => l.name == w).taken)
            {
                var indexTo = locations.IndexOf(locations.First(l => !l.taken));

                locations[index] = (w, true);
                (locations[indexTo], locations[index]) = (locations[index], locations[indexTo]);

                index = indexTo;
                Debug.Assert(locations[index].name == w);
            }
        }

        if (line.Contains(" is at "))
        {
            var index = locations.IndexOf((words[0], true));
            var numbers = line.Split()[^1].Split(',').Select(decimal.Parse).ToArray();
            (decimal row, decimal col) = (numbers[0],numbers[1]);

            equation[index] = 1;
            equation[^2] = row;
            equation[^1] = col;
        }
        else if (line.Contains(" is between "))
        {
            Debug.Assert(words.Length == 3);

            var A = locations.IndexOf((words[0], true));
            var B = locations.IndexOf((words[1], true));
            var C = locations.IndexOf((words[2], true));

            equation[A] = 2;
            equation[B] = -1;
            equation[C] = -1;
        }
        else if (line.Contains(" from "))
        {
            Debug.Assert(words.Length == 2);

            var A = locations.IndexOf((words[0], true));
            var B = locations.IndexOf((words[1], true));

            var numbers = line.Split()[2].Split(',').Select(decimal.Parse).ToArray();
            (decimal row, decimal col) = (numbers[0],numbers[1]);

            equation[A] = 1;
            equation[B] = -1;
            equation[^2] = row;
            equation[^1] = col;
        }
        else
            throw new Exception($"implement {line}");


        return equation;
    }

    //     var minRow = _solved.Values.Min(v => v.row).Dump("minmax");
    //     var maxRow = _solved.Values.Max(v => v.row).Dump("minmax");
    //     var minCol = _solved.Values.Min(v => v.col).Dump("minmax");
    //     var maxCol = _solved.Values.Max(v => v.col).Dump("minmax");

    //     var rules = new Dictionary<string, HashSet<string>>();

    //     var q = new Stack<string>();
    //     var seen = new HashSet<string>();
    //     q.Append("X");
    //     seen.Add("X");

    //     while (q.Any())
    //     {
    //         var next = q.Pop();

    //         var lns = new List<(string, string[])>();
    //         // rules[next] = [];
    //         foreach(var l in input.Lines())
    //         {
    //             var words = Regex.Matches(l, "[A-Z]+")
    //                 .SelectMany(m => m.Captures.Select(c => c.Value)).ToArray();

    //             if (words.Contains(next))
    //             {
    //                 lns.Add((l,words));
    //             }

    //             foreach(var wds in lns)
    //             {
    //                 wds.Dump();
    //             }
    //         }
    //     }

    //     rules.Dump();
    // }

    private (decimal row, decimal col) Find(string key)
    {
        if (_solved.ContainsKey(key))
        {
            return _solved[key];
        }

        // $"{key} => {string.Join(' ',_instructions[key])}".Dump();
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
