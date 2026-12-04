# SUIFormGrid: fields and observations with automatic spacing

Use `ChildContent` for column fields and `FullWidthContent` for observations or other fields that occupy the entire width. The grid uses `Spacing` to separate all lines and also the blocks within `FullWidthContent`. The default is 4 (16px token); Zero is respected. There is no need to add margin to the consumer.

```razor
<SUIFormGrid Columns="2">
    <ChildContent>
        <SUITextField TValue="string" Label="Representante" />
        <SUITextField TValue="decimal" Label="Comissão" />
    </ChildContent>
    <FullWidthContent>
        <SUITextField TValue="string" Label="Informações adicionais" Multiline="true" />
    </FullWidthContent>
</SUIFormGrid>
```

The entire width content follows the mobile adaptation of the grid and does not reserve label lines for neighboring columns. Without the slot, the existing DOM and behavior are preserved. The consumer page should use the grid for related fields; the library does not add global margins to inputs, avoiding duplicate spaces in layouts that already have gap.

## Unmatched columns

`ColumnTemplate` receives an `grid-template-columns` (e.g. `"2fr 1fr"`) and replaces the equal division of `Columns` above `44rem`; with `StackOnMobile` the grid keeps stacking in a column. The value goes in `data-sui-style` (`--sui-form-grid-template`), applied via CSSOM to operate under strict CSP (`style-src-attr 'none'`); before the JS the grid divides the tracks into equal columns. Values outside the allow-list (`;`, keys, quotes, `url()`, functions other than `minmax`/`repeat`/`calc`/`var`/`min`/`max`/ `clamp`/`fit-content`) are ignored and the grid returns to the equal split. See [CSP strict](README.md#csp-estrita).

```razor
<SUIFormGrid ColumnTemplate="minmax(0, 2fr) minmax(0, 1fr)">…</SUIFormGrid>
```
