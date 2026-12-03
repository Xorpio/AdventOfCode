using System.IO.Pipelines;
using AdventOfCode.Solutions.Core;
using Dumpify;
using Spectre.Console.Rendering;

namespace AdventOfCode.Solutions.Y2026.Day03;

[Year(2026), Day(3)]
public class Day03 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var lines = input.Split(Environment.NewLine);

        var grid = lines.Select(s => s.Select(c => c == '#').ToArray()).ToArray();

        decimal squares = 0;
        for (int row = 0; row < grid.Length; row++)
        {
            for(int col = 0; col < grid[row].Length; col++)
            {
                if (grid[row][col])
                {
                    int r = row + 1;
                    int c = col + 1;
                    while(r < grid.Length && c < grid[r].Length)
                    {
                        if (grid[r][c])
                        {
                            if(grid[row][c] && grid[r][col])
                            {
                                squares++.Dump();
                                $"{row},{col} - {row},{r}".Dump();
                                $"{r},{col} - {r},{r}".Dump();
                            }
                        }
                        r++;
                        c++;
                    }
                }
            }
        }
        yield return new SolveResult(squares.ToString()); // Part 1
    }
}
