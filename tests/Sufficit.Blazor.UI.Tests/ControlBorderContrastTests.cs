using System.Globalization;
using System.Text.RegularExpressions;
using Sufficit.Blazor.UI.Themes;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// WCAG 1.4.11 (Non-text Contrast): the boundary of a form control needs 3:1
/// against the surface it sits on. The boundary colour is derived in CSS with
/// color-mix from the theme's border and text tokens, which axe does not
/// evaluate, so this computes what the browser paints for every shipped theme
/// from the rule that actually ships.
/// </summary>
public sealed class ControlBorderContrastTests
{
    public static TheoryData<string> ShippedThemes() => new()
    {
        nameof(SUITheme.Light), nameof(SUITheme.Dark),
        nameof(SUITheme.LinearInspiredLight), nameof(SUITheme.LinearInspiredDark),
    };

    [Theory]
    [MemberData(nameof(ShippedThemes))]
    public void ControlBorder_ReachesThreeToOneOnBothSurfaces(string themeName)
    {
        var theme = (SUITheme)typeof(SUITheme).GetProperty(themeName)!.GetValue(null)!;
        var palette = theme.Palette;
        var share = BorderShare(theme.IsDark);
        var border = Mix(Rgb(palette.BorderStrong), Rgb(palette.TextPrimary), share);

        foreach (var surface in new[] { palette.Surface, palette.Surface2 })
        {
            var ratio = Contrast(border, Rgb(surface));
            Assert.True(ratio >= 3, $"{themeName}: control border on {surface} is {ratio:0.00}:1");
        }
    }

    [Theory]
    [InlineData("src/styles/sui-foundations.css")]
    [InlineData("src/styles/sui-shared-select-listbox.css")]
    [InlineData("src/styles/sui-checkbox.css")]
    [InlineData("src/Components/Forms/SUIChoiceCard.razor.css")]
    public void FormControls_DrawTheirEdgeWithTheControlToken(string stylesheet)
    {
        var css = File.ReadAllText(Path.Combine(RepositoryLayout.Root, stylesheet));

        Assert.Contains("var(--sui-control-border)", css, StringComparison.Ordinal);
    }

    /// <summary>Share of --sui-border-strong in the shipped rule for the given mode.</summary>
    private static double BorderShare(bool dark)
    {
        var css = RepositoryLayout.ReadStyles("sui-control-border.css");
        var rules = Regex.Matches(css,
            @"--sui-control-border:\s*color-mix\(in srgb,\s*var\(--sui-border-strong\)\s*(\d+)%,\s*var\(--sui-text-primary\)\)");
        Assert.Equal(2, rules.Count);
        // The light rule comes first; the dark selectors override it below.
        return double.Parse(rules[dark ? 1 : 0].Groups[1].Value, CultureInfo.InvariantCulture) / 100;
    }

    private static double[] Rgb(string hex) => new[] { 1, 3, 5 }
        .Select(i => (double)Convert.ToInt32(hex.Substring(i, 2), 16)).ToArray();

    private static double[] Mix(double[] a, double[] b, double share)
        => a.Zip(b, (x, y) => x * share + y * (1 - share)).ToArray();

    private static double Luminance(double[] rgb)
    {
        var channels = rgb.Select(v => v / 255)
            .Select(v => v <= .03928 ? v / 12.92 : Math.Pow((v + .055) / 1.055, 2.4)).ToArray();
        return .2126 * channels[0] + .7152 * channels[1] + .0722 * channels[2];
    }

    private static double Contrast(double[] a, double[] b)
    {
        var (lighter, darker) = (Math.Max(Luminance(a), Luminance(b)), Math.Min(Luminance(a), Luminance(b)));
        return (lighter + .05) / (darker + .05);
    }
}
