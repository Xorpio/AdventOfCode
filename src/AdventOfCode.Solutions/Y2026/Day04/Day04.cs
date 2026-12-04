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
            var chars = line.Where(c => c!= '?').ToArray().Distinct();

            if (chars.Count() < 2)
            {
                count+= 1;
                continue;
            }

            // o??v???y
            // 123132123 X 1 errors
            // 123412341234 x 
            // 1234512345 V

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

            count += min;
        }

        yield return new SolveResult(count.ToString()); // Part 1
    }
}
