using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

namespace DragoAnt.Build.Sdk.Own.Tests;

/// <summary>A repository with one library, in a folder of its own, that builds with the Sdk/ files of this checkout.</summary>
internal sealed class Repository : IDisposable
{
    public static readonly string Root = FindRoot();

    private readonly string _project;
    private readonly string _folder = Directory.CreateTempSubdirectory("da-own-").FullName;

    public Repository(string aboveTheImport = "", string code = "namespace Shop;\n\npublic sealed class Cart;\n", string project = "Shop")
    {
        _project = project;
        Write("Directory.Build.props", $"""
            <Project>
              <PropertyGroup>{aboveTheImport}</PropertyGroup>
              <Import Project="{Root}/Sdk/Sdk.props" />
            </Project>
            """);
        Write("Directory.Build.targets", $"""<Project><Import Project="{Root}/Sdk/Sdk.targets" /></Project>""");
        Write($"{project}/{project}.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup><TargetFramework Condition="'$(TargetFramework)'==''">net10.0</TargetFramework></PropertyGroup>
            </Project>
            """);
        Write($"{project}/Cart.cs", code);
    }

    public string Get(string property) => Run($"msbuild {_project} -getProperty:{property}").Output.Trim();

    public (int ExitCode, string Output) Build() => Run($"build {_project} -v:quiet -tl:off");

    public static (int ExitCode, string Output) Dotnet(string folder, string arguments)
    {
        var start = new ProcessStartInfo("dotnet", arguments)
        {
            WorkingDirectory = folder,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
        };
        // The CI sets these for its own build, and MSBuild reads every environment variable as a property.
        foreach (var name in new[] { "VERSION", "CONFIGURATION", "MSBuildSDKsPath", "MSBUILD_EXE_PATH", "MSBuildExtensionsPath" })
        {
            start.Environment.Remove(name);
        }

        start.Environment["MSBUILDDISABLENODEREUSE"] = "1";
        using var process = Process.Start(start)!;
        var output = new StringBuilder();
        process.OutputDataReceived += Append;
        process.ErrorDataReceived += Append;
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        process.WaitForExit();
        return (process.ExitCode, output.ToString());

        void Append(object sender, DataReceivedEventArgs line)
        {
            lock (output)
            {
                output.AppendLine(line.Data);
            }
        }
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private (int ExitCode, string Output) Run(string arguments) => Dotnet(_folder, arguments);

    private void Write(string path, string text)
    {
        var file = Path.Combine(_folder, path);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, text);
    }

    // The CI builds with mapped source paths, so the folder of this file is not always the real one.
    private static string FindRoot([CallerFilePath] string file = "")
    {
        var folder = File.Exists(file) ? Path.GetDirectoryName(file) : AppContext.BaseDirectory;
        while (folder is not null && !File.Exists(Path.Combine(folder, "DragoAnt.Build.Sdk.Own.slnx")))
        {
            folder = Path.GetDirectoryName(folder);
        }

        return folder ?? throw new InvalidOperationException("The tests run only inside the repository.");
    }
}
