using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Sufficit.Blazor.UI.Components;
using Sufficit.Blazor.UI.Services;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// A dialog opened while another is open goes on top of it. The host used to
/// replace the open dialog: a confirmation asked from inside a form dialog
/// destroyed the form that was waiting for the answer.
/// </summary>
public sealed class DialogStackingTests
{
    private static (BunitContext Context, SUIDialogService Service, IRenderedComponent<SUIDialogHost> Host) Arrange()
    {
        var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var service = new SUIDialogService();
        context.Services.AddSingleton<ISUIDialogService>(service);
        return (context, service, context.Render<SUIDialogHost>());
    }

    [Fact]
    public async Task RemovingHostCompletesConfirmationAsDismissed()
    {
        var (context, service, host) = Arrange();
        using var _ = context;
        var pending = service.ConfirmAsync("Review", "Continue?");
        host.WaitForElement(".sui-dialog");
        await host.InvokeAsync(async () => await host.Instance.DisposeAsync());
        Assert.False(await pending.WaitAsync(TimeSpan.FromSeconds(1)));
    }

    [Fact]
    public async Task TheDialogUnderneath_KeepsItsComponentInstanceWhileAnotherIsOnTop()
    {
        var (context, service, host) = Arrange();
        using var _ = context;

        var form = await service.ShowAsync<SUIConfirmDialog>("Editar cliente");
        host.WaitForElement(".sui-dialog");
        var instance = host.FindComponent<SUIConfirmDialog>().Instance;

        var confirm = await service.ShowAsync<SUIConfirmDialog>("Descartar alterações?");
        host.WaitForAssertion(() => Assert.Equal(2, host.FindComponents<SUIConfirmDialog>().Count));
        confirm.Complete(true);

        host.WaitForAssertion(() => Assert.Single(host.FindComponents<SUIConfirmDialog>()));
        Assert.Same(instance, host.FindComponent<SUIConfirmDialog>().Instance);
        Assert.False(form.Result.IsCompleted);
    }

    [Fact]
    public async Task Escape_DismissesOnlyTheDialogOnTop()
    {
        var (context, service, host) = Arrange();
        using var _ = context;
        var first = await service.ShowAsync<SUIConfirmDialog>("Primeiro");
        var second = await service.ShowAsync<SUIConfirmDialog>("Segundo");
        host.WaitForAssertion(() => Assert.Equal(2, host.FindAll(".sui-dialog").Count));

        await host.InvokeAsync(() => host.Instance.DismissFromKeyboardAsync());

        Assert.Null(await second.Result.WaitAsync(TimeSpan.FromSeconds(1)));
        Assert.False(first.Result.IsCompleted);
        host.WaitForAssertion(() => Assert.Equal("Primeiro", host.Find(".sui-dialog__title").TextContent));
    }

    [Fact]
    public async Task ClosingTheDialogUnderneathFirst_LeavesTheOneOnTopOpen()
    {
        var (context, service, host) = Arrange();
        using var _ = context;
        var first = await service.ShowAsync<SUIConfirmDialog>("Primeiro");
        var second = await service.ShowAsync<SUIConfirmDialog>("Segundo");
        host.WaitForAssertion(() => Assert.Equal(2, host.FindAll(".sui-dialog").Count));

        first.Complete(false);

        host.WaitForAssertion(() => Assert.Single(host.FindAll(".sui-dialog")));
        Assert.Equal("Segundo", host.Find(".sui-dialog__title").TextContent);
        Assert.False(host.Find(".sui-dialog-overlay").HasAttribute("inert"));
        Assert.False(second.Result.IsCompleted);
    }

    [Fact]
    public void Module_LocksPageScrollAndIgnoresKeysOnInertDialogs()
    {
        var module = File.ReadAllText(Path.Combine(
            RepositoryLayout.Src, "Components", "Overlays", "SUIDialogHost.razor.js"));

        var behavior = File.ReadAllText(Path.Combine(RepositoryLayout.WebRoot, "sui-modal.js"));
        Assert.Contains("lockScroll: true", module, StringComparison.Ordinal);
        Assert.Contains("root.closest('[inert]')", behavior, StringComparison.Ordinal);
        Assert.Contains("lockPageScroll()", behavior, StringComparison.Ordinal);
        Assert.Contains("unlockPageScroll()", behavior, StringComparison.Ordinal);
    }
}
