using System.IO.Compression;
using Xunit;

namespace DragoAnt.Build.Sdk.Own.Tests;

public sealed class SdkTests
{
    [Fact]
    public void A_library_carries_the_name_and_the_license()
    {
        using var repository = new Repository();

        Assert.Equal("MIT", repository.Get("PackageLicenseExpression"));
        Assert.Contains("DragoAnt", repository.Get("Copyright"), StringComparison.Ordinal);
        Assert.EndsWith("icon.png", repository.Get("PackageIconPath"), StringComparison.Ordinal);
    }

    [Fact]
    public void What_a_repository_sets_above_the_import_wins()
    {
        using var repository = new Repository("<PackageLicenseExpression>Apache-2.0</PackageLicenseExpression>");

        Assert.Equal("Apache-2.0", repository.Get("PackageLicenseExpression"));
    }

    [Theory]
    [InlineData("generators", "roslyn")]
    [InlineData("Observability", "observability")]
    [InlineData("tools", "dotnet-tool")]
    public void A_team_adds_its_own_lines(string team, string tag)
    {
        using var repository = new Repository($"<DA_Team>{team}</DA_Team>");

        Assert.Contains(tag, repository.Get("PackageTags"), StringComparison.Ordinal);
    }

    [Fact]
    public void The_data_team_may_use_the_internal_API_of_EF_Core()
    {
        using var repository = new Repository("<DA_Team>data</DA_Team>");

        Assert.Contains("EF1001", repository.Get("NoWarn"), StringComparison.Ordinal);
    }

    [Fact]
    public void A_team_that_does_not_exist_stops_the_build_and_names_the_ones_that_do()
    {
        using var repository = new Repository("<DA_Team>generator</DA_Team>");

        var (exitCode, output) = repository.Build();

        Assert.NotEqual(0, exitCode);
        Assert.Contains("DAOWN001", output, StringComparison.Ordinal);
        Assert.Contains("generators", output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_library_without_problems_builds()
    {
        using var repository = new Repository();

        var (exitCode, output) = repository.Build();

        Assert.True(exitCode == 0, output);
    }

    [Fact]
    public void Text_that_depends_on_the_culture_of_the_machine_stops_the_build()
    {
        using var repository = new Repository(code: """
            namespace Shop;

            public static class Price
            {
                public static string Format(decimal price) => price.ToString();
            }
            """);

        var (exitCode, output) = repository.Build();

        Assert.NotEqual(0, exitCode);
        Assert.Contains("error CA1305", output, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Shop", false)]
    [InlineData("Shop.Tests", true)]
    public void Tests_are_free_of_the_rules_that_are_about_libraries(string project, bool skipped)
    {
        using var repository = new Repository(project: project);

        var rules = repository.Get("DASDK_RulesSkip").Split(';');

        Assert.Equal(skipped, rules.Contains("CA2007"));
        Assert.Equal(skipped, rules.Contains("MA0009"));
    }

    [Fact]
    public void Public_members_need_documentation_only_where_a_repository_asks_for_it()
    {
        using var repository = new Repository("<EnforcePublicApiDocs>true</EnforcePublicApiDocs>");

        var (exitCode, output) = repository.Build();

        Assert.NotEqual(0, exitCode);
        Assert.Contains("error CS1591", output, StringComparison.Ordinal);
    }

    [Fact]
    public void The_package_has_the_SDK_and_the_skill_and_no_library()
    {
        var folder = Directory.CreateTempSubdirectory("da-own-pack-").FullName;
        try
        {
            var (exitCode, output) = Repository.Dotnet(Repository.Root, $"pack DragoAnt.Build.Sdk.Own.csproj -tl:off -p:Version=0.0.1-test -o \"{folder}\"");
            Assert.True(exitCode == 0, output);

            using var package = ZipFile.OpenRead(Path.Combine(folder, "DragoAnt.Build.Sdk.Own.0.0.1-test.nupkg"));
            var files = package.Entries.Select(entry => entry.FullName).ToArray();

            Assert.Contains("Sdk/Sdk.props", files);
            Assert.Contains("Sdk/Sdk.targets", files);
            Assert.Contains("Sdk/teams/generators.props", files);
            Assert.Contains("skills/dragoant-build-sdk-own/SKILL.md", files);
            Assert.DoesNotContain(files, file => file.StartsWith("lib/", StringComparison.Ordinal));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
