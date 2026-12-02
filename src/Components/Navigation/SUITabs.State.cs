namespace Sufficit.Blazor.UI.Components;

public partial class SUITabs
{
    // The parent's value is adopted only when the parent changes it. A plain
    // write to the parameter made a one-way ActiveIndex="0" snap the user's
    // choice back to the first tab on the parent's next render. The property
    // is still kept in step so a reference reading it sees the active tab.
    private int _activeIndex;
    private int _suppliedActiveIndex;
    private bool _activeIndexAdopted;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (!_activeIndexAdopted || _suppliedActiveIndex != ActiveIndex)
        {
            _activeIndex = ActiveIndex;
            _suppliedActiveIndex = ActiveIndex;
            _activeIndexAdopted = true;
        }
        else ActiveIndex = _activeIndex;
    }

    private void SetActiveIndex(int index)
    {
        _activeIndex = index;
        ActiveIndex = index;
    }
}
