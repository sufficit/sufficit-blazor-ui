namespace Sufficit.Blazor.UI.Components;

[Flags]
internal enum NotificationPauseReason
{
    None = 0,
    Manual = 1,
    Pointer = 2,
    Focus = 4,
}
