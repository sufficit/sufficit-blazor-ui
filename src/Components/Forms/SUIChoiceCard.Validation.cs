using Microsoft.AspNetCore.Components.Forms;

namespace Sufficit.Blazor.UI.Components;

/// <summary>A selectable card or action with optional form validation.</summary>
public partial class SUIChoiceCard<TValue>
{
    private EditContext? _groupContext;
    private object? _groupKey;
    private List<SUIChoiceCard<TValue>>? _group;

    private string ErrorId => (_group?.FirstOrDefault() ?? this).InputId + "-error";
    private bool OwnsError => _group is null || ReferenceEquals(_group[0], this);

    private void ConfigureGroup()
    {
        object? key = !IsAction && FormContext is not null && SelectedValueExpression is not null
            && !string.IsNullOrEmpty(Name)
            ? (typeof(SUIChoiceCard<TValue>), FieldIdentifier.Create(SelectedValueExpression), Name)
            : null;
        if (ReferenceEquals(FormContext, _groupContext) && Equals(key, _groupKey)) return;
        LeaveGroup();
        if (key is null || FormContext is null) return;
        _groupKey = key;
        _groupContext = FormContext;
        if (!FormContext.Properties.TryGetValue(key, out var members))
            FormContext.Properties[key] = members = new List<SUIChoiceCard<TValue>>();
        _group = (List<SUIChoiceCard<TValue>>)members;
        _group.Add(this);
    }

    private void LeaveGroup()
    {
        if (_group is null) return;
        var wasOwner = OwnsError;
        _group.Remove(this);
        if (_group.Count == 0) _groupContext!.Properties.Remove(_groupKey!);
        else if (wasOwner)
            foreach (var card in _group.ToArray()) _ = card.InvokeAsync(card.StateHasChanged);
        _group = null;
        _groupContext = null;
        _groupKey = null;
    }
}
