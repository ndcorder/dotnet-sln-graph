# dotnet-sln-graph

Generate visual dependency graphs from .NET solution and project files.

## Description

A .NET global tool that reads `.sln` files, resolves all `<ProjectReference>` edges across every `.csproj`, and outputs a dependency graph in Mermaid, DOT (Graphviz), JSON, or D2 format. Includes cycle detection and graph statistics.

## Features

- Multiple output formats (Mermaid, DOT/Graphviz, JSON, D2)
- Solution and project file parsing
- Cycle detection with warnings
- Graph statistics
- Glob-based filtering (include/exclude)
- Solution folder clustering
- Optional NuGet PackageReference visualization

## Installation

```bash
dotnet tool install -g dotnet-sln-graph
```

## Quick Start

```bash
# Generate Mermaid graph from solution in current directory
dotnet sln-graph

# Generate DOT graph from specific solution
dotnet sln-graph ./MySolution.sln --format dot

# Include NuGet packages and output to file
dotnet sln-graph --include-packages --output graph.md

# Filter and get statistics
dotnet sln-graph --filter "*.Api" --stats

# Left-to-right with clustering
dotnet sln-graph --direction LR --cluster
```

## Example Output

```mermaid
graph TB
    MyApp_Api["MyApp.Api"] --> MyApp_Core["MyApp.Core"]
    MyApp_Api["MyApp.Api"] --> MyApp_Infrastructure["MyApp.Infrastructure"]
    MyApp_Core["MyApp.Core"] --> MyApp_Domain["MyApp.Domain"]
    MyApp_Infrastructure["MyApp.Infrastructure"] --> MyApp_Domain["MyApp.Domain"]
    MyApp_Tests["MyApp.Tests"] --> MyApp_Api["MyApp.Api"]
```

## CLI Reference

| Option | Alias | Description | Default |
|-|-|-|-|
| `<PATH>` | | Path to `.sln` file or directory | Current directory |
| `--format` | `-f` | Output format: `mermaid`, `dot`, `json`, `d2` | `mermaid` |
| `--output` | `-o` | Write output to file instead of stdout | |
| `--direction` | `-d` | Graph direction: `TB`, `LR`, `BT`, `RL` | `TB` |
| `--include-packages` | `-p` | Include NuGet PackageReference nodes | `false` |
| `--filter` | | Glob pattern to include matching projects | |
| `--exclude` | | Glob pattern to exclude matching projects | |
| `--cluster` | `-c` | Group projects by solution folder | `false` |
| `--stats` | `-s` | Print graph statistics (node/edge counts, cycles) | `false` |
| `--no-transitive` | | Remove transitive edges | `false` |
| `--version` | | Show version information | |
| `--help` | `-h` | Show help | |

## Output Formats

### Mermaid

```mermaid
graph TB
    A["ProjectA"] --> B["ProjectB"]
```

### DOT (Graphviz)

```dot
digraph dependencies {
    "ProjectA" -> "ProjectB"
}
```

### JSON

```json
{
  "nodes": ["ProjectA", "ProjectB"],
  "edges": [{ "from": "ProjectA", "to": "ProjectB" }]
}
```

### D2

```d2
ProjectA -> ProjectB
```

## CI/CD Integration

### GitHub Actions

```yaml
- name: Generate dependency graph
  run: |
    dotnet tool install -g dotnet-sln-graph
    dotnet sln-graph --format mermaid --output docs/dependencies.md
```

## License

MIT -- see [LICENSE](LICENSE) for details.
