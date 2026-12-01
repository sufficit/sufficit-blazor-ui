#!/usr/bin/env python3
"""
Purpose: generate the agent-facing documentation of Sufficit.Blazor.UI
         (llms.txt, llms-full.txt, components.json) from the generated demo
         catalog, so coding agents read the real parameters and a compiled
         example of every component instead of guessing them.
Usage:   python3 scripts/generate_agent_docs.py <output-directory>
             [--base-url https://sufficit.github.io/sufficit-blazor-ui/]
             [--catalog samples/Sufficit.Blazor.UI.Demos/catalog.json]
Last modified: 2026-12-01
"""
import argparse
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DEFAULT_CATALOG = ROOT / 'samples' / 'Sufficit.Blazor.UI.Demos' / 'catalog.json'

SETUP = '''## Setup

Package: `Sufficit.Blazor.UI` (NuGet, `net10.0`). No third-party UI framework is needed or allowed next to it.

```xml
<PackageReference Include="Sufficit.Blazor.UI" Version="2.*" />
```

```html
<link href="_content/Sufficit.Blazor.UI/sufficit-ui.css" rel="stylesheet" />
<link href="YourApp.styles.css" rel="stylesheet" />
```

```csharp
using Sufficit.Blazor.UI;

builder.Services.AddSufficitUI();
```

```razor
@using Sufficit.Blazor.UI.Components
@using Sufficit.Blazor.UI.Themes

<SUIThemeProvider>
    @Body
    <SUIDialogHost />
    <SUISnackbarHost />
    <SUIToastHost />
</SUIThemeProvider>
```

Do not add script tags: each component imports its own module.
'''

RULES = '''## Rules that prevent the usual mistakes

- Use a SUI component for every control on screen. Do not hand-write menus, dropdowns, tables or dialogs with raw HTML and page CSS.
- `ISUIDialogService`, `ISUISnackbar` and `ISUIToast` only show something when their host (`SUIDialogHost`, `SUISnackbarHost`, `SUIToastHost`) is rendered in the layout. Without it the call is logged and nothing appears.
- Icon parameters (`Icon`, `StartIcon`, `EndIcon`, `SUIIcon.Name`) take either a name known to `SUIIcon` or a `SUIIcons.*` constant. An unknown name draws a circle and logs a warning; it never fails the build.
- Every component accepts `Class`, `Style` and `AdditionalAttributes` (unmatched attributes). `UserAttributes` and `Attributes` are obsolete aliases.
- Enumerated options are typed parameters ending in `Value` (`ColorValue`, `SizeValue`, `VariantValue`, `ToneValue`) with enums such as `SUIColor`, `SUISize`, `SUIVariant`, `SUITone`.
- A Razor slot named like a void HTML element (`<Meta>`, `<Link>`, `<Input>`) breaks the parser. Use the `*Content` alias of the slot (for example `MetaContent`).
- Page-scoped CSS (`.razor.css`) does not reach inside a SUI component. Use a wrapper element of the page with `::deep`.
- Under a strict Content-Security-Policy the `style` attribute is ignored. Prefer component parameters and classes over `Style`.
- Built-in texts default to Brazilian Portuguese and are overridable through parameters.
- Cards do not lift on hover unless a consumer explicitly opts in.
'''


def load(catalog_path):
    components = json.loads(Path(catalog_path).read_text(encoding='utf-8'))
    return sorted(components, key=lambda c: (c['family'], c['name']))


def families(components):
    grouped = {}
    for component in components:
        grouped.setdefault(component['family'], []).append(component)
    return grouped


def summary(component):
    """First sentence of the most descriptive public parameter is not a
    component description, so the index line states only verifiable facts."""
    parameters = [p for p in component['parameters'] if not p['deprecated']]
    required = [p['name'] for p in parameters if p['required']]
    text = f"{len(parameters)} parameters"
    if required:
        text += f"; required: {', '.join(required)}"
    return text


def cell(value):
    # The catalog writes this marker, in Portuguese, when a parameter has no
    # explicit initializer.
    if value == 'Padrão do tipo':
        return 'type default'
    return str(value).replace('|', '\\|').replace('\n', ' ').strip()


def component_section(component):
    lines = [f"### {component['name']}", '', f"Family: {component['family']}.", '']
    parameters = [p for p in component['parameters'] if not p['deprecated']]
    if parameters:
        lines += ['| Parameter | Type | Default | Required | Description |', '|---|---|---|---|---|']
        for p in parameters:
            lines.append('| `{}` | `{}` | {} | {} | {} |'.format(
                p['name'], cell(p['type']), cell(p['default']) or '-',
                'yes' if p['required'] else 'no', cell(p['description']) or '-'))
        lines.append('')
    deprecated = [p['name'] for p in component['parameters'] if p['deprecated']]
    if deprecated:
        lines += [f"Obsolete, do not use: {', '.join(f'`{n}`' for n in deprecated)}.", '']
    lines += ['Example (compiled in CI):', '', '```razor', component['source'].rstrip(), '```', '']
    return '\n'.join(lines)


def build_index(components, base_url):
    lines = ['# Sufficit.Blazor.UI', '',
             '> Blazor component library and design system (SUI) for .NET 10: '
             f'{len(components)} components, theming through CSS custom properties, '
             'no third-party UI dependency.', '', SETUP, RULES, '## Documents', '',
             f'- [Full component reference]({base_url}llms-full.txt): every parameter and a compiled example per component',
             f'- [Component manifest]({base_url}components.json): the same data as JSON',
             f'- [Live showcase]({base_url}): rendered components', '']
    for family, members in families(components).items():
        lines += [f'## {family}', '']
        lines += [f"- `{c['name']}`: {summary(c)}" for c in members]
        lines.append('')
    return '\n'.join(lines).rstrip() + '\n'


def build_full(components):
    lines = ['# Sufficit.Blazor.UI: full component reference', '', SETUP, RULES]
    for family, members in families(components).items():
        lines += [f'## {family}', '']
        lines += [component_section(c) for c in members]
    return '\n'.join(lines).rstrip() + '\n'


def write(output, components, base_url):
    output = Path(output)
    output.mkdir(parents=True, exist_ok=True)
    (output / 'llms.txt').write_text(build_index(components, base_url), encoding='utf-8')
    (output / 'llms-full.txt').write_text(build_full(components), encoding='utf-8')
    (output / 'components.json').write_text(
        json.dumps(components, ensure_ascii=False, indent=1) + '\n', encoding='utf-8')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('output', type=Path)
    parser.add_argument('--base-url', default='https://sufficit.github.io/sufficit-blazor-ui/')
    parser.add_argument('--catalog', type=Path, default=DEFAULT_CATALOG)
    args = parser.parse_args()
    base_url = args.base_url.rstrip('/') + '/'
    components = load(args.catalog)
    write(args.output, components, base_url)
    print(f'Agent docs for {len(components)} components written to {args.output}')


if __name__ == '__main__':
    main()
