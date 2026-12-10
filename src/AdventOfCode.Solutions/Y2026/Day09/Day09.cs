using System.Data;
using System.Diagnostics;
using System.Net;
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

        var q = new Queue<(int row, int col)>();

        for (int row = 0; row < grid.Length; row++)
        {
            for (int col = 0; col < grid[row].Length; col++)
            {
                char cell = grid[row][col];
                if (cell == '.')
                    q.Enqueue((row, col));
            }
        }

        while(q.Any())
        {
            (int r, int c) = q.Dequeue();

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
                if (up is '.' && !q.Contains((r - 1, c)))
                    q.Enqueue((r - 1, c));

                if (left is '.' && !q.Contains((r, c - 1)))
                    q.Enqueue((r, c -1));

                if (down is '.' && !q.Contains((r + 1,c)))
                    q.Enqueue((r + 1, c));

                if (right is '.' && !q.Contains((r, c + 1)))
                    q.Enqueue((r, c + 1));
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


        Queue<(int r, int c, int pr, int pc)> qu = [];
        if (grid[0][1] == '#' || grid[0][1] == '.')
            throw new Exception("adjust code");

        qu.Enqueue((0,0,0,1));
    }

}
