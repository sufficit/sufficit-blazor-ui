using Microsoft.AspNetCore.Components;
using Sufficit.Blazor.UI.Utilities;

namespace Sufficit.Blazor.UI.Components;

/// <summary>Selected state: single choice (radio), multiple choice (checkbox) and the current action.</summary>
public partial class SUIChoiceCard<TValue>
{
    /// <summary>
    /// Multiple choice: the card is a checkbox that adds or removes <see cref="Value"/> from
    /// <see cref="SelectedValues"/> (bindable through <see cref="SelectedValuesChanged"/>);
    /// the indicator becomes a check box. <see cref="SelectedValue"/> is ignored.
    /// </summary>
    [Parameter] public bool Multiple { get; set; }

    /// <summary>Selected values of a <see cref="Multiple"/> group.</summary>
    [Parameter] public IReadOnlyCollection<TValue>? SelectedValues { get; set; }

    /// <summary>Raised with the new selection when a <see cref="Multiple"/> card is toggled.</summary>
    [Parameter] public EventCallback<IReadOnlyCollection<TValue>> SelectedValuesChanged { get; set; }

    /// <summary>
    /// Action mode: marks this card as the current item (e.g. the plan in use or the open
    /// page) with the selected look and <c>aria-current</c>. Ignored by radio and checkbox cards,
    /// whose selection comes from <see cref="SelectedValue"/>/<see cref="SelectedValues"/>.
    /// </summary>
    [Parameter] public bool Current { get; set; }

    private bool IsSelected => Multiple
        ? SelectedValues?.Contains(Value) == true
        : EqualityComparer<TValue>.Default.Equals(SelectedValue, Value);

    private async Task OnInputChangedAsync(ChangeEventArgs args)
    {
        if (!Multiple)
        {
            await SelectAsync(args);
            return;
        }

        if (Disabled) return;
        var selection = new List<TValue>(SelectedValues ?? Array.Empty<TValue>());
        if (!selection.Remove(Value))
            selection.Add(Value);
        await SelectedValuesChanged.InvokeAsync(selection);
        _field.Notify();
    }

    private string ClassName
        => SUIClassBuilder.Default("sui-choice-card")
            .AddClass("is-selected", IsAction ? Current : IsSelected)
            .AddClass("sui-choice-card--action", IsAction)
            .AddClass("sui-choice-card--multiple", Multiple && !IsAction)
            .AddClass("is-disabled", Disabled)
            .AddClass("sui-choice-card--has-leading", IconContent is not null)
            .AddClass("sui-choice-card--has-description", !string.IsNullOrWhiteSpace(Description))
            .AddClass("sui-choice-card--has-trailing", HasTrailing)
            .AddClass("sui-choice-card--has-custom-trailing", TrailingContent is not null)
            .AddClass(Class)
            .Build();

    private bool HasTrailing => TrailingContent is not null || ShowSelectionIndicator;

    private string TrailingClassName
        => SUIClassBuilder.Default("sui-choice-card__trailing")
            .AddClass("sui-choice-card__trailing--custom", TrailingContent is not null)
            .Build();

    private string IconClassName
        => SUIClassBuilder.Default("sui-choice-card__leading")
            .AddClass($"sui-choice-card__leading--{SUIClassBuilder.Slug(LeadingTone)}")
            .AddClass(LeadingClass)
            .Build();
}
