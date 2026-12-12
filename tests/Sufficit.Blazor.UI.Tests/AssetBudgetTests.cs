using System.IO.Compression;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Payload budgets for everything the library pushes over the wire. Transfer
/// size is what a consumer actually pays for, so the budgets are asserted on
/// the Brotli and gzip encodings a static file server negotiates, with the raw
/// size kept as a parse-cost ceiling.
/// </summary>
public sealed class AssetBudgetTests
{
    // Headroom rule (2026-09-11): a ceiling is the measured value × 1.03,
    // rounded up to the next 256 B. Less than that turned every unrelated
    // commit into a budget failure (three CI failures on 10–11/09 with nothing
    // over budget in the change itself). Ceilings ratchet DOWN in a dedicated
    // commit when a measurement drops; they go up only with a justification
    // in the commit that adds the bytes. Measured values are recorded beside
    // each constant so the next reader can see the real headroom.
    // Raised 2026-10-01 for the .sui-datetime__token nowrap rule (each date/time
    // token never breaks internally; the spaces between tokens stay wrappable).
    // Raised 2026-10-28 for SUISection ToneValue (danger/warning zones) and the
    // section header decision row; ceilings follow the headroom rule.
    // 2026-11-17: native chip wrapping adds 642 B raw; existing 3%/256 B rule.
    // Compressed ceilings remain unchanged (11,640 gzip / 10,139 Brotli).
    // 2026-11-23: SUIArtwork (decorative generated layer) and the SUICard
    // Glass surface; 3%/256 B rule.
    // 2026-12-09: consumer-migration wave (form rhythm, responsive drawer before its
    // script, SUIFactList, selectable/accent SUIChip); 3% rule.
    // 2026-12-09 (adoption gaps): container-width table stacking, quiet alert,
    // plain/described/phone-full-width button, text truncate, dense section;
    // raised minimally to the next 256 B (see scripts/build-css.mjs).
    // 2026-12-10 (release C): breadcrumbs, slider, scroll area, app bar hide on scroll,
    // drawer rail, fact hint, pressed icon button; next 256 B (see scripts/build-css.mjs).
    // 2026-12-10 (release C follow-up): rail pre-script width and drawer FullScreenOnPhone;
    // next 256 B (see scripts/build-css.mjs).
    // 2026-12-12: the full-width app bar owns the drawer and content grid.
    private const int BundleRawBudget = 77_824;               // measured 75,517 B
    private const int BundleGzipBudget = 14_080;              // measured 13,571 B
    private const int BundleBrotliBudget = 12_288;            // measured 11,821 B
    private const int JsModuleRawBudget = 12 * 1024;
    // Every colocated module together, Brotli. Numeric interop remains opt-in;
    // this ceiling measures all of them at once. Raised 2026-09-13 for the
    // SUISlidingTabs indicator module (position + resize/font repositioning).
    // Raised 2026-09-19 for the SUITable grid-row keyboard module (WAI-ARIA
    // row focus replacing tr[role=button]) and the clipboard HTTPS message.
    // Raised 2026-09-20 for the SUIPopover module (hover-intent delays, focus,
    // Escape, fixed positioning with viewport flip) — measured 12,387 B.
    // 2026-10-21: SUIMenu adds keyboard/focus/viewport handling; all modules
    // measured 13,283 B. Existing 3% headroom rule rounded to 256 B.
    // 2026-10-28: SUITooltip rich content (title + body) and the persistent
    // aria-describedby link — measured 13,952 B; rounded to 256 B.
    // 2026-11-16: baseline before media components already measures 14,706 B
    // after the committed clipboard/floating work. Media adds no JS. Reconcile
    // that existing source measurement with the documented 3%/256 B rule.
    // 2026-11-16: SUIPopup adds controlled interactive top-layer positioning and native
    // light-dismiss synchronization; geometry is shared with SUIPopover. Measured
    // 15,604 B total; existing 3% headroom rounded up to the next 256 B.
    // SUIContextMenu shares top-layer, viewport and focus logic across consumers.
    // 2026-12-02: dialog stacking and page scroll lock, tooltip hover/Escape,
    // null guards and the browser's own "today": measured 18,105 B; x1.03 -> 18,688 B.
    // The shared modal module counts toward the same budget. It is loaded
    // once for both hosts and detaches browser handlers on DOM removal.
    // 2026-12-10 (release C): SUIAppBar hide-on-scroll, SUIScrollArea follow-to-bottom,
    // SUIDrawer device Back and remembered state, rail flyout keyboard (Escape, arrows) and
    // the ISUIFileDownload module (now counted here too): measured 21,251 B; next 256 B.
    private const int JsTotalBrotliBudget = 21_504;
    // Raw bytes of every .razor.css (source/parse cost of CSS isolation).
    // Raised 2026-09-13 for SUISlidingTabs (pill track + sliding indicator,
    // micro-interactions, responsive collapse, reduced-motion) — measured
    // 32,217 B; headroom rule keeps ~3% slack.
    // Raised 2026-09-20 for SUIPopover (dark floating surface, per-placement
    // arrows, open state, reduced-motion) — measured 34,491 B.
    // Raised 2026-10-06 for SUIExpansionPanel (header row, titles, chevron
    // rotation, content padding) — measured 35,905 B.
    // 2026-10-21: responsive records/menu/equal action columns add shared
    // component CSS, replacing page-local styles. Measured 39,654 B; +3%.
    // 2026-10-22: SUIStat appearances (soft, gradient, image with built-in wave
    // pattern), delta tones, watermark icon, sparkline, skeleton loading and the
    // SUIAnimation enter/value-change/hover keyframes — measured 45354 B; +3%.
    // 2026-10-28: consumer-migration gaps — checkbox description, rich tooltip,
    // numeric unit suffix, FormGrid column template, ChoiceCard action mode and
    // ExpansionPanel mounted content/header slot. Measured 49,106 B; +3%.
    // 2026-11-16: file chooser and native audio player share scoped CSS instead
    // of consumer styles. Measured 51,792 B; documented 3%/256 B headroom.
    // 2026-12-09: timeline appearances, dense rows and live-log viewport; dense
    // expansion panel. Measured 55,457 B; 3% rule.
    // Safe-area placement and scrolling for application-owned toast stacks.
    // 2026-12-09 (adoption gaps): interactive/dense SUIStat and its Soft contrast
    // fix, tab panel inset, menu panel width, table clip wrapper and cell-layer
    // hover; raised minimally to the next 256 B.
    // 2026-12-10 (release C): SUIMenu FullWidthOnMobile and the multiple-choice
    // SUIChoiceCard check box (indicator rules compacted); next 256 B.
    private const int IsolatedCssRawBudget = 59_648; // measured 59,534 B

    [Fact]
    public void GlobalStylesheet_FitsTheTransferBudget()
    {
        var bundle = File.ReadAllBytes(Path.Combine(RepositoryLayout.WebRoot, "sufficit-ui.css"));

        Assert.True(bundle.Length <= BundleRawBudget,
            $"sufficit-ui.css raw is {bundle.Length} B, budget {BundleRawBudget} B.");
        Assert.True(Gzip(bundle) <= BundleGzipBudget,
            $"sufficit-ui.css gzip is {Gzip(bundle)} B, budget {BundleGzipBudget} B.");
        Assert.True(Brotli(bundle) <= BundleBrotliBudget,
            $"sufficit-ui.css brotli is {Brotli(bundle)} B, budget {BundleBrotliBudget} B.");
    }

    [Fact]
    public void EveryJsModule_FitsTheParseBudget()
    {
        var offenders = ComponentModules()
            .Select(file => (Path: RepositoryLayout.Relative(file), Size: new FileInfo(file).Length))
            .Where(module => module.Size > JsModuleRawBudget)
            .Select(module => $"{module.Path}: {module.Size} B > {JsModuleRawBudget} B")
            .ToArray();

        Assert.True(offenders.Length == 0, string.Join(Environment.NewLine, offenders));
    }

    [Fact]
    public void AllJsModulesTogether_FitTheTransferBudget()
    {
        var total = ComponentModules()
            .Sum(file => Brotli(File.ReadAllBytes(file)));

        Assert.True(total <= JsTotalBrotliBudget,
            $"Colocated JS modules total {total} B brotli, budget {JsTotalBrotliBudget} B.");
    }

    private static IEnumerable<string> ComponentModules() =>
        RepositoryLayout.Files(RepositoryLayout.Src, "*.razor.js")
            .Append(Path.Combine(RepositoryLayout.WebRoot, "sui-modal.js"))
            .Append(Path.Combine(RepositoryLayout.WebRoot, "sui-download.js"));

    [Fact]
    public void ScopedComponentCss_StaysSmall()
    {
        var total = RepositoryLayout.Files(RepositoryLayout.Src, "*.razor.css")
            .Sum(file => new FileInfo(file).Length);

        Assert.True(total <= IsolatedCssRawBudget,
            $"CSS isolation files total {total} B, budget {IsolatedCssRawBudget} B.");
    }

    [Fact]
    public void GeneratedBundle_IsMinifiedNotAuthored()
    {
        var bundle = File.ReadAllText(Path.Combine(RepositoryLayout.WebRoot, "sufficit-ui.css"));
        var authored = RepositoryLayout.Files(RepositoryLayout.Styles, "*.css")
            .Sum(file => new FileInfo(file).Length);

        Assert.True(bundle.Length < authored,
            "sufficit-ui.css must be the minified build output of src/styles; run `npm run build:css`.");
        Assert.DoesNotContain("\n\n", bundle, StringComparison.Ordinal);
    }

    private static long Gzip(byte[] payload) => Compress(payload, stream =>
        new GZipStream(stream, CompressionLevel.SmallestSize, leaveOpen: true));

    private static long Brotli(byte[] payload) => Compress(payload, stream =>
        new BrotliStream(stream, CompressionLevel.SmallestSize, leaveOpen: true));

    private static long Compress(byte[] payload, Func<Stream, Stream> encoder)
    {
        using var output = new MemoryStream();
        using (var compressor = encoder(output))
            compressor.Write(payload, 0, payload.Length);

        return output.Length;
    }
}
