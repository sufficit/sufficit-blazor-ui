using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.JSInterop;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Static server rendering produces HTML once and never runs
/// <c>OnAfterRender</c>, so a component may not need the browser to produce
/// its markup. Every public component is rendered through the framework's
/// <see cref="HtmlRenderer"/> with a JS runtime that fails on any call.
/// </summary>
public sealed class StaticServerRenderingTests
{
    public static TheoryData<Type> Components()
    {
        var data = new TheoryData<Type>();
        foreach (var type in typeof(SUIButton).Assembly.GetExportedTypes()
                     .Where(type => typeof(IComponent).IsAssignableFrom(type) && !type.IsAbstract)
                     .OrderBy(type => type.FullName, StringComparer.Ordinal))
            data.Add(type.IsGenericTypeDefinition ? type.MakeGenericType(TypeArgumentFor(type)) : type);
        return data;
    }

    // string fits every unconstrained component; numeric-only ones (SUISlider) get int.
    private static Type TypeArgumentFor(Type definition)
        => definition.GetGenericArguments()[0].GetGenericParameterConstraints().Length == 0
            && !definition.GetGenericArguments()[0].GenericParameterAttributes.HasFlag(System.Reflection.GenericParameterAttributes.NotNullableValueTypeConstraint)
            ? typeof(string)
            : typeof(int);

    [Theory]
    [MemberData(nameof(Components))]
    public async Task Component_RendersWithoutTheBrowser(Type component)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSufficitUI();
        services.AddSingleton<IJSRuntime, ForbiddenJsRuntime>();
        services.AddSingleton<NavigationManager, StaticNavigationManager>();
        await using var provider = services.BuildServiceProvider();
        await using var renderer = new HtmlRenderer(provider, NullLoggerFactory.Instance);

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var output = await renderer.RenderComponentAsync(component);
            return output.ToHtmlString();
        });

        Assert.NotNull(html);
    }

    public static TheoryData<Type, string, object> PostedControls() => new()
    {
        { typeof(SUITextField<string>), "Value", "Ana" },
        { typeof(SUINumericField<int>), "Value", 7 },
        { typeof(SUISelect<string>), "Value", "a" },
        { typeof(SUIAutocomplete<string>), "Value", "Ana" },
        { typeof(SUIDateField), "Value", new DateOnly(2026, 12, 1) },
        { typeof(SUISwitch), "Value", true },
        { typeof(SUICheckbox), "Value", true },
    };

    /// <summary>
    /// A plain HTML form posts only named controls. Custom controls render a
    /// native or hidden input carrying the name, so the value reaches the
    /// server with no script at all.
    /// </summary>
    [Theory]
    [MemberData(nameof(PostedControls))]
    public async Task FormControl_PostsItsValueUnderItsNameWithoutScript(Type component, string valueParameter, object value)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSufficitUI();
        services.AddSingleton<IJSRuntime, ForbiddenJsRuntime>();
        services.AddSingleton<NavigationManager, StaticNavigationManager>();
        await using var provider = services.BuildServiceProvider();
        await using var renderer = new HtmlRenderer(provider, NullLoggerFactory.Instance);

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var output = await renderer.RenderComponentAsync(component, ParameterView.FromDictionary(
                new Dictionary<string, object?> { ["Name"] = "posted-field", [valueParameter] = value }));
            return output.ToHtmlString();
        });

        Assert.Matches("<input[^>]*name=\"posted-field\"", html);
    }

    private sealed class ForbiddenJsRuntime : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => throw new InvalidOperationException($"Static rendering called the browser: {identifier}");

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => throw new InvalidOperationException($"Static rendering called the browser: {identifier}");
    }

    private sealed class StaticNavigationManager : NavigationManager
    {
        public StaticNavigationManager() => Initialize("https://example.test/", "https://example.test/");

        protected override void NavigateToCore(string uri, bool forceLoad) { }
    }
}
