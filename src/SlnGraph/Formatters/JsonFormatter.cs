using System.Text.Json;
using System.Text.Json.Serialization;
using SlnGraph.Graph;

namespace SlnGraph.Formatters;

public class JsonFormatter : IGraphFormatter
{
    public string Format(DependencyGraph graph, FormatOptions options)
    {
        var nodes = graph.GetNodes().Select(n => new JsonNode
        {
            Id = n.Id,
            Path = n.Path,
            Type = n.Type switch
            {
                NodeType.Project => "project",
                NodeType.TestProject => "test_project",
                NodeType.Package => "package",
                _ => n.Type.ToString()
            },
            Cluster = n.Cluster
        }).ToList();

        var edges = graph.GetEdges().Select(e => new JsonEdge
        {
            From = e.From,
            To = e.To,
            Type = e.Type switch
            {
                EdgeType.ProjectReference => "project_reference",
                EdgeType.PackageReference => "package_reference",
                _ => e.Type.ToString()
            }
        }).ToList();

        var stats = GraphStatistics.Compute(graph);
        var statsObj = new JsonStats
        {
            NodeCount = stats.NodeCount,
            EdgeCount = stats.EdgeCount,
            MaxDepth = stats.MaxDepth,
            MostDepended = stats.MostDepended,
            MostDependent = stats.MostDependent,
            LeafCount = stats.LeafCount,
            RootCount = stats.RootCount,
            HasCycles = stats.HasCycles
        };

        var output = new JsonOutput
        {
            Nodes = nodes,
            Edges = edges,
            Statistics = statsObj
        };

        var jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        return JsonSerializer.Serialize(output, jsonOptions);
    }

    private class JsonOutput
    {
        public List<JsonNode> Nodes { get; set; } = new();
        public List<JsonEdge> Edges { get; set; } = new();
        public JsonStats Statistics { get; set; } = new();
    }

    private class JsonNode
    {
        public string Id { get; set; } = "";
        public string? Path { get; set; }
        public string Type { get; set; } = "";
        public string? Cluster { get; set; }
    }

    private class JsonEdge
    {
        public string From { get; set; } = "";
        public string To { get; set; } = "";
        public string Type { get; set; } = "";
    }

    private class JsonStats
    {
        public int NodeCount { get; set; }
        public int EdgeCount { get; set; }
        public int MaxDepth { get; set; }
        public string? MostDepended { get; set; }
        public string? MostDependent { get; set; }
        public int LeafCount { get; set; }
        public int RootCount { get; set; }
        public bool HasCycles { get; set; }
    }
}
