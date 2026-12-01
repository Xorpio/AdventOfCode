using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2015.Day06;

[Year(2015), Day(6)]
public class Day06 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var grid = new bool[1000, 1000];
        var part2 = new int[1000, 1000];

        foreach (var line in input.Split(Environment.NewLine))
        {
            var words = line.Split();

            var from = words[^3].Split(',')
                .Select(int.Parse)
                .ToArray();
            var to = words[^1].Split(',')
                .Select(int.Parse)
                .ToArray();

            if (words[0] == "toggle")
            {
                for (int row = from[0]; row <= to[0]; row++)
                {
                    for (int col = from[1]; col <= to[1]; col++)
                    {
                        grid[row, col] = !grid[row, col];
                        part2[row, col] += 2;
                    }
                }
            }
            else if (words[1] == "on")
            {
                for (int row = from[0]; row <= to[0]; row++)
                {
                    for (int col = from[1]; col <= to[1]; col++)
                    {
                        grid[row, col] = true;
                        part2[row, col] += 1;
                    }
                }
            }

            else if (words[1] == "off")
            {
                for (int row = from[0]; row <= to[0]; row++)
                {
                    for (int col = from[1]; col <= to[1]; col++)
                    {
                        grid[row, col] = false;
                        if (part2[row, col] > 0)
                            part2[row, col] -= 1;
                    }
                }
            }
        }

        decimal count = 0;
        foreach (var x in grid)
        {
            if (x)
                count++;
        }
        yield return new SolveResult(count.ToString());
        count = 0;
        foreach (var x in part2)
        {
            count += x;
        }
        yield return new SolveResult(count.ToString());
    }
}
