using FluentAssertions;
using SlnGraph.Graph;
using Xunit;

namespace SlnGraph.Tests.Graph;

public class CycleDetectorTests
{
    private readonly CycleDetector _detector = new();

    [Fact]
    public void DetectsCycle()
    {
        var graph = new DependencyGraph();
        graph.AddNode(new GraphNode("A", null, NodeType.Project));
        graph.AddNode(new GraphNode("B", null, NodeType.Project));
        graph.AddNode(new GraphNode("C", null, NodeType.Project));
        graph.AddEdge(new GraphEdge("A", "B", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("B", "C", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("C", "A", EdgeType.ProjectReference));

        var cycles = _detector.DetectCycles(graph);

        cycles.Should().NotBeEmpty();
        var flatCycleNodes = cycles.SelectMany(c => c).Distinct().ToList();
        flatCycleNodes.Should().Contain("A");
        flatCycleNodes.Should().Contain("B");
        flatCycleNodes.Should().Contain("C");
    }

    [Fact]
    public void DetectsNoCycleInAcyclicGraph()
    {
        var graph = new DependencyGraph();
        graph.AddNode(new GraphNode("A", null, NodeType.Project));
        graph.AddNode(new GraphNode("B", null, NodeType.Project));
        graph.AddNode(new GraphNode("C", null, NodeType.Project));
        graph.AddEdge(new GraphEdge("A", "B", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("B", "C", EdgeType.ProjectReference));

        var cycles = _detector.DetectCycles(graph);

        cycles.Should().BeEmpty();
    }

    [Fact]
    public void DetectsMultipleCycles()
    {
        var graph = new DependencyGraph();
        graph.AddNode(new GraphNode("A", null, NodeType.Project));
        graph.AddNode(new GraphNode("B", null, NodeType.Project));
        graph.AddNode(new GraphNode("C", null, NodeType.Project));
        graph.AddNode(new GraphNode("D", null, NodeType.Project));
        graph.AddEdge(new GraphEdge("A", "B", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("B", "A", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("C", "D", EdgeType.ProjectReference));
        graph.AddEdge(new GraphEdge("D", "C", EdgeType.ProjectReference));

        var cycles = _detector.DetectCycles(graph);

        cycles.Should().HaveCountGreaterThanOrEqualTo(2);
    }

    [Fact]
    public void HandlesEmptyGraph()
    {
        var graph = new DependencyGraph();

        var cycles = _detector.DetectCycles(graph);

        cycles.Should().BeEmpty();
    }

    [Fact]
    public void HandlesSelfLoop()
    {
        var graph = new DependencyGraph();
        graph.AddNode(new GraphNode("A", null, NodeType.Project));
        graph.AddEdge(new GraphEdge("A", "A", EdgeType.ProjectReference));

        var cycles = _detector.DetectCycles(graph);

        cycles.Should().NotBeEmpty();
        cycles.SelectMany(c => c).Should().Contain("A");
    }
}
