using Bunit;
using Sufficit.Blazor.UI.Components;
using Xunit.Abstractions;

namespace Sufficit.Blazor.UI.Tests;

public sealed class VirtualTableAllocationTests(ITestOutputHelper output)
{
    [Fact]
    public async Task FixedWindowRenderAllocationsStayBoundedAsTheListGrows()
    {
        static async Task<long> Measure(int count)
        {
            using var context = new BunitContext();
            context.JSInterop.Mode = JSRuntimeMode.Loose;
            var items = Enumerable.Range(0, count).ToArray();
            var table = context.Render<SUITable<int>>(p => p.Add(c => c.Items, items).Add(c => c.Virtualize, true));
            return await table.InvokeAsync(() =>
            {
                table.Render();
                var start = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < 5; i++) table.Render();
                return (GC.GetAllocatedBytesForCurrentThread() - start) / 5;
            });
        }

        long small = await Measure(1_000);
        long large = await Measure(100_000);
        output.WriteLine($"Bytes per render at 1,000 / 100,000 rows: {small} / {large}");
        Assert.True(large < small + 64_000, $"Allocation grew from {small} to {large} bytes per render.");
    }
}
