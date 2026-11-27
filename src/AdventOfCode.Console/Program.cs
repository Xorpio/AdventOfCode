using AdventOfCode.Solutions.Core;
using Spectre.Console;

if (args.Length == 0 || args[0] is "-h" or "--help")
{
    PrintUsage();
    return 0;
}

if (args[0] == "scaffold")
    return Scaffold(args[1..]);

return Run(args);

static int Run(string[] args)
{
    if (args.Length < 2 || !int.TryParse(args[0], out int year) || !int.TryParse(args[1], out int day))
    {
        AnsiConsole.MarkupLine("[red]Usage: aoc <year> <day> [input-file][/]");
        return 1;
    }

    string? inputPath = args.Length >= 3 ? args[2] : null;
    inputPath ??= Path.Combine("inputs", year.ToString(), $"{day:D2}.txt");

    if (!File.Exists(inputPath))
    {
        AnsiConsole.MarkupLine($"[red]Input file not found: {inputPath}[/]");
        return 1;
    }

    string input = File.ReadAllText(inputPath);
    var solution = SolutionRegistry.Get(year, day);

    if (solution is null)
    {
        AnsiConsole.MarkupLine($"[red]No solution found for {year} day {day}.[/]");
        return 1;
    }

    var progress = new Progress<string>(msg =>
        AnsiConsole.MarkupLine($"  [dim]{msg.EscapeMarkup()}[/]"));

    AnsiConsole.Write(new Rule($"[yellow]{year} Day {day}[/] — [cyan]Part 1[/]").LeftJustified());
    var part1 = solution.SolvePart1(input, progress);
    AnsiConsole.MarkupLine($"[bold green]Answer:[/] {part1.Answer.EscapeMarkup()}");
    if (part1.Visual is not null)
        AnsiConsole.WriteLine(part1.Visual);

    AnsiConsole.WriteLine();
    AnsiConsole.Write(new Rule($"[yellow]{year} Day {day}[/] — [cyan]Part 2[/]").LeftJustified());
    var part2 = solution.SolvePart2(input, progress);
    AnsiConsole.MarkupLine($"[bold green]Answer:[/] {part2.Answer.EscapeMarkup()}");
    if (part2.Visual is not null)
        AnsiConsole.WriteLine(part2.Visual);

    return 0;
}

static int Scaffold(string[] args)
{
    if (args.Length < 2 || !int.TryParse(args[0], out int year) || !int.TryParse(args[1], out int day))
    {
        AnsiConsole.MarkupLine("[red]Usage: aoc scaffold <year> <day>[/]");
        return 1;
    }

    string solutionsRoot = FindSolutionsRoot();
    string dir = Path.Combine(solutionsRoot, $"Y{year}", $"Day{day:D2}");

    if (Directory.Exists(dir))
    {
        AnsiConsole.MarkupLine($"[red]Already exists: {dir}[/]");
        return 1;
    }

    Directory.CreateDirectory(dir);

    string classFile = Path.Combine(dir, $"Day{day:D2}.cs");
    File.WriteAllText(classFile, $$"""
        using AdventOfCode.Solutions.Core;

        namespace AdventOfCode.Solutions.Y{{year}}.Day{{day:D2}};

        [Year({{year}}), Day({{day}})]
        public class Day{{day:D2}} : ISolution
        {
            public SolveResult SolvePart1(string input, IProgress<string>? progress = null)
            {
                throw new NotImplementedException();
            }

            public SolveResult SolvePart2(string input, IProgress<string>? progress = null)
            {
                throw new NotImplementedException();
            }
        }
        """);

    File.WriteAllText(Path.Combine(dir, "test.txt"), string.Empty);

    AnsiConsole.MarkupLine($"[green]Created:[/] {classFile.EscapeMarkup()}");
    return 0;
}

static string FindSolutionsRoot()
{
    string current = Directory.GetCurrentDirectory();
    while (current is not null)
    {
        string candidate = Path.Combine(current, "src", "AdventOfCode.Solutions");
        if (Directory.Exists(candidate)) return candidate;
        string? parent = Directory.GetParent(current)?.FullName;
        if (parent == current) break;
        current = parent!;
    }
    return Path.Combine(Directory.GetCurrentDirectory(), "src", "AdventOfCode.Solutions");
}

static void PrintUsage()
{
    var table = new Table().NoBorder().HideHeaders();
    table.AddColumn("");
    table.AddColumn("");
    table.AddRow("[cyan]aoc <year> <day> [input-file][/]", "Run a solution");
    table.AddRow("[cyan]aoc scaffold <year> <day>[/]",     "Create solution stub");
    table.AddRow("[dim]Default input:[/]",                 "[dim]inputs/<year>/<day:D2>.txt[/]");
    AnsiConsole.Write(table);
}
