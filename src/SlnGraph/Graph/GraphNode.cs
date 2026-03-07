namespace SlnGraph.Graph;

public enum NodeType { Project, Package, TestProject }

public class GraphNode
{
    public string Id { get; }
    public string? Path { get; }
    public NodeType Type { get; }
    public string? Cluster { get; set; }

    public GraphNode(string id, string? path, NodeType type)
    {
        Id = id;
        Path = path;
        Type = type;
    }

    public override bool Equals(object? obj) => obj is GraphNode other && Id == other.Id;
    public override int GetHashCode() => Id.GetHashCode();
    public override string ToString() => Id;
}
