using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace Sufficit.Blazor.UI.Services;

/// <summary>
/// Delivers notifications from a service to the host component that renders
/// them, and keeps the ones published while no host is listening.
/// </summary>
/// <remarks>
/// A notification raised with no host on the page used to vanish without a
/// trace: the event simply had no subscriber. The channel holds a small number
/// of such entries, hands them to the first host that subscribes while they
/// are still current, and logs a warning naming the missing host so the setup
/// mistake is visible.
/// </remarks>
internal sealed class SUIHostChannel<TEntry>
{
    private const int Capacity = 8;

    private readonly object _sync = new();
    private readonly Queue<TEntry> _pending = new();
    private readonly Func<TEntry, DateTime> _expiresAt;
    private readonly ILogger? _logger;
    private readonly string _hostName;
    private Action<TEntry>? _handlers;
    private bool _warned;

    public SUIHostChannel(string hostName, Func<TEntry, DateTime> expiresAt, ILogger? logger)
    {
        _hostName = hostName;
        _expiresAt = expiresAt;
        _logger = logger;
    }

    public void Subscribe(Action<TEntry>? handler)
    {
        if (handler is null) return;

        TEntry[] pending;
        lock (_sync)
        {
            _handlers += handler;
            pending = _pending.ToArray();
            _pending.Clear();
        }

        var now = DateTime.UtcNow;
        foreach (var entry in pending)
            if (_expiresAt(entry) > now)
                handler(entry);
    }

    public void Unsubscribe(Action<TEntry>? handler)
    {
        lock (_sync)
            _handlers -= handler;
    }

    public void Publish(TEntry entry)
    {
        Action<TEntry>? handlers;
        var warn = false;
        lock (_sync)
        {
            handlers = _handlers;
            if (handlers is null)
            {
                if (_pending.Count == Capacity) _pending.Dequeue();
                _pending.Enqueue(entry);
                warn = !_warned;
                _warned = true;
            }
        }

        if (handlers is not null)
        {
            handlers(entry);
            return;
        }

        if (warn)
            _logger?.LogWarning(
                "A notification was raised but no {Host} is rendered in this session, so nothing shows it. "
                + "Add <{Host} /> to the layout. Up to {Capacity} notifications are kept and shown if a host appears before they expire.",
                _hostName, _hostName, Capacity);
    }
}
