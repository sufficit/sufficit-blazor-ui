using System.Globalization;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Sufficit.Blazor.UI.Utilities;

namespace Sufficit.Blazor.UI.Components;

/// <summary>
/// Range slider over a native <c>input type="range"</c>: keyboard (arrows, Page Up/Down,
/// Home/End), touch and screen readers work as the browser provides, with a visible label,
/// the current value beside it (also announced through <c>aria-valuetext</c>) and helper
/// and validation messages. Works with any numeric type (<c>int</c>, <c>decimal</c>, <c>double</c>…).
/// </summary>
/// <typeparam name="TValue">Numeric type of the value.</typeparam>
public partial class SUISlider<TValue>
{
    private readonly string _generatedId = $"sui-slider-{Guid.NewGuid():N}";
    private readonly SUIFieldBinding<TValue> _field = new();

    [CascadingParameter] private EditContext? FormContext { get; set; }

    /// <summary>Current value. Bindable through <see cref="ValueChanged"/> (<c>@bind-Value</c>).</summary>
    [Parameter] public TValue Value { get; set; }

    /// <summary>Raised with the new value: while dragging when <see cref="Immediate"/> (default), otherwise on release.</summary>
    [Parameter] public EventCallback<TValue> ValueChanged { get; set; }

    /// <summary>Bound field (supplied by <c>@bind-Value</c>); inside an <c>EditForm</c> its validation message is shown.</summary>
    [Parameter] public Expression<Func<TValue>>? ValueExpression { get; set; }

    /// <summary>Lowest value. Default 0.</summary>
    [Parameter] public TValue Min { get; set; } = TValue.Zero;

    /// <summary>Highest value. Default 100.</summary>
    [Parameter] public TValue Max { get; set; } = TValue.CreateChecked(100);

    /// <summary>Distance between selectable values. Default 1.</summary>
    [Parameter] public TValue Step { get; set; } = TValue.One;

    /// <summary>Visible label, linked to the input.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>Supporting text under the slider, linked through <c>aria-describedby</c>.</summary>
    [Parameter] public string? HelperText { get; set; }

    /// <summary>Validation message; outside an <c>EditForm</c> it is shown as is.</summary>
    [Parameter] public string? ErrorText { get; set; }

    /// <summary>Shows the current value next to the label. Default <c>true</c>.</summary>
    [Parameter] public bool ShowValue { get; set; } = true;

    /// <summary>Formats the value for display and for <c>aria-valuetext</c> (e.g. <c>v =&gt; $"{v} GB"</c>). Null uses the current culture.</summary>
    [Parameter] public Func<TValue, string>? ValueFormat { get; set; }

    /// <summary>Raises <see cref="ValueChanged"/> while dragging (default); false raises it only when the thumb is released.</summary>
    [Parameter] public bool Immediate { get; set; } = true;

    /// <summary>Disables the slider.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Input id; generated when omitted.</summary>
    [Parameter] public string? Id { get; set; }

    /// <summary>Form field name submitted with a plain HTML form.</summary>
    [Parameter] public string? Name { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
        => _field.Configure(FormContext, ValueExpression, () => _ = InvokeAsync(StateHasChanged));

    /// <inheritdoc />
    public void Dispose() => _field.Dispose();

    private string EffectiveId => string.IsNullOrWhiteSpace(Id) ? _generatedId : Id!;
    private string HelperId => $"{EffectiveId}-helper";
    private string ErrorId => $"{EffectiveId}-error";
    private string? EffectiveErrorText => string.IsNullOrWhiteSpace(ErrorText) ? _field.Error : ErrorText;

    private string? DescribedBy
    {
        get
        {
            var ids = new List<string>(2);
            if (!string.IsNullOrWhiteSpace(HelperText)) ids.Add(HelperId);
            if (EffectiveErrorText is not null) ids.Add(ErrorId);
            return ids.Count == 0 ? null : string.Join(' ', ids);
        }
    }

    private string DisplayText => ValueFormat is not null ? ValueFormat(Value) : Value.ToString(null, CultureInfo.CurrentCulture);

    private static string Format(TValue value) => value.ToString(null, CultureInfo.InvariantCulture);

    private Task OnInputAsync(ChangeEventArgs args) => Immediate ? CommitAsync(args) : Task.CompletedTask;

    private Task OnChangeAsync(ChangeEventArgs args) => CommitAsync(args);

    private async Task CommitAsync(ChangeEventArgs args)
    {
        if (Disabled || !decimal.TryParse(Convert.ToString(args.Value, CultureInfo.InvariantCulture),
                NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
            return;

        var value = TValue.Clamp(TValue.CreateSaturating(parsed), Min, Max);
        if (value == Value)
            return;

        Value = value;
        await ValueChanged.InvokeAsync(value);
        _field.Notify();
    }

    private string Classname
        => SUIClassBuilder.Default("sui-slider sui-field")
            .AddClass("is-disabled", Disabled)
            .AddClass(Class)
            .Build();
}
