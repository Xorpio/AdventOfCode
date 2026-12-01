using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2016.Day01;

[Year(2016), Day(1)]
public class Day01 : ISolution
{
    public SolveResult SolvePart1(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Facing North");

        int row = 0;
        int col = 0;
        var dir = 0; //0 == north, 1 east, 2 south, 3 = west
        foreach (var word in input.Split(", "))
        {
            if (word[0] == 'R')
                dir = (dir + 1) % 4;
            else
                dir = (dir + 3) % 4;

            var move = Int32.Parse(word[1..]);
            switch (dir)
            {
                case 0:
                    row = row - move;
                    break;
                case 1:
                    col = col + move;
                    break;
                case 2:
                    row = row + move;
                    break;
                case 3:
                    col = col - move;
                    break;
            }
        }

        var dist = Math.Abs(col) + Math.Abs(row);
        return new SolveResult(dist.ToString());
    }

    public SolveResult SolvePart2(string input, IProgress<string>? progress = null)
    {
        int row = 0;
        int col = 0;
        var dir = 0; //0 == north, 1 east, 2 south, 3 = west
        var seen = new HashSet<string>();
        seen.Add($"{row},{col}");
        foreach (var word in input.Split(", "))
        {
            if (word[0] == 'R')
                dir = (dir + 1) % 4;
            else
                dir = (dir + 3) % 4;

            var move = Int32.Parse(word[1..]);
            while (move > 0)
            {

                switch (dir)
                {
                    case 0:
                        row = row - 1;
                        break;
                    case 1:
                        col = col + 1;
                        break;
                    case 2:
                        row = row + 1;
                        break;
                    case 3:
                        col = col - 1;
                        break;
                }
                // $"{row},{col},{dir}".Dump();
                if (seen.Contains($"{row},{col}"))
                {
                    var dist = Math.Abs(col) + Math.Abs(row);
                    return new SolveResult(dist.ToString());
                }
                seen.Add($"{row},{col}");

                move--;
            }
        }

        throw new Exception("No solution found");
    }
}
