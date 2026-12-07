using System.ComponentModel;
using System.Runtime.InteropServices;
using AdventOfCode.Solutions.Core;
using Dumpify;
using Microsoft.VisualBasic;
using Spectre.Console;

namespace AdventOfCode.Solutions.Y2026.Day06;

[Year(2026), Day(6)]
public class Day06 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        Dictionary<int, List<int>> cons = [];
        foreach(var line in input.Split("\n"))
        {
            line.Dump();
            var parts = line.Split('-');
            var id = int.Parse(parts[0]);
            var connections = parts[1].Split(',').Select(int.Parse).ToList();

            if (!cons.ContainsKey(id))
            {
                cons[id]= [];
            }

            cons[id] = cons[id].Union(connections).ToList();

            foreach(var c in connections)
            {
                if (!cons.ContainsKey(c))
                        cons[c] = [];

                cons[c] = cons[c].Union([id]).ToList();
            }
        }

        List<Dictionary<(int row,int col), int>> grids = [];

        foreach(var first in cons.OrderBy(l => l.Value.Count()).Take(4))
        {
            var placed = new HashSet<int>();
            Dictionary<(int row,int col), int> grid = [];
            grid[(0,0)] = first.Key;
            grid[(0,1)] = first.Value[0];
            grid[(1,0)] = first.Value[1];

            placed.Add(first.Key);
            placed.Add(first.Value[0]);
            placed.Add(first.Value[1]);

            grid[(1,1)] = cons[first.Value[1]].Intersect(cons[first.Value[0]]).Except(placed).Single();
            placed.Add(grid[(1,1)]);
            grids.Add(SolveGrid(cons, grid, placed));

            placed = new HashSet<int>();
            grid = [];
            grid[(0,0)] = first.Key;
            grid[(0,1)] = first.Value[1];
            grid[(1,0)] = first.Value[0];

            placed.Add(first.Key);
            placed.Add(first.Value[1]);
            placed.Add(first.Value[0]);

            grid[(1,1)] = cons[first.Value[1]].Intersect(cons[first.Value[0]]).Except(placed).Single();
            placed.Add(grid[(1,1)]);
            grids.Add(SolveGrid(cons, grid, placed));
        }

        int row = grids.First().Keys.Max(k => k.row) + 1;
        int col = grids.First().Keys.Max(k => k.col) + 1;

        int mr = (int)Math.Floor((decimal)row / 2);
        int mc = (int)Math.Floor((decimal)col / 2);

        yield return new SolveResult(grids.First()[(mr,mc)].ToString());

        var found = row == 3 ? 
            "(11, 20)(10, 22)(12, 20)":
            "(47, 30)(29, 59)(56, 35)";

        var val = row == 3 ? 7 : 2026;

        foreach(var g in grids)
        {
            var grid = Translate(g, row, col);

            var key1 = grid.First(kv => kv.Value == 1).Key;
            var key2 = grid.First(kv => kv.Value == 2).Key;
            var key3 = grid.First(kv => kv.Value == 3).Key;

            if ($"{key1}{key2}{key3}".Dump() == found)
            {
                var key2026 = grid.First(kv => kv.Value == val).Key;
                yield return new SolveResult($"{key2026.row}, {key2026.col}");
            }
        }
    }

    private Dictionary<(int row, int col), int> SolveGrid(Dictionary<int, List<int>> cons, Dictionary<(int row, int col), int> grid, HashSet<int> placed)
    {
        var row = 2;
        var col = 2;
        while (placed.Count() < cons.Count())
        {
            int cur;
            for (int c = 0; c < col; c++)
            {
                var above = grid[(row - 1, c)];

                if (c == 0)
                {
                    var nextToThat = grid[(row - 1, c + 1)];
                    cur = cons[above].Except([nextToThat]).Except(placed).Single();
                }
                else
                {
                    var left = grid[(row, c - 1)];
                    cur = cons[above].Intersect(cons[left]).Except(placed).Single();
                }

                grid[(row, c)] = cur;
                placed.Add(cur);
            }

            row++;

            for (int r = 0; r < row; r++)
            {
                var left = grid[(r, col - 1)];

                if (r == 0)
                {
                    var belowThat = grid[(r + 1, col - 1)];
                    cur = cons[left].Except([belowThat]).Except(placed).Single();
                }
                else
                {
                    var above = grid[(r - 1, col)];
                    cur = cons[left].Intersect(cons[above]).Except(placed).Single();
                }

                grid[(r, col)] = cur;
                placed.Add(cur);
            }
            col++;
        }

        return grid;
    }

    public Dictionary<(int row,int col), int> Flip(Dictionary<(int row,int col), int> grid, int rows, int cols)
    {
        "Flipping".Dump();
        return grid;
    }

    public Dictionary<(int row,int col), int> Rotate(Dictionary<(int row,int col), int> grid, int rows, int cols)
    {
        "Rotating".Dump();
        var newGrid = new Dictionary<(int row,int col), int>();
        for(int r = 0; r < rows; r++)
        {
        }
        return grid;
    }

    public Dictionary<(int row,int col), int> Translate(Dictionary<(int row,int col), int> grid, int rows, int cols)
    {
        "Translating".Dump();
        var key1 = grid.First(kv => kv.Value == 1).Key;

        var newRow = rows == 3 ? 11 : 47;
        var newCol = rows == 3 ? 20 : 30;

        var dr = newRow - key1.row;
        var dc = newCol - key1.col;

        var newGrid = new Dictionary<(int row,int col), int>();
        foreach(var cel in grid)
        {
            newGrid[(cel.Key.row + dr, cel.Key.col + dc)] = cel.Value;
        }
        return newGrid;
    }
}
