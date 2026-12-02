using Microsoft.AspNetCore.Components;
using Sufficit.Blazor.UI.Services;

namespace Sufficit.Blazor.UI.Components;

/// <summary>One open dialog of a <see cref="SUIDialogHost"/> and its browser state.</summary>
internal sealed class SUIDialogLayer
{
    public SUIDialogLayer(SUIDialogRequest request)
    {
        Request = request;
        Parameters = new Dictionary<string, object?>(request.Parameters);
    }

    /// <summary>The request that opened the dialog.</summary>
    public SUIDialogRequest Request { get; }

    /// <summary>A private copy of the parameters, so a caller reusing its dictionary cannot change an open dialog.</summary>
    public IDictionary<string, object?> Parameters { get; }

    /// <summary>The dialog element, assigned when the layer renders.</summary>
    public ElementReference Element;

    /// <summary>True once the browser module was asked to open the dialog.</summary>
    public bool Opened { get; set; }

    /// <summary>True while the dialog is being closed, so a second completion does not close it twice.</summary>
    public bool Closing { get; set; }

    /// <summary>True between a press inside the dialog and its click.</summary>
    public bool PressStartedInside { get; set; }
}
