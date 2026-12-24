using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Diagnostics;
using System.Net;
using System.Net.Quic;
using AdventOfCode.Solutions.Core;
using Dumpify;
using Spectre.Console;

namespace AdventOfCode.Solutions.Y2026.Day09;

[Year(2026), Day(9)]
public class Day09 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var grid = input.Lines().Select(l => l.ToCharArray()).ToArray();

        var qpart1 = new Queue<(int row, int col)>();

        for (int row = 0; row < grid.Length; row++)
        {
            for (int col = 0; col < grid[row].Length; col++)
            {
                char cell = grid[row][col];
                if (cell == '.')
                    qpart1.Enqueue((row, col));
            }
        }

        while(qpart1.Any())
        {
            (int r, int c) = qpart1.Dequeue();

            // List<char> choices = ['F', '7', 'L', 'J', '|', '-'];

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

            grid[r][c] = DetermineCell(up,left,down,right);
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
                if (up is '.' && !qpart1.Contains((r - 1, c)))
                    qpart1.Enqueue((r - 1, c));

                if (left is '.' && !qpart1.Contains((r, c - 1)))    
                    qpart1.Enqueue((r, c -1));

                if (down is '.' && !qpart1.Contains((r + 1,c)))
                    qpart1.Enqueue((r + 1, c));

                if (right is '.' && !qpart1.Contains((r, c + 1)))
                    qpart1.Enqueue((r, c + 1));
            }
        }

        decimal cost = CalcCost(grid);

        PrintGrid(grid);

        yield return new SolveResult(cost.ToString());

        grid = SolvePart2(grid);

        cost = CalcCost(grid);

        yield return new SolveResult(cost.ToString());

        // var q = new Queue<(int row, int col)>();

        // for (int r = 0; r < grid.Length; r++)
        // {
        //     for (int c = 0; c < grid[r].Length; c++)
        //     {
        //         if (grid[r][c] is not '.')
        //             q.Enqueue((r,c));
        //     }
        // }

        // while(grid.Any(l => l.Contains('.')))
        // {
        //     var next = q.Dequeue();

        //     var solvedParts = TrySolveFrom(next, grid);
        //     foreach(var s in solvedParts)
        //     {
        //         grid[s.row][s.col] = s.val;
        //     }

        //     q.Enqueue(next);

        //     PrintGrid(grid);

        //     next.Dump();
        // }

        // cost = 0;
        // for (int row = 0; row < grid.Length; row++)
        // {
        //     for (int col = 0; col < grid[row].Length; col++)
        //     {
        //         var b = grid[row][col] switch
        //         {
        //             '|' => 2,
        //             '-' => 3,
        //             'F' => 5,
        //             '7' => 7,
        //             'L' => 11,
        //             'J' => 13,
        //             _ => 0
        //         };

        //         cost += b * (1 + row + (col * 1000));
        //     }
        // }

        // PrintGrid(grid);

        // yield return new SolveResult(cost.ToString());
    }

    private char DetermineCell(char up, char left, char down, char right) => (up, left, down, right) switch 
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

    private char[][] SolvePart2(char[][] grid)
    {
        throw new NotImplementedException();
    }

    private decimal CalcCost(char[][] grid)
    {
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
        return cost;
    }

    private void PrintGrid(char[][] grid)
    {

        var line = "+ ";
        for (int c = 0; c < grid[0].Length; c++)
            line += c.ToString();

        Console.WriteLine(line);
        Console.WriteLine();
        for (int r = 0; r < grid.Length; r++)
        {
            line = $"{r} ";
            for (int c = 0; c < grid[r].Length; c++)
            {
                line += grid[r][c];
            }

            Console.WriteLine(line);
        }
    }

    private IEnumerable<(int row, int col, char val)> TrySolveFrom((int row, int col) from, char[][] grid)
    {
        // first find the ends of the line. '.'
        var q = new Queue<(int cr, int cc, int pr, int pc)>();

        switch(grid[from.row][from.col])
        {

            case '|': 
                q.Enqueue((from.row - 1,from.col, from.row, from.col));
                q.Enqueue((from.row + 1,from.col, from.row, from.col));
                break;
            case '-': 
                q.Enqueue((from.row,from.col - 1, from.row, from.col));
                q.Enqueue((from.row,from.col + 1, from.row, from.col));
                break;
            case 'F': 
                q.Enqueue((from.row + 1,from.col, from.row, from.col));
                q.Enqueue((from.row,from.col + 1, from.row, from.col));
                break;
            case '7': 
                q.Enqueue((from.row + 1,from.col, from.row, from.col));
                q.Enqueue((from.row,from.col - 1, from.row, from.col));
                break;
            case 'L': 
                q.Enqueue((from.row - 1,from.col, from.row, from.col));
                q.Enqueue((from.row,from.col + 1, from.row, from.col));
                break;
            case 'J': 
                q.Enqueue((from.row - 1,from.col, from.row, from.col));
                q.Enqueue((from.row,from.col - 1, from.row, from.col));
                break;

            default:
                throw new Exception("Did not expect " + grid[from.row][from.col]);
        }

        (int row, int col)[] dots = FindDots(q, grid).ToArray();

        Debug.Assert(dots.Length == 2);

        dots.Dump();

        var even = true;
        (int r, int c) = dots[even ? 0 : 1];
        (int otherR, int otherC) = dots[even ? 1 : 0];
        even = !even; 

        char up = (r == 0) || (r - 1 == otherR && c == otherC) ? '#' : grid[r - 1][c];
        char left = (c == 0) || (r == otherR && c - 1 == otherC) ? '#' : grid[r][c - 1];
        char down = (r == grid.Length - 1) || (r + 1 == otherR && c == otherC) ? '#' : grid[r + 1][c];
        char right = (c == grid[c].Length - 1) || (r == otherR && c + 1 == otherC) ? '#' : grid[r][c + 1];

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

        if (grid[r][c] is not '.')
        {
            yield return (r,c,grid[r][c]);
        }

        (r, c) = dots[even ? 0 : 1];
        (otherR, otherC) = dots[even ? 1 : 0];

        up = (r == 0) || (r - 1 == otherR && c == otherC) ? '#' : grid[r - 1][c];
        left = (c == 0) || (r == otherR && c - 1 == otherC) ? '#' : grid[r][c - 1];
        down = (r == grid.Length - 1) || (r + 1 == otherR && c == otherC) ? '#' : grid[r + 1][c];
        right = (c == grid[c].Length - 1) || (r == otherR && c + 1 == otherC) ? '#' : grid[r][c + 1];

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

        if (grid[r][c] is not '.')
        {
            yield return (r,c,grid[r][c]);
        }
    }

    private IEnumerable<(int row, int col)> FindDots(Queue<(int cr, int cc, int pr, int pc)> q, char[][] grid)
    {
        var seen = new HashSet<(int r, int c)>();
        while(q.Any())
        {
            (int cr, int cc, int pr, int pc) = q.Dequeue();
            if (grid[cr][cc] is '.')
            {
                yield return (cr,cc);
            }
            else
            {
                if (!seen.Contains((cr,cc)))
                {
                    seen.Add((cr,cc));

                    var c = grid[cr][cc];
                    var p = grid[pr][pc];
                    
                    if (c is '|' && pr > cr)
                        q.Enqueue((cr - 1, cc, cr, cc));
                    else if (c is '|')
                        q.Enqueue((cr + 1, cc, cr, cc));

                    else if (c is '-' && pc > cc)
                        q.Enqueue((cr, cc + 1, cr, cc));
                    else if (c is '-')
                        q.Enqueue((cr, cc - 1, cr, cc));
                    
                    else if (c is 'L' && pr != cr)
                        q.Enqueue((cr, cc + 1, cr, cc));
                    else if (c is 'L')
                        q.Enqueue((cr - 1, cc, cr, cc));

                    else if (c is 'F' && pr != cr)
                        q.Enqueue((cr, cc + 1, cr, cc));
                    else if (c is 'F')
                        q.Enqueue((cr + 1, cc, cr, cc));

                    else if (c is '7' && pr != cr)
                        q.Enqueue((cr, cc - 1, cr, cc));
                    else if (c is '7')
                        q.Enqueue((cr + 1, cc, cr, cc));

                    else if (c is 'J' && pr != cr)
                        q.Enqueue((cr, cc - 1, cr, cc));
                    else if (c is 'J')
                        q.Enqueue((cr - 1, cc, cr, cc));

                    else
                    {
                        (cr, cc, pr, pc).Dump();
                        throw new Exception("Did not expect this");
                    }

                }
            }
        }
    }
}
