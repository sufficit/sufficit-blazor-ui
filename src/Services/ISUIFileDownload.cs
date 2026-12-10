namespace Sufficit.Blazor.UI.Services;

/// <summary>
/// Saves content produced in .NET (a report, an export, a recording) as a file in the
/// browser: the bytes are streamed to the page, wrapped in a temporary object URL and
/// handed to the browser's download. Registered by <c>AddSufficitUI</c>.
/// </summary>
public interface ISUIFileDownload
{
    /// <summary>Downloads <paramref name="content"/> as <paramref name="fileName"/>.</summary>
    /// <param name="fileName">Suggested file name, e.g. <c>relatorio.xlsx</c>.</param>
    /// <param name="content">File content; read to the end, not disposed.</param>
    /// <param name="contentType">MIME type. Default <c>application/octet-stream</c>.</param>
    /// <param name="cancellationToken">Cancels the transfer.</param>
    Task DownloadAsync(string fileName, Stream content, string contentType = "application/octet-stream", CancellationToken cancellationToken = default);

    /// <summary>Downloads <paramref name="content"/> as <paramref name="fileName"/>.</summary>
    Task DownloadAsync(string fileName, byte[] content, string contentType = "application/octet-stream", CancellationToken cancellationToken = default);

    /// <summary>Downloads <paramref name="text"/> (UTF-8) as <paramref name="fileName"/>. Default type <c>text/plain;charset=utf-8</c>.</summary>
    Task DownloadTextAsync(string fileName, string text, string contentType = "text/plain;charset=utf-8", CancellationToken cancellationToken = default);
}
