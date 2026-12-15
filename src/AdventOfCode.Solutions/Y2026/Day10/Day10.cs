using System.Data.Common;
using System.Linq.Expressions;
using System.Net;
using System.Security.Cryptography.X509Certificates;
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
        decimal countPart2 = 1;

        foreach(var block in blocks)
        {
            block.Dump();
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

            var co = SolveMaze2(block);
            co.Dump();
            countPart2 *= co;
        }

        yield return new SolveResult(count.ToString());
        yield return new SolveResult(countPart2.ToString());
    }

    private decimal SolveMaze2(string[] block)
    {
        //find all @ and S

        var shelters = new List<(int r, int c)>();
        var bots = new List<(int r, int c)>();
        var q = new PriorityQueue<((int r, int c)[] bots, int s), int>();

        for (int c = 0; c < block[0].Length; c++)
        {
            for (int r = 0; r < block.Length; r++)
                {
                    if (block[r][c] is '@')
                        bots.Add((r,c));

                    if (block[r][c] is 'S')
                        shelters.Add((r,c));
                }
        }

        var h = 0;

        for (int i = 0; i < bots.Count; i++)
        {
            h += Math.Abs(bots[i].r - shelters[i].r) + Math.Abs(bots[i].c - shelters[i].c);
        }

        q.Enqueue((bots.ToArray(), 0), h);

        var seen = new HashSet<string>();
        do
        {
            var next = q.Dequeue();

            (int dr, int dc)[] dirs = [(0, 1), (0, -1), (1,0), (-1,0)];

            foreach(var dir in dirs)
            {
                var newBots = new (int r, int c)[shelters.Count()];

                for (int i = 0; i < next.bots.Length; i++)
                {
                    (int r, int c) = next.bots[i];
                    r = r + dir.dr;
                    c = c + dir.dc;
                    if (block[r][c] is '#')
                    {
                        newBots[i] = next.bots[i];
                    }
                    else
                    {
                        newBots[i] = (r,c);
                    }
                }

                var found = true;
                h = next.s * 5;
                var seenKey = "";
                for (int i = 0; i < bots.Count; i++)
                {
                    h += Math.Abs(newBots[i].r - shelters[i].r) + Math.Abs(newBots[i].c - shelters[i].c);
                    if (newBots[i].r != shelters[i].r || newBots[i].c != shelters[i].c)
                    {
                        found = false;
                    }

                    seenKey += $"{newBots[i]}";
                }

                if (found)
                    return next.s + 1;

                if (!seen.Contains(seenKey))
                {
                    seen.Add(seenKey);
                    q.Enqueue((newBots, next.s + 1), h);
                }
            }

        } while(q.TryPeek(out _, out _));

        throw new Exception("No solution found");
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
                        // $"Found - {item.steps + 1}".Dump();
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

        // mazes.Dump();
        return instructions;
    }
}
