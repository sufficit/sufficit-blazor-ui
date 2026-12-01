using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Services;

/// <summary>
/// Default <see cref="ISUISnackbar"/> implementation. Enqueues entries that
/// <c>SUISnackbarHost</c> renders and auto-dismisses after the duration.
/// </summary>
public sealed class SUISnackbarService : ISUISnackbar
{
    private readonly SUIHostChannel<SUISnackbarEntry> _channel;

    /// <summary>Creates the service without diagnostics.</summary>
    public SUISnackbarService() : this(null) { }

    /// <summary>Creates the service; <paramref name="logger"/> reports a snackbar raised with no host on the page.</summary>
    public SUISnackbarService(Microsoft.Extensions.Logging.ILogger<SUISnackbarService>? logger)
        => _channel = new("SUISnackbarHost", entry => entry.ExpiresAt, logger);

    /// <inheritdoc />
    public event Action<SUISnackbarEntry>? OnEnqueue
    {
        add => _channel.Subscribe(value);
        remove => _channel.Unsubscribe(value);
    }

    /// <inheritdoc />
    /// <remarks>The tone slug comes from the shared <c>SUIToneNormalizer</c>; entries expire <paramref name="durationMs"/> after being added.</remarks>
    public void Add(string message, SUITone tone = SUITone.Info, int durationMs = 4000)
    {
        var entry = new SUISnackbarEntry(
            Guid.NewGuid(),
            message,
            SUIToneNormalizer.Slug(tone),
            DateTime.UtcNow.AddMilliseconds(durationMs));
        _channel.Publish(entry);
    }
}
