using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Sufficit.Blazor.UI.Components;
using Sufficit.Blazor.UI.Services;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// A component removed while its first render still awaits a browser module
/// (a drawer restoring its rail from <c>StateKey</c>, a filtered menu, a closed
/// tab) must neither call the module after disposing it nor let any exception
/// escape: an unhandled exception in a lifecycle method ends the whole Blazor
/// Server circuit. The module must still be released, never leaked.
/// </summary>
public sealed class DisposeSafeInteropTests
{
    [Fact]
    public async Task RailNavGroup_RemovedWhileItsFirstRenderConnects_KeepsTheCircuitAlive()
    {
        await using var context = new BunitContext();
        var runtime = new ControlledJSRuntime();
        context.Services.AddSingleton<IJSRuntime>(runtime);
        runtime.Module.Hold("connectRailFlyout");

        var host = context.Render<ToggleHost>(parameters => parameters
            .Add(component => component.Rail, true)
            .Add(component => component.Content, RailGroup()));
        Assert.NotNull(host.Find(".sui-rail-trigger"));

        // The drawer restores its rail state and the menu drops the group
        // before the module import of the group's first render returned.
        host.Render(parameters => parameters.Add(component => component.Show, false));
        await host.InvokeAsync(runtime.CompleteImport);
        await host.InvokeAsync(() => runtime.Module.Release("connectRailFlyout"));

        await EventuallyAsync(() => runtime.Module.Disposed, "the module was not released");
        await AssertCircuitAliveAsync(context);
        Assert.DoesNotContain("updateRailFlyout", runtime.Module.Calls);
    }

    [Fact]
    public async Task RailNavGroup_RemovedWhileConnectIsPending_StopsBeforeTheNextCall()
    {
        await using var context = new BunitContext();
        var runtime = new ControlledJSRuntime();
        context.Services.AddSingleton<IJSRuntime>(runtime);
        runtime.Module.Hold("connectRailFlyout");
        runtime.CompleteImport();

        var host = context.Render<ToggleHost>(parameters => parameters
            .Add(component => component.Rail, true)
            .Add(component => component.Content, RailGroup()));
        await EventuallyAsync(() => runtime.Module.Calls.Contains("connectRailFlyout"), "the group never connected");

        host.Render(parameters => parameters.Add(component => component.Show, false));
        await EventuallyAsync(() => runtime.Module.Disposed, "the module was not released");
        await host.InvokeAsync(() => runtime.Module.Release("connectRailFlyout"));

        await AssertCircuitAliveAsync(context);
        Assert.DoesNotContain("updateRailFlyout", runtime.Module.Calls);
        Assert.Contains("disconnectRailFlyout", runtime.Module.Calls);
    }

    public static TheoryData<string> Components() => new(Fragments.Keys);

    [Theory]
    [MemberData(nameof(Components))]
    public async Task Component_RemovedWhileItsModuleImports_ReleasesItAndKeepsTheCircuitAlive(string name)
    {
        await using var context = new BunitContext();
        var runtime = new ControlledJSRuntime();
        context.Services.AddSingleton<IJSRuntime>(runtime);
        context.Services.AddSingleton<ISUIDialogService>(new SUIDialogService());

        var host = context.Render<ToggleHost>(parameters => parameters
            .Add(component => component.Rail, name == "SUINavGroup")
            .Add(component => component.Content, Fragments[name]));
        await EventuallyAsync(() => runtime.Imports > 0, $"{name} imported no module.");

        host.Render(parameters => parameters.Add(component => component.Show, false));
        await host.InvokeAsync(runtime.CompleteImport);

        await EventuallyAsync(() => runtime.Module.Disposed, $"{name} leaked its module.");
        await AssertCircuitAliveAsync(context);
    }

    private static readonly IReadOnlyDictionary<string, RenderFragment> Fragments = new Dictionary<string, RenderFragment>
    {
        ["SUINavGroup"] = RailGroup(),
        ["SUIDrawer"] = Fragment<SUIDrawer>(("Variant", "responsive"), ("StateKey", "tests.drawer")),
        ["SUITooltip"] = Fragment<SUITooltip>(("Text", "Ajuda")),
        ["SUIPopover"] = Fragment<SUIPopover>(("Content", (RenderFragment)(b => b.AddContent(0, "Detalhes")))),
        ["SUIDateField"] = Fragment<SUIDateField>(("Label", "Vencimento")),
        ["SUIAutocomplete"] = Fragment<SUIAutocomplete<string>>(("Label", "Cidade")),
        ["SUINumericField"] = Fragment<SUINumericField<int>>(("Label", "Quantidade"), ("ChangeOnWheel", true)),
        ["SUIScrollArea"] = Fragment<SUIScrollArea>(("FollowBottom", true), ("Label", "Conversa")),
        ["SUIAppBar"] = Fragment<SUIAppBar>(("HideOnScroll", true)),
        ["SUITimeline"] = Fragment<SUITimeline>(("FollowLatest", true)),
        ["SUITable"] = Fragment<SUITable<string>>(
            ("Items", new[] { "Linha" }),
            ("OnRowClick", EventCallback.Factory.Create<string>(new object(), (string _) => { }))),
        ["SUIMenu"] = Fragment<SUIMenu>(),
        ["SUILoadingButton"] = Fragment<SUILoadingButton>(("ChildContent", (RenderFragment)(b => b.AddContent(0, "Salvar")))),
        ["SUIDialogHost"] = Fragment<SUIDialogHost>(),
    };

    private static RenderFragment RailGroup() => Fragment<SUINavGroup>(
        ("Title", "Financeiro"),
        ("Icon", SUIIcons.Home),
        ("ChildContent", (RenderFragment)(b => b.AddContent(0, "Boletos"))));

    private static RenderFragment Fragment<TComponent>(params (string Name, object Value)[] attributes)
        where TComponent : IComponent
        => builder =>
        {
            builder.OpenComponent<TComponent>(0);
            foreach (var (name, value) in attributes)
                builder.AddAttribute(1, name, value);
            builder.CloseComponent();
        };

    // Disposal and late continuations run without a new render, which is what
    // WaitForAssertion waits on: poll instead.
    private static async Task EventuallyAsync(Func<bool> condition, string because)
    {
        for (var attempt = 0; attempt < 200 && !condition(); attempt++)
            await Task.Delay(10);
        Assert.True(condition(), because);
    }

    private static async Task AssertCircuitAliveAsync(BunitContext context)
    {
        // Give a late continuation the chance to run and fail.
        await Task.Delay(50);
        var unhandled = context.Renderer.UnhandledException;
        Assert.False(unhandled.IsCompleted, unhandled.IsCompleted ? unhandled.Result.ToString() : null);
    }
}
