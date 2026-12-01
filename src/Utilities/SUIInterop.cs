using Microsoft.JSInterop;
using System;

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
}
