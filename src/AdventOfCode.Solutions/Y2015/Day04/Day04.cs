using System.Security.Cryptography;
using System.Text;
using AdventOfCode.Solutions.Core;
using Dumpify;

namespace AdventOfCode.Solutions.Y2015.Day04;

[Year(2015), Day(4)]
public class Day04 : Solution
{
    public override IEnumerable<SolveResult> Solve(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");

        var count = 0;

        var hash = Md5Hex($"{input}{count}");
        do
        {
            count++;
            hash = Md5Hex($"{input}{count}");
            if (count % 1000000 == 0)
                progress?.Report("trying hash " + count.ToString());

            if (hash[..5] == "00000")
                yield return new SolveResult(count.ToString(), null, 1); // Part 1
        } while (hash[..6] != "000000");

        yield return new SolveResult(count.ToString(), null, 2); // Part 2
    }

    static string Md5Hex(string input)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(input);
        byte[] hash = MD5.HashData(bytes);      // .NET 5+
        return Convert.ToHexString(hash);       // "5D41402ABC4B2A76B9719D911017C592"
    }
}
