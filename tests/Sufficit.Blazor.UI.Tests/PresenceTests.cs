using Bunit;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>SUIPresence: delayed entrance and fading exit (Genius transcription toast, owner 2026-12-04).</summary>
public sealed class PresenceTests
{
    [Fact]
    public void ShowsAfterTheDelayAndNeverFlashesAStateThatEndedSooner()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIPresence>(p => p.Add(c => c.Visible, true)
            .Add(c => c.ShowDelay, TimeSpan.FromMilliseconds(150)).AddChildContent("<span>status</span>"));
        Assert.Empty(cut.FindAll(".sui-presence"));
        cut.WaitForAssertion(() => Assert.Contains("status", cut.Find(".sui-presence").TextContent), TimeSpan.FromSeconds(2));

        var quick = context.Render<SUIPresence>(p => p.Add(c => c.Visible, true)
            .Add(c => c.ShowDelay, TimeSpan.FromMilliseconds(150)).AddChildContent("<span>quick</span>"));
        quick.Render(p => p.Add(c => c.Visible, false));
        Thread.Sleep(300);
        quick.Render();
        Assert.Empty(quick.FindAll(".sui-presence"));
    }

    [Fact]
    public async Task FadesOutForTheExitStepThenLeavesAndReports()
    {
        using var context = new BunitContext();
        var exited = 0;
        var cut = context.Render<SUIPresence>(p => p.Add(c => c.Visible, true).Add(c => c.Exit, SUIPresenceExit.Fast)
            .Add(c => c.OnExited, () => exited++).AddChildContent("<span>status</span>"));
        Assert.Contains("sui-presence--exit-fast", cut.Find(".sui-presence").ClassName);

        cut.Render(p => p.Add(c => c.Visible, false));
        Assert.Contains("sui-presence--leaving", cut.Find(".sui-presence").ClassName);
        Assert.Contains("status", cut.Find(".sui-presence").TextContent);
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".sui-presence")), TimeSpan.FromSeconds(2));
        await Task.Delay(50);
        Assert.Equal(1, exited);
    }

    [Fact]
    public void ComingBackWhileFadingStaysWithoutAnotherDelay()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIPresence>(p => p.Add(c => c.Visible, true).Add(c => c.Exit, SUIPresenceExit.Slow)
            .Add(c => c.ShowDelay, TimeSpan.Zero).AddChildContent("<span>status</span>"));
        cut.Render(p => p.Add(c => c.Visible, false));
        cut.Render(p => p.Add(c => c.Visible, true).Add(c => c.ShowDelay, TimeSpan.FromSeconds(5)));
        Assert.DoesNotContain("sui-presence--leaving", cut.Find(".sui-presence").ClassName);
        Thread.Sleep(1700);
        cut.Render();
        Assert.NotEmpty(cut.FindAll(".sui-presence"));
    }

    [Theory]
    [InlineData(SUIPresenceExit.None, 0)]
    [InlineData(SUIPresenceExit.Fast, 200)]
    [InlineData(SUIPresenceExit.Normal, 600)]
    [InlineData(SUIPresenceExit.Slow, 1500)]
    public void ExitStepsMatchTheirStylesheetDurations(SUIPresenceExit exit, int milliseconds) =>
        Assert.Equal(TimeSpan.FromMilliseconds(milliseconds), SUIPresence.ExitDuration(exit));
}
