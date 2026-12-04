using System.Text.RegularExpressions;

namespace Sufficit.Blazor.UI.Tests;

public sealed class DocumentationNamingTests
{
    [Fact]
    public void MarkdownFilesUseCanonicalNames()
    {
        var directory = Path.Combine(RepositoryLayout.Root, "docs");
        var invalid = RepositoryLayout.Files(directory, "*.md")
            .Select(path => Path.GetRelativePath(directory, path).Replace(Path.DirectorySeparatorChar, '/'))
            .Where(path => !IsCanonical(path))
            .ToArray();

        Assert.True(invalid.Length == 0,
            $"Documentation filenames must use TYPE-FAMILY-SUBJECT: {string.Join(", ", invalid)}");
    }

    private static bool IsCanonical(string path)
    {
        var filename = Path.GetFileName(path);
        if (filename is "README.md" or "AGENTS.md")
            return true;

        const string familyAndSubject = @"[A-Z0-9]+(?:-[A-Z0-9]+)+\.md\z";
        var pattern = path.StartsWith("activities/", StringComparison.Ordinal)
            ? @"\A\d{8}(?:\d{4})?-ACTIVITY-" + familyAndSubject
            : @"\A(?:APPENDIX|ARCHITECTURE|DESIGN|EVALUATION|INVESTIGATION|PLAN|REFERENCE|RUNBOOK|USAGE)-" + familyAndSubject;

        return Regex.IsMatch(filename, pattern, RegexOptions.CultureInvariant);
    }
}
