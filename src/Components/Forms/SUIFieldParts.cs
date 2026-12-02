using Microsoft.AspNetCore.Components;

namespace Sufficit.Blazor.UI.Components;

/// <summary>Small markup pieces shared by the field components.</summary>
internal static class SUIFieldParts
{
    /// <summary>Default suffix of <c>Optional</c> fields.</summary>
    internal const string DefaultOptionalText = "(opcional)";

    /// <summary>
    /// The secondary "(optional)" marker appended inside a field label, or
    /// nothing when the field is not optional. Being inside the label, it is
    /// part of the accessible name. A real space precedes the marker, so the
    /// label reads "Name (optional)" both on screen and to assistive technology
    /// without callers padding their text; HTML whitespace collapsing keeps a
    /// caller's own leading space from doubling the gap.
    /// </summary>
    internal static RenderFragment? OptionalMarker(bool optional, string? text)
        => !optional || string.IsNullOrWhiteSpace(text) ? null : builder =>
        {
            builder.AddContent(0, " ");
            builder.OpenElement(1, "span");
            builder.AddAttribute(2, "class", "sui-field__optional");
            builder.AddContent(3, text);
            builder.CloseElement();
        };

    /// <summary>
    /// The messages under a field, in the one order every field uses: helper,
    /// warning, error. Each field used to write these three spans itself and
    /// they drifted apart (only some announced the error). The error is a
    /// live region in all of them now, so a message that appears after
    /// validation is read without the user having to find it.
    /// </summary>
    /// <param name="helperId">Id referenced by the control's <c>aria-describedby</c>.</param>
    /// <param name="helperContent">Rich helper; wins over <paramref name="helperText"/>.</param>
    /// <param name="helperText">Plain helper text.</param>
    /// <param name="warningId">Id of the warning, when the field has one.</param>
    /// <param name="warningText">Non-blocking warning text.</param>
    /// <param name="errorId">Id referenced by <c>aria-errormessage</c>.</param>
    /// <param name="errorText">Validation message.</param>
    /// <param name="reserveLine">
    /// Gives the error element the height of one line, so a form row does not
    /// jump when a message appears.
    /// </param>
    /// <param name="renderEmptyError">Renders the error element even with no message (fields inside a form).</param>
    internal static RenderFragment Messages(
        string helperId, RenderFragment? helperContent, string? helperText,
        string? warningId, string? warningText,
        string errorId, string? errorText, bool reserveLine = false, bool renderEmptyError = false)
        => builder =>
        {
            if (helperContent is not null || !string.IsNullOrWhiteSpace(helperText))
            {
                builder.OpenElement(0, "span");
                builder.AddAttribute(1, "id", helperId);
                builder.AddAttribute(2, "class", "sui-field__helper");
                if (helperContent is not null) builder.AddContent(3, helperContent);
                else builder.AddContent(4, helperText);
                builder.CloseElement();
            }

            if (!string.IsNullOrWhiteSpace(warningText))
            {
                builder.OpenElement(5, "span");
                builder.AddAttribute(6, "id", warningId);
                builder.AddAttribute(7, "class", "sui-field__warning");
                builder.AddContent(8, warningText);
                builder.CloseElement();
            }

            if (renderEmptyError || !string.IsNullOrWhiteSpace(errorText))
            {
                builder.OpenElement(9, "span");
                builder.AddAttribute(10, "id", errorId);
                builder.AddAttribute(11, "class", reserveLine ? "sui-field__error sui-field__error--reserve" : "sui-field__error");
                builder.AddAttribute(12, "role", "alert");
                builder.AddContent(13, errorText);
                builder.CloseElement();
            }
        };
}
