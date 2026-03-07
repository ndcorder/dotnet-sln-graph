using System.Text.Json;
using FluentAssertions;
using SlnGraph.Formatters;
using SlnGraph.Graph;
using Xunit;

namespace SlnGraph.Tests.Formatters;

public class FormatterOutputTests
{
    private static DependencyGraph CreateSampleGraph()
    {
        var graph = new DependencyGraph();
        graph.AddNode(new GraphNode("MyApp.Api", null, NodeType.Project));
        graph.AddNode(new GraphNode("MyApp.Core", null, NodeType.Project));
        graph.AddNode(new GraphNode("MyApp.Domain", null, NodeType.Project));
        graph.AddEdge(new GraphEdge("MyApp.Api", "MyApp.Core", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("MyApp.Core", "MyApp.Domain", EdgeType.ProjectReference));
        return graph;
    }

    [Fact]
    public void DotFormatterProducesValidOutput()
    {
        var formatter = new DotFormatter();
        var graph = CreateSampleGraph();

        var output = formatter.Format(graph, new FormatOptions());

        output.Should().NotBeNullOrWhiteSpace();
        output.Should().Contain("digraph");
        output.Should().Contain("->");
    }

    [Fact]
    public void JsonFormatterProducesValidJson()
    {
        var formatter = new JsonFormatter();
        var graph = CreateSampleGraph();

        var output = formatter.Format(graph, new FormatOptions());

        output.Should().NotBeNullOrWhiteSpace();

        // Should deserialize without error
        var doc = JsonDocument.Parse(output);
        var root = doc.RootElement;

        // Should have nodes and edges properties (case-insensitive check)
        var hasNodes = root.TryGetProperty("nodes", out _) || root.TryGetProperty("Nodes", out _);
        var hasEdges = root.TryGetProperty("edges", out _) || root.TryGetProperty("Edges", out _);

        hasNodes.Should().BeTrue("JSON output should contain a nodes property");
        hasEdges.Should().BeTrue("JSON output should contain an edges property");
    }

    [Fact]
    public void D2FormatterProducesValidOutput()
    {
        var formatter = new D2Formatter();
        var graph = CreateSampleGraph();

        var output = formatter.Format(graph, new FormatOptions());

        output.Should().NotBeNullOrWhiteSpace();
        output.Should().Contain("->");
    }
}
