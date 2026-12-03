using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

public sealed class CompactSnackbarHost : SUISnackbarHost
{
    protected override int MaxVisible => 2;
}
