using AdventOfCode.Solutions.Core;

namespace AdventOfCode.Solutions.Y2015.Day03;

[Year(2015), Day(3)]
public class Day03 : ISolution
{
    public SolveResult SolvePart1(string input, IProgress<string>? progress = null)
    {
        var row = 0;
        var col = 0;

        var visits = new List<string>();
        visits.Add($"{col},{row}");

        foreach (var d in input)
        {
            switch (d)
            {
                case '^':
                    row--;
                    break;
                case '>':
                    col++;
                    break;
                case 'v':
                    row++;
                    break;
                case '<':
                    col--;
                    break;
            }

            visits.Add($"{col},{row}");
        }

        var houses = visits.GroupBy(h => h);

        return new SolveResult(houses.Count().ToString());
    }

    public SolveResult SolvePart2(string input, IProgress<string>? progress = null)
    {
        var srow = 0;
        var scol = 0;
        var rrow = 0;
        var rcol = 0;

        var visits = new List<string>();
        visits.Add($"{scol},{srow}");

        var turn = false;
        foreach (var d in input)
        {
            if (turn)
            {
                switch (d)
                {
                    case '^':
                        srow--;
                        break;
                    case '>':
                        scol++;
                        break;
                    case 'v':
                        srow++;
                        break;
                    case '<':
                        scol--;
                        break;
                }
            }
            else
            {
                switch (d)
                {
                    case '^':
                        rrow--;
                        break;
                    case '>':
                        rcol++;
                        break;
                    case 'v':
                        rrow++;
                        break;
                    case '<':
                        rcol--;
                        break;
                }
            }

            visits.Add($"{scol},{srow}");
            visits.Add($"{rcol},{rrow}");

            turn = !turn;
        }

        var houses = visits.GroupBy(h => h);

        return new SolveResult(houses.Count().ToString());
    }
}
