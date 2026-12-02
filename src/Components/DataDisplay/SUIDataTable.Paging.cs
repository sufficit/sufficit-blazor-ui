namespace Sufficit.Blazor.UI.Components;

public partial class SUIDataTable<TItem>
{
    // The page the user moved to survives a parent render that supplies the
    // same one-way PageIndex or PageSize again. Without this, PageIndex="0"
    // written in markup sent the table back to the first page whenever the
    // parent re-rendered. A value the parent actually changes is still adopted.
    private int _suppliedPageIndex;
    private int _currentPageIndex;
    private int _suppliedPageSize;
    private int _currentPageSize;
    private bool _pagingAdopted;

    private void KeepPagingUnlessTheParentChangedIt()
    {
        if (!_pagingAdopted || PageIndex != _suppliedPageIndex)
            _suppliedPageIndex = _currentPageIndex = PageIndex;
        else
            PageIndex = _currentPageIndex;

        if (!_pagingAdopted || PageSize != _suppliedPageSize)
            _suppliedPageSize = _currentPageSize = PageSize;
        else
            PageSize = _currentPageSize;

        _pagingAdopted = true;
    }
}
