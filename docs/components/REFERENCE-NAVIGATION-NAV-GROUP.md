# SUINavGroup

Em navegação expandida, NavGroup renderiza um button associado por `aria-controls` ao collapse e coordena accordion entre irmãos. Em rail raiz, renderiza trigger de 48 px e flyout com menu, fechamento atrasado e exclusão mútua entre flyouts.

The placed module measures and repositions only connected flyouts, uses ResizeObserver and viewport listeners per instance and releases everyone in the layout. `Title` provides accessible name; `TitleContent` changes presentation, does not eliminate the name obligation.
