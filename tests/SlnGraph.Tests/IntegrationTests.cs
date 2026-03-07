using FluentAssertions;
using SlnGraph.Formatters;
using SlnGraph.Graph;
using SlnGraph.Parsers;
using Xunit;

namespace SlnGraph.Tests;

public class IntegrationTests
{
    private static string GetTestDataPath(string relativePath)
    {
        // Walk up from the output directory to find the TestData folder
        var baseDir = AppContext.BaseDirectory;
        return Path.Combine(baseDir, "TestData", relativePath);
    }

    private static DependencyGraph BuildGraphFromSln(string slnPath, bool includePackages = false)
    {
        var slnParser = new SlnFileParser();
        var projectParser = new ProjectFileParser();
        var graph = new DependencyGraph();

        var slnResult = slnParser.Parse(slnPath);

        foreach (var project in slnResult.Projects)
        {
            var projectResult = projectParser.Parse(project.AbsolutePath, includePackages);
            var nodeType = projectResult.IsTestProject ? NodeType.TestProject : NodeType.Project;
            graph.AddNode(new GraphNode(project.Name, project.AbsolutePath, nodeType));

            foreach (var projectRef in projectResult.ProjectReferences)
            {
                graph.AddEdge(new GraphEdge(project.Name, projectRef.Name, EdgeType.ProjectReference));
            }

            foreach (var packageRef in projectResult.PackageReferences)
            {
                var packageNodeId = packageRef.Name;
                graph.AddNode(new GraphNode(packageNodeId, null, NodeType.Package));
                graph.AddEdge(new GraphEdge(project.Name, packageNodeId, EdgeType.PackageReference));
            }
        }

        return graph;
    }

    [Fact]
    public void FullPipelineProducesGraph()
    {
        var slnPath = GetTestDataPath("Sample.sln");
        var graph = BuildGraphFromSln(slnPath);

        var formatter = new MermaidFormatter();
        var output = formatter.Format(graph, new FormatOptions());

        output.Should().NotBeNullOrWhiteSpace();
        output.Should().Contain("graph TB");
        output.Should().Contain("-->");

        // Verify expected edges exist in the graph
        graph.Edges.Should().Contain(e => e.From == "MyApp.Api" && e.To == "MyApp.Core");
        graph.Edges.Should().Contain(e => e.From == "MyApp.Api" && e.To == "MyApp.Domain");
        graph.Edges.Should().Contain(e => e.From == "MyApp.Core" && e.To == "MyApp.Domain");
        graph.Edges.Should().Contain(e => e.From == "MyApp.Tests" && e.To == "MyApp.Api");
    }

    [Fact]
    public void FullPipelineWithStatistics()
    {
        var slnPath = GetTestDataPath("Sample.sln");
        var graph = BuildGraphFromSln(slnPath);

        var stats = GraphStatistics.Compute(graph);

        // 4 project nodes: MyApp.Api, MyApp.Core, MyApp.Domain, MyApp.Tests
        stats.NodeCount.Should().Be(4);
        // Edges: Api->Core, Api->Domain, Core->Domain, Tests->Api
        stats.EdgeCount.Should().Be(4);
        stats.HasCycles.Should().BeFalse();
        stats.LeafCount.Should().BeGreaterThan(0);
        stats.RootCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public void FullPipelineWithFiltering()
    {
        var slnPath = GetTestDataPath("Sample.sln");
        var graph = BuildGraphFromSln(slnPath);

        var filtered = graph.Filter(node => node.Id.EndsWith(".Api"));

        filtered.Nodes.Should().HaveCount(1);
        filtered.Nodes.Should().Contain(n => n.Id == "MyApp.Api");
    }
}
