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
}
