namespace SlnGraph.Parsers;

public class DirectoryScanner
{
    public List<string> FindProjects(string directory)
    {
        var results = new List<string>();
        ScanDirectory(directory, results);
        return results;
    }

    private static void ScanDirectory(string directory, List<string> results)
    {
        try
        {
            var extensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".csproj", ".fsproj", ".vbproj" };
            foreach (var file in Directory.EnumerateFiles(directory))
            {
                if (extensions.Contains(Path.GetExtension(file)))
                {
                    results.Add(Path.GetFullPath(file));
                }
            }

            foreach (var subDir in Directory.GetDirectories(directory))
            {
                var dirName = Path.GetFileName(subDir);

                // Skip common non-project directories
                if (dirName.StartsWith('.') ||
                    dirName.Equals("bin", StringComparison.OrdinalIgnoreCase) ||
                    dirName.Equals("obj", StringComparison.OrdinalIgnoreCase) ||
                    dirName.Equals("node_modules", StringComparison.OrdinalIgnoreCase) ||
                    dirName.Equals("packages", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                ScanDirectory(subDir, results);
            }
        }
        catch (UnauthorizedAccessException)
        {
            // Skip directories we cannot access
        }
    }
}
