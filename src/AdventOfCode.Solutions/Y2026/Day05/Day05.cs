using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Net.Cache;
using System.Numerics;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2026.Day05;

[Year(2026), Day(5)]
public class Day05 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        input.Dump();

        var buttons = input.Split();

        decimal val1 = 0;
        decimal val2 = 0;
        decimal val3 = 0;
        HashSet<decimal> seen = [0];

        for (int btn1 = 0; btn1 < buttons.Length; btn1++)
        {
            val1 = btnPress(buttons[btn1], 0);
            seen.Add(val1);

            for (int btn2 = 0; btn2 < buttons.Length; btn2++)
            {
                val2 = btnPress(buttons[btn2], val1);
                seen.Add(val2);

                for (int btn3 = 0; btn3 < buttons.Length; btn3++)
                {
                    val3 = btnPress(buttons[btn3], val2);
                    seen.Add(val3);
                }
            }
        }

        yield return new SolveResult(seen.Sum().ToString()); // Part 1
        
        progress?.Report("Starting part 2..");

        seen = [0];
        Queue<decimal> q = new();
        q.Enqueue(0);

        while(q.Any())
        {
            var next = q.Dequeue();
            foreach(var btn in buttons)
            {
                val1 = btnPress(btn, next);
                if (val1 > 9999)
                    continue;

                if (!seen.Contains(val1))
                {
                    seen.Add(val1);
                    q.Enqueue(val1);
                }
            }
        }

        yield return new SolveResult(seen.Sum().ToString()); // Part 2
    }

    private decimal btnPress(string btn, decimal curVal)
    {
        if (btn[1] == '*')
        {
            var btnValMult = decimal.Parse(btn[2..^1]);
            return curVal * btnValMult;
        }

        if (btn[1] == '/')
        {
            var btnValdiv = decimal.Parse(btn[2..^1]);
            return Math.Floor(curVal / btnValdiv);
        }

        if (btn.Contains("->"))
        {
            var vals = btn.Split("->");
            var val1 = vals[0][1..];
            var val2 = vals[1][..^1];
            return decimal.Parse(curVal.ToString().Replace(val1, val2));
        }

        if (btn == "[oct]")
        {
            return decimal.Parse(Convert.ToString((Int64)curVal, 8));
        }

        if (btn == "[bksp]")
        {
            return curVal < 10 ? 0 : decimal.Parse(curVal.ToString()[..^1]);
        }

        var btnVal = btn[1..^1];
        return decimal.Parse(curVal == 0 ? btnVal : $"{curVal}{btnVal}");
    }
}
