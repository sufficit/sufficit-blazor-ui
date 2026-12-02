using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Services;

/// <summary>
/// CSS slug of a transient-feedback tone, shared by <see cref="ISUISnackbar"/>
/// and <see cref="ISUIToast"/> so both hosts style a tone the same way.
/// </summary>
internal static class SUIToneNormalizer
{
    /// <summary>
    /// Renders the CSS slug for a tone (<c>info</c>/<c>success</c>/<c>warning</c>/
    /// <c>danger</c>), mapping <see cref="SUITone.Neutral"/> to <c>info</c>:
    /// the feedback surfaces define no neutral variant in the stylesheets.
    /// </summary>
    public static string Slug(SUITone tone)
        => (tone == SUITone.Neutral ? SUITone.Info : tone).ToString().ToLowerInvariant();
}
