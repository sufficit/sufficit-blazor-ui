using Microsoft.JSInterop;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// A module reference that behaves like the framework's: once disposed, every
/// call throws <see cref="ObjectDisposedException"/>. Functions listed with
/// <see cref="Hold"/> stay pending until <see cref="Release"/>.
/// </summary>
internal sealed class ControlledJSModule : IJSObjectReference
{
    private readonly Dictionary<string, TaskCompletionSource> _held = new();
    private readonly List<string> _calls = new();

    public bool Disposed { get; private set; }

    public IReadOnlyList<string> Calls => _calls;

    public void Hold(string identifier)
        => _held[identifier] = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

    public void Release(string identifier)
    {
        if (_held.Remove(identifier, out var pending))
            pending.TrySetResult();
    }

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
        => InvokeAsync<TValue>(identifier, CancellationToken.None, args);

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
    {
        ObjectDisposedException.ThrowIf(Disposed, this);
        _calls.Add(identifier);
        return _held.TryGetValue(identifier, out var pending)
            ? new ValueTask<TValue>(WaitAsync<TValue>(pending.Task))
            : ValueTask.FromResult<TValue>(default!);
    }

    private static async Task<TValue> WaitAsync<TValue>(Task pending)
    {
        await pending;
        return default!;
    }

    public ValueTask DisposeAsync()
    {
        Disposed = true;
        return ValueTask.CompletedTask;
    }
}
