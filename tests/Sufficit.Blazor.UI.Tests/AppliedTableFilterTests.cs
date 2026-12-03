using Bunit;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

public sealed class AppliedTableFilterTests
{
    [Fact]
    public async Task ApplyFromThirdPageLoadsOnceAndLateRowsCannotReplaceFilteredRows()
    {
        using var context = new BunitContext();
        var requests = new List<(int Page, bool Delivered)>();
        var oldPage = new TaskCompletionSource<SUITablePage<string>>(TaskCreationOptions.RunContinuationsAsynchronously);
        CancellationToken oldToken = default;
        Task<SUITablePage<string>> Load(SUITableQuery query, bool delivered, CancellationToken token)
        {
            requests.Add((query.PageIndex, delivered));
            if (!delivered)
            {
                oldToken = token;
                return oldPage.Task;
            }
            return Task.FromResult(new SUITablePage<string> { Items = [$"filtered {query.PageIndex}"], TotalItems = 100 });
        }

        var reportedPages = new List<int>();
        var table = context.Render<SUIDataTable<string>>(p => p
            .Add(c => c.Source, SUITableSource<string>.Create(false, Load))
            .Add(c => c.PageIndex, 2).Add(c => c.ShowPagination, true)
            .Add(c => c.PageIndexChanged, reportedPages.Add)
            .Add(c => c.RowTemplate, text => b => b.AddContent(0, text)));
        var applied = SUITableSource<string>.Create(true, Load);
        table.Render(p => p.Add(c => c.Source, applied));
        table.Render(p => p.Add(c => c.Source, applied).Add(c => c.PageIndex, 0));
        Assert.True(oldToken.IsCancellationRequested);
        Assert.Equal([0], reportedPages);
        Assert.Equal([(2, false), (0, true)], requests);
        Assert.Contains("filtered 0", table.Markup);
        await table.InvokeAsync(() => table.FindComponent<SUIPagination>().Instance.PageIndexChanged.InvokeAsync(1));
        oldPage.SetResult(new() { Items = ["obsolete"], TotalItems = 1 });
        await table.InvokeAsync(() => Task.CompletedTask);
        Assert.Equal([(2, false), (0, true), (1, true)], requests);
        Assert.Contains("filtered 1", table.Markup);
        Assert.DoesNotContain("obsolete", table.Markup);
    }
}
