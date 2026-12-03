using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Sufficit.Blazor.UI.Components;
using Sufficit.Blazor.UI.Services;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// A missing host or an unknown icon name used to fail in silence: the call
/// returned, nothing appeared and nothing was logged. These tests keep the
/// mistake visible.
/// </summary>
public sealed class SetupDiagnosticsTests
{
    [Fact]
    public void Snackbar_WithoutHost_WarnsOnceAndKeepsTheMessageForALaterHost()
    {
        var logger = new RecordingLogger<SUISnackbarService>();
        var service = new SUISnackbarService(logger);

        service.Add("Salvo");
        service.Add("Salvo de novo");

        var warning = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Warning, warning.Level);
        Assert.Contains("SUISnackbarHost", warning.Message, StringComparison.Ordinal);

        var delivered = new List<string>();
        service.OnEnqueue += entry => delivered.Add(entry.Message);

        Assert.Equal(["Salvo", "Salvo de novo"], delivered);
    }

    [Fact]
    public void Snackbar_ExpiredWhileNoHostListened_IsNotReplayed()
    {
        var service = new SUISnackbarService();
        service.Add("Antigo", durationMs: -1);

        var delivered = new List<string>();
        service.OnEnqueue += entry => delivered.Add(entry.Message);

        Assert.Empty(delivered);
    }

    [Fact]
    public void Toast_WithHost_IsDeliveredAtOnceWithoutWarning()
    {
        var logger = new RecordingLogger<SUIToastService>();
        var service = new SUIToastService(logger);
        var delivered = new List<string>();
        service.OnEnqueue += entry => delivered.Add(entry.Message);

        service.Add("Pronto");

        Assert.Equal(["Pronto"], delivered);
        Assert.Empty(logger.Entries);
    }

    [Fact]
    public async Task MissingHostDismissesConfirmationAndDoesNotReplayIt()
    {
        var service = new SUIDialogService(null, TimeSpan.FromMilliseconds(10));
        Assert.False(await service.ConfirmAsync("Review", "Continue?").WaitAsync(TimeSpan.FromSeconds(2)));
        int received = 0;
        service.OnShow += request => { received++; request.Reference.Complete(true); };
        Assert.True(await service.ConfirmAsync("New request", "Continue?"));
        Assert.Equal(1, received);
    }

    [Fact]
    public async Task Dialog_WithoutHost_IsReportedAfterTheGracePeriod()
    {
        var logger = new RecordingLogger<SUIDialogService>();
        var service = new SUIDialogService(logger, TimeSpan.FromMilliseconds(20));

        _ = service.ConfirmAsync("Excluir registro", "Confirma?");

        for (var attempt = 0; attempt < 100 && logger.Entries.Count == 0; attempt++)
            await Task.Delay(20);

        var error = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Error, error.Level);
        Assert.Contains("SUIDialogHost", error.Message, StringComparison.Ordinal);
        Assert.Contains("Excluir registro", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Dialog_PickedUpByAHostInTime_IsNotReported()
    {
        var logger = new RecordingLogger<SUIDialogService>();
        var service = new SUIDialogService(logger, TimeSpan.FromMilliseconds(60));

        _ = service.ConfirmAsync("Excluir registro", "Confirma?");
        service.OnShow += _ => { };
        await Task.Delay(200);

        Assert.Empty(logger.Entries);
    }

    [Fact]
    public void Icon_WithUnknownName_IsReportedOnce()
    {
        var logger = new RecordingLogger<SUIIcon>();
        using var context = new BunitContext();
        context.Services.AddSingleton<ILoggerFactory>(logger);
        var name = "no-such-icon-" + Guid.NewGuid().ToString("N")[..8];

        context.Render<SUIIcon>(parameters => parameters.Add(icon => icon.Name, name));
        context.Render<SUIIcon>(parameters => parameters.Add(icon => icon.Name, name));
        context.Render<SUIIcon>(parameters => parameters.Add(icon => icon.Name, "calendar"));

        // The factory also receives the renderer's own debug entries.
        var warning = Assert.Single(logger.Entries, entry => entry.Message.Contains(name, StringComparison.Ordinal));
        Assert.Equal(LogLevel.Warning, warning.Level);
        Assert.DoesNotContain(logger.Entries, entry => entry.Message.Contains("'calendar'", StringComparison.Ordinal));
    }
}
