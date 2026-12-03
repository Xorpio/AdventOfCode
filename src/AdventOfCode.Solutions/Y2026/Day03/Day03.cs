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

        var maxrow = grid.Length;
        var maxcol = grid[0].Length;

        decimal squaresPart1 = 0;
        decimal squaresPart2 = 0;
        for (int r1 = 0; r1 < grid.Length; r1++)
        {
            for (int c1 = 0; c1 < grid[r1].Length; c1++)
            {
                if (grid[r1][c1])
                {
                    for (int r2 = r1; r2 < grid.Length; r2++)
                    {
                        for (int c2 = c1 + 1; c2 < grid[r2].Length; c2++)
                        {
                            if (r1 == r2 && c1 == c2)
                                continue;

                            if (grid[r2][c2])
                            {
                                var rdiff = r2 - r1;
                                var cdiff = c2 - c1;

                                //third
                                var r3 = r2 + cdiff;
                                var c3 = c2 - rdiff;
                                if (r3 >= maxrow || c3 >= maxcol || r3 < 0 || c3 < 0)
                                    continue;

                                var r4 = r1 + cdiff;
                                var c4 = c1 - rdiff;
                                if (r4 >= maxrow || c4 >= maxcol || r4 < 0 || c4 < 0)
                                    continue;

                                if (grid[r3][c3] && grid[r4][c4])
                                {
                                    if (r1 == r2)
                                        squaresPart1++;
                                    squaresPart2++;
                                }
                            }
                        }
                    }
                }
            }
        }
        yield return new SolveResult(squaresPart1.ToString()); // Part 1
        yield return new SolveResult(squaresPart2.ToString()); // Part 1
    }
}
