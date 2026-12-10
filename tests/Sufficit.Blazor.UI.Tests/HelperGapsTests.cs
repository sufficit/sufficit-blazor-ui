using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Sufficit.Blazor.UI.Components;
using Sufficit.Blazor.UI.Services;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Helper gaps from the sufficit-blazor adoption (release C, G7): slider, scroll area,
/// clipboard and download services, pressed icon buttons, choice card states, fact hint,
/// rich expansion title, table wrapper and the phone-width menu trigger.
/// </summary>
public sealed class HelperGapsTests : BunitContext
{
    public HelperGapsTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    [Fact]
    public void Slider_RendersAnAccessibleRangeAndClampsInput()
    {
        var value = 4;
        var cut = Render<SUISlider<int>>(p => p.Add(c => c.Label, "Canais").Add(c => c.Value, 4)
            .Add(c => c.Min, 1).Add(c => c.Max, 30).Add(c => c.Step, 1)
            .Add(c => c.ValueFormat, v => $"{v} canais").Add(c => c.HelperText, "Use as setas.")
            .Add(c => c.ValueChanged, v => value = v));

        var input = cut.Find("input[type=range]");
        Assert.Equal(input.Id, cut.Find("label").GetAttribute("for"));
        Assert.Equal("1", input.GetAttribute("min"));
        Assert.Equal("30", input.GetAttribute("max"));
        Assert.Equal("4 canais", input.GetAttribute("aria-valuetext"));
        Assert.Equal(input.Id + "-helper", input.GetAttribute("aria-describedby"));
        Assert.Equal("4 canais", cut.Find("output.sui-slider__value").TextContent);

        input.Input("12");
        Assert.Equal(12, value);
        cut.Find("input").Input("99");
        Assert.Equal(30, value);
    }

    [Fact]
    public void Slider_NotImmediate_CommitsOnReleaseWithInvariantDecimals()
    {
        decimal? value = null;
        var cut = Render<SUISlider<decimal>>(p => p.Add(c => c.Value, 2.5m).Add(c => c.Min, 0.5m)
            .Add(c => c.Max, 10m).Add(c => c.Step, 0.5m).Add(c => c.Immediate, false)
            .Add(c => c.ValueChanged, v => value = v));

        var input = cut.Find("input");
        Assert.Equal("0.5", input.GetAttribute("step"));
        input.Input("3.5");
        Assert.Null(value);
        cut.Find("input").Change("3.5");
        Assert.Equal(3.5m, value);
    }

    [Fact]
    public async Task ScrollArea_FollowBottom_ShowsTheJumpButtonForUnseenContent()
    {
        var module = JSInterop.SetupSuiModule("Components/Layout/SUIScrollArea.razor.js");
        module.Mode = JSRuntimeMode.Loose;
        var cut = Render<SUIScrollArea>(p => p.Add(c => c.FollowBottom, true).Add(c => c.Live, true)
            .Add(c => c.Label, "Conversa").AddChildContent("<p>Olá</p>"));

        var viewport = cut.Find(".sui-scroll-area__viewport");
        Assert.Equal("log", viewport.GetAttribute("role"));
        Assert.Equal("polite", viewport.GetAttribute("aria-live"));
        Assert.Equal("0", viewport.GetAttribute("tabindex"));
        Assert.Single(module.Invocations["follow"]);
        Assert.Empty(cut.FindAll(".sui-scroll-area__jump"));

        await cut.InvokeAsync(() => cut.Instance.SetUnseenAsync(true));
        cut.Find(".sui-scroll-area__jump button").Click();
        Assert.Empty(cut.FindAll(".sui-scroll-area__jump"));
    }

    [Fact]
    public void ScrollArea_Static_IsANamedRegionWithoutTheBrowser()
    {
        var cut = Render<SUIScrollArea>(p => p.Add(c => c.Label, "Lista").Add(c => c.MaxHeight, "20rem"));

        var viewport = cut.Find(".sui-scroll-area__viewport");
        Assert.Equal("region", viewport.GetAttribute("role"));
        Assert.Equal("--sui-scroll-area-max-height:20rem", viewport.GetAttribute("data-sui-style"));
        Assert.DoesNotContain(JSInterop.Invocations, invocation => invocation.Identifier == "import");
    }

    [Fact]
    public async Task Clipboard_UsesTheSharedModuleAndReportsRefusals()
    {
        var module = JSInterop.SetupSuiModule("Components/Actions/SUICopyToClipboard.razor.js");
        module.SetupVoid("copyText", "ok").SetVoidResult();
        module.SetupVoid("copyText", "negado").SetException(new JSException("Não foi possível copiar."));
        var clipboard = new SUIClipboard(JSInterop.JSRuntime);

        Assert.True(await clipboard.TryCopyAsync("ok"));
        Assert.False(await clipboard.TryCopyAsync("negado"));
        await Assert.ThrowsAsync<JSException>(() => clipboard.CopyAsync("negado"));
    }

    [Fact]
    public async Task FileDownload_StreamsTheContentWithItsNameAndType()
    {
        var module = JSInterop.SetupSuiModule("sui-download.js");
        module.Mode = JSRuntimeMode.Loose;
        var downloads = new SUIFileDownload(JSInterop.JSRuntime);

        await downloads.DownloadTextAsync("conversa.md", "# Olá", "text/markdown");

        var call = Assert.Single(module.Invocations["download"]);
        Assert.Equal("conversa.md", call.Arguments[0]);
        Assert.Equal("text/markdown", call.Arguments[1]);
        Assert.IsType<DotNetStreamReference>(call.Arguments[2]);
    }

    [Fact]
    public void AddSufficitUI_RegistersClipboardAndDownload()
    {
        var services = new ServiceCollection().AddSingleton(JSInterop.JSRuntime);
        services.AddSufficitUI();
        using var provider = services.BuildServiceProvider();

        Assert.IsType<SUIClipboard>(provider.GetRequiredService<ISUIClipboard>());
        Assert.IsType<SUIFileDownload>(provider.GetRequiredService<ISUIFileDownload>());
    }

    [Fact]
    public void IconButton_Pressed_RendersAriaPressedOnlyWhenSet()
    {
        var plain = Render<SUIIconButton>(p => p.Add(c => c.Icon, SUIIcons.Info).Add(c => c.Title, "Favorito"));
        Assert.False(plain.Find("button").HasAttribute("aria-pressed"));

        var on = Render<SUIIconButton>(p => p.Add(c => c.Icon, SUIIcons.Info).Add(c => c.Title, "Favorito").Add(c => c.Pressed, true));
        Assert.Equal("true", on.Find("button").GetAttribute("aria-pressed"));
        Assert.Contains("is-pressed", on.Find("button").ClassList);

        on.Render(p => p.Add(c => c.Pressed, false));
        Assert.Equal("false", on.Find("button").GetAttribute("aria-pressed"));
        Assert.DoesNotContain("is-pressed", on.Find("button").ClassList);
    }

    [Fact]
    public void IconButton_StopPropagation_KeepsTheClickFromTheHostRow()
    {
        int row = 0, button = 0;
        var cut = Render(builder =>
        {
            builder.OpenElement(0, "div");
            builder.AddAttribute(1, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => row++));
            builder.OpenComponent<SUIIconButton>(2);
            builder.AddAttribute(3, nameof(SUIIconButton.Title), "Detalhes");
            builder.AddAttribute(4, nameof(SUIIconButton.StopPropagation), true);
            builder.AddAttribute(5, nameof(SUIIconButton.OnClick), EventCallback.Factory.Create<MouseEventArgs>(this, () => button++));
            builder.CloseComponent();
            builder.CloseElement();
        });

        cut.Find("button").Click();

        Assert.Equal(1, button);
        Assert.Equal(0, row);
    }

    [Fact]
    public void ChoiceCard_Multiple_TogglesTheValueInTheSelection()
    {
        IReadOnlyCollection<string>? selection = null;
        var cut = Render<SUIChoiceCard<string>>(p => p.Add(c => c.Value, "chat").Add(c => c.Title, "Chat")
            .Add(c => c.Multiple, true).Add(c => c.SelectedValues, new[] { "voz" })
            .Add(c => c.SelectedValuesChanged, values => selection = values));

        var input = cut.Find("input");
        Assert.Equal("checkbox", input.GetAttribute("type"));
        Assert.Contains("sui-choice-card--multiple", cut.Find("label").ClassList);
        input.Change(true);
        Assert.Equal(new[] { "voz", "chat" }, selection);

        cut.Render(p => p.Add(c => c.SelectedValues, new[] { "voz", "chat" }));
        Assert.Contains("is-selected", cut.Find("label").ClassList);
        Assert.NotNull(cut.Find(".sui-choice-card__indicator svg"));
        cut.Find("input").Change(false);
        Assert.Equal(new[] { "voz" }, selection);
    }

    [Fact]
    public void ChoiceCard_ActionCurrent_MarksTheCurrentItem()
    {
        var cut = Render<SUIChoiceCard<string>>(p => p.Add(c => c.Value, "basico").Add(c => c.Title, "Básico")
            .Add(c => c.Current, true).Add(c => c.OnClick, (string _) => { }));

        var button = cut.Find("button.sui-choice-card--action");
        Assert.Equal("true", button.GetAttribute("aria-current"));
        Assert.Contains("is-selected", button.ClassList);

        var link = Render<SUIChoiceCard<string>>(p => p.Add(c => c.Value, "x").Add(c => c.Title, "Plano").Add(c => c.Href, "/plano").Add(c => c.Current, true));
        Assert.Equal("page", link.Find("a").GetAttribute("aria-current"));
    }

    [Fact]
    public void Fact_Hint_RendersASecondaryLineInsideTheValue()
    {
        var cut = Render<SUIFact>(p => p.Add(c => c.Label, "Vencimento").Add(c => c.Value, "15/12").Add(c => c.Hint, "vence em 5 dias"));

        Assert.Equal("vence em 5 dias", cut.Find("dd > span.sui-facts__hint").TextContent);
    }

    [Fact]
    public void ExpansionPanel_TitleContent_ReplacesTheTitle()
    {
        var cut = Render<SUIExpansionPanel>(p => p.Add(c => c.TitleContent, "<b>Pendente</b>"));

        Assert.Equal("Pendente", cut.Find("button .sui-expansion__title b").TextContent);
        Assert.Single(cut.FindAll(".sui-expansion__title"));
    }

    [Fact]
    public void Table_WrapperElement_IsTheRenderedWrapper()
    {
        var cut = Render<SUITable<string>>(p => p.Add(c => c.Items, new[] { "a" }).Add(c => c.ScrollRegion, true));

        Assert.False(string.IsNullOrEmpty(cut.Instance.WrapperElement.Id));
    }

    [Fact]
    public void Menu_FullWidthOnMobile_MarksTheRoot()
    {
        var cut = Render<SUIMenu>(p => p.Add(c => c.FullWidthOnMobile, true));

        Assert.Contains("sui-menu--full-width-mobile", cut.Find(".sui-menu").ClassList);
    }
}
