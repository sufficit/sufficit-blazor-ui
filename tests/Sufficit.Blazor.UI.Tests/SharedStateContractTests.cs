using Bunit;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Runtime.CompilerServices;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// On Blazor Server every user of a process shares the library's static
/// members. A static event or a writable static field therefore couples
/// sessions that must not know about each other, and lets one user's
/// interaction run code against another user's components outside their
/// dispatcher. Shared state has to be immutable or scoped to the session.
/// </summary>
public sealed class SharedStateContractTests
{
    /// <summary>Writable static fields reviewed and accepted, with the reason.</summary>
    private static readonly Dictionary<string, string> Accepted = new(StringComparer.Ordinal)
    {
        // A monotonic counter that only makes element ids unique; it carries no
        // user data and is advanced with Interlocked.
        ["Sufficit.Blazor.UI.Artwork.SUIArtwork._instances"] = "id counter",
    };

    [Fact]
    public void Library_HasNoWritableStaticState()
    {
        var offenders = typeof(SUIButton).Assembly.GetTypes()
            .Where(type => !IsCompilerGenerated(type))
            .SelectMany(type => type.GetFields(
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            .Where(field => !field.IsLiteral && !field.IsInitOnly)
            .Where(field => !field.Name.Contains('<', StringComparison.Ordinal) || IsEventOrAutoProperty(field))
            .Select(field => $"{field.DeclaringType!.FullName}.{field.Name}")
            .Where(name => !Accepted.ContainsKey(name))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.True(offenders.Length == 0,
            "Writable static state is shared by every session of a server process. "
            + "Scope it to the session or make it readonly:\n" + string.Join("\n", offenders));
    }

    [Fact]
    public void Library_HasNoStaticEvents()
    {
        var offenders = typeof(SUIButton).Assembly.GetTypes()
            .SelectMany(type => type.GetEvents(
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            .Select(@event => $"{@event.DeclaringType!.FullName}.{@event.Name}")
            .ToArray();

        Assert.True(offenders.Length == 0,
            "A static event links every session of a server process:\n" + string.Join("\n", offenders));
    }

    [Fact]
    public void RailFlyout_OpeningInOneSession_LeavesAnotherSessionOpen()
    {
        using var first = new BunitContext();
        using var second = new BunitContext();
        var mine = RenderRail(first, "Clientes");
        var theirs = RenderRail(second, "Financeiro");

        mine.Find(".sui-rail-trigger").TriggerEvent("onfocusin", new Microsoft.AspNetCore.Components.Web.FocusEventArgs());
        theirs.Find(".sui-rail-trigger").TriggerEvent("onfocusin", new Microsoft.AspNetCore.Components.Web.FocusEventArgs());

        Assert.Contains("is-open", mine.Find(".sui-rail-trigger").ClassList);
        Assert.Contains("is-open", theirs.Find(".sui-rail-trigger").ClassList);
    }

    [Fact]
    public void RailFlyout_OpeningAnotherGroupOfTheSameSession_ClosesTheFirst()
    {
        using var context = new BunitContext();
        var first = RenderRail(context, "Clientes");
        var second = RenderRail(context, "Financeiro");

        first.Find(".sui-rail-trigger").TriggerEvent("onfocusin", new Microsoft.AspNetCore.Components.Web.FocusEventArgs());
        second.Find(".sui-rail-trigger").TriggerEvent("onfocusin", new Microsoft.AspNetCore.Components.Web.FocusEventArgs());

        first.WaitForAssertion(() => Assert.DoesNotContain("is-open", first.Find(".sui-rail-trigger").ClassList));
        Assert.Contains("is-open", second.Find(".sui-rail-trigger").ClassList);
    }

    private static IRenderedComponent<SUINavGroup> RenderRail(BunitContext context, string title)
    {
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        return context.Render<SUINavGroup>(parameters => parameters
            .AddCascadingValue("SufficitRailMode", true)
            .Add(group => group.Title, title));
    }

    private static bool IsCompilerGenerated(Type type)
        => type.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false)
            || type.Name.Contains('<', StringComparison.Ordinal);

    // Auto-property and field-like event backing fields carry angle brackets
    // or the member name; lambda caches and other compiler artifacts do not
    // hold library state.
    private static bool IsEventOrAutoProperty(FieldInfo field)
        => field.Name.EndsWith(">k__BackingField", StringComparison.Ordinal);
}
