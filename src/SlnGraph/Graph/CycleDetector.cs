namespace SlnGraph.Graph;

public class CycleDetector
{
    private enum Color { White, Gray, Black }

    public List<List<string>> DetectCycles(DependencyGraph graph)
    {
        var color = new Dictionary<string, Color>();
        var parent = new Dictionary<string, string?>();
        var cycles = new List<List<string>>();

        foreach (var node in graph.GetNodes())
        {
            color[node.Id] = Color.White;
            parent[node.Id] = null;
        }

        foreach (var node in graph.GetNodes())
        {
            if (color[node.Id] == Color.White)
            {
                Dfs(node.Id, graph, color, parent, cycles);
            }
        }

        return cycles;
    }

    private static void Dfs(
        string nodeId,
        DependencyGraph graph,
        Dictionary<string, Color> color,
        Dictionary<string, string?> parent,
        List<List<string>> cycles)
    {
        color[nodeId] = Color.Gray;

        foreach (var edge in graph.GetOutgoingEdges(nodeId))
        {
            if (!color.ContainsKey(edge.To))
            {
                continue;
            }

            if (color[edge.To] == Color.White)
            {
                parent[edge.To] = nodeId;
                Dfs(edge.To, graph, color, parent, cycles);
            }
            else if (color[edge.To] == Color.Gray)
            {
                // Found a cycle - reconstruct it
                var cycle = new List<string> { edge.To };
                string? current = nodeId;
                while (current != null && current != edge.To)
                {
                    cycle.Add(current);
                    current = parent.GetValueOrDefault(current);
                }
                cycle.Add(edge.To);
                cycle.Reverse();
                cycles.Add(cycle);
            }
        }

        color[nodeId] = Color.Black;
    }
}
