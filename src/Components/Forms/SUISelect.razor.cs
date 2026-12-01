using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Sufficit.Blazor.UI.Utilities;

namespace Sufficit.Blazor.UI.Components;

/// <summary>Single-select combobox built from nested <see cref="SUISelectItem"/> options; the listbox opens in the top layer and supports the arrow keys, Home/End, Enter/Space and Escape.</summary>
/// <typeparam name="TValue">Value type; item values are converted to it, with <see cref="Guid"/> parsed from text.</typeparam>
public partial class SUISelect<TValue>
{
    [CascadingParameter] private Microsoft.AspNetCore.Components.Forms.EditContext? FormContext { get; set; }
    private readonly SUIFieldBinding<TValue?> _field = new();
    /// <summary>Field expression used to bind validation messages from the surrounding <c>EditContext</c>.</summary>
    [Parameter] public System.Linq.Expressions.Expression<Func<TValue?>>? ValueExpression { get; set; }
    private string? EffectiveErrorText => ErrorText ?? _field.Error;

    /// <summary>Selected value, matched against each item's <c>Value</c>; when null, an item marked <c>Selected</c> is shown.</summary>
    [Parameter]
    public TValue? Value { get; set; }

    /// <summary>Raised when an enabled option is chosen; enables <c>@bind-Value</c>.</summary>
    [Parameter]
    public EventCallback<TValue?> ValueChanged { get; set; }

    /// <summary>Decorative leading icon, independent of the selected option; accepts SUIIcon names or trusted SVG markup.</summary>
    [Parameter] public string? StartIcon { get; set; }

    /// <summary>Decorative trailing icon, placed after the selected value and before the dropdown indicator; accepts SUIIcon names or trusted SVG markup.</summary>
    [Parameter] public string? EndIcon { get; set; }

    /// <summary>Semantic color of the leading and trailing field icons. Defaults to inheriting the field color.</summary>
    [Parameter] public SUIColor IconColorValue { get; set; } = SUIColor.Inherit;

    /// <summary>Visible label; also names the trigger and the listbox.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Text shown in the trigger while no item matches <see cref="Value"/>.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Helper text rendered under the field and linked through <c>aria-describedby</c>.</summary>
    [Parameter]
    public string? HelperText { get; set; }

    /// <summary>Markup label; takes precedence over <see cref="Label"/> and names the trigger the same way.</summary>
    [Parameter]
    public RenderFragment? LabelContent { get; set; }

    /// <summary>Markup helper content; takes precedence over <see cref="HelperText"/>.</summary>
    [Parameter]
    public RenderFragment? HelperContent { get; set; }

    /// <summary>Non-blocking warning in the warning tone, linked by <c>aria-describedby</c>; never sets <c>aria-invalid</c>.</summary>
    [Parameter]
    public string? WarningText { get; set; }

    /// <summary>Explicit error message; takes precedence over validation messages from the form.</summary>
    [Parameter]
    public string? ErrorText { get; set; }

    /// <summary>Forces the invalid state (<c>aria-invalid</c>) without an error message.</summary>
    [Parameter]
    public bool Invalid { get; set; }

    /// <summary>Id of the trigger button; generated when omitted.</summary>
    [Parameter]
    public string? Id { get; set; }

    /// <summary>Extra element ids prepended to the trigger's <c>aria-describedby</c>.</summary>
    [Parameter]
    public string? AriaDescribedBy { get; set; }

    /// <summary>Disables the trigger and closes an open menu.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>
    /// Form field name. When set, the selection is also rendered as a hidden
    /// input so a plain HTML form post carries it.
    /// </summary>
    [Parameter]
    public string? Name { get; set; }

    /// <summary>Converts the value into the submitted token; defaults to its invariant-culture text.</summary>
    [Parameter]
    public Func<TValue, string>? ToFormValueFunc { get; set; }

    /// <summary>
    /// Optional CSS width for the open menu. When omitted, the menu sizes itself
    /// to its content while preserving the trigger width as its minimum.
    /// </summary>
    [Parameter]
    public string? MenuWidth { get; set; }

    /// <summary>
    /// Optional CSS max-width for the open menu. The viewport guard always wins,
    /// so a menu cannot become wider than the available browser window.
    /// </summary>
    [Parameter]
    public string? MenuMaxWidth { get; set; }


    /// <summary>The <see cref="SUISelectItem"/> options; rendered hidden so they can register with the select.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Legacy alias for <see cref="SUIComponentBase.AdditionalAttributes"/>; forwarded to the trigger button.</summary>
    [Parameter, Obsolete("Use AdditionalAttributes instead; this alias will be removed in the next breaking release.")]
    public Dictionary<string, object?> UserAttributes { get; set; } = new();

    private readonly List<SUISelectItem> _items = new();
    private readonly Dictionary<SUISelectItem, int> _itemVersions = new();
    private readonly string _generatedId = $"sui-select-{Guid.NewGuid():N}";
    private ElementReference _triggerElement;
    private ElementReference _menuElement;
    private IJSObjectReference? _module;
    private bool _open;
    private int _focusVersion;
    private bool _interopOpen;
    private bool _keyboardInteropConnected;
    private int _activeIndex = -1;

    private string EffectiveId => string.IsNullOrWhiteSpace(Id) ? _generatedId : Id.Trim();
    private string LabelId => $"{EffectiveId}-label";
    private string HelperId => $"{EffectiveId}-helper";
    private string ErrorId => $"{EffectiveId}-error";
    private string WarningId => $"{EffectiveId}-warning";
    private string MenuId => $"{EffectiveId}-menu";
    private string? LabelledBy => LabelContent is null && string.IsNullOrWhiteSpace(Label) ? null : LabelId;
    private string? ErrorMessageId => !string.IsNullOrWhiteSpace(EffectiveErrorText) ? ErrorId : null;
    private string? ActiveDescendantId
        => _open && _activeIndex >= 0 && _activeIndex < _items.Count
            ? OptionId(_activeIndex)
            : null;
    private string? DescribedBy
    {
        get
        {
            var ids = new[]
            {
                AriaDescribedBy,
                HelperContent is null && string.IsNullOrWhiteSpace(HelperText) ? null : HelperId,
                string.IsNullOrWhiteSpace(WarningText) ? null : WarningId,
                !string.IsNullOrWhiteSpace(EffectiveErrorText) ? ErrorId : null
            };
            var value = string.Join(" ", ids.Where(id => !string.IsNullOrWhiteSpace(id)));
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }
    }

    private string? FormValue
        => Value is not null ? SUIFormValue.Format(Value, ToFormValueFunc) : SUIFormValue.Format(SelectedItem?.Value);

    private bool ShowPlaceholder => !string.IsNullOrWhiteSpace(Placeholder);

    // Item values are objects, and markup usually writes them as text
    // (Value="1") while the model is typed. Selecting converts the text; the
    // display has to match it the same way, or the trigger shows the
    // placeholder for a value that is in the list.
    private SUISelectItem? SelectedItem
        => _items.FirstOrDefault(item => Equals(item.Value, Value))
            ?? (Value is null
                ? _items.FirstOrDefault(item => item.Selected)
                : _items.FirstOrDefault(item => item.Value is string text
                    && string.Equals(text, SUIFormValue.Format(Value, ToFormValueFunc), StringComparison.Ordinal)));

    private string Classname
        => SUIClassBuilder.Default("sui-field sui-select")
            .AddClass(Class)
            .AddClass(_open ? "sui-select--open" : null)
            .Build();

    private string MenuClass => _open
        ? "sui-select__menu sui-select__menu--open"
        : "sui-select__menu";

    // Applied by the browser module through CSSOM (style.setProperty) when
    // the menu opens: a style attribute in the markup is exactly what a strict
    // CSP (style-src-attr 'none') drops. Validated by the same allow-list as
    // data-sui-style (SUIStyleBuilder), so a value cannot smuggle other
    // properties; such a value is ignored.
    private static string? MenuLength(string? value)
        => SUIStyleBuilder.IsSafeValue(value) ? value!.Trim() : null;

    void ISUISelectRegistry.Register(SUISelectItem item)
    {
        if (!_items.Contains(item))
        {
            _items.Add(item);
            _itemVersions[item] = item.Version;
            _ = InvokeAsync(StateHasChanged);
            return;
        }

        if (_itemVersions.TryGetValue(item, out var version) && version == item.Version)
        {
            return;
        }

        _itemVersions[item] = item.Version;
        _ = InvokeAsync(StateHasChanged);
    }

    void ISUISelectRegistry.Unregister(SUISelectItem item)
    {
        if (_items.Remove(item))
        {
            _itemVersions.Remove(item);
            _ = InvokeAsync(StateHasChanged);
        }
    }

    /// <summary>Wires form validation and closes the menu when disabled.</summary>
    protected override void OnParametersSet()
    {
#pragma warning disable CS0618 // deliberate bridge for the obsolete parameter
        MergeLegacyAttributes(UserAttributes);
#pragma warning restore CS0618
        _field.Configure(FormContext, ValueExpression, () => _ = InvokeAsync(StateHasChanged));
        if (Disabled)
        {
            _open = false;
        }
    }

    private void Toggle()
    {
        if (Disabled)
        {
            return;
        }

        _open = !_open;
        if (_open)
        {
            _activeIndex = SelectedIndex();
        }
    }

    private async Task OnKeyDown(KeyboardEventArgs args)
    {
        if (Disabled || _items.Count == 0)
        {
            return;
        }

        switch (args.Key)
        {
            case "Escape":
                _open = false;
                break;
            case "ArrowDown":
                OpenAndMove(1);
                break;
            case "ArrowUp":
                OpenAndMove(-1);
                break;
            case "Home":
                _open = true;
                _activeIndex = FindEnabledIndex(0, 1);
                break;
            case "End":
                _open = true;
                _activeIndex = FindEnabledIndex(_items.Count - 1, -1);
                break;
            case "Enter":
            case " ":
                if (!_open)
                {
                    _open = true;
                    _activeIndex = SelectedIndex();
                }
                else if (_activeIndex >= 0)
                {
                    await SelectAsync(_items[_activeIndex]);
                }
                break;
        }
    }

    private void OpenAndMove(int direction)
    {
        if (!_open)
        {
            _open = true;
            var selected = SelectedItem;
            _activeIndex = selected is not null && !selected.Disabled
                ? _items.IndexOf(selected)
                : FindEnabledIndex(direction > 0 ? 0 : _items.Count - 1, direction);
            return;
        }

        _open = true;
        var current = _activeIndex >= 0 ? _activeIndex : SelectedIndex();
        var next = current + direction;
        if (current < 0)
        {
            next = direction > 0 ? 0 : _items.Count - 1;
        }

        _activeIndex = FindEnabledIndex(next, direction);
    }

    private async Task OnFocusOutAsync(FocusEventArgs _)
    {
        // Keep multiple close paths: toggle, option selection, Escape, and focus loss
        // cover pointer, keyboard, and browser-specific interaction scenarios.
        var focusVersion = ++_focusVersion;
        await Task.Delay(120);
        // A previous blur must not close a menu after focus has returned.
        if (!_open || focusVersion != _focusVersion)
        {
            return;
        }

        _open = false;
        await InvokeAsync(StateHasChanged);
    }

    private async Task SelectAsync(SUISelectItem item)
    {
        if (item.Disabled)
        {
            return;
        }

        _open = false;
        _activeIndex = _items.IndexOf(item);

        if (TryConvertValue(item.Value, out var value))
        {
            await ValueChanged.InvokeAsync(value);
        _field.Notify();
        }
    }

    private int SelectedIndex()
    {
        var selected = SelectedItem;
        if (selected is not null && !selected.Disabled)
        {
            return _items.IndexOf(selected);
        }

        return FindEnabledIndex(0, 1);
    }

    private bool IsSelected(SUISelectItem item)
        => ReferenceEquals(item, SelectedItem);

    private string OptionClass(int index)
    {
        var item = _items[index];
        var classes = new List<string> { "sui-select__option" };
        if (index == _activeIndex)
        {
            classes.Add("sui-select__option--active");
        }

        if (item.Disabled)
        {
            classes.Add("sui-select__option--disabled");
        }

        return string.Join(" ", classes);
    }

    private string OptionId(int index) => $"{EffectiveId}-option-{index}";

    private int FindEnabledIndex(int start, int direction)
    {
        if (_items.Count == 0)
        {
            return -1;
        }

        var index = Math.Clamp(start, 0, _items.Count - 1);
        while (index >= 0 && index < _items.Count)
        {
            if (!_items[index].Disabled)
            {
                return index;
            }

            index += direction;
        }

        return -1;
    }

    private static bool TryConvertValue(object? raw, out TValue? value)
    {
        if (raw is null)
        {
            value = default;
            return true;
        }

        if (raw is TValue typed)
        {
            value = typed;
            return true;
        }

        try
        {
            var targetType = Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);
            object converted = targetType == typeof(Guid)
                ? Guid.Parse(raw.ToString()!)
                : Convert.ChangeType(raw, targetType, CultureInfo.InvariantCulture)!;
            value = (TValue)converted;
            return true;
        }
        catch (FormatException)
        {
            value = default;
            return false;
        }
        catch (InvalidCastException)
        {
            value = default;
            return false;
        }
    }

}
