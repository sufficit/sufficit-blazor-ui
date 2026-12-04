# Labeled fields and actions in the same bar

The label is part of the field wrapper. Centering a button in relation to this wrapper leaves the button above the center of the input. Use existing composition:

```razor
<SUIStack Row Wrap AlignItems="End" Spacing="3">
    <div style="flex:1 1 16rem;min-width:0">
        <SUITextField TValue="string" Label="Buscar" @bind-Value="search" />
    </div>
    <SUIButton VariantValue="SUIVariant.Outlined" OnClick="Apply">Aplicar</SUIButton>
</SUIStack>
```

Maintain field and action at the same control size. `Wrap` allows another line when there is no space; `min-width:0` allows content to respect your container. The executable example is in `SUIStackExample`; the fixture `/fixtures/field-actions` tests base aligned, break, immediate filter and action.

This pattern serves ajuda/erro without messages under the fields. In forms with these messages, use `SUIFormGrid` and a group of actions after the grid: the wrapper base starts to include the message and no longer represents the input base.

Consumer learning Identity/Fleet: generic classes of toolbar can overwrite the local grid in the cascade; CSS isolated from the parent does not automatically style the root of a child component. Prefer the `AlignItems` API to internal selectors and check out the published version, including attributes that can be forwarded to HTML without the component really implementing the functionality.
