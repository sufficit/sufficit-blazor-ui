namespace Sufficit.Blazor.UI.Services;

/// <summary>
/// Writes text to the system clipboard from code (a menu action, a toolbar button, a
/// keyboard shortcut) with the same fallback the <c>SUICopyToClipboard</c> component uses:
/// the asynchronous Clipboard API on secure pages, then the legacy copy command.
/// Registered by <c>AddSufficitUI</c>. Call it from a user gesture; browsers refuse
/// clipboard writes that do not follow one.
/// </summary>
public interface ISUIClipboard
{
    /// <summary>Copies <paramref name="text"/>; throws a <see cref="Microsoft.JSInterop.JSException"/> with a readable (Portuguese) reason when the browser refuses.</summary>
    Task CopyAsync(string text, CancellationToken cancellationToken = default);

    /// <summary>Copies <paramref name="text"/> and reports whether it worked, without throwing for a browser refusal.</summary>
    Task<bool> TryCopyAsync(string text, CancellationToken cancellationToken = default);
}
