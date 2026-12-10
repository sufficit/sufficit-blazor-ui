using Microsoft.JSInterop;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// A JS runtime whose module imports stay pending until the test completes
/// them, so a component can be removed while its first render still awaits
/// the import, which is the order a slow Blazor Server circuit produces.
/// Every import returns the same <see cref="ControlledJSModule"/>.
/// </summary>
internal sealed class ControlledJSRuntime : IJSRuntime
{
    private readonly TaskCompletionSource<IJSObjectReference> _import =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    public ControlledJSModule Module { get; } = new();

    public int Imports { get; private set; }

    public void CompleteImport() => _import.TrySetResult(Module);

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
        => InvokeAsync<TValue>(identifier, CancellationToken.None, args);

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
    {
        if (identifier == "import")
        {
            Imports++;
            return new ValueTask<TValue>(ImportAsync<TValue>());
        }

        return ValueTask.FromResult<TValue>(default!);
    }

    private async Task<TValue> ImportAsync<TValue>()
        => (TValue)(object)await _import.Task;
}
