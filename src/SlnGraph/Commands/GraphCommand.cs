using System.ComponentModel;
using SlnGraph.Filters;
using SlnGraph.Formatters;
using SlnGraph.Graph;
using SlnGraph.Parsers;
using Spectre.Console.Cli;

namespace SlnGraph.Commands;

public sealed class GraphCommand : Command<GraphCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [Description("Path to .sln, .csproj, or directory. Defaults to current directory.")]
        [CommandArgument(0, "[PATH]")]
        public string? Path { get; init; }

        [Description("Output format: mermaid, dot, json, d2")]
        [CommandOption("-f|--format")]
        [DefaultValue("mermaid")]
        public string Format { get; init; } = "mermaid";

        [Description("Output file path. If not specified, writes to stdout.")]
        [CommandOption("-o|--output")]
        public string? Output { get; init; }

        [Description("Include NuGet package references in the graph.")]
        [CommandOption("--include-packages")]
        [DefaultValue(false)]
        public bool IncludePackages { get; init; }

        [Description("Glob pattern to include nodes.")]
        [CommandOption("--filter")]
        public string? Filter { get; init; }

        [Description("Glob pattern to exclude nodes.")]
        [CommandOption("--exclude")]
        public string? Exclude { get; init; }

        [Description("Group nodes by solution folder or directory.")]
        [CommandOption("--cluster")]
        [DefaultValue(false)]
        public bool Cluster { get; init; }

        [Description("Print graph statistics to stderr.")]
        [CommandOption("--stats")]
        [DefaultValue(false)]
        public bool Stats { get; init; }

        [Description("Graph direction: TB, LR, BT, RL")]
        [CommandOption("--direction")]
        [DefaultValue("TB")]
        public string Direction { get; init; } = "TB";
    }

    public override int Execute(CommandContext context, Settings settings)
    {
        var path = settings.Path ?? Directory.GetCurrentDirectory();
        path = System.IO.Path.GetFullPath(path);

        var graph = BuildGraph(path, settings);

        if (graph.Nodes.Count == 0)
        {
            Console.Error.WriteLine("No projects found.");
            return 1;
        }

        // Apply filters
        if (!string.IsNullOrEmpty(settings.Filter) || !string.IsNullOrEmpty(settings.Exclude))
        {
            graph = graph.Filter(node =>
            {
                var included = string.IsNullOrEmpty(settings.Filter) || GlobFilter.Matches(node.Id, settings.Filter);
                var excluded = !string.IsNullOrEmpty(settings.Exclude) && GlobFilter.Matches(node.Id, settings.Exclude);
                return included && !excluded;
            });
        }

        // Detect cycles
        var cycleDetector = new CycleDetector();
        var cycles = cycleDetector.DetectCycles(graph);
        if (cycles.Count > 0)
        {
            Console.Error.WriteLine($"Warning: {cycles.Count} cycle(s) detected:");
            foreach (var cycle in cycles)
            {
                Console.Error.WriteLine($"  {string.Join(" -> ", cycle)}");
            }
        }

        // Format output
        IGraphFormatter formatter = settings.Format.ToLowerInvariant() switch
        {
            "mermaid" => new MermaidFormatter(),
            "dot" => new DotFormatter(),
            "json" => new JsonFormatter(),
            "d2" => new D2Formatter(),
            _ => throw new InvalidOperationException($"Unknown format: {settings.Format}")
        };

        var options = new FormatOptions(settings.Direction, settings.Cluster);
        var output = formatter.Format(graph, options);

        if (!string.IsNullOrEmpty(settings.Output))
        {
            var outputDir = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(settings.Output));
            if (!string.IsNullOrEmpty(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }
            File.WriteAllText(settings.Output, output);
            Console.Error.WriteLine($"Output written to {settings.Output}");
        }
        else
        {
            Console.Write(output);
        }

        // Stats
        if (settings.Stats)
        {
            var stats = GraphStatistics.Compute(graph, cycles);
            Console.Error.WriteLine();
            Console.Error.WriteLine("--- Graph Statistics ---");
            Console.Error.WriteLine($"  Nodes:          {stats.NodeCount}");
            Console.Error.WriteLine($"  Edges:          {stats.EdgeCount}");
            Console.Error.WriteLine($"  Max Depth:      {(stats.MaxDepth >= 0 ? stats.MaxDepth.ToString() : "N/A (cyclic)")}");
            Console.Error.WriteLine($"  Most Depended:  {stats.MostDepended ?? "N/A"}");
            Console.Error.WriteLine($"  Most Dependent: {stats.MostDependent ?? "N/A"}");
            Console.Error.WriteLine($"  Leaf Projects:  {stats.LeafCount}");
            Console.Error.WriteLine($"  Root Projects:  {stats.RootCount}");
            Console.Error.WriteLine($"  Has Cycles:     {stats.HasCycles}");
        }

        return 0;
    }

    private static DependencyGraph BuildGraph(string path, Settings settings)
    {
        var graph = new DependencyGraph();

        if (File.Exists(path) && path.EndsWith(".sln", StringComparison.OrdinalIgnoreCase))
        {
            BuildFromSolution(path, graph, settings);
        }
        else if (File.Exists(path) && path.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
        {
            BuildFromProject(path, graph, settings, null);
        }
        else if (Directory.Exists(path))
        {
            // Try to find a .sln file first
            var slnFiles = Directory.GetFiles(path, "*.sln", SearchOption.TopDirectoryOnly);
            if (slnFiles.Length > 0)
            {
                BuildFromSolution(slnFiles[0], graph, settings);
                if (slnFiles.Length > 1)
                {
                    Console.Error.WriteLine($"Warning: Multiple .sln files found, using {System.IO.Path.GetFileName(slnFiles[0])}");
                }
            }
            else
            {
                // Scan for .csproj files
                var scanner = new DirectoryScanner();
                var csprojFiles = scanner.FindProjects(path);
                foreach (var csproj in csprojFiles)
                {
                    BuildFromProject(csproj, graph, settings, null);
                }
            }
        }
        else
        {
            Console.Error.WriteLine($"Path not found: {path}");
        }

        return graph;
    }

    private static void BuildFromSolution(string slnPath, DependencyGraph graph, Settings settings)
    {
        var slnParser = new SlnFileParser();
        var result = slnParser.Parse(slnPath);

        foreach (var proj in result.Projects)
        {
            if (!File.Exists(proj.AbsolutePath))
            {
                Console.Error.WriteLine($"Warning: Project file not found: {proj.AbsolutePath}");
                continue;
            }

            string? cluster = null;
            if (settings.Cluster && result.NestedProjects.TryGetValue(proj.ProjectGuid, out var parentGuid))
            {
                cluster = result.FolderNames.GetValueOrDefault(parentGuid) ?? parentGuid.ToString();
            }

            BuildFromProject(proj.AbsolutePath, graph, settings, cluster);
        }
    }

    private static void BuildFromProject(string csprojPath, DependencyGraph graph, Settings settings, string? cluster)
    {
        var projectParser = new ProjectFileParser();
        var result = projectParser.Parse(csprojPath, settings.IncludePackages);

        var projectName = System.IO.Path.GetFileNameWithoutExtension(csprojPath);
        var nodeType = result.IsTestProject ? NodeType.TestProject : NodeType.Project;

        var node = new GraphNode(projectName, csprojPath, nodeType) { Cluster = cluster };
        graph.AddNode(node);

        foreach (var projRef in result.ProjectReferences)
        {
            var refNode = new GraphNode(projRef.Name, projRef.AbsolutePath, NodeType.Project);
            graph.AddNode(refNode);
            graph.AddEdge(new GraphEdge(projectName, projRef.Name, EdgeType.ProjectReference));
        }

        if (settings.IncludePackages)
        {
            foreach (var pkgRef in result.PackageReferences)
            {
                var pkgNode = new GraphNode(pkgRef.Name, null, NodeType.Package);
                graph.AddNode(pkgNode);
                graph.AddEdge(new GraphEdge(projectName, pkgRef.Name, EdgeType.PackageReference));
            }
        }
    }
}
