using System.Text;
using SlnGraph.Graph;

namespace SlnGraph.Formatters;

public class MermaidFormatter : IGraphFormatter
{
    public string Format(DependencyGraph graph, FormatOptions options)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"graph {options.Direction}");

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
                    sb.AppendLine($"    subgraph {SanitizeId(group.Key)}[\"{group.Key}\"]");
                    foreach (var node in group)
                    {
                        WriteNodeDeclaration(sb, node, "        ");
                    }
                    sb.AppendLine("    end");
                }
                else
                {
                    foreach (var node in group)
                    {
                        WriteNodeDeclaration(sb, node, "    ");
                    }
                }
            }
        }
        else
        {
            foreach (var node in nodes)
            {
                WriteNodeDeclaration(sb, node, "    ");
            }
        }

        foreach (var edge in edges)
        {
            var fromId = SanitizeId(edge.From);
            var toId = SanitizeId(edge.To);

            if (edge.Type == EdgeType.PackageReference)
            {
                sb.AppendLine($"    {fromId} -.-> {toId}");
            }
            else
            {
                sb.AppendLine($"    {fromId} --> {toId}");
            }
        }

        return sb.ToString();
    }

    private static void WriteNodeDeclaration(StringBuilder sb, GraphNode node, string indent)
    {
        var id = SanitizeId(node.Id);
        var label = node.Id;

        switch (node.Type)
        {
            case NodeType.TestProject:
                sb.AppendLine($"{indent}{id}[\"🧪 {label}\"]");
                break;
            case NodeType.Package:
                sb.AppendLine($"{indent}{id}([\"📦 {label}\"])");
                break;
            default:
                sb.AppendLine($"{indent}{id}[\"{label}\"]");
                break;
        }
    }

    internal static string SanitizeId(string name)
    {
        return name
            .Replace('.', '_')
            .Replace('-', '_')
            .Replace(' ', '_')
            .Replace('/', '_')
            .Replace('\\', '_');
    }
}
