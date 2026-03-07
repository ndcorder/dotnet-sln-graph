using System.Text;
using SlnGraph.Graph;

namespace SlnGraph.Formatters;

public class DotFormatter : IGraphFormatter
{
    public string Format(DependencyGraph graph, FormatOptions options)
    {
        var sb = new StringBuilder();
        sb.AppendLine("digraph solution {");
        sb.AppendLine($"    rankdir={options.Direction};");
        sb.AppendLine("    node [shape=box, style=rounded];");
        sb.AppendLine();

        var nodes = graph.GetNodes();
        var edges = graph.GetEdges();

        // Node declarations with styling
        foreach (var node in nodes)
        {
            var attrs = new List<string>();
            attrs.Add($"label=\"{EscapeDot(node.Id)}\"");

            switch (node.Type)
            {
                case NodeType.TestProject:
                    attrs.Add("style=\"rounded,dashed\"");
                    attrs.Add("color=blue");
                    break;
                case NodeType.Package:
                    attrs.Add("shape=ellipse");
                    attrs.Add("style=filled");
                    attrs.Add("fillcolor=lightyellow");
                    break;
            }

            sb.AppendLine($"    \"{EscapeDot(node.Id)}\" [{string.Join(", ", attrs)}];");
        }

        sb.AppendLine();

        if (options.Cluster)
        {
            var clustered = nodes
                .Where(n => n.Cluster != null)
                .GroupBy(n => n.Cluster!)
                .OrderBy(g => g.Key);

            var clusterIndex = 0;
            foreach (var group in clustered)
            {
                sb.AppendLine($"    subgraph cluster_{clusterIndex} {{");
                sb.AppendLine($"        label=\"{EscapeDot(group.Key)}\";");
                sb.AppendLine("        style=dashed;");
                foreach (var node in group)
                {
                    sb.AppendLine($"        \"{EscapeDot(node.Id)}\";");
                }
                sb.AppendLine("    }");
                sb.AppendLine();
                clusterIndex++;
            }
        }

        // Edges
        foreach (var edge in edges)
        {
            var attrs = edge.Type == EdgeType.PackageReference ? " [style=dashed]" : "";
            sb.AppendLine($"    \"{EscapeDot(edge.From)}\" -> \"{EscapeDot(edge.To)}\"{attrs};");
        }

        sb.AppendLine("}");
        return sb.ToString();
    }

    private static string EscapeDot(string value)
    {
        return value.Replace("\"", "\\\"");
    }
}
