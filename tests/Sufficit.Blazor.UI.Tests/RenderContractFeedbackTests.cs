using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Sufficit.Blazor.UI.Components;
using Sufficit.Blazor.UI.Services;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Minimal render contracts for the feedback family: root element, base class,
/// attribute forwarding and the live-region / progressbar / alert semantics.
/// </summary>
public sealed class RenderContractFeedbackTests
{
    [Fact]
    public void StatusBanner_IsAPoliteStatusRegionAndForwardsAttributes()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIStatusBanner>(parameters => parameters
            .Add(component => component.Title, "Tudo operacional")
            .Add(component => component.Description, "Sem incidentes")
            .Add(component => component.Class, "probe")
            .AddUnmatched("data-test", "banner"));

        var root = cut.Find("section.sui-status-banner");
        Assert.Equal("status", root.GetAttribute("role"));
        Assert.Equal("polite", root.GetAttribute("aria-live"));
        Assert.Equal("banner", root.GetAttribute("data-test"));
        Assert.True(root.ClassList.Contains("sui-status-banner--neutral"));
        Assert.True(root.ClassList.Contains("probe"));
        Assert.Equal("Tudo operacional", cut.Find("h2.sui-status-banner__title").TextContent);
        Assert.Equal("Sem incidentes", cut.Find(".sui-status-banner__description").TextContent);
        Assert.Equal("true", cut.Find(".sui-status-banner__signal").GetAttribute("aria-hidden"));
    }

    [Fact]
    public void StatusBanner_AppliesToneAndOptionalActionLink()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIStatusBanner>(parameters => parameters
            .Add(component => component.Title, "Degradado")
            .Add(component => component.Tone, SUITone.Warning)
            .Add(component => component.ShowSignal, false)
            .Add(component => component.AriaLive, "assertive")
            .Add(component => component.ActionText, "Ver status")
            .Add(component => component.ActionHref, "/status"));

        var root = cut.Find(".sui-status-banner");
        Assert.True(root.ClassList.Contains("sui-status-banner--warning"));
        Assert.True(root.ClassList.Contains("sui-status-banner--without-signal"));
        Assert.Equal("assertive", root.GetAttribute("aria-live"));
        Assert.Empty(cut.FindAll(".sui-status-banner__signal"));
        Assert.Equal("/status", cut.Find("a.sui-status-banner__action").GetAttribute("href"));
    }

    [Fact]
    public void SnackbarHost_RendersLiveRegionAndShowsEnqueuedMessages()
    {
        using var context = new BunitContext();
        context.Services.AddSufficitUI();
        var cut = context.Render<SUISnackbarHost>();

        var root = cut.Find(".sui-snackbar-host");
        Assert.Equal("polite", root.GetAttribute("aria-live"));
        Assert.Equal("true", root.GetAttribute("aria-atomic"));
        Assert.Empty(cut.FindAll(".sui-snackbar"));

        context.Services.GetRequiredService<ISUISnackbar>().Success("Salvo");

        cut.WaitForAssertion(() =>
        {
            var snackbar = cut.Find(".sui-snackbar");
            Assert.Equal("status", snackbar.GetAttribute("role"));
            Assert.True(snackbar.ClassList.Contains("sui-snackbar--success"));
            Assert.Equal("Salvo", cut.Find(".sui-snackbar__message").TextContent);
            Assert.Equal("Fechar", cut.Find(".sui-snackbar__close").GetAttribute("aria-label"));
        });
    }

    [Fact]
    public void DerivedSnackbarHost_KeepsNewestTwoMessagesAndInheritsDismissal()
    {
        using var context = new BunitContext();
        context.Services.AddSufficitUI();
        var host = context.Render<CompactSnackbarHost>();
        var snackbar = context.Services.GetRequiredService<ISUISnackbar>();

        foreach (var message in new[] { "First", "Second", "Third" })
            snackbar.Add(message, durationMs: 60_000);

        host.WaitForAssertion(() => Assert.Equal(
            new[] { "Second", "Third" },
            host.FindAll("[role=status]").Select(entry => entry.TextContent.Trim())));

        host.Find("[role=status] button").Click();

        host.WaitForAssertion(() =>
            Assert.Equal("Third", Assert.Single(host.FindAll("[role=status]")).TextContent.Trim()));
    }

    [Fact]
    public void ToastHost_RendersAssertiveToastsWithToneAndAction()
    {
        using var context = new BunitContext();
        context.Services.AddSufficitUI();
        var cut = context.Render<SUIToastHost>();

        Assert.Empty(cut.FindAll(".sui-toast"));

        var actionInvoked = false;
        context.Services.GetRequiredService<ISUIToast>().Add(
            "Falha ao salvar", SUITone.Danger, actionLabel: "Tentar de novo", onAction: () => actionInvoked = true);

        cut.WaitForAssertion(() =>
        {
            var toast = cut.Find(".sui-toast");
            Assert.Equal("alert", toast.GetAttribute("role"));
            Assert.True(toast.ClassList.Contains("sui-toast--error"));
            Assert.Equal("Falha ao salvar", cut.Find(".sui-toast__message").TextContent);
            Assert.Equal("Tentar de novo", cut.Find(".sui-toast__action").TextContent);
            Assert.Equal("Fechar", cut.Find(".sui-toast__dismiss").GetAttribute("aria-label"));
        });

        cut.Find(".sui-toast__action").Click();
        Assert.True(actionInvoked);
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".sui-toast")));
    }

    [Fact]
    public void ToastHost_AutoDismissesAfterDuration()
    {
        using var context = new BunitContext();
        context.Services.AddSufficitUI();
        var cut = context.Render<SUIToastHost>();

        context.Services.GetRequiredService<ISUIToast>().Add("Processando", durationMs: 50);

        cut.WaitForAssertion(() => Assert.Single(cut.FindAll(".sui-toast")), TimeSpan.FromSeconds(5));
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".sui-toast")), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void ToastService_DangerTone_EnqueuesTheDangerSlug()
    {
        using var context = new BunitContext();
        context.Services.AddSufficitUI();
        var service = context.Services.GetRequiredService<ISUIToast>();

        SUIToastEntry? enqueued = null;
        service.OnEnqueue += entry => enqueued = entry;

        service.Add("falhou", SUITone.Danger, actionLabel: "Repetir");
        Assert.NotNull(enqueued);
        Assert.Equal("danger", enqueued!.Severity);
        Assert.Equal("falhou", enqueued.Message);
        Assert.Equal("Repetir", enqueued.ActionLabel);
        Assert.True(enqueued.ExpiresAt > DateTime.UtcNow);
    }

    [Fact]
    public void SnackbarService_TypeOverload_MapsNeutralToInfoSlug()
    {
        using var context = new BunitContext();
        context.Services.AddSufficitUI();
        var service = context.Services.GetRequiredService<ISUISnackbar>();

        SUISnackbarEntry? enqueued = null;
        service.OnEnqueue += entry => enqueued = entry;

        service.Add("neutro", SUITone.Neutral);
        Assert.NotNull(enqueued);
        Assert.Equal("info", enqueued!.Severity);
        Assert.Equal("neutro", enqueued.Message);
    }

    [Fact]
    public void ProgressCircular_DeterminateExposesProgressbarValuesAndForwardsAttributes()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIProgressCircular>(parameters => parameters
            .Add(component => component.Value, 40)
            .Add(component => component.AriaLabel, "Carregando")
            .Add(component => component.SizeValue, SUISize.Small)
            .Add(component => component.ColorValue, SUIColor.Primary)
            .Add(component => component.Class, "probe")
            .AddUnmatched("data-test", "progress"));

        var root = cut.Find("span.sui-progress-circular");
        Assert.Equal("progressbar", root.GetAttribute("role"));
        Assert.Equal("40", root.GetAttribute("aria-valuenow"));
        Assert.Equal("0", root.GetAttribute("aria-valuemin"));
        Assert.Equal("100", root.GetAttribute("aria-valuemax"));
        Assert.Equal("Carregando", root.GetAttribute("aria-label"));
        Assert.Equal("progress", root.GetAttribute("data-test"));
        Assert.True(root.ClassList.Contains("sui-progress-circular--sm"));
        Assert.True(root.ClassList.Contains("sui-progress-circular--static"));
        Assert.True(root.ClassList.Contains("sui-color-primary"));
        Assert.True(root.ClassList.Contains("probe"));
        Assert.Equal(2, cut.FindAll("svg circle").Count);
    }

    [Fact]
    public void ProgressCircular_IndeterminateOmitsValueAttributes()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIProgressCircular>(parameters => parameters
            .Add(component => component.Indeterminate, true)
            .Add(component => component.SpinDirection, SUISpinDirection.CounterClockwise));

        var root = cut.Find("[role=progressbar]");
        Assert.False(root.HasAttribute("aria-valuenow"));
        Assert.False(root.HasAttribute("aria-valuemin"));
        Assert.False(root.HasAttribute("aria-valuemax"));
        Assert.True(root.ClassList.Contains("sui-progress-circular--md"));
        Assert.True(root.ClassList.Contains("sui-progress-circular--reverse"));
        Assert.False(root.ClassList.Contains("sui-progress-circular--static"));
        Assert.Equal("true", cut.Find("svg").GetAttribute("aria-hidden"));
    }

    [Fact]
    public void SkeletonLoader_DefaultsToASingleTextBlock()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUISkeletonLoader>(parameters => parameters
            .Add(component => component.Class, "probe"));

        var root = cut.Find("div.sui-skeleton-loader");
        Assert.True(root.ClassList.Contains("probe"));
        Assert.Single(cut.FindAll(".sui-skeleton.sui-skeleton-text"));
    }

    [Fact]
    public void SkeletonLoader_RendersOneRowPerTableLineAndSizedCircle()
    {
        using var context = new BunitContext();
        var table = context.Render<SUISkeletonLoader>(parameters => parameters
            .Add(component => component.Type, SUISkeletonType.Table)
            .Add(component => component.Rows, 4));
        var circle = context.Render<SUISkeletonLoader>(parameters => parameters
            .Add(component => component.Type, SUISkeletonType.Circle)
            .Add(component => component.Size, "32px"));

        Assert.Equal(4, table.FindAll(".sui-skeleton-text").Count);
        Assert.Equal("--sui-skeleton-size:32px", circle.Find(".sui-skeleton-circle").GetAttribute("data-sui-style"));
        Assert.False(circle.Find(".sui-skeleton-circle").HasAttribute("style"));
    }

    [Fact]
    public void Toast_IsAnAssertiveAlertAndForwardsAttributes()
    {
        using var context = new BunitContext();
        var dismissed = false;
        var cut = context.Render<SUIToast>(parameters => parameters
            .Add(component => component.Id, "toast-1")
            .Add(component => component.Class, "probe")
            .Add(component => component.OnDismiss, EventCallback.Factory.Create(this, () => dismissed = true))
            .AddUnmatched("data-test", "toast")
            .AddChildContent("Falhou"));

        var root = cut.Find("div.sui-toast");
        Assert.Equal("alert", root.GetAttribute("role"));
        Assert.Equal("assertive", root.GetAttribute("aria-live"));
        Assert.Equal("toast-1", root.Id);
        Assert.Equal("toast", root.GetAttribute("data-test"));
        Assert.True(root.ClassList.Contains("sui-toast--error"));
        Assert.True(root.ClassList.Contains("probe"));
        Assert.Equal("true", cut.Find(".sui-toast__icon").GetAttribute("aria-hidden"));
        Assert.Equal("Falhou", cut.Find(".sui-toast__content").TextContent.Trim());

        var dismiss = cut.Find("button.sui-toast__dismiss");
        Assert.Equal("Fechar", dismiss.GetAttribute("aria-label"));
        dismiss.Click();

        Assert.True(dismissed);
    }

    [Fact]
    public void Toast_HidesDismissButtonWhenNotDismissible()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIToast>(parameters => parameters
            .Add(component => component.Color, SUIColor.Success)
            .Add(component => component.Dismissible, false));

        Assert.True(cut.Find(".sui-toast").ClassList.Contains("sui-toast--success"));
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public async Task Snackbar_PausesExpiryWhileHovered_AndResumesWithRemainingTime()
    {
        using var context = new BunitContext();
        context.Services.AddSufficitUI();
        var cut = context.Render<SUISnackbarHost>();

        context.Services.GetRequiredService<ISUISnackbar>().Add("Salvando…", durationMs: 800);
        cut.WaitForAssertion(() => Assert.Single(cut.FindAll(".sui-snackbar")));

        // WCAG 2.2.1: hovering (or focusing) a transient message must stop its clock.
        var snackbar = cut.Find(".sui-snackbar");
        snackbar.TriggerEvent("onmouseenter", new MouseEventArgs());
        await Task.Delay(1_600);
        Assert.Single(cut.FindAll(".sui-snackbar")); // stayed paused well past the deadline

        // Leaving resumes from the remaining time, not from zero: dismissal
        // must follow within a fresh, bounded window.
        snackbar.TriggerEvent("onmouseleave", new MouseEventArgs());
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".sui-snackbar")), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Snackbar_PausesExpiryWhileFocused()
    {
        using var context = new BunitContext();
        context.Services.AddSufficitUI();
        var cut = context.Render<SUISnackbarHost>();

        context.Services.GetRequiredService<ISUISnackbar>().Add("Processando", durationMs: 700);
        cut.WaitForAssertion(() => Assert.Single(cut.FindAll(".sui-snackbar")));

        var snackbar = cut.Find(".sui-snackbar");
        snackbar.TriggerEvent("onfocusin", new FocusEventArgs());
        await Task.Delay(1_400);
        Assert.Single(cut.FindAll(".sui-snackbar"));

        snackbar.TriggerEvent("onfocusout", new FocusEventArgs());
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".sui-snackbar")), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Toast_PausesExpiryWhileHovered_AndResumesAfterwards()
    {
        using var context = new BunitContext();
        context.Services.AddSufficitUI();
        var cut = context.Render<SUIToastHost>();

        context.Services.GetRequiredService<ISUIToast>().Add("Falha ao salvar", durationMs: 800);
        cut.WaitForAssertion(() => Assert.Single(cut.FindAll(".sui-toast")));

        var toast = cut.Find(".sui-toast");
        toast.TriggerEvent("onmouseenter", new MouseEventArgs());
        await Task.Delay(1_600);
        Assert.Single(cut.FindAll(".sui-toast"));

        toast.TriggerEvent("onmouseleave", new MouseEventArgs());
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".sui-toast")), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void EmptyState_RendersCopyAndForwardsAttributes()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIEmptyState>(parameters => parameters
            .Add(component => component.Title, "Nada por aqui")
            .Add(component => component.Description, "Crie o primeiro registro")
            .Add(component => component.IconPath, SUIEmptyState.Icons.Inbox)
            .Add(component => component.Class, "probe")
            .Add(component => component.Actions, builder => builder.AddMarkupContent(0, "<button>Criar</button>"))
            .AddUnmatched("data-test", "empty"));

        var root = cut.Find("div.sui-empty");
        Assert.True(root.ClassList.Contains("probe"));
        Assert.Equal("empty", root.GetAttribute("data-test"));
        Assert.Equal("Nada por aqui", cut.Find(".sui-empty__title").TextContent);
        Assert.Equal("Crie o primeiro registro", cut.Find(".sui-empty__description").TextContent);
        Assert.NotEmpty(cut.FindAll("svg.sui-empty__icon path"));
        Assert.Equal("Criar", cut.Find(".sui-empty__actions button").TextContent);
    }

    [Fact]
    public void EmptyState_OmitsOptionalSectionsWhenEmpty()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIEmptyState>();

        Assert.NotNull(cut.Find(".sui-empty"));
        Assert.Empty(cut.FindAll(".sui-empty__icon"));
        Assert.Empty(cut.FindAll(".sui-empty__title"));
        Assert.Empty(cut.FindAll(".sui-empty__description"));
        Assert.Empty(cut.FindAll(".sui-empty__actions"));
    }
    [Fact]
    public void LinearProgressUsesInvariantAriaNumbersInPortuguese()
    {
        var previousCulture = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("pt-BR");
            using var context = new BunitContext();
            var progress = context.Render<SUIProgressLinear>(p => p.Add(x => x.Value, 16.5));

            Assert.Equal("16.5", progress.Find("[role=progressbar]").GetAttribute("aria-valuenow"));
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [Fact]
    public void LinearProgressSwitchesBetweenKnownAndUnknownWithoutFalsePercentages()
    {
        using var context = new BunitContext();
        var progress = context.Render<SUIProgressLinear>(p => p.Add(x => x.Value, 65).Add(x => x.AriaLabel, "Carregando"));
        Assert.Equal("65", progress.Find("[role=progressbar]").GetAttribute("aria-valuenow"));
        progress.Render(p => p.Add(x => x.Indeterminate, true));
        Assert.Null(progress.Find("[role=progressbar]").GetAttribute("aria-valuenow"));
        Assert.Null(progress.Find(".sui-progress-linear__bar").GetAttribute("data-sui-style"));
        Assert.Equal("Carregando", progress.Find("[role=progressbar]").GetAttribute("aria-label"));
        progress.Render(p => p.Add(x => x.Indeterminate, false).Add(x => x.Value, 80));
        Assert.Equal("80", progress.Find("[role=progressbar]").GetAttribute("aria-valuenow"));
    }

}
