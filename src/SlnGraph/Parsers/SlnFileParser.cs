using System.Text.RegularExpressions;

namespace SlnGraph.Parsers;

public class SlnFileParser
{
    private static readonly Guid SolutionFolderTypeGuid = Guid.Parse("2150E333-8FDC-42A3-9474-1A3956D46DE8");

    private static readonly Regex ProjectLineRegex = new(
        @"^Project\(""\{(?<TypeGuid>[A-Fa-f0-9\-]+)\}""\)\s*=\s*""(?<Name>[^""]*)""\s*,\s*""(?<Path>[^""]*)""\s*,\s*""\{(?<ProjectGuid>[A-Fa-f0-9\-]+)\}""",
        RegexOptions.Compiled);

    private static readonly Regex NestedProjectRegex = new(
        @"^\s*\{(?<Child>[A-Fa-f0-9\-]+)\}\s*=\s*\{(?<Parent>[A-Fa-f0-9\-]+)\}",
        RegexOptions.Compiled);

    public SlnParseResult Parse(string slnFilePath)
    {
        var slnDir = Path.GetDirectoryName(Path.GetFullPath(slnFilePath))
                     ?? throw new InvalidOperationException($"Cannot determine directory for {slnFilePath}");

        var lines = File.ReadAllLines(slnFilePath);
        var projects = new List<SlnProject>();
        var folderNames = new Dictionary<Guid, string>();
        var nestedProjects = new Dictionary<Guid, Guid>();

        var inNestedProjects = false;

        foreach (var line in lines)
        {
            var trimmed = line.Trim();

            // Parse Project lines
            var projectMatch = ProjectLineRegex.Match(trimmed);
            if (projectMatch.Success)
            {
                var typeGuid = Guid.Parse(projectMatch.Groups["TypeGuid"].Value);
                var name = projectMatch.Groups["Name"].Value;
                var relativePath = projectMatch.Groups["Path"].Value.Replace('\\', Path.DirectorySeparatorChar);
                var projectGuid = Guid.Parse(projectMatch.Groups["ProjectGuid"].Value);

                if (typeGuid == SolutionFolderTypeGuid)
                {
                    folderNames[projectGuid] = name;
                    continue;
                }

                // Only include actual project files
                if (relativePath.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase) ||
                    relativePath.EndsWith(".fsproj", StringComparison.OrdinalIgnoreCase) ||
                    relativePath.EndsWith(".vbproj", StringComparison.OrdinalIgnoreCase))
                {
                    var absolutePath = Path.GetFullPath(Path.Combine(slnDir, relativePath));
                    projects.Add(new SlnProject(name, relativePath, absolutePath, projectGuid, typeGuid));
                }

                continue;
            }

            // Track NestedProjects section
            if (trimmed.StartsWith("GlobalSection(NestedProjects)", StringComparison.OrdinalIgnoreCase))
            {
                inNestedProjects = true;
                continue;
            }

            if (inNestedProjects)
            {
                if (trimmed.StartsWith("EndGlobalSection", StringComparison.OrdinalIgnoreCase))
                {
                    inNestedProjects = false;
                    continue;
                }

                var nestedMatch = NestedProjectRegex.Match(trimmed);
                if (nestedMatch.Success)
                {
                    var child = Guid.Parse(nestedMatch.Groups["Child"].Value);
                    var parent = Guid.Parse(nestedMatch.Groups["Parent"].Value);
                    nestedProjects[child] = parent;
                }
            }
        }

        return new SlnParseResult(projects, nestedProjects, slnDir, folderNames);
    }
}

public record SlnProject(string Name, string RelativePath, string AbsolutePath, Guid ProjectGuid, Guid TypeGuid);

public record SlnParseResult(
    List<SlnProject> Projects,
    Dictionary<Guid, Guid> NestedProjects,
    string SolutionDirectory,
    Dictionary<Guid, string> FolderNames);
