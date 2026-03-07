using System.Xml.Linq;

namespace SlnGraph.Parsers;

public class ProjectFileParser
{
    private static readonly HashSet<string> TestPackages = new(StringComparer.OrdinalIgnoreCase)
    {
        "Microsoft.NET.Test.Sdk",
        "xunit",
        "xunit.core",
        "NUnit",
        "NUnit3TestAdapter",
        "MSTest.TestFramework",
        "MSTest.TestAdapter"
    };

    public ProjectParseResult Parse(string csprojPath, bool includePackages = false)
    {
        var csprojDir = Path.GetDirectoryName(Path.GetFullPath(csprojPath))
                        ?? throw new InvalidOperationException($"Cannot determine directory for {csprojPath}");

        var doc = XDocument.Load(csprojPath);
        var ns = doc.Root?.Name.Namespace ?? XNamespace.None;

        var projectReferences = new List<ProjectReference>();
        var packageReferences = new List<PackageReference>();
        var isTestProject = false;

        foreach (var element in doc.Descendants())
        {
            var localName = element.Name.LocalName;

            if (localName == "ProjectReference")
            {
                var includePath = element.Attribute("Include")?.Value;
                if (!string.IsNullOrEmpty(includePath))
                {
                    var normalizedPath = includePath.Replace('\\', Path.DirectorySeparatorChar);
                    var absolutePath = Path.GetFullPath(Path.Combine(csprojDir, normalizedPath));
                    var name = Path.GetFileNameWithoutExtension(absolutePath);
                    projectReferences.Add(new ProjectReference(name, absolutePath, includePath));
                }
            }
            else if (localName == "PackageReference")
            {
                var packageName = element.Attribute("Include")?.Value;
                if (!string.IsNullOrEmpty(packageName))
                {
                    var version = element.Attribute("Version")?.Value ?? element.Element(element.Name.Namespace + "Version")?.Value ?? "*";

                    if (TestPackages.Contains(packageName))
                    {
                        isTestProject = true;
                    }

                    if (includePackages)
                    {
                        packageReferences.Add(new PackageReference(packageName, version));
                    }
                }
            }
        }

        // Also check for <IsTestProject>true</IsTestProject> property
        var isTestProjectProp = doc.Descendants()
            .FirstOrDefault(e => e.Name.LocalName == "IsTestProject");
        if (isTestProjectProp != null &&
            string.Equals(isTestProjectProp.Value.Trim(), "true", StringComparison.OrdinalIgnoreCase))
        {
            isTestProject = true;
        }

        return new ProjectParseResult(projectReferences, packageReferences, isTestProject);
    }
}

public record ProjectReference(string Name, string AbsolutePath, string RelativePath);
public record PackageReference(string Name, string Version);
public record ProjectParseResult(List<ProjectReference> ProjectReferences, List<PackageReference> PackageReferences, bool IsTestProject);
