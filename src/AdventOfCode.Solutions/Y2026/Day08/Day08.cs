using System.Formats.Asn1;
using System.Security;
using System.Text.RegularExpressions;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2026.Day08;

[Year(2026), Day(8)]
public class Day08 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var lines = input.Split(Environment.NewLine);
        lines.Dump();

        var seed = lines[0].Split()[1].Dump();

        decimal start = int.Parse(lines[1].Split()[2]) - 1;
        var length = int.Parse(lines[2].Split()[2]);

        // var round = 1;
        // Match match;
        // do
        // {
        //     var part = new string(seed[(round - 1)..(round + round - 1)].Reverse().ToArray());
        //     seed += part;
        //     $"seed: {seed.Length} - round: {round} - {round * (round +1) / 2}".Dump();
        //     round++;

        //     match = Regex.Match(seed, @"(.+?)\1\1$");

        //     // match.Success.Dump();

        //     if (match.Success)
        //     {
        //         string result = match.Groups[1].Value.Dump();
        //     }


        // } while(seed.Length <= start + length);

        // round.Dump();

        // var password = seed[start..(start + length)];
        // // yield return new SolveResult(password); // Part 2

        // seed = lines[0].Split()[1].Dump();
        string password = "";
        for(decimal i = start; i < start + length; i++)
        {
            password += FindValue(i + 1, seed);
        }
        yield return new SolveResult(password); // Part 2

        // password = "";
        // start = start + 100000000000000;
        // for(decimal i = start ; i < start + length; i++)
        // {
        //     password += FindValue(i + 1, seed);
        // }
        // yield return new SolveResult(password); // Part 2
    }

    private static Dictionary<decimal, char> _mem = [];

    private char FindValue(decimal index, string seed)
    {
        if (_mem.ContainsKey(index))
            return _mem[index];

        if (index <= seed.Length)
        {
            _mem[index] = seed[(int)index - 1];
            return _mem[index];
        }

        // calculate lenght instead of iterating lenght
        // var rounds = 0;
        // var lenght = seed.Length;
        // do
        // {
        //     rounds++;
        //     lenght += rounds;
        // } while(lenght < index);
        decimal rounds = (decimal)Math.Ceiling((Math.Sqrt((double)(1 + 8 * index)) - 1) / 2);
        decimal lenght = seed.Length + (rounds * (rounds + 1) / 2);
        var a = index - (lenght - rounds); // position on last part
        decimal newindex = (rounds * 2) - a;
abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccd
          ^^^^^^^^^^^                                       vvvvvvvvvvv
abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccdceacbedeacc
        _mem[index] = FindValue(newindex, seed);
        return _mem[index];
    }
}

/*        1111111
1234567890123456
abcdeacbedc
   ^^^^    vvvv
abcdeacbedccaed
           7654

5 + (4 * (4 + 1) / 2) == 15
5 + (3 * (3 + 1) / 2) == 11

12 -> 7
13 -> 6
14 -> 5
15 -> 4
*/
