namespace Sufficit.Blazor.UI.Components;

/// <summary>A server loader bound to the criteria of one applied search.</summary>
/// <remarks>Keep the source instance while paging or editing draft controls. Create a new
/// instance on Apply, even for an explicit repeat search. Use an immutable filter value.</remarks>
public sealed class SUITableSource<TItem>
{
    private SUITableSource(Func<SUITableQuery, CancellationToken, Task<SUITablePage<TItem>>> load)
        => Load = load;

    internal Func<SUITableQuery, CancellationToken, Task<SUITablePage<TItem>>> Load { get; }

    /// <summary>Binds an applied filter to every request for this source, including refreshes and retries.</summary>
    public static SUITableSource<TItem> Create<TFilter>(TFilter filters,
        Func<SUITableQuery, TFilter, CancellationToken, Task<SUITablePage<TItem>>> loadPage)
    {
        ArgumentNullException.ThrowIfNull(loadPage);
        return new((query, token) => loadPage(query, filters, token));
    }
}
