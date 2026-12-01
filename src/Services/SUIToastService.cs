using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Services;

/// <summary>
/// Default <see cref="ISUIToast"/> implementation. Enqueues entries that
/// <c>SUIToastHost</c> renders and auto-dismisses after the duration.
/// </summary>
public sealed class SUIToastService : ISUIToast
{
    private readonly SUIHostChannel<SUIToastEntry> _channel;

    /// <summary>Creates the service without diagnostics.</summary>
    public SUIToastService() : this(null) { }

    /// <summary>Creates the service; <paramref name="logger"/> reports a toast raised with no host on the page.</summary>
    public SUIToastService(Microsoft.Extensions.Logging.ILogger<SUIToastService>? logger)
        => _channel = new("SUIToastHost", entry => entry.ExpiresAt, logger);

    /// <inheritdoc />
    public event Action<SUIToastEntry>? OnEnqueue
    {
        add => _channel.Subscribe(value);
        remove => _channel.Unsubscribe(value);
    }

    /// <inheritdoc />
    /// <remarks>The tone slug comes from the shared <c>SUIToneNormalizer</c> (never "error" or "neutral").</remarks>
    public void Add(string message, SUITone tone = SUITone.Info, int durationMs = 6000, string? actionLabel = null, Action? onAction = null)
    {
        var entry = new SUIToastEntry(
            Guid.NewGuid(),
            message,
            SUIToneNormalizer.Slug(tone),
            DateTime.UtcNow.AddMilliseconds(durationMs),
            string.IsNullOrWhiteSpace(actionLabel) ? null : actionLabel,
            onAction);
        _channel.Publish(entry);
    }
}
