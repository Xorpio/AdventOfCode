using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2018.Day01;

[Year(2018), Day(1)]
public class Day01 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var freqs = new HashSet<decimal>
        {
            0
        };

        var terms = input.Split(Environment.NewLine);
        decimal freq = 0;
        bool solvedOne = false;
        while (true)
        {
            for (int i = 0; i < terms.Length; i++)
            {
                string? t = terms[i];
                if (t[0] == '+')
                    freq += Int32.Parse(t[1..]);
                else
                    freq -= Int32.Parse(t[1..]);

                if (freqs.Contains(freq))
                {
                    yield return new SolveResult(freq.ToString(), null, 2); // Part 2
                    yield break;
                }
                else
                {
                    freqs.Add(freq);
                }
            }
            if (!solvedOne)
            {
                solvedOne = true;
                yield return new SolveResult(freq.ToString(), null, 1); // Part 1
            }
        }

    }
}
