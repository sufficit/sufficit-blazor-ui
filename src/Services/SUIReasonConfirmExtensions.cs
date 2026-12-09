using System.Collections.Generic;
using System.Threading.Tasks;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Services;

/// <summary>Opens <see cref="SUIReasonConfirmDialog"/> through the dialog service.</summary>
public static class SUIReasonConfirmExtensions
{
    /// <summary>
    /// Asks for a confirmation with a required written reason. Returns the trimmed reason, or
    /// null when the dialog is cancelled or dismissed.
    /// </summary>
    public static async Task<string?> ConfirmWithReasonAsync(this ISUIDialogService dialogs, string title,
        string? message = null, string? description = null, string? consequence = null,
        SUITone consequenceTone = SUITone.Warning, string? confirmText = null,
        SUIColor confirmColor = SUIColor.Primary, string reasonLabel = "Motivo",
        string? reasonPlaceholder = null, string? reasonHelperText = null)
    {
        var parameters = new Dictionary<string, object?>
        {
            [nameof(SUIReasonConfirmDialog.Message)] = message,
            [nameof(SUIReasonConfirmDialog.Description)] = description,
            [nameof(SUIReasonConfirmDialog.Consequence)] = consequence,
            [nameof(SUIReasonConfirmDialog.ConsequenceTone)] = consequenceTone,
            [nameof(SUIReasonConfirmDialog.ConfirmText)] = confirmText,
            [nameof(SUIReasonConfirmDialog.ConfirmColor)] = confirmColor,
            [nameof(SUIReasonConfirmDialog.ReasonLabel)] = reasonLabel,
            [nameof(SUIReasonConfirmDialog.ReasonPlaceholder)] = reasonPlaceholder,
            [nameof(SUIReasonConfirmDialog.ReasonHelperText)] = reasonHelperText,
        };
        var reference = await dialogs.ShowAsync<SUIReasonConfirmDialog>(title, parameters);
        return await reference.Result as string;
    }
}
