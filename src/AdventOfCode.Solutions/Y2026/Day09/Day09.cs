using System.Data;
using System.Diagnostics;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2026.Day09;

[Year(2026), Day(9)]
public class Day09 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var grid = input.Lines().Select(l => l.ToCharArray()).ToArray();

        var qPart1 = new Queue<(int row, int col)>();

        for (int row = 0; row < grid.Length; row++)
        {
            for (int col = 0; col < grid[row].Length; col++)
            {
                char cell = grid[row][col];
                if (cell == '.')
                    qPart1.Enqueue((row, col));
            }
        }

        while(qPart1.Any())
        {
            (int r, int c) = qPart1.Dequeue();

            List<char> choices = ['F', '7', 'L', 'J', '|', '-'];

            char up = (r == 0) ? '#' : grid[r - 1][c];
            char left = (c == 0) ? '#' : grid[r][c - 1];
            char down = (r == grid.Length - 1) ? '#' : grid[r + 1][c];
            char right = (c == grid[c].Length - 1) ? '#' : grid[r][c + 1];

/*
    F connects to the tile below it and the tile to the right.
    7 connects to the tile below it and the tile to the left.
    L connects to the tile above it and the tile to the right.
    J connects to the tile above it and the tile to the left.
    . is a damaged trace. A trace clearly was supposed to be here, but you can't tell what shape it needs to be.
    | is a vertical trace. It connects to the tiles above and below it.
    - is a horizontal trace. It connects to its left and right.
*/

            grid[r][c] = (up, left, down, right) switch 
            {
                // F
                ('#' or 'L' or 'J' or '-', '#' or '7' or 'J' or '|', _, _) => 'F',
                (_, _, 'L' or 'J' or '|', '7' or 'J' or '-') => 'F',
                
                //7
                ('#' or 'L' or 'J' or '-', _, _, '#' or 'F' or 'L' or '|') => '7',
                (_, '-' or 'L' or 'F', '|' or 'L' or 'J',_) => '7',

                //L
                (_, '#' or 'J' or '|' or '7', '#' or '-' or '7' or 'F', _) => 'L',
                ('|' or '7' or 'F', _, _, '-' or '7' or 'J') => 'L',

                //J
                (_, _, '#' or '-' or 'F' or '7', '#' or '|' or 'F' or 'L') => 'J',
                ('|' or '7' or 'F', '-' or 'F' or 'L', _, _) => 'J',

                //-
                ('#' or '-' or 'L' or 'J', _, '-' or '#' or 'F' or '7', _) => '-',
                (_, '-' or 'L' or 'F', _, '-' or '7' or 'J') => '-',

                //|
                (_, '#' or 'J' or '|' or '7', _, '#' or '|' or 'L' or 'F') => '|',
                ('|' or '7' or 'F', _, '|' or 'J' or 'L', _) => '|',

                _ => '.'
            };

            if (grid[r][c] != '.')
            {
                if (up is '.' && !qPart1.Contains((r - 1, c)))
                    qPart1.Enqueue((r - 1, c));

                if (left is '.' && !qPart1.Contains((r, c - 1)))
                    qPart1.Enqueue((r, c -1));

                if (down is '.' && !qPart1.Contains((r + 1,c)))
                    qPart1.Enqueue((r + 1, c));

                if (right is '.' && !qPart1.Contains((r, c + 1)))
                    qPart1.Enqueue((r, c + 1));
            }
        }

        decimal cost = 0;
        for (int row = 0; row < grid.Length; row++)
        {
            for (int col = 0; col < grid[row].Length; col++)
            {
                var b = grid[row][col] switch
                {
                    '|' => 2,
                    '-' => 3,
                    'F' => 5,
                    '7' => 7,
                    'L' => 11,
                    'J' => 13,
                    _ => 0
                };

                cost += b * (1 + row + (col * 1000));
            }
        }

        yield return new SolveResult(cost.ToString()); 

        // char dir = '#';

        // var qPart2 = new Queue<(int r, int c, int pr, int pc)>();
        // qPart2.Enqueue((1,0,0,0));

        // var bigQ = new Queue<string[]>();
        // var _g = grid.Select(l => new string(l)).ToArray();
        // bigQ.Enqueue(_g);

        // //while grids
        // var solved = false;
        // var seen = new HashSet<string[]>
        // {
        //     _g
        // };

        // while (bigQ.Any())
        // {
        List<(int r, int c, char[] o)> optionsList = [];
        var g = grid;

        for (int r = 0; r < g.Length; r++)
        {
            for (int c = 0; c < g[r].Length; c++)
            {
                if (c != '.')
                    continue;
                
                char up = (r == 0) ? '#' : g[r - 1][c];
                char left = (c == 0) ? '#' : g[r][c - 1];
                char down = (r == g.Length - 1) ? '#' : g[r + 1][c];
                char right = (c == g[c].Length - 1) ? '#' : g[r][c + 1];

                var options = new List<char>();
                // |
                if (up is '.' or '|' or '7' or 'F' &&
                    left is '.' or '|' or '#' or '7' or 'J' &&
                    down is '.' or '|' or 'J' or 'L' &&
                    right is '.' or '|' or '#' or 'F' or 'L')
                    options.Add('|');
                
                // - 
                if (up is '.' or '#' or 'J' or 'L' or '-' &&
                    left is '.' or '-' or 'L' or 'F' &&
                    down is '.' or '#' or 'F' or '7' &&
                    right is '.' or '-' or '7' or 'J')
                    options.Add('-');

                // // - 
                // if (up is &&
                //     left is &&
                //     down is &&
                //     right is )
                //     options.Add('-');

                // foreach(var option in options)
                // {
                //     string[] newGrid = g.ToArray();
                //     var line = newGrid[r].ToCharArray();
                //     line[c] = option;
                //     newGrid[r] = new string(line);

                //     if (!seen.Contains(newGrid))
                //     {
                //         seen.Add(newGrid);
                //         bigQ.Enqueue(newGrid);
                //     }
                // }
                optionsList.Add((r,c,options.ToArray()));
            }
        }

        optionsList.Dump();

        //     // while (qPart2.Any())
        //     // {
        //     //     (int r, int c, int pr, int pc) = qPart2.Dequeue();

        //     //     if (g[r][c] is '.')
        //     //     {
        //     //         throw new Exception($"{r}, {c}, {pr}, {pc}");
        //     //     }
        //     //     else
        //     //     {
        //     //         //keep walking
        //     //         if (r < pr)
        //     //             dir = '^';
        //     //         if (c > pc)
        //     //             dir = '>';
        //     //         if (r > pr)
        //     //             dir = 'v';
        //     //         if (c < pc)
        //     //             dir = '<';

        //     //         pr = r;
        //     //         pc = c;

        //     //         (r, c) = (g[r][c], dir) switch
        //     //         {
        //     //             ('|', '^') => (r - 1, c),
        //     //             ('|', _) => (r + 1, c),

        //     //             ('-', '>') => (r, c + 1),
        //     //             ('-', _) => (r, c - 1),

        //     //             ('F', '^') => (r, c + 1),
        //     //             ('F', _) => (r + 1, c),

        //     //             ('7', '>') => (r + 1, c),
        //     //             ('7', _) => (r, c -1),

        //     //             ('L', 'v') => (r, c + 1),
        //     //             ('L', _) => (r - 1, c),
                        
        //     //             ('J', '>') => (r - 1, c),
        //     //             ('J', _) => (r, c - 1),

        //     //             _ => throw new Exception("Not implemented")
        //     //         };

        //     //         qPart2.Enqueue((r, c, pr, pc));
        //     //         // qPart2.Enqueue(())
        //     //     }
        //     // }

        //     bigQ.Count();
        // }
    }
}
