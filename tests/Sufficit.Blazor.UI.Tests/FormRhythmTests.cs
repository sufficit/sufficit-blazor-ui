namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Owner rule (2026-12-08): stacked fields are spaced by default and the default stays
/// overridable. The rhythm uses zero-specificity selectors and a variable, ships in the bundle,
/// and applies only inside vertical flow containers, never to grids or rows of fields.
/// </summary>
public sealed class FormRhythmTests
{
    [Fact]
    public void StackedFieldsAreSpacedByAnOverridableDefault()
    {
        var css = File.ReadAllText(Path.Combine(RepositoryLayout.Root, "src", "styles", "sui-shared-form-rhythm.css"));
        Assert.Contains(":where(section, fieldset, .sui-card__content, .sui-expansion__content, .sui-dialog__body)", css, StringComparison.Ordinal);
        Assert.Contains("> :where(.sui-field, .sui-checkbox) + :where(", css, StringComparison.Ordinal);
        Assert.Contains("margin-block-start: var(--sui-field-stack-gap, var(--sui-space-3));", css, StringComparison.Ordinal);

        var entry = File.ReadAllText(Path.Combine(RepositoryLayout.Root, "src", "styles", "sui-components.css"));
        Assert.Contains("@import \"./sui-shared-form-rhythm.css\";", entry, StringComparison.Ordinal);

        var bundle = File.ReadAllText(Path.Combine(RepositoryLayout.WebRoot, "sufficit-ui.css"));
        Assert.Contains("--sui-field-stack-gap", bundle, StringComparison.Ordinal);
    }
}
