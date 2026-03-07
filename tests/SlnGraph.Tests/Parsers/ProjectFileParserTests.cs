using FluentAssertions;
using SlnGraph.Parsers;
using Xunit;

namespace SlnGraph.Tests.Parsers;

public class ProjectFileParserTests
{
    private readonly ProjectFileParser _parser = new();

    [Fact]
    public void ParsesProjectReferences()
    {
        var csprojContent = """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net8.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
                <ProjectReference Include="..\MyApp.Core\MyApp.Core.csproj" />
                <ProjectReference Include="..\MyApp.Domain\MyApp.Domain.csproj" />
              </ItemGroup>
            </Project>
            """;

        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var csprojPath = Path.Combine(tempDir, "MyApp.Api", "MyApp.Api.csproj");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(csprojPath)!);
            File.WriteAllText(csprojPath, csprojContent);

            var result = _parser.Parse(csprojPath);

            result.ProjectReferences.Should().HaveCount(2);
            result.ProjectReferences.Select(r => r.Name).Should().BeEquivalentTo("MyApp.Core", "MyApp.Domain");
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void ParsesPackageReferences()
    {
        var csprojContent = """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net8.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
                <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
                <PackageReference Include="Serilog" Version="3.1.1" />
              </ItemGroup>
            </Project>
            """;

        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var csprojPath = Path.Combine(tempDir, "MyApp.Core", "MyApp.Core.csproj");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(csprojPath)!);
            File.WriteAllText(csprojPath, csprojContent);

            var result = _parser.Parse(csprojPath, includePackages: true);

            result.PackageReferences.Should().HaveCount(2);
            result.PackageReferences.Should().Contain(p => p.Name == "Newtonsoft.Json" && p.Version == "13.0.3");
            result.PackageReferences.Should().Contain(p => p.Name == "Serilog" && p.Version == "3.1.1");
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void IgnoresPackagesByDefault()
    {
        var csprojContent = """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net8.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
                <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
              </ItemGroup>
            </Project>
            """;

        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var csprojPath = Path.Combine(tempDir, "MyApp.Core", "MyApp.Core.csproj");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(csprojPath)!);
            File.WriteAllText(csprojPath, csprojContent);

            var result = _parser.Parse(csprojPath, includePackages: false);

            result.PackageReferences.Should().BeEmpty();
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void DetectsTestProject()
    {
        var csprojContent = """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net8.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
                <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
                <PackageReference Include="xunit" Version="2.6.2" />
              </ItemGroup>
            </Project>
            """;

        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var csprojPath = Path.Combine(tempDir, "MyApp.Tests", "MyApp.Tests.csproj");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(csprojPath)!);
            File.WriteAllText(csprojPath, csprojContent);

            var result = _parser.Parse(csprojPath);

            result.IsTestProject.Should().BeTrue();
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void HandlesNoReferences()
    {
        var csprojContent = """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net8.0</TargetFramework>
              </PropertyGroup>
            </Project>
            """;

        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var csprojPath = Path.Combine(tempDir, "MyApp.Domain", "MyApp.Domain.csproj");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(csprojPath)!);
            File.WriteAllText(csprojPath, csprojContent);

            var result = _parser.Parse(csprojPath);

            result.ProjectReferences.Should().BeEmpty();
            result.PackageReferences.Should().BeEmpty();
            result.IsTestProject.Should().BeFalse();
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }
}
