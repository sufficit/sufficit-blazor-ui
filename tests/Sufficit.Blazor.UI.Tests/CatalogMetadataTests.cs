using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

public sealed class CatalogMetadataTests
{
    [Fact]
    public void Catalog_DocumentsEveryPublicComponentParameter()
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(RepositoryLayout.Root,
            "samples", "Sufficit.Blazor.UI.Demos", "catalog.json")));
        var assembly = typeof(SUIButton).Assembly;
        foreach (var entry in json.RootElement.EnumerateArray())
        {
            var name = entry.GetProperty("name").GetString()!;
            var type = assembly.GetTypes().Single(type => type.Name.Split('`')[0] == name && typeof(ComponentBase).IsAssignableFrom(type));
            var parameters = type.GetProperties().Where(p => p.IsDefined(typeof(ParameterAttribute)))
                .Select(p => p.Name).Order().ToArray();
            var documented = entry.GetProperty("parameters").EnumerateArray()
                .Select(p => p.GetProperty("name").GetString()!).Order().ToArray();
            Assert.True(parameters.SequenceEqual(documented),
                name + " missing: " + string.Join(", ", parameters.Except(documented)));
        }
    }

    /// <summary>
    /// The catalog feeds IntelliSense-independent readers: the showcase and the
    /// generated agent reference. A parameter with no description there is a
    /// parameter a caller has to guess, so every one carries a summary.
    /// </summary>
    [Fact]
    public void Catalog_DescribesEveryParameter()
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(RepositoryLayout.Root,
            "samples", "Sufficit.Blazor.UI.Demos", "catalog.json")));

        var undescribed = json.RootElement.EnumerateArray()
            .SelectMany(entry => entry.GetProperty("parameters").EnumerateArray()
                .Where(parameter => string.IsNullOrWhiteSpace(parameter.GetProperty("description").GetString()))
                .Select(parameter => $"{entry.GetProperty("name").GetString()}.{parameter.GetProperty("name").GetString()}"))
            .ToArray();

        Assert.True(undescribed.Length == 0,
            "Parameters without a <summary>:\n" + string.Join("\n", undescribed));
    }

    /// <summary>
    /// The compiler's missing-documentation check (CS1591) does not look inside
    /// Razor <c>@code</c> blocks, so public members declared there could ship
    /// with no summary. This reads the sources instead.
    /// </summary>
    [Fact]
    public void RazorCodeBlocks_DocumentEveryPublicMember()
    {
        var member = new System.Text.RegularExpressions.Regex(
            @"^\s*(public|protected)\s+(?!class|enum|record|struct|interface|sealed|partial)[\w<>\?\[\], .]+?\s+(\w+)\s*(\(|\{|=>|=|;)");
        var offenders = new List<string>();

        foreach (var file in RepositoryLayout.Files(RepositoryLayout.Src, "*.razor"))
        {
            var lines = File.ReadAllLines(file);
            var inCode = false;
            for (var index = 0; index < lines.Length; index++)
            {
                if (lines[index].TrimStart().StartsWith("@code", StringComparison.Ordinal)) inCode = true;
                var match = inCode ? member.Match(lines[index]) : System.Text.RegularExpressions.Match.Empty;
                if (!match.Success || lines[index].Contains("override", StringComparison.Ordinal)) continue;

                var documented = lines[index].Contains("[Inject", StringComparison.Ordinal);
                for (var above = index - 1; above >= 0; above--)
                {
                    var text = lines[above].Trim();
                    if (text.StartsWith("///", StringComparison.Ordinal)) { documented = true; break; }
                    if (text.StartsWith("[Inject", StringComparison.Ordinal)) { documented = true; break; }
                    if (!text.StartsWith('[')) break;
                }

                if (!documented)
                    offenders.Add($"{RepositoryLayout.Relative(file)}:{index + 1} {match.Groups[2].Value}");
            }
        }

        Assert.True(offenders.Count == 0, "Public members without a summary:\n" + string.Join("\n", offenders));
    }
}
