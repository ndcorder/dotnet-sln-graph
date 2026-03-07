using System.Text;
using SlnGraph.Graph;

namespace SlnGraph.Formatters;

public class D2Formatter : IGraphFormatter
{
    public string Format(DependencyGraph graph, FormatOptions options)
    {
        var sb = new StringBuilder();

        // D2 direction mapping
        var direction = options.Direction.ToUpperInvariant() switch
        {
            "TB" => "down",
            "BT" => "up",
            "LR" => "right",
            "RL" => "left",
            _ => "down"
        };
        sb.AppendLine($"direction: {direction}");
        sb.AppendLine();

        var nodes = graph.GetNodes();
        var edges = graph.GetEdges();

        if (options.Cluster)
        {
            var clustered = nodes
                .GroupBy(n => n.Cluster ?? "__unclustered__")
                .OrderBy(g => g.Key);

            foreach (var group in clustered)
            {
                if (group.Key != "__unclustered__")
                {
                    var containerId = SanitizeD2Id(group.Key);
                    sb.AppendLine($"{containerId}: {group.Key} {{");
                    foreach (var node in group)
                    {
                        WriteNodeDeclaration(sb, node, "  ");
                    }
                    sb.AppendLine("}");
                    sb.AppendLine();
                }
                else
                {
                    foreach (var node in group)
                    {
                        WriteNodeDeclaration(sb, node, "");
                    }
                }
            }

            // Edges with cluster-qualified names
            var nodeMap = nodes.ToDictionary(n => n.Id);
            foreach (var edge in edges)
            {
                var fromNode = nodeMap.GetValueOrDefault(edge.From);
                var toNode = nodeMap.GetValueOrDefault(edge.To);

                var fromId = GetQualifiedId(fromNode);
                var toId = GetQualifiedId(toNode);

                if (edge.Type == EdgeType.PackageReference)
                {
                    sb.AppendLine($"{fromId} -> {toId}: {{style.stroke-dash: 3}}");
                }
                else
                {
                    sb.AppendLine($"{fromId} -> {toId}");
                }
            }
        }
        else
        {
            // Node declarations
            foreach (var node in nodes)
            {
                WriteNodeDeclaration(sb, node, "");
            }
            sb.AppendLine();

            // Edges
            foreach (var edge in edges)
            {
                var fromId = SanitizeD2Id(edge.From);
                var toId = SanitizeD2Id(edge.To);

                if (edge.Type == EdgeType.PackageReference)
                {
                    sb.AppendLine($"{fromId} -> {toId}: {{style.stroke-dash: 3}}");
                }
                else
                {
                    sb.AppendLine($"{fromId} -> {toId}");
                }
            }
        }

        return sb.ToString();
    }

    private static void WriteNodeDeclaration(StringBuilder sb, GraphNode node, string indent)
    {
        var id = SanitizeD2Id(node.Id);

        switch (node.Type)
        {
            case NodeType.TestProject:
                sb.AppendLine($"{indent}{id}: {node.Id} {{");
                sb.AppendLine($"{indent}  style.stroke-dash: 3");
                sb.AppendLine($"{indent}  style.stroke: blue");
                sb.AppendLine($"{indent}}}");
                break;
            case NodeType.Package:
                sb.AppendLine($"{indent}{id}: {node.Id} {{");
                sb.AppendLine($"{indent}  shape: oval");
                sb.AppendLine($"{indent}  style.fill: lightyellow");
                sb.AppendLine($"{indent}}}");
                break;
            default:
                sb.AppendLine($"{indent}{id}: {node.Id}");
                break;
        }
    }

    private static string GetQualifiedId(GraphNode? node)
    {
        if (node == null) return "unknown";
        var id = SanitizeD2Id(node.Id);
        if (node.Cluster != null)
        {
            return $"{SanitizeD2Id(node.Cluster)}.{id}";
        }
        return id;
    }

    internal static string SanitizeD2Id(string name)
    {
        // D2 allows most characters in IDs but we sanitize for safety
        return name
            .Replace(' ', '-')
            .Replace('/', '-')
            .Replace('\\', '-');
    }
}
