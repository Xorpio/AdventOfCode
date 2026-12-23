# Advent of Code

Personal Advent of Code solutions published as a Blazor WebAssembly site.

## Project structure

```
AdventOfCode.sln
├── src/
│   ├── AdventOfCode.Solutions/   # Shared library — all puzzle solutions live here
│   ├── AdventOfCode.Generator/   # Source generator — auto-registers solutions at build time
│   ├── AdventOfCode.Console/     # CLI runner for local development
│   └── AdventOfCode.Web/         # Blazor WASM website
├── tests/
│   └── AdventOfCode.Tests/       # xUnit v3 tests
├── templates/
│   └── aoc-day/                  # dotnet new template for scaffolding new days
└── inputs/                       # Puzzle inputs (git-ignored, never committed)
```

## Development environment

The project ships with a dev container. Open in VS Code and choose **Reopen in Container** — .NET 11, Node 20, and the `aoc-day` template are pre-installed. The container runs as the `ubuntu` user (UID 1000) so files created inside are owned by your host user.

**Exec into the running container** — always specify the user to get the correct environment (templates, dotnet tools):
```bash
docker exec -it -u ubuntu aoc-dev bash
```

**On NixOS / with Podman** (rootless), point VS Code at Podman's socket:
```json
// VS Code settings.json
"dev.containers.dockerPath": "podman",
"dev.containers.dockerSocketPath": "//wsl.localhost/<distro>/run/user/1000/podman/podman.sock"
```

## Scaffolding a new day

Install the template once (the dev container does this automatically):
```bash
dotnet new install ./templates/aoc-day
```

Then from inside `src/AdventOfCode.Solutions/`:
```bash
dotnet new aoc-day --name Day01 --year 2024
```

This creates:
```
src/AdventOfCode.Solutions/Y2024/Day01/
├── Day01.cs    ← implement SolvePart1 and SolvePart2 here
└── test.txt    ← paste the example input from the puzzle page
```

The source generator picks up the new class automatically — no registration needed.

## Adding puzzle inputs

Inputs are personal data and are never committed. Place them at:
```
inputs/<year>/<day zero-padded>.txt
```

Example:
```
inputs/2024/01.txt
```

## Running solutions

**Via VS Code** — use the Run & Debug panel (`Ctrl+Shift+D`):
- **Launch Console** — prompts for year and day, runs the solution
- **Launch Website** — starts the dev server on `http://localhost:5000`

**Via terminal:**
```bash
# Run a solution (uses inputs/<year>/<day>.txt automatically)
dotnet run --project src/AdventOfCode.Console -- 2024 1

# Run with an explicit input file
dotnet run --project src/AdventOfCode.Console/AdventOfCode.Console.csproj -- 2026 11 src/AdventOfCode.Solutions/Y2026/Day11/test.txt
```

## Running tests

```bash
dotnet test
```

Watch a single day's tests (re-runs on every save):
```bash
dotnet watch test --project tests/AdventOfCode.Tests -- --filter "FullyQualifiedName~Y2026.Day11"
```

Tests live in `tests/AdventOfCode.Tests/Y<year>/Day<day>Tests.cs`. See `Y2015/Day01Tests.cs` for the reference example showing how to test both parts and verify `IProgress<string>` trace output.

## Solution interface

Every solution implements `ISolution`:

```csharp
[Year(2024), Day(1)]
public class Day01 : ISolution
{
    public SolveResult SolvePart1(string input, IProgress<string>? progress = null)
    {
        progress?.Report("Parsing input...");
        // return new SolveResult("answer");
        // return new SolveResult("answer", visualAsciiArt);  // for grid puzzles
        throw new NotImplementedException();
    }

    public SolveResult SolvePart2(string input, IProgress<string>? progress = null)
    {
        throw new NotImplementedException();
    }
}
```

- `progress` emits trace lines shown in the website's trace panel and in the console output
- `SolveResult.Visual` is an optional ASCII-art string rendered in a `<pre>` block on the website (useful for grid/image puzzles)

## Website

The site is published automatically on every push to `main`:
- **GitHub Pages** — served at `https://xorpio.github.io/AdventOfCode`
- **Docker** — image pushed to `ghcr.io/xorpio/adventofcode:latest`

Pull and run locally:
```bash
docker pull ghcr.io/xorpio/adventofcode:latest
docker run -p 8080:80 ghcr.io/xorpio/adventofcode:latest
```

## Upgrading .NET

When a new .NET devcontainer image is available, update `.devcontainer/Dockerfile` to use it instead of building from `dotnet/sdk`. Until then the Dockerfile installs the SDK on top of the previous base image.

To bump the target framework across all projects:
```bash
find . -name "*.csproj" -exec sed -i 's/net11.0/net12.0/g' {} \;
sed -i 's/11.0.100/12.0.100/g' global.json
```
