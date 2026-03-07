using FluentAssertions;
using SlnGraph.Graph;
using Xunit;

namespace SlnGraph.Tests.Graph;

public class GraphStatisticsTests
{
    [Fact]
    public void ComputesNodeAndEdgeCounts()
    {
        var graph = new DependencyGraph();
        graph.AddNode(new GraphNode("A", null, NodeType.Project));
        graph.AddNode(new GraphNode("B", null, NodeType.Project));
        graph.AddNode(new GraphNode("C", null, NodeType.Project));
        graph.AddNode(new GraphNode("D", null, NodeType.Project));
        graph.AddEdge(new GraphEdge("A", "B", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("A", "C", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("B", "C", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("B", "D", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("C", "D", EdgeType.ProjectReference));

        var stats = GraphStatistics.Compute(graph);

        stats.NodeCount.Should().Be(4);
        stats.EdgeCount.Should().Be(5);
    }

    [Fact]
    public void FindsMostDepended()
    {
        // B has the most in-edges (A->B, C->B)
        var graph = new DependencyGraph();
        graph.AddNode(new GraphNode("A", null, NodeType.Project));
        graph.AddNode(new GraphNode("B", null, NodeType.Project));
        graph.AddNode(new GraphNode("C", null, NodeType.Project));
        graph.AddNode(new GraphNode("D", null, NodeType.Project));
        graph.AddEdge(new GraphEdge("A", "B", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("C", "B", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("A", "D", EdgeType.ProjectReference));

        var stats = GraphStatistics.Compute(graph);

        stats.MostDepended.Should().Be("B");
    }

    [Fact]
    public void FindsMostDependent()
    {
        // A has the most out-edges (A->B, A->C, A->D)
        var graph = new DependencyGraph();
        graph.AddNode(new GraphNode("A", null, NodeType.Project));
        graph.AddNode(new GraphNode("B", null, NodeType.Project));
        graph.AddNode(new GraphNode("C", null, NodeType.Project));
        graph.AddNode(new GraphNode("D", null, NodeType.Project));
        graph.AddEdge(new GraphEdge("A", "B", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("A", "C", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("A", "D", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("B", "C", EdgeType.ProjectReference));

        var stats = GraphStatistics.Compute(graph);

        stats.MostDependent.Should().Be("A");
    }

    [Fact]
    public void ComputesLeafAndRootCounts()
    {
        // Roots (no incoming): A
        // Leaves (no outgoing): C, D
        var graph = new DependencyGraph();
        graph.AddNode(new GraphNode("A", null, NodeType.Project));
        graph.AddNode(new GraphNode("B", null, NodeType.Project));
        graph.AddNode(new GraphNode("C", null, NodeType.Project));
        graph.AddNode(new GraphNode("D", null, NodeType.Project));
        graph.AddEdge(new GraphEdge("A", "B", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("A", "C", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("B", "D", EdgeType.ProjectReference));

        var stats = GraphStatistics.Compute(graph);

        stats.RootCount.Should().Be(1);
        stats.LeafCount.Should().Be(2);
    }

    [Fact]
    public void ComputesMaxDepth()
    {
        // Linear chain: A -> B -> C -> D => MaxDepth = 3
        var graph = new DependencyGraph();
        graph.AddNode(new GraphNode("A", null, NodeType.Project));
        graph.AddNode(new GraphNode("B", null, NodeType.Project));
        graph.AddNode(new GraphNode("C", null, NodeType.Project));
        graph.AddNode(new GraphNode("D", null, NodeType.Project));
        graph.AddEdge(new GraphEdge("A", "B", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("B", "C", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("C", "D", EdgeType.ProjectReference));

        var stats = GraphStatistics.Compute(graph);

        stats.MaxDepth.Should().Be(3);
    }
}
