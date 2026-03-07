using SlnGraph.Graph;

namespace SlnGraph.Formatters;

public interface IGraphFormatter
{
    string Format(DependencyGraph graph, FormatOptions options);
}

public record FormatOptions(string Direction = "TB", bool Cluster = false);
