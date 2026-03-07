namespace SlnGraph.Graph;

public enum EdgeType { ProjectReference, PackageReference }

public class GraphEdge
{
    public string From { get; }
    public string To { get; }
    public EdgeType Type { get; }

    public GraphEdge(string from, string to, EdgeType type)
    {
        From = from;
        To = to;
        Type = type;
    }

    public override bool Equals(object? obj) =>
        obj is GraphEdge other && From == other.From && To == other.To && Type == other.Type;

    public override int GetHashCode() => HashCode.Combine(From, To, Type);
    public override string ToString() => $"{From} -> {To} ({Type})";
}
