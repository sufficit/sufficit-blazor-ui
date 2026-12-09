namespace Sufficit.Blazor.UI.Components;

/// <summary>How a timeline entry reads, so activity logs can tell kinds of events apart.</summary>
public enum SUITimelineAppearance
{
    /// <summary>Regular entry.</summary>
    Default,
    /// <summary>Monospace text on a faint surface: tool calls, commands, payloads.</summary>
    Code,
    /// <summary>Secondary italic text: progress notes, reasoning, asides.</summary>
    Note,
    /// <summary>Framed entry tinted with the marker colour: approvals, reports, results that need attention.</summary>
    Highlight,
}
