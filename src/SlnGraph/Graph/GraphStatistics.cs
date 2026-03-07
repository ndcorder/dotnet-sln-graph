namespace SlnGraph.Graph;

public class GraphStatistics
{
    public int NodeCount { get; init; }
    public int EdgeCount { get; init; }
    public int MaxDepth { get; init; }
    public string? MostDepended { get; init; }
    public string? MostDependent { get; init; }
    public int LeafCount { get; init; }
    public int RootCount { get; init; }
    public bool HasCycles { get; init; }

    public static GraphStatistics Compute(DependencyGraph graph, List<List<string>>? precomputedCycles = null)
    {
        var nodes = graph.GetNodes();
        var edges = graph.GetEdges();

        var inDegree = new Dictionary<string, int>();
        var outDegree = new Dictionary<string, int>();

        foreach (var node in nodes)
        {
            inDegree[node.Id] = 0;
            outDegree[node.Id] = 0;
        }

        foreach (var edge in edges)
        {
            if (outDegree.ContainsKey(edge.From))
                outDegree[edge.From]++;
            if (inDegree.ContainsKey(edge.To))
                inDegree[edge.To]++;
        }

        var mostDepended = inDegree.Count > 0
            ? inDegree.MaxBy(kv => kv.Value) is var md && md.Value > 0 ? md.Key : null
            : null;

        var mostDependent = outDegree.Count > 0
            ? outDegree.MaxBy(kv => kv.Value) is var mo && mo.Value > 0 ? mo.Key : null
            : null;

        var leafCount = outDegree.Count(kv => kv.Value == 0);
        var rootCount = inDegree.Count(kv => kv.Value == 0);

        var cycles = precomputedCycles ?? new CycleDetector().DetectCycles(graph);
        var hasCycles = cycles.Count > 0;

        var maxDepth = hasCycles ? -1 : ComputeMaxDepth(graph, inDegree);

        return new GraphStatistics
        {
            NodeCount = nodes.Count,
            EdgeCount = edges.Count,
            MaxDepth = maxDepth,
            MostDepended = mostDepended,
            MostDependent = mostDependent,
            LeafCount = leafCount,
            RootCount = rootCount,
            HasCycles = hasCycles
        };
    }

    private static int ComputeMaxDepth(DependencyGraph graph, Dictionary<string, int> inDegree)
    {
        // Topological sort using Kahn's algorithm to find longest path
        var nodes = graph.GetNodes();
        var inDegreeCopy = new Dictionary<string, int>(inDegree);
        var distance = new Dictionary<string, int>();
        var queue = new Queue<string>();

        foreach (var node in nodes)
        {
            distance[node.Id] = 0;
            if (inDegreeCopy[node.Id] == 0)
            {
                queue.Enqueue(node.Id);
            }
        }

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var edge in graph.GetOutgoingEdges(current))
            {
                if (!distance.ContainsKey(edge.To))
                    continue;

                var newDist = distance[current] + 1;
                if (newDist > distance[edge.To])
                {
                    distance[edge.To] = newDist;
                }

                inDegreeCopy[edge.To]--;
                if (inDegreeCopy[edge.To] == 0)
                {
                    queue.Enqueue(edge.To);
                }
            }
        }

        return distance.Count > 0 ? distance.Values.Max() : 0;
    }
}
