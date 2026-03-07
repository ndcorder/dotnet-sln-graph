using FluentAssertions;
using SlnGraph.Formatters;
using SlnGraph.Graph;
using Xunit;

namespace SlnGraph.Tests.Formatters;

public class MermaidFormatterTests
{
    private readonly MermaidFormatter _formatter = new();

    [Fact]
    public void FormatsBasicGraph()
    {
        var graph = new DependencyGraph();
        graph.AddNode(new GraphNode("A", null, NodeType.Project));
        graph.AddNode(new GraphNode("B", null, NodeType.Project));
        graph.AddNode(new GraphNode("C", null, NodeType.Project));
        graph.AddEdge(new GraphEdge("A", "B", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("B", "C", EdgeType.ProjectReference));

        var output = _formatter.Format(graph, new FormatOptions());

        output.Should().Contain("graph TB");
        output.Should().Contain("-->");
        output.Should().Contain("A");
        output.Should().Contain("B");
        output.Should().Contain("C");
    }

    [Fact]
    public void FormatsWithDirection()
    {
        var graph = new DependencyGraph();
        graph.AddNode(new GraphNode("A", null, NodeType.Project));
        graph.AddNode(new GraphNode("B", null, NodeType.Project));
        graph.AddEdge(new GraphEdge("A", "B", EdgeType.ProjectReference));

        var output = _formatter.Format(graph, new FormatOptions(Direction: "LR"));

        output.Should().Contain("graph LR");
    }

    [Fact]
    public void FormatsWithClustering()
    {
        var graph = new DependencyGraph();
        var nodeA = new GraphNode("A", null, NodeType.Project) { Cluster = "src" };
        var nodeB = new GraphNode("B", null, NodeType.Project) { Cluster = "src" };
        var nodeC = new GraphNode("C", null, NodeType.TestProject) { Cluster = "tests" };
        graph.AddNode(nodeA);
        graph.AddNode(nodeB);
        graph.AddNode(nodeC);
        graph.AddEdge(new GraphEdge("A", "B", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("C", "A", EdgeType.ProjectReference));

        var output = _formatter.Format(graph, new FormatOptions(Cluster: true));

        output.Should().Contain("subgraph");
    }

    [Fact]
    public void HandlesEmptyGraph()
    {
        var graph = new DependencyGraph();

        var output = _formatter.Format(graph, new FormatOptions());

        output.Should().Contain("graph TB");
        output.Should().NotContain("-->");
    }
}
