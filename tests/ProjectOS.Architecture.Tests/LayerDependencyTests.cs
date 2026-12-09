using System.Diagnostics;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;
using Xunit;

namespace ProjectOS.Architecture.Tests;

[Trait("Category", "Architecture")]
public sealed class LayerDependencyTests
{
    private static readonly string[] ForbiddenDomainReferencePrefixes =
    [
        "PresentationFramework", "PresentationCore", "WindowsBase", "System.Xaml", "Microsoft.WindowsDesktop",
        "System.Windows.Forms", "Microsoft.EntityFrameworkCore", "Microsoft.Data.Sqlite",
        "System.Net.Http", "System.Net.Sockets", "Microsoft.Extensions.Http", "LibGit2Sharp", "Microsoft.AspNetCore"
    ];

    [Theory]
    [InlineData("Application", "Contracts", "Domain")]
    [InlineData("Contracts")]
    [InlineData("Desktop", "Application", "Infrastructure", "Persistence")]
    [InlineData("Domain")]
    [InlineData("Infrastructure", "Application", "Contracts", "Domain")]
    [InlineData("Persistence", "Application", "Domain")]
    public async Task ProductionProjectReferencesFollowLayerRules(string layer, params string[] allowedLayers)
    {
        using var project = await EvaluateProjectAsync(layer);
        var allowedPaths = allowedLayers.Select(ProjectPath).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var forbidden = project.RootElement.GetProperty("Items").GetProperty("ProjectReference")
            .EnumerateArray()
            .Select(item => item.GetProperty("FullPath").GetString()!)
            .Where(path => !allowedPaths.Contains(path))
            .Select(path => $"ProjectOS.{layer} -> {Path.GetRelativePath(RepositoryRoot, path)}");

        Assert.Empty(forbidden);
    }

    [Fact]
    public async Task DomainDoesNotReferenceUiPersistenceOrNetwork()
    {
        using var project = await EvaluateProjectAsync("Domain");
        var forbidden = string.Join(Environment.NewLine, ForbiddenDomainDependencies(project.RootElement));
        Assert.True(forbidden.Length == 0, forbidden);
    }

    [Fact]
    public async Task DomainAssemblyDoesNotUseUiPersistenceOrNetworkAssemblies()
    {
        using var project = await EvaluateProjectAsync("Domain");
        var targetPath = project.RootElement.GetProperty("Properties").GetProperty("TargetPath").GetString()!;
        using var assembly = new PEReader(File.OpenRead(targetPath));
        var metadata = assembly.GetMetadataReader();
        var forbidden = metadata.AssemblyReferences
            .Select(handle => metadata.GetString(metadata.GetAssemblyReference(handle).Name))
            .Where(IsForbiddenDomainReference);

        Assert.Empty(forbidden);
    }

    [Fact]
    public async Task DomainWpfFixtureIsRejected()
    {
        var fixture = Path.Combine(RepositoryRoot, "tests", "fixtures", "architecture", "DomainWithWpf.props");
        using var project = await EvaluateProjectAsync("Domain", fixture);
        Assert.Contains("Domain -> FrameworkReference Microsoft.WindowsDesktop.App.WPF",
            ForbiddenDomainDependencies(project.RootElement));
    }

    private static IEnumerable<string> ForbiddenDomainDependencies(JsonElement project)
    {
        var properties = project.GetProperty("Properties");
        foreach (var property in new[] { "UseWPF", "UseWindowsForms" })
        {
            if (string.Equals(properties.GetProperty(property).GetString(), "true", StringComparison.OrdinalIgnoreCase))
            {
                yield return $"Domain sets {property}=true";
            }
        }

        foreach (var kind in new[] { "FrameworkReference", "PackageReference", "Reference" })
        {
            foreach (var item in project.GetProperty("Items").GetProperty(kind).EnumerateArray())
            {
                var name = item.GetProperty("Identity").GetString()!.Split(',')[0];
                if (IsForbiddenDomainReference(name))
                {
                    yield return $"Domain -> {kind} {name}";
                }
            }
        }
    }

    private static bool IsForbiddenDomainReference(string name) =>
        ForbiddenDomainReferencePrefixes.Any(prefix => name.Equals(prefix, StringComparison.OrdinalIgnoreCase)
            || name.StartsWith(prefix + ".", StringComparison.OrdinalIgnoreCase));

    private static async Task<JsonDocument> EvaluateProjectAsync(string layer, string? fixture = null)
    {
        var startInfo = new ProcessStartInfo(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet")
        {
            WorkingDirectory = RepositoryRoot,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        foreach (var argument in new[] { "msbuild", ProjectPath(layer), "-nologo",
                     "-p:Configuration=Release", "-p:Platform=x64", "-getProperty:UseWPF,UseWindowsForms,TargetPath",
                     "-getItem:ProjectReference,FrameworkReference,PackageReference,Reference" })
        {
            startInfo.ArgumentList.Add(argument);
        }
        if (fixture is not null)
        {
            startInfo.ArgumentList.Add($"-p:CustomBeforeMicrosoftCommonTargets={fixture}");
        }

        using var process = Process.Start(startInfo)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }
        Assert.True(process.ExitCode == 0, $"MSBuild evaluation failed for {layer}: {await output}{await errors}");
        return JsonDocument.Parse(await output);
    }

    private static string ProjectPath(string layer) =>
        Path.Combine(RepositoryRoot, "src", $"ProjectOS.{layer}", $"ProjectOS.{layer}.csproj");

    private static string RepositoryRoot { get; } = FindRepositoryRoot();

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "ProjectOS.sln")))
            {
                return directory.FullName;
            }
        }
        throw new DirectoryNotFoundException("Could not locate ProjectOS.sln from the test output directory.");
    }
}
