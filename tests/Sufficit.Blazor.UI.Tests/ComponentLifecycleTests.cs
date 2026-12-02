using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Sufficit.Blazor.UI.Components;
using Sufficit.Blazor.UI.Services;

namespace Sufficit.Blazor.UI.Tests;

public sealed class ComponentLifecycleTests
{
    [Fact]
    public async Task Autocomplete_DisposeCancelsPendingDebounce()
    {
        var context = new BunitContext();
        context.JSInterop.SetupModule("./_content/Sufficit.Blazor.UI/Components/Forms/SUIAutocomplete.razor.js").Mode = JSRuntimeMode.Loose;
        context.JSInterop.SetupVoid("Blazor._internal.domWrapper.focus", _ => true);
        var cut = context.Render<SUIAutocomplete<string>>(parameters => parameters
            .Add(component => component.DebounceInterval, 5_000)
            .Add(component => component.SearchFunc,
                _ => Task.FromResult<IEnumerable<string>>(["São Paulo"])));

        var inputTask = cut.Find("input").InputAsync("s");
        cut.WaitForAssertion(() =>
            Assert.Equal("true", cut.Find("input").GetAttribute("aria-expanded")));

        await context.DisposeAsync();

        await inputTask.WaitAsync(TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Autocomplete_ClearButtonResetsControlledValue()
    {
        using var context = new BunitContext();
        string? changedValue = "Destino atual";
        context.JSInterop.SetupModule("./_content/Sufficit.Blazor.UI/Components/Forms/SUIAutocomplete.razor.js").Mode = JSRuntimeMode.Loose;
        context.JSInterop.SetupVoid("Blazor._internal.domWrapper.focus", _ => true);
        var cut = context.Render<SUIAutocomplete<string>>(parameters => parameters
            .Add(component => component.Value, "Destino atual")
            .Add(component => component.Clearable, true)
            .Add(component => component.ValueChanged, value => changedValue = value));

        cut.Find("button[aria-label='Limpar seleção']").Click();

        Assert.Null(changedValue);
        Assert.Equal(string.Empty, cut.Find("input").GetAttribute("value"));
    }

    [Fact]
    public void CardHeader_SupportsLegacyNamedSlotsDuringSuiMigration()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUICardHeader>(parameters => parameters
            .Add(component => component.CardHeaderAvatar,
                builder => builder.AddMarkupContent(0, "<span data-slot='avatar'>A</span>"))
            .Add(component => component.CardHeaderContent,
                builder => builder.AddMarkupContent(0, "<span data-slot='content'>C</span>"))
            .Add(component => component.CardHeaderActions,
                builder => builder.AddMarkupContent(0, "<span data-slot='actions'>X</span>")));

        Assert.NotNull(cut.Find("[data-slot='avatar']"));
        Assert.NotNull(cut.Find("[data-slot='content']"));
        Assert.NotNull(cut.Find("[data-slot='actions']"));
    }

    [Fact]
    public void Avatar_FallsBackToChildContentWhenImageFails()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIAvatar>(parameters => parameters
            .Add(component => component.Src, "https://avatars.tests.local/owner.jpg")
            .Add(component => component.Alt, string.Empty)
            .AddChildContent("OP"));

        cut.Find("img").TriggerEvent("onerror", new EventArgs());

        var fallback = cut.Find("div.sui-avatar");
        Assert.Equal("OP", fallback.TextContent);
        Assert.Equal("true", fallback.GetAttribute("aria-hidden"));
    }

    [Fact]
    public void Avatar_RetriesWhenItsSourceChanges()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIAvatar>(parameters => parameters
            .Add(component => component.Src, "https://avatars.tests.local/first.jpg")
            .AddChildContent("OP"));
        cut.Find("img").TriggerEvent("onerror", new EventArgs());

        cut.Render(parameters => parameters
            .Add(component => component.Src, "https://avatars.tests.local/second.jpg")
            .AddChildContent("OP"));

        Assert.Equal(
            "https://avatars.tests.local/second.jpg",
            cut.Find("img").GetAttribute("src"));
    }

    [Fact]
    public async Task DialogHost_StacksDialogsAndCompletesBackdropAndDisposedRequests()
    {
        var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var service = new SUIDialogService();
        context.Services.AddSingleton<ISUIDialogService>(service);
        var cut = context.Render<SUIDialogHost>();

        var first = await service.ShowAsync<SUIConfirmDialog>("Primeiro");
        cut.WaitForElement("[role=dialog]");
        var second = await service.ShowAsync<SUIConfirmDialog>("Segundo");

        // The second dialog sits above the first, which stays open and inert.
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("[role=dialog]").Count));
        Assert.False(first.Result.IsCompleted);
        var overlays = cut.FindAll(".sui-dialog-overlay");
        Assert.True(overlays[0].HasAttribute("inert"));
        Assert.False(overlays[1].HasAttribute("inert"));
        Assert.Equal("Segundo", cut.FindAll(".sui-dialog__title")[1].TextContent);

        cut.FindAll(".sui-dialog-overlay")[1].Click();
        await second.Result.WaitAsync(TimeSpan.FromSeconds(1));
        cut.WaitForAssertion(() => Assert.Single(cut.FindAll("[role=dialog]")));
        Assert.False(cut.Find(".sui-dialog-overlay").HasAttribute("inert"));
        Assert.Equal("Primeiro", cut.Find(".sui-dialog__title").TextContent);

        cut.Find(".sui-dialog-overlay").Click();
        await first.Result.WaitAsync(TimeSpan.FromSeconds(1));
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll("[role=dialog]")));

        var third = await service.ShowAsync<SUIConfirmDialog>("Terceiro");
        cut.WaitForElement("[role=dialog]");
        await context.DisposeAsync();

        await third.Result.WaitAsync(TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task DialogService_DeliversRequestCreatedBeforeHostSubscribes()
    {
        var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var service = new SUIDialogService();
        context.Services.AddSingleton<ISUIDialogService>(service);

        var reference = await service.ShowAsync<SUIConfirmDialog>(
            "Desvincular",
            new Dictionary<string, object?> { ["Message"] = "Confirmar operação?" });

        Assert.False(reference.Result.IsCompleted);

        var host = context.Render<SUIDialogHost>();
        host.WaitForAssertion(() =>
            Assert.Equal("Desvincular", host.Find(".sui-dialog__title").TextContent));

        host.FindAll("button").Single(button => button.TextContent.Contains("Confirmar")).Click();

        Assert.True(await reference.Result.WaitAsync(TimeSpan.FromSeconds(1)) is true);
    }
}
