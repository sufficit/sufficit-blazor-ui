using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Sufficit.Blazor.UI.Components;
using Sufficit.Blazor.UI.Services;

namespace Sufficit.Blazor.UI.Tests;

public sealed class NotificationHostInteractionTests
{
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

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Snackbar_WaitsUntilBothPointerAndFocusLeave(bool pointerLeavesFirst)
    {
        using var context = new BunitContext();
        context.Services.AddSufficitUI();
        var host = context.Render<SUISnackbarHost>();
        context.Services.GetRequiredService<ISUISnackbar>().Add("Uploading", durationMs: 800);

        const string selector = ".sui-snackbar";
        host.WaitForAssertion(() => Assert.Single(host.FindAll(selector)));
        var notification = host.Find(selector);
        notification.TriggerEvent("onmouseenter", new MouseEventArgs());
        notification.TriggerEvent("onfocusin", new FocusEventArgs());

        if (pointerLeavesFirst)
            notification.TriggerEvent("onmouseleave", new MouseEventArgs());
        else
            notification.TriggerEvent("onfocusout", new FocusEventArgs());

        await Task.Delay(1600);
        Assert.Single(host.FindAll(selector));

        if (pointerLeavesFirst)
            notification.TriggerEvent("onfocusout", new FocusEventArgs());
        else
            notification.TriggerEvent("onmouseleave", new MouseEventArgs());

        host.WaitForAssertion(() => Assert.Empty(host.FindAll(selector)), TimeSpan.FromSeconds(5));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Toast_WaitsUntilBothPointerAndFocusLeave(bool pointerLeavesFirst)
    {
        using var context = new BunitContext();
        context.Services.AddSufficitUI();
        var host = context.Render<SUIToastHost>();
        context.Services.GetRequiredService<ISUIToast>().Add("Uploading", durationMs: 800);

        const string selector = ".sui-toast";
        host.WaitForAssertion(() => Assert.Single(host.FindAll(selector)));
        var notification = host.Find(selector);
        notification.TriggerEvent("onmouseenter", new MouseEventArgs());
        notification.TriggerEvent("onfocusin", new FocusEventArgs());

        if (pointerLeavesFirst)
            notification.TriggerEvent("onmouseleave", new MouseEventArgs());
        else
            notification.TriggerEvent("onfocusout", new FocusEventArgs());

        await Task.Delay(1600);
        Assert.Single(host.FindAll(selector));

        if (pointerLeavesFirst)
            notification.TriggerEvent("onfocusout", new FocusEventArgs());
        else
            notification.TriggerEvent("onmouseleave", new MouseEventArgs());

        host.WaitForAssertion(() => Assert.Empty(host.FindAll(selector)), TimeSpan.FromSeconds(5));
    }
}
