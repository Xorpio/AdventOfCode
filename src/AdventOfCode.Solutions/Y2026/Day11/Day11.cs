using System.Diagnostics;
using System.Reflection;
using System.Text.RegularExpressions;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2026.Day11;

[Year(2026), Day(11)]
public class Day11 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        decimal acc = 2026;

        foreach(var line in input.Lines())
        {
            var words = line.Split();

            var nums = Regex.Matches(line, @"-?\d+")
                .SelectMany(m => m.Captures.Select(c => c.Value))
                .Select(decimal.Parse)
                .ToArray();

            acc = Step(line, words, nums, acc);
        }

        yield return new SolveResult(acc.ToString()); // Part 1

        progress?.Report("Start solving part 2");

        List<(decimal from, decimal to)> ranges = [(2026,2026)];

        foreach(var line in input.Lines().Reverse())
        {
            var words = line.Split();

            var nums = Regex.Matches(line, @"-?\d+")
                .SelectMany(m => m.Captures.Select(c => c.Value))
                .Select(decimal.Parse)
                .ToArray();

            if (words.Contains("if"))
            {
                List<(decimal from, decimal to)> newRanges = [];
                for (int i = 0; i < ranges.Count; i++)
                {
                    newRanges.AddRange(CalcNewRanges(ranges[i], words,nums));
                }

                ranges = OptimizeRanges(newRanges);
            }
            else
            {
                for (int i = 0; i < ranges.Count; i++)
                {
                    ranges[i] = AdjustRange(ranges[i], words,nums);
                }
            }
        }

        yield return new SolveResult("jaj");

        #region old part2
        // List<decimal> options = [2026];
        // foreach(var line in input.Lines().Reverse())
        // {
        //     var words = line.Split();

        //     var nums = Regex.Matches(line, @"-?\d+")
        //         .SelectMany(m => m.Captures.Select(c => c.Value))
        //         .Select(decimal.Parse)
        //         .ToArray();

        //     List<decimal> newOptions = [];
        //     Dictionary<(string, decimal), decimal[]> mem = [];
        //     foreach(var option in options)
        //     {
        //         if (mem.ContainsKey((line, option)))
        //         {
        //             newOptions.AddRange(mem[(line,options)]);
        //         }
        //         var opts = (mem.ContainsKey((line, option))) ?
        //             mem[(line,option)] :
        //             FindOptions(option, line, words, nums);
        //         // Debug.Assert(opts.All(o => option == Step(line, o)), $"{line} | {option} | {string.Join(",", opts)}");
        //         // Debug.Assert(opts.Count() < 3, $"{line} | {option} | {string.Join(",", opts)}");
        //         newOptions.AddRange(opts);
        //     }

        //     line.Dump();
        //     options = newOptions.Distinct().ToList();
        //     options.Count().Dump();
        // }

        // yield return new SolveResult(options.Count().ToString());

        #endregion
    }

    public List<(decimal from, decimal to)> OptimizeRanges(List<(decimal from, decimal to)> ranges)
    {
        ranges = ranges.OrderBy(x => x.from).ToList();
        if (ranges.Count() > 1)
        {
            var index = 0;
            do
            {
                if (ranges[index].to >= ranges[index + 1].from)
                {
                    var to = (ranges[index].to >= ranges[index + 1].to) ?
                        ranges[index].to : 
                        ranges[index + 1].to;

                    ranges[index] = (ranges[index].from, to);
                    ranges.RemoveAt(index + 1);
                    index--;
                }
                index++;
            } while(index < ranges.Count() - 1);
        }

        return ranges;
    }

    public IEnumerable<(decimal from, decimal to)> CalcNewRanges((decimal from, decimal to) range, string[] words, decimal[] nums)
    {
        range.Dump();
        words.Dump();
        nums.Dump();

        // LET OP! RANGES WORDEN OMGEDRAAID. from <> to
        var newRange = AdjustRange(range, words, nums);
        yield return newRange;

        // if (option == Step(string.Join(' ', words), words, nums, newRange.from))
            // yield return ans;
            
        // if (option == Step(line, words, nums, option))
        //     yield return option;
        // throw new NotImplementedException();
    }

    public (decimal from, decimal to) AdjustRange((decimal from, decimal to) range, string[] words, decimal[] nums) => (words[2], words[3]) switch
    {
        ("acc", "-") => (range.from + nums[0], range.to + nums[0]),
        (_, "+") => (range.from - nums[0], range.to - nums[0]),
        (_, "-") => (nums[0] - range.from, nums[0] - range.to),
    };

    private Dictionary<(string, decimal), decimal> _mem = [];
    public decimal Step(string line, string[] words, decimal[] nums, decimal acc)
    {
        if (_mem.ContainsKey((line,acc)))
            return _mem[(line,acc)];

        if (words.Length > 5)
        {
            // Debug.Assert(nums.Length == 2, "assume 2 numbers max");
            // Debug.Assert(words[6] == "acc");

            if (words[7] is "<")
            {
                if (!(acc < nums[1]))
                {
                    _mem[(line,acc)] = acc;
                    return acc;
                }
            }
            else if (words[7] is ">")
            {
                if (!(acc > nums[1]))
                {
                    _mem[(line,acc)] = acc;
                    return acc;
                }
            }
            else
            {
                throw new Exception("Did not expect input");
            }
        }

        var ans = (words[2], words[3]) switch
        {
            ("acc", "-") => acc - nums[0],
            (_, "+") => nums[0] + acc,
            (_, "-") => nums[0] - acc,
            _ => throw new Exception("Expected word 3 to be - or +")
        };

        _mem[(line,acc)] = ans;
        return ans;
    }

    public IEnumerable<decimal> FindOptions(decimal option, string line, string[] words, decimal[] nums)
    {
        var ans = (words[2], words[3]) switch
        {
            ("acc", "+") => option - nums[0],
            ("acc", "-") => option - nums[0],
            (_, "+") => option + nums[0],
            (_, "-") => nums[0] - option,
            _ => throw new Exception("Expected word 3 to be - or +")
        };

        // ans.Dump();

        if (option == Step(line, words, nums, ans))
            yield return ans;
            
        if (option == Step(line, words, nums, option))
            yield return option;
    }
}
