using FluentAssertions;
using SlnGraph.Parsers;
using Xunit;

namespace SlnGraph.Tests.Parsers;

public class SlnFileParserTests
{
    private readonly SlnFileParser _parser = new();

    [Fact]
    public void ParsesProjectEntries()
    {
        var slnContent =
"""
Microsoft Visual Studio Solution File, Format Version 12.00
# Visual Studio Version 17
VisualStudioVersion = 17.0.31903.59
MinimumVisualStudioVersion = 10.0.40219.1
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "MyApp.Core", "src\MyApp.Core\MyApp.Core.csproj", "{11111111-1111-1111-1111-111111111111}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "MyApp.Api", "src\MyApp.Api\MyApp.Api.csproj", "{22222222-2222-2222-2222-222222222222}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "MyApp.Domain", "src\MyApp.Domain\MyApp.Domain.csproj", "{33333333-3333-3333-3333-333333333333}"
EndProject
Global
EndGlobal
""";

        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var slnPath = Path.Combine(tempDir, "Test.sln");
        try
        {
            Directory.CreateDirectory(tempDir);
            File.WriteAllText(slnPath, slnContent);

            var result = _parser.Parse(slnPath);

            result.Projects.Should().HaveCount(3);
            result.Projects.Select(p => p.Name).Should().BeEquivalentTo("MyApp.Core", "MyApp.Api", "MyApp.Domain");
            result.Projects.Should().OnlyContain(p => p.RelativePath.EndsWith(".csproj"));
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void IgnoresSolutionFolders()
    {
        var slnContent =
"""
Microsoft Visual Studio Solution File, Format Version 12.00
# Visual Studio Version 17
VisualStudioVersion = 17.0.31903.59
MinimumVisualStudioVersion = 10.0.40219.1
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "MyApp.Core", "src\MyApp.Core\MyApp.Core.csproj", "{11111111-1111-1111-1111-111111111111}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "MyApp.Api", "src\MyApp.Api\MyApp.Api.csproj", "{22222222-2222-2222-2222-222222222222}"
EndProject
Project("{2150E333-8FDC-42A3-9474-1A3956D46DE8}") = "src", "src", "{33333333-3333-3333-3333-333333333333}"
EndProject
Global
EndGlobal
""";

        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var slnPath = Path.Combine(tempDir, "Test.sln");
        try
        {
            Directory.CreateDirectory(tempDir);
            File.WriteAllText(slnPath, slnContent);

            var result = _parser.Parse(slnPath);

            result.Projects.Should().HaveCount(2);
            result.Projects.Select(p => p.Name).Should().BeEquivalentTo("MyApp.Core", "MyApp.Api");
            result.Projects.Should().NotContain(p => p.Name == "src");
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void ParsesNestedProjects()
    {
        var slnContent =
"""
Microsoft Visual Studio Solution File, Format Version 12.00
# Visual Studio Version 17
VisualStudioVersion = 17.0.31903.59
MinimumVisualStudioVersion = 10.0.40219.1
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "MyApp.Core", "src\MyApp.Core\MyApp.Core.csproj", "{11111111-1111-1111-1111-111111111111}"
EndProject
Project("{2150E333-8FDC-42A3-9474-1A3956D46DE8}") = "src", "src", "{22222222-2222-2222-2222-222222222222}"
EndProject
Global
	GlobalSection(NestedProjects) = preSolution
		{11111111-1111-1111-1111-111111111111} = {22222222-2222-2222-2222-222222222222}
	EndGlobalSection
EndGlobal
""";

        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var slnPath = Path.Combine(tempDir, "Test.sln");
        try
        {
            Directory.CreateDirectory(tempDir);
            File.WriteAllText(slnPath, slnContent);

            var result = _parser.Parse(slnPath);

            var childGuid = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var parentGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");

            result.NestedProjects.Should().ContainKey(childGuid);
            result.NestedProjects[childGuid].Should().Be(parentGuid);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void HandlesEmptySolution()
    {
        var slnContent =
"""
Microsoft Visual Studio Solution File, Format Version 12.00
# Visual Studio Version 17
VisualStudioVersion = 17.0.31903.59
MinimumVisualStudioVersion = 10.0.40219.1
Global
EndGlobal
""";

        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var slnPath = Path.Combine(tempDir, "Test.sln");
        try
        {
            Directory.CreateDirectory(tempDir);
            File.WriteAllText(slnPath, slnContent);

            var result = _parser.Parse(slnPath);

            result.Projects.Should().BeEmpty();
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }
}
