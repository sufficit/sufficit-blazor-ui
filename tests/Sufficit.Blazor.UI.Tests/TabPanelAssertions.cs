using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace Sufficit.Blazor.UI.Tests;

internal static class TabPanelAssertions
{
    public static IElement ActivePanel<T>(IRenderedComponent<T> cut) where T : IComponent
    {
        var activePanel = Assert.Single(cut.FindAll("[role=tabpanel]:not([hidden])"));
        foreach (var tab in cut.FindAll("[role=tab]"))
        {
            var panel = cut.Find($"#{tab.GetAttribute("aria-controls")}");
            Assert.Equal("tabpanel", panel.GetAttribute("role"));
            Assert.Equal(tab.Id, panel.GetAttribute("aria-labelledby"));
            if (tab.GetAttribute("aria-selected") == "true")
            {
                Assert.Equal(activePanel.Id, panel.Id);
                Assert.Equal("0", panel.GetAttribute("tabindex"));
            }
            else
            {
                Assert.True(panel.HasAttribute("hidden"));
                Assert.False(panel.HasAttribute("tabindex"));
                Assert.Empty(panel.TextContent.Trim());
            }
        }
        return activePanel;
    }
}
