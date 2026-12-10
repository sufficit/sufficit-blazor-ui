using System.Collections.Generic;
using System.Threading.Tasks;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Services;

/// <summary>Opens <see cref="SUIConfirmDialog"/> with its optional texts and colour in one call.</summary>
public static class SUIConfirmExtensions
{
    /// <summary>
    /// Shows a confirmation with a supporting <paramref name="description"/>, custom button texts
    /// and confirm colour. Returns true only when the user confirms.
    /// </summary>
    public static async Task<bool> ConfirmAsync(this ISUIDialogService dialogs, string title, string message,
        string? description, string? confirmText = null, SUIColor confirmColor = SUIColor.Error, string? cancelText = null)
    {
        var parameters = new Dictionary<string, object?>
        {
            [nameof(SUIConfirmDialog.Message)] = message,
            [nameof(SUIConfirmDialog.Description)] = description,
            [nameof(SUIConfirmDialog.ConfirmText)] = confirmText,
            [nameof(SUIConfirmDialog.ConfirmColor)] = confirmColor,
            [nameof(SUIConfirmDialog.CancelText)] = cancelText,
        };
        var reference = await dialogs.ShowAsync<SUIConfirmDialog>(title, parameters);
        return await reference.Result is true;
    }
}
