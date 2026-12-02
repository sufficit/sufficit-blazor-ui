using Microsoft.AspNetCore.Components;

namespace Sufficit.Blazor.UI.Components;

/// <summary>Navigation link; this part holds the appearance parameters of its rail tooltip.</summary>
public partial class SUINavLink
{
    /// <summary>Preferred side of the rail tooltip. Defaults to <c>Right</c>.</summary>
    [Parameter] public SUITooltipPlacement TooltipPlacement { get; set; } = SUITooltipPlacement.Right;
    /// <summary>Forwarded to the rail tooltip as its surface color; null keeps the tooltip default.</summary>
    [Parameter] public string? TooltipBackgroundColor { get; set; }
    /// <summary>Forwarded to the rail tooltip as its text color; null keeps the tooltip default.</summary>
    [Parameter] public string? TooltipTextColor { get; set; }
    /// <summary>Forwarded to the rail tooltip as its border color; null renders no custom border.</summary>
    [Parameter] public string? TooltipBorderColor { get; set; }
    /// <summary>Opacity of the rail tooltip surface, from 0 to 1. Defaults to 0.95.</summary>
    [Parameter] public double TooltipOpacity { get; set; } = .95;
    /// <summary>Distance in pixels between the link and the rail tooltip. Defaults to 10.</summary>
    [Parameter] public int TooltipOffset { get; set; } = 10;
    /// <summary>Maximum width of the rail tooltip in pixels. Defaults to 240.</summary>
    [Parameter] public int TooltipMaxWidth { get; set; } = 240;
    /// <summary>Delay in milliseconds before the rail tooltip appears. Defaults to 220.</summary>
    [Parameter] public int TooltipShowDelay { get; set; } = 220;
    /// <summary>Delay in milliseconds before the rail tooltip disappears. Defaults to 70.</summary>
    [Parameter] public int TooltipHideDelay { get; set; } = 70;
    /// <summary>Whether the rail tooltip renders its directional arrow. Defaults to true.</summary>
    [Parameter] public bool TooltipShowArrow { get; set; } = true;
    /// <summary>CSS border radius forwarded to the rail tooltip; null keeps the tooltip default.</summary>
    [Parameter] public string? TooltipBorderRadius { get; set; }
    /// <summary>CSS padding forwarded to the rail tooltip; null keeps the tooltip default.</summary>
    [Parameter] public string? TooltipPadding { get; set; }
    /// <summary>CSS box shadow forwarded to the rail tooltip; null keeps the tooltip default.</summary>
    [Parameter] public string? TooltipBoxShadow { get; set; }
    /// <summary>CSS font size forwarded to the rail tooltip; null keeps the tooltip default.</summary>
    [Parameter] public string? TooltipFontSize { get; set; }
    /// <summary>Font weight forwarded to the rail tooltip. Defaults to 600.</summary>
    [Parameter] public int TooltipFontWeight { get; set; } = 600;
    /// <summary>Additional CSS class forwarded to the floating rail tooltip element.</summary>
    [Parameter] public string? TooltipClass { get; set; }
    /// <summary>Suppresses the rail tooltip and the <c>aria-label</c> derived from it, even in a collapsed rail.</summary>
    [Parameter] public bool DisableTooltip { get; set; }
}
