using System.Net;
using AdventOfCode.Solutions.Core;
using Dumpify;
using Microsoft.Win32.SafeHandles;

namespace AdventOfCode.Solutions.Y2026.Day10;

[Year(2026), Day(10)]
public class Day10 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var blocks = input.Split(["\r\n\r\n", "\n\n"], StringSplitOptions.None).Select(b => b.Lines());

        var mazes = new List<string[]>();

        decimal count = 1;

        foreach(var block in blocks)
        {
            var from = 0;
            for(int c = 1; c < block[0].Length; c++)
            {
                if (block.All(b => b[c] is '#'))
                {
                    var maze = block.Select(s => s[from..(c + 1)]).ToArray();
                    from = c;
                    mazes.Add(maze);
                }
            }

            count *= SolveMazes(mazes);
            mazes = [];
        }

        yield return new SolveResult(count.ToString());
    }

    private decimal SolveMazes(List<string[]> mazes)
    {
        var instructions = 0;

        //find start and end
        (int sr, int sc, int er, int ec) = (0,0,0,0);

        foreach(var maze in mazes)
        {
            for (int r = 0; r < maze.Length; r++)
            {
                for (int c = 0; c < maze[r].Length; c++)
                {
                    if (maze[r][c] is '@')
                    {
                        sr = r;
                        sc = c;
                    }

                    if (maze[r][c] is 'S')
                    {
                        er = r;
                        ec = c;
                    }
                }
            }

            var q = new PriorityQueue<(int row, int col, int steps), int>();
            var seen = new HashSet<(int row, int col)>();
            q.Enqueue((sr, sc, 0), Math.Abs(sr - er) + Math.Abs(sc - ec));
            seen.Add((sr,sc));

            while (q.TryDequeue(out var item, out _))
            {
                (int dr, int dc)[] steps = [(0,1),(0,-1),(1,0),(-1,0)];
                foreach(var step in steps)
                {
                    (int dr, int dc) = step;
                    if (maze[item.row + dr][item.col + dc] is '#')
                        continue;

                    if ((item.row + dr) == er && (item.col + dc) == ec)
                    {
                        $"Found - {item.steps + 1}".Dump();
                        instructions += item.steps + 1;
                        q.Clear();
                    }
                    else if (maze[item.row + dr][item.col + dc] is '.' && !seen.Contains((item.row + dr, item.col + dc)))
                    {
                        seen.Add((item.row + dr, item.col + dc));
                        q.Enqueue((item.row + dr, item.col + dc, item.steps + 1), Math.Abs(item.row + dr - er) + Math.Abs(item.row + dc - ec));
                    }
                }
            }
        }

        mazes.Dump();
        return instructions.Dump();
    }
}

/*
###################
#@#...#@....#@....#
#.#.#.#.###.#.#####
#...#.#.#.#.#.#...#
#.#####.#.#.#.#.#.#
#....S#...#S#...#S#
###################

#########################
#@..#.#@....#@..#.#@....#
#.###.#.#####.#.#.#####.#
#.....#.#...#.#.#.#.#...#
#####.#.#.###.###.#.#.###
#....S#....S#....S#....S#
#########################

#########################
#@..#...#@....#.#@......#
#.#.#.#.#.#####.#.#.#####
#.#...#.#.#.....#.#.....#
#.#######.#.###.#.#####.#
#...#...#.#...#.#.#...#.#
#.#.#.###.###.#.#.###.#.#
#.#....S#.....#S#...#..S#
#########################

*/
