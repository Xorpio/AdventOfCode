using System.ComponentModel.DataAnnotations;
using AdventOfCode.Solutions.Core;
using Dumpify;
using Microsoft.Extensions.FileProviders;

namespace AdventOfCode.Solutions.Y2026.Day04;

[Year(2026), Day(4)]
public class Day04 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        decimal count = 0;
        foreach(var line in input.Split(Environment.NewLine))
        {
            count += findMin(line);
        }

        var longLine = input.Replace(Environment.NewLine, "");

        yield return new SolveResult(count.ToString()); // Part 1
        yield return new SolveResult(findMin(longLine).ToString());
    }

    private int findMin (string line)
    {
            var chars = line.Where(c => c!= '?').ToArray().Distinct();

            if (chars.Count() < 2)
            {
                return 1;
            }

            var min = chars.Count();
            bool found;
            do
            {
                found = true;
                var mask = "".PadRight(min, '?').ToCharArray();

                for (int i = 0; i < line.Length; i++)
                {
                    char c = line[i];
                    var cmask = mask[i % min];
                    
                    if (mask[i % min] == '?')
                        mask[i % min] = line[i];

                    if (line[i] != '?' && mask[i % min] != line[i])
                    {
                        found = false;
                    }
                }

                if (!found)
                    min++;
            } while (!found);

            return min;
    }
}
