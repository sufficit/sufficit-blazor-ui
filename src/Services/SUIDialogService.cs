using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Services;

/// <summary>
/// Default <see cref="ISUIDialogService"/>. Builds <see cref="SUIDialogRequest"/>s
/// that <c>SUIDialogHost</c> renders, and wires the reference completion.
/// </summary>
public sealed class SUIDialogService : ISUIDialogService
{
    private readonly object _sync = new();
    private readonly LinkedList<SUIDialogRequest> _pendingRequests = new();
    private Action<SUIDialogRequest>? _onShow;
    private readonly Microsoft.Extensions.Logging.ILogger? _logger;
    private readonly TimeSpan _hostGracePeriod;

    /// <summary>Creates the service without diagnostics.</summary>
    public SUIDialogService() : this(null) { }

    /// <summary>Creates the service; <paramref name="logger"/> reports a dialog requested with no host on the page.</summary>
    public SUIDialogService(Microsoft.Extensions.Logging.ILogger<SUIDialogService>? logger)
        : this(logger, TimeSpan.FromSeconds(5)) { }

    /// <summary>Creates the service with an explicit wait before a dialog without host is reported.</summary>
    public SUIDialogService(Microsoft.Extensions.Logging.ILogger<SUIDialogService>? logger, TimeSpan hostGracePeriod)
    {
        _logger = logger;
        _hostGracePeriod = hostGracePeriod;
    }

    /// <summary>
    /// Raised when a dialog is requested; <c>SUIDialogHost</c> subscribes. Requests made
    /// before any subscriber exists are queued and replayed to the first subscriber.
    /// </summary>
    public event Action<SUIDialogRequest>? OnShow
    {
        add
        {
            if (value is null)
                return;

            SUIDialogRequest[] pending;
            lock (_sync)
            {
                _onShow += value;
                pending = _pendingRequests.ToArray();
                _pendingRequests.Clear();
            }

            // InteractiveAuto can create the scoped service before the layout's
            // dialog host subscribes during the server-to-WASM transition. Keep
            // requests made in that interval instead of losing them and leaving
            // callers waiting forever for an unrendered dialog.
            foreach (var request in pending)
                value(request);
        }
        remove
        {
            lock (_sync)
                _onShow -= value;
        }
    }

    /// <inheritdoc />
    public Task<SUIDialogReference> ShowAsync<T>(string title, IDictionary<string, object?>? parameters = null)
        where T : ComponentBase
        => ShowAsync<T>(title, parameters, new SUIDialogOptions());

    /// <inheritdoc />
    public Task<SUIDialogReference> ShowAsync<T>(string title, IDictionary<string, object?>? parameters, SUIDialogOptions options)
        where T : ComponentBase
    {
        var reference = new SUIDialogReference();
        var request = new SUIDialogRequest(
            reference.Id,
            typeof(T),
            title,
            (IReadOnlyDictionary<string, object?>?)parameters ?? new Dictionary<string, object?>(),
            reference) { Options = options };
        Action<SUIDialogRequest>? handler;
        lock (_sync)
        {
            handler = _onShow;
            if (handler is null)
                _pendingRequests.AddLast(request);
        }

        if (handler is null)
            _ = ReportMissingHostAsync(request);
        else
            handler(request);
        return Task.FromResult(reference);
    }

    // A request can legitimately wait for a moment (see the OnShow accessor).
    // One that is still waiting after the grace period has no host to render
    // it, and its caller would otherwise await forever in silence.
    private async Task ReportMissingHostAsync(SUIDialogRequest request)
    {
        await Task.Delay(_hostGracePeriod).ConfigureAwait(false);
        bool stillPending;
        lock (_sync)
            stillPending = _pendingRequests.Remove(request);

        if (!stillPending) return;
        request.Reference.Complete(null);
        if (_logger is not null)
            Microsoft.Extensions.Logging.LoggerExtensions.LogError(
                _logger,
                "The dialog '{Title}' was requested {Seconds:0.#} s ago but no SUIDialogHost is rendered in this session, "
                + "so it was dismissed. Add <SUIDialogHost /> to the layout.",
                request.Title, _hostGracePeriod.TotalSeconds);
    }

    /// <inheritdoc />
    public async Task<bool> ConfirmAsync(string title, string message)
    {
        var parameters = new Dictionary<string, object?>
        {
            ["Message"] = message,
        };
        var reference = await ShowAsync<SUIConfirmDialog>(title, parameters);
        var result = await reference.Result;
        return result is true;
    }
}
