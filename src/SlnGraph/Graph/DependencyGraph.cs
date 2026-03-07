namespace SlnGraph.Graph;

public class DependencyGraph
{
    private readonly Dictionary<string, GraphNode> _nodes = new();
    private readonly List<GraphEdge> _edges = new();
    private readonly HashSet<(string, string, EdgeType)> _edgeSet = new();
    private readonly Dictionary<string, List<GraphEdge>> _adjacency = new();

    public IReadOnlyCollection<GraphNode> Nodes => _nodes.Values;
    public IReadOnlyCollection<GraphEdge> Edges => _edges;

    public void AddNode(GraphNode node)
    {
        if (!_nodes.ContainsKey(node.Id))
        {
            _nodes[node.Id] = node;
            _adjacency[node.Id] = new List<GraphEdge>();
        }
        else
        {
            // Update cluster if the existing node has no cluster but the new one does
            var existing = _nodes[node.Id];
            if (existing.Cluster == null && node.Cluster != null)
            {
                existing.Cluster = node.Cluster;
            }

            // Upgrade from Project to TestProject if needed
            if (existing.Type == NodeType.Project && node.Type == NodeType.TestProject)
            {
                _nodes[node.Id] = new GraphNode(node.Id, node.Path ?? existing.Path, NodeType.TestProject)
                {
                    Cluster = node.Cluster ?? existing.Cluster
                };
            }
        }
    }

    public void AddEdge(GraphEdge edge)
    {
        // Avoid duplicate edges
        if (!_edgeSet.Add((edge.From, edge.To, edge.Type)))
        {
            return;
        }

        _edges.Add(edge);

        if (!_adjacency.ContainsKey(edge.From))
        {
            _adjacency[edge.From] = new List<GraphEdge>();
        }
        _adjacency[edge.From].Add(edge);
    }

    public IReadOnlyList<GraphNode> GetNodes() => _nodes.Values.ToList();
    public IReadOnlyList<GraphEdge> GetEdges() => _edges;

    public IReadOnlyList<GraphEdge> GetOutgoingEdges(string nodeId)
    {
        return _adjacency.TryGetValue(nodeId, out var edges) ? edges : Array.Empty<GraphEdge>();
    }

    public DependencyGraph Filter(Func<GraphNode, bool> predicate)
    {
        var filtered = new DependencyGraph();
        var includedIds = new HashSet<string>();

        foreach (var node in _nodes.Values.Where(predicate))
        {
            filtered.AddNode(node);
            includedIds.Add(node.Id);
        }

        foreach (var edge in _edges)
        {
            if (includedIds.Contains(edge.From) && includedIds.Contains(edge.To))
            {
                filtered.AddEdge(edge);
            }
        }

        return filtered;
    }
}
