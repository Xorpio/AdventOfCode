using System.Diagnostics;
using System.Reflection;
using System.Text.RegularExpressions;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2026.Day11;

[Year(2026), Day(11)]
public class Day11 : Solution
{
    public decimal solvePart1(decimal acc, string[] lines)
    {
        foreach(var line in lines)
        {
            var words = line.Split();

            var nums = Regex.Matches(line, @"-?\d+")
                .SelectMany(m => m.Captures.Select(c => c.Value))
                .Select(decimal.Parse)
                .ToArray();

            acc = Step(line, words, nums, acc);
        }

        return acc;
    }
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        yield return new SolveResult(solvePart1(2026, input.Lines().ToArray()).ToString());

        progress?.Report("Start solving part 2");

        List<(decimal from, decimal to)> ranges = [(2026,2026)];

        var inputLines = input.Lines().Reverse().ToArray();
        for (int i1 = 0; i1 < inputLines.Length; i1++)
        {
            string line = inputLines[i1];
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

        yield return new SolveResult(ranges.Aggregate(0M, (acc, x) => acc + (x.to - x.from) + 1).ToString());

    }

    public List<(decimal from, decimal to)> OptimizeRanges(List<(decimal from, decimal to)> ranges)
    {
        ranges = ranges.OrderBy(x => x.from).ToList();
        if (ranges.Count() > 1)
        {
            var index = 0;
            do
            {
                if (ranges[index].to + 1 >= ranges[index + 1].from)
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
        var newRange = AdjustRange(range, words, nums);

        //return range die niet voldoet aan de if
        //return newrange die wel vodloet aan de if
        if (words[7] is "<")
        {
            if (range.from >= nums[1])
                yield return range;
            else if (range.to >= nums[1])
                yield return (nums[1],range.to);

            if (newRange.to < nums[1])
                yield return newRange;
            else if (newRange.from < nums[1])
                yield return (newRange.from, nums[1] - 1);
        }
        else
        {
            if (range.to <= nums[1])
               yield return range;
            else if (range.from <= nums[1])
                yield return (range.from, nums[1]);

            if (newRange.from > nums[1])
                yield return newRange;
            else if (newRange.to > nums[1])
                yield return (nums[1] + 1, newRange.to);
        }
    }

    public (decimal from, decimal to) AdjustRange((decimal from, decimal to) range, string[] words, decimal[] nums)
    {
        (decimal from, decimal to) ans =  (words[2], words[3]) switch
        {
            ("acc", "-") => (range.from + nums[0], range.to + nums[0]),
            (_, "+") => (range.from - nums[0], range.to - nums[0]),
            (_, "-") => (nums[0] - range.to, nums[0] - range.from),
        };

        if (ans.from > ans.to)
        {
            return (ans.to, ans.from);
        }

        return ans;
    }

    private Dictionary<(string, decimal), decimal> _mem = [];
    public decimal Step(string line, string[] words, decimal[] nums, decimal acc)
    {
        if (_mem.ContainsKey((line,acc)))
            return _mem[(line,acc)];

        if (words.Length > 5)
        {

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

        if (option == Step(line, words, nums, ans))
            yield return ans;
            
        if (option == Step(line, words, nums, option))
            yield return option;
    }
}
