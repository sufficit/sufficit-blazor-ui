namespace Sufficit.Blazor.UI.Components;

/// <summary>How <see cref="SUIPresence"/> leaves when <see cref="SUIPresence.Visible"/> turns false: the content
/// stays on screen, fading out, for this long, then leaves the DOM. Fixed steps (no inline style) so hosts with
/// a strict Content-Security-Policy keep the motion.</summary>
public enum SUIPresenceExit
{
    /// <summary>Leaves at once, without fading.</summary>
    None,
    /// <summary>Fades out over 200 ms.</summary>
    Fast,
    /// <summary>Fades out over 600 ms.</summary>
    Normal,
    /// <summary>Fades out over 1.5 s: for a status that just finished (progress toasts).</summary>
    Slow,
}
