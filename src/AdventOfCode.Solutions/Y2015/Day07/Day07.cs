using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2015.Day07;

[Year(2015), Day(7)]
public class Day07 : Solution
{
    private static Dictionary<string, ushort> _mem = new();

    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        Dictionary<string, string> program = [];

        foreach (var line in input.Split(Environment.NewLine))
        {
            var parts = line.Split(" -> ");

            program[parts[1]] = parts[0];
        }

        var ans = runProgram(program, "a");
        yield return new SolveResult(ans.ToString());
        progress?.Report("Now for part 2");

        program = [];
        foreach (var line in input.Split(Environment.NewLine))
        {
            var parts = line.Split(" -> ");

            program[parts[1]] = parts[0];
        }

        program["b"] = ans.ToString();
        _mem.Clear();
        ans = runProgram(program, "a");

        yield return new SolveResult(ans.ToString());
    }

    private ushort runProgram(Dictionary<string, string> program, string part)
    {
        if (_mem.ContainsKey(part))
            return _mem[part];

        var look = program[part].Split().ToArray();

        if (look.Count() == 1)
        {
            ushort result;
            if (!ushort.TryParse(look[0], out result))
                result = runProgram(program, look[0]);

            _mem[part] = result;
            return _mem[part];
        }
        else if (look[1] == "AND")
        {
            ushort left;
            if (!ushort.TryParse(look[0], out left))
                left = runProgram(program, look[0]);

            ushort right;
            if (!ushort.TryParse(look[2], out right))
                right = runProgram(program, look[2]);

            var result = (ushort)(left & right);

            _mem[part] = result;
            return _mem[part];
        }
        else if (look[1] == "OR")
        {
            ushort left;
            if (!ushort.TryParse(look[0], out left))
                left = runProgram(program, look[0]);

            ushort right;
            if (!ushort.TryParse(look[2], out right))
                right = runProgram(program, look[2]);

            var result = (ushort)(left | right);

            _mem[part] = result;
            return _mem[part];
        }
        else if (look[1] == "RSHIFT")
        {
            ushort left;
            if (!ushort.TryParse(look[0], out left))
                left = runProgram(program, look[0]);

            ushort right;
            if (!ushort.TryParse(look[2], out right))
                right = runProgram(program, look[2]);

            var result = (ushort)(left >> right);

            _mem[part] = result;
            return _mem[part];
        }
        else if (look[1] == "LSHIFT")
        {
            ushort left;
            if (!ushort.TryParse(look[0], out left))
                left = runProgram(program, look[0]);

            ushort right;
            if (!ushort.TryParse(look[2], out right))
                right = runProgram(program, look[2]);

            var result = (ushort)(left << right);

            _mem[part] = result;
            return _mem[part];
        }
        else if (look[0] == "NOT")
        {
            ushort right;
            if (!ushort.TryParse(look[1], out right))
                right = runProgram(program, look[1]);

            var result = (ushort)~right;

            _mem[part] = result;
            return _mem[part];
        }
        else
        {
            look.Dump();
            throw new Exception("Now config");
        }
        return 0;
    }
}
