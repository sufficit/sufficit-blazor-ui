using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace Sufficit.Blazor.UI.Utilities;

/// <summary>
/// Shared rules for browser calls made from component lifecycle methods.
/// </summary>
internal static class SUIInterop
{
    /// <summary>
    /// True for the failures that only mean the browser side is gone: the
    /// circuit disconnected, the component was disposed or the call was
    /// cancelled while a navigation tore the page down. They are expected and
    /// must not escape a lifecycle method, where an unhandled exception ends
    /// the whole circuit. A <see cref="JSException"/> is a real script error
    /// and is deliberately not included.
    /// </summary>
    public static bool IsBrowserGone(Exception exception)
        => exception is JSDisconnectedException or ObjectDisposedException or OperationCanceledException;

    /// <summary>
    /// True for the failures a lifecycle method may swallow: the browser is
    /// gone (<see cref="IsBrowserGone"/>) or, once the component is disposed,
    /// a script error or invalid call caused by its element or module being
    /// torn down underneath an awaited call.
    /// </summary>
    public static bool IsTeardown(Exception exception, bool disposed)
        => IsBrowserGone(exception) || (disposed && exception is JSException or InvalidOperationException);

    /// <summary>
    /// True for the failures <c>DisposeAsync</c> may swallow: during disposal
    /// every browser call is best effort, including one that meets a removed
    /// element or an already disposed module.
    /// </summary>
    public static bool IsDisposalNoise(Exception exception)
        => IsTeardown(exception, disposed: true);

    /// <summary>Disposes a browser object reference, ignoring <see cref="IsDisposalNoise"/> failures.</summary>
    public static async ValueTask DisposeQuietlyAsync(IAsyncDisposable? reference)
    {
        if (reference is null)
            return;

        try { await reference.DisposeAsync(); }
        catch (Exception ex) when (IsDisposalNoise(ex)) { }
    }

    /// <summary>
    /// Releases a browser handle returned by a module entry point: calls its
    /// <c>dispose()</c>, then the reference itself, ignoring
    /// <see cref="IsDisposalNoise"/> failures.
    /// </summary>
    public static async ValueTask ReleaseHandleAsync(IJSObjectReference? handle)
    {
        if (handle is null)
            return;

        try { await handle.InvokeVoidAsync("dispose"); }
        catch (Exception ex) when (IsDisposalNoise(ex)) { }
        await DisposeQuietlyAsync(handle);
    }

    private static readonly string ModuleVersion =
        typeof(SUIInterop).Assembly.GetName().Version?.ToString() ?? "0";

    /// <summary>
    /// Address of a colocated browser module, with the library version as a
    /// query string.
    /// </summary>
    /// <remarks>
    /// The modules are served from a fixed path, and hosts that do not send
    /// <c>Cache-Control</c> let the browser keep an old copy by heuristics.
    /// After an upgrade the new component would then call a function the
    /// cached module does not export, which throws inside a lifecycle method
    /// and ends the circuit. A version in the address makes every release a
    /// new resource, with no setup in the consuming application.
    /// </remarks>
    /// <param name="path">Path under the library content root, e.g. <c>Components/Forms/SUISelect.razor.js</c>.</param>
    public static string Module(string path)
        => $"./_content/Sufficit.Blazor.UI/{path}?v={ModuleVersion}";
}
