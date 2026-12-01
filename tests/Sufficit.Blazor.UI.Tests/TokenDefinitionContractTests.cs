using System.Text.RegularExpressions;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// A <c>var(--sui-x)</c> read without a fallback resolves to nothing when no
/// stylesheet, theme writer or script ever declares <c>--sui-x</c>: the
/// declaration becomes invalid at computed-value time and the property
/// silently falls back to its initial value. Optional hooks are fine as long
/// as they carry a fallback; a required token must exist.
/// </summary>
public sealed class TokenDefinitionContractTests
{
    private static readonly Regex Read =
        new(@"var\(\s*(--sui-[a-z0-9-]+)\s*([,)])", RegexOptions.Compiled);

    private static readonly Regex Declaration =
        new(@"(--sui-[a-z0-9-]+)\s*:", RegexOptions.Compiled);

    private static readonly Regex Literal =
        new(@"[""'](--sui-[a-z0-9-]+)[""']", RegexOptions.Compiled);

    [Fact]
    public void EveryTokenReadWithoutFallback_IsDeclaredSomewhere()
    {
        var sources = RepositoryLayout.Files(RepositoryLayout.Src, "*.css", "*.razor", "*.cs", "*.js")
            .Where(path => !RepositoryLayout.Relative(path).StartsWith("src/wwwroot/", StringComparison.Ordinal))
            .Select(path => (Path: RepositoryLayout.Relative(path), Text: File.ReadAllText(path)))
            .ToArray();

        var declared = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (_, text) in sources)
        {
            foreach (Match match in Declaration.Matches(text)) declared.Add(match.Groups[1].Value);
            foreach (Match match in Literal.Matches(text)) declared.Add(match.Groups[1].Value);
        }

        var offenders = sources
            .SelectMany(source => Read.Matches(source.Text)
                .Where(match => match.Groups[2].Value == ")")
                .Select(match => (source.Path, Token: match.Groups[1].Value)))
            .Where(read => !declared.Contains(read.Token))
            .Select(read => $"{read.Path}: {read.Token}")
            .Distinct(StringComparer.Ordinal)
            .OrderBy(line => line, StringComparer.Ordinal)
            .ToArray();

        Assert.True(offenders.Length == 0,
            "Tokens read without a fallback and declared nowhere:\n" + string.Join("\n", offenders));
    }
}
