# Controles SUI no Genius

Genius consumes SUI by ProjectReference when there is brother checkout and by NuGet 2.x in isolated builds. Changes in consumption must preserve both paths.

- Common buttons use SUIButton; Icon-only actions use SUIIconButton.
- SUICheckbox allows an external label consisting of icon, title and description: provide stable Id to the component and use label[for] to the consumer. The selection remains in Value/ValueChanged; the external label does not replace the control.
- Native cópia/abertura Callbacks continue to belong to the consumer.
- Palette, typography and control dimensions can be connected by public tokens --sui-*. The app preserves your identity and uses the states of the library.

Follow up: sufficit/sufficit-blazor-ui#17 and sufficit/sufficit-ai-genius#624.

SUIButton respects `Style="justify-content:flex-start;text-align:start"` for labels at the beginning and `justify-content:space-between` for text with side indicator. The consumer does not need to know the internal element of the label. Wordbreakers continue to use the library's global policy.

Genius's UI, Desktop, and Mobile projects accept the same MSBuild `SufficitBlazorUIProjectPath` property. Point to an existing checkout chooses font; a nonexistent path exercises NuGet fallback. The consumption was verified with NuGet 2.2.1 and the library source. The visual correction of the alignment is in the updated source and will be included in a later publication of the package.
