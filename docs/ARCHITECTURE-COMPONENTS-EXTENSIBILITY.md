# Component simplicity and extensibility

Design each SUI component around one job it does well. The common case should work with sensible defaults. Prioritize correct behavior, accessibility and compatibility when deciding what belongs in the library. Keep application-specific rules in the consumer and give consumers a supported way to specialize the component.

## Choosing an extension point

- **Custom content.** Let the consumer supply the part that varies. For example, a provisioning table can render a device name and status through `RowTemplate`. The table still owns row interaction and keyboard handling. [SUITable implementation](../src/Components/DataDisplay/SUITable.razor)
- **Application behavior.** Use a typed callback when the application owns a decision or responds to an action. Document when it fires and what state the component has already updated. A consumer can then compose a workflow from existing components.
- **Inherited behavior.** When a specialization needs to change one step of a shared algorithm, give it a narrow, named protected member. Use a virtual member with a working default for optional behavior. Reserve abstract members for decisions every derived type must supply. For example, a notification host supplies its capacity through `MaxVisible`; the base class handles expiry, pause on focus and cleanup. [Notification host base](../src/Components/Feedback/SUINotificationHostBase.cs) and [snackbar implementation](../src/Components/Feedback/SUISnackbarHost.razor)

## Limit a snackbar host to two messages

Define a C# component in your application and use `<CompactSnackbarHost />` in the layout where you would use `<SUISnackbarHost />`.

```csharp
using Sufficit.Blazor.UI.Components;

public sealed class CompactSnackbarHost : SUISnackbarHost
{
    protected override int MaxVisible => 2;
}
```

The host reads this positive limit when a notification arrives. With the default host, five messages can remain visible. With this override, the third message evicts the oldest. The derived component inherits the markup and close button, so users can still dismiss either remaining message. [Consumer-side regression test](../tests/Sufficit.Blazor.UI.Tests/NotificationHostInteractionTests.cs)

## Reviewing the contract

Show the default use and one realistic extension from a consumer's perspective. If the extension requires copying the component's markup, inspecting private state or relying on an internal CSS selector, identify the missing contract. Expose the smallest supported hook that solves that use case. Keep mutable implementation state private.

Document what a derived component may override, when the hook runs, whether it must call the base implementation, and which responsibilities stay with the base. Exercise the default and customized paths in tests, including keyboard, focus or disposal behavior when the extension can affect them.

Treat documented templates, callbacks and protected hooks as compatibility commitments. Preserve existing defaults when adding a hook. To replace one, introduce the new contract, migrate consumers, and retire the old member only after checking all consumer repositories and worktrees for remaining use. [Versioning and compatibility](ARCHITECTURE-RELEASE-VERSIONING-AND-TFM.md)

## Stack toasts owned by application components

Wrap the application shell in `SUIToastStack` to position its `SUIToast`
components in one scrollable viewport stack. The newest appears first.
Each producer controls visibility, progress, custom markup and dismissal
through the normal `SUIToast` parameters. The stack leaves surrounding UI
interactive and uses the SUI spacing and entrance motion.

For product layout, set `--sui-toast-stack-width` to the desktop card width
through a class on the stack. It defaults to 420 px and cards fill the
available width on compact screens. Applications that supply their own
safe-area values can set `--sui-toast-stack-safe-start`,
`--sui-toast-stack-safe-end`, `--sui-toast-stack-safe-top` and
`--sui-toast-stack-safe-bottom` on the same class. Use a single stack for a
viewport slot. The service-driven `SUIToastHost` remains available for
timed text messages with a single action.
