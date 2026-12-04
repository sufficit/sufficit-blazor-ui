---
name: Sufficit.Blazor.UI
description: Visual system for the Blazor component library and showcase.
colors:
  library-primary: "#2563eb"
  library-primary-dark: "#93c5fd"
  showcase-primary: "#c2410c"
  showcase-primary-dark: "#fb923c"
  showcase-action: "#c2410c"
  showcase-action-contrast: "#fff7ed"
  preset-red: "#b91c1c"
  preset-red-dark: "#fca5a5"
  primary-soft: "color-mix(in srgb, var(--sui-color-primary) 14%, transparent)"
  secondary: "#64748b"
  surface: "#ffffff"
  surface-2: "#f1f5f9"
  surface-3: "#e2e8f0"
  text-primary: "#0f172a"
  text-secondary: "#475569"
  text-disabled: "#94a3b8"
  border: "#e2e8f0"
  border-strong: "#cbd5e1"
  info: "#0369a1"
  success: "#166534"
  warning: "#92400e"
  error: "#b91c1c"
  dark-surface: "#0f172a"
  dark-surface-2: "#1e293b"
  dark-surface-3: "#334155"
  dark-text-primary: "#f1f5f9"
  dark-text-secondary: "#cbd5e1"
  dark-secondary: "#cbd5e1"
  dark-secondary-contrast: "#0f172a"
  dark-border: "#334155"
  dark-border-strong: "#64748b"
  dark-info: "#7dd3fc"
  dark-success: "#4ade80"
  dark-warning: "#fbbf24"
  dark-error: "#fca5a5"
typography:
  body:
    fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, Arial, sans-serif'
    fontSize: "15px"
    lineHeight: 1.6
  display:
    fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, Arial, sans-serif'
    fontSize: "clamp(2rem, 3.1vw, 3rem)"
    fontWeight: 700
    lineHeight: 1.13
    letterSpacing: "-.035em"
  headline:
    fontSize: "1.35rem"
    lineHeight: 1.3
    letterSpacing: "-.02em"
  label:
    fontSize: ".78rem"
    fontWeight: 600
  mono:
    fontFamily: 'ui-monospace, SFMono-Regular, "SF Mono", Menlo, Consolas, monospace'
    fontSize: ".8rem"
    lineHeight: 1.75
  library-display:
    fontSize: "clamp(1.55rem, 2.2vw, 2.25rem)"
    lineHeight: 1.2
    letterSpacing: "-.025em"
  library-headline:
    fontSize: "1.28rem"
    lineHeight: 1.2
  library-body:
    fontSize: ".875rem"
    lineHeight: 1.45
  library-label:
    fontSize: ".75rem"
    lineHeight: 1.2
rounded:
  sm: "4px"
  default: "8px"
  lg: "14px"
  full: "9999px"
  showcase-control: "6px"
  showcase-panel: "12px"
spacing:
  space-1: "4px"
  space-2: "8px"
  space-3: "12px"
  space-4: "16px"
  space-5: "24px"
  space-6: "32px"
components:
  button-primary:
    backgroundColor: "{colors.showcase-action}"
    textColor: "{colors.showcase-action-contrast}"
    rounded: "10px"
    padding: "4px 14px"
    height: "40px"
    fontSize: "14px"
    fontWeight: 500
    iconSize: "17.5px"
  button-outlined:
    backgroundColor: "transparent"
    textColor: "{colors.showcase-primary}"
    rounded: "10px"
    padding: "0 14px"
    height: "40px"
  button-text:
    backgroundColor: "transparent"
    textColor: "{colors.showcase-primary}"
    rounded: "10px"
    padding: "0 14px"
    height: "40px"
  input:
    backgroundColor: "{colors.surface}"
    textColor: "{colors.text-primary}"
    rounded: "{rounded.default}"
    padding: "0 12px"
    height: "40px"
  card:
    backgroundColor: "{colors.surface}"
    rounded: "{rounded.lg}"
    padding: "{spacing.space-4}"
  chip:
    backgroundColor: "{colors.surface-2}"
    textColor: "{colors.text-primary}"
    rounded: "{rounded.full}"
    padding: "0 12px"
    height: "32px"
  navigation-active:
    backgroundColor: "{colors.primary-soft}"
    textColor: "{colors.text-primary}"
    rounded: "5px"
    padding: ".4rem .65rem"
---

# Design System: Sufficit.Blazor.UI

## Overview

**Creative North Star: "Component database"**

Inferred description of the implementation, without representing a new brand decision approved by the user: a sober, readable and operational documentation interface, in which the controls themselves demonstrate the system. Hot accents score actions and navigation; neutral surfaces, thin partitions and strong titles organize the content.

This document records the system present in the library and window code. The library keeps the default theme blue. The showcase applies a proper amber theme and offers blue and red presets, light, dark and system modes, and comfortable and compact densities. The components tokens on the frontmatter represent the clear and comfortable amber window; `library` or `dark` prefix tokens explicitly identify other contexts. The editorial composition of the showcase is not an obligation for consumer applications.

The preset opt-in `LinearInspiredLight`/`LinearInspiredDark` offers another direction for consumer applications: soft separators, neutral surfaces, contained shadow, and field focus as 2 px contour visuals without external halo. The filled action retains its own color and contrast. The [contract theme](docs/DESIGN-THEMES-LINEAR-INSPIRED.md) records values, reference and use; It does not change the library pattern or the display presets.

**Key Characteristics:**

- System typography, no dependency on external sources.
- Contrast and hierarchy by color, weight and spacing.
- Real examples accompanied by code and API contract.
- Global theme shared by interface, components and portals.

Implementing normative sources: `src/Themes/SUIPalette.cs`, `SUITheme.cs`, `SUILayout.cs`, `SUITypography.cs`, `SUIThemeProvider.razor`, `src/wwwroot/styles/`, `samples/Sufficit.Blazor.UI.Showcase/ShowcaseTheme.cs` and `wwwroot/showcase.css`. Background: `PRODUCT.md` and `.impeccable/DIRECTION.md`. The descriptive names below are inferred documentation from these sources.

## Colors

### Primary

The blue library is the fallback configuration, preserved for existing consumers. The burned amber of the showcase marks links, focus and identity. The filled action uses `showcase-action` with its own contrast; this allows to keep text readable even when the accent of dark mode becomes brighter.

The blue preset uses the same claro/escuro primary from the library. Red uses `preset-red` and `preset-red-dark`. In blue and red presets, filled action accompanies the primary; in amber, the surface of the action remains stable in both modes. Contrast about primary is white in the light and `text-primary` of the light theme in the dark. Semantic contrasts follow the same alternation; amber action has its specific contrast.

### Secondary

The edge of a form control (field, selection, marking box, choice card) uses `--sui-control-border`, derived in CSS from `border-strong` and `text-primary` (60/40 in the light, 80/20 in the dark) to reach 3:1 against the surface on any consumer palette (WCAG 1.4.11). `border-strong` remains the dividing tone of tables, panels and notices; a consumer can fix `--sui-control-border` on the CSS itself.

The blue grey `secondary` offers secondary emphasis on the light. In the dark, `dark-secondary` and its own contrast preserve the reading of secondary actions. Information, success, warning and error have their own semantic roles and clear variants for dark surfaces. Brand red and error may share a value, but they remain tokens with distinct responsibilities.

### Neutral

White surface, cold back planes and almost black blue text support the clear mode. In the dark, the plans pass to deep blue and the text becomes clear. The edges follow the corresponding plane. Auxiliary text uses `text-secondary`; the minor importance does not imply using disabled token. The selection and active navigation employ accent and smooth mix, respectively.

**The Global Theme Rule.** Consume `--sui-*` variables on new surfaces. `SUIThemeProvider` publishes values in `:root` and `.sui-root[data-sui-theme]`, including `color-scheme`; portals linked to the body receive the same palette. The current contract is global: nested providers do not constitute isolated local themes. The clara/escura comparison uses documents in separate iframes to get real isolation.

## Typography

The main family of system serves titles, body and controls in the standard preset. The editor allows you to choose system family, Georgia or monospaced; this demo option does not change the library pattern. Code uses the monospaced family of the frontmatter; library labels can use `FontFamilyLabel`, whose default references the main family.

In the showcase, the main title is responsive (`display`) and passes to fixed size from 2.15rem to 640px. Section titles use `headline`; smaller subtitles use 1rem. Text run uses `body`, with reading limited to 70ch; introductions use 1.05rem and 62ch limit. Navigation labels use .8rem, while block code uses `mono` and inline code uses .85em.

The library has its own semantic scale, partially represented by `library-*` tokens, and preserves the historical scale h1–h6. Do not apply the display security scale globally to the components. Buttons use .875rem and weight 500; the support text of the fields uses .75rem and italics, and errors use weight 600.

## Layout

The display uses fixed header during scrolling (76px), side navigation (260px) and grid document. The set has a maximum width of 1600px, and the document is limited to 1200px, with vertical breath of 3.5rem and horizontal responsive between 1.5rem and 5rem. The side rolls independently and occupies the available height below the header.

Up to 900px, the side drops to 220px; index groups and theme editor move to a column. Up to 640px, header and navigation enter the stream, the side occupies the top with maximum height of 16rem and the detailed groups appear during the search. Content receives 2rem by 1rem; the index is in one column, and color samples are in two. Code and API tables keep scrolling themselves. The parameter table preserves minimum width of 760px, including on mobile, within the keyboard-accessible scroll container. The comparison of themes goes from two columns to one up to 700px.

The library's rhythm uses the `space-1` scale to `space-6`. Average controls have 36px by default in the library, 40px in the comfortable window and 32px in the compact. Buttons and fields receive target of at least 44px in thick hand or width up to 599.98px. Up to 599.98px, the dialogs (modal screens that open to the center, `SUIDialogHost`) occupy the full screen on `--sui-overlay-compact-background`, which the product uses for a smooth theme background. Context menus and other popovers remain anchored as balloons. Mobile window navigation also uses 44px. Compact density does not eliminate these touch adjustments.

## Elevation & Depth

The showcase organizes plans mainly with surface color and 1px edges. Previews and documentary blocks do not receive decorative shade. The library offers three shade levels for high cards and elements, in addition to the shadowless option; exact values are in the sidecar extensions.

Overlays use `Overlay` of the palette, distinguished for light and dark. Field focus combines primary edge with soft ring (3px). General visible focus uses 2px contour with 3px remote; SUI buttons use 2px remote.

## Shapes

Discreetly rounded corners characterize the controls. The library uses small, standard, large, circular rays according to the frontmatter. SUI cards use the big radius; display panels use `showcase-panel`. Action links, search and window code blocks use `showcase-control`. Theme header and editor selectors use SUISelect and its tokens, including in the open menu. Chips are capsules. Borders delimit states and groupings without requiring shadow.

## Components

### Buttons

Filled buttons communicate the main action; outlined and text keep the accent color in smaller degrees of emphasis. Filled darken its surface with mixing of 94% da cor original no hover e 88% in active state. Outlined and text receive mixing from accent to 8% no hover e 14% while pressing. Soft uses tonal background 18%, 22% no hover e 26% by pressing, text derived from accent and discrete border to 20%. All variants, including IconButton without Edge, use radius 1,25×base e peso 500. Disabled have opacity .55 and unavailable cursor. Color, border and shadow transitions use the standard token; the preference for reduced motion removes the transition of these buttons.

### Inputs / Fields

SUI fields use base surface, strong edge, standard radius and horizontal `space-3` fill. The focus highlights edge and ring; invalid status uses error border and text message. Disabled use secondary surface and disabled text. The native search field follows the specific rules of the display, including minimum height of 44px. The header organizes the label and SUISelect horizontally; editor selectors follow the library field layout. Do not assume that every entry is exactly the height of the medium token.

### Cards / Containers

SUI cards have base surface, edge and spacing `space-4`; header, content and actions slots take up spacing when present. Previews of the display have upper caption separated by edge and content with 2rem of breath, reduced in the mobile. The opening form uses secondary surface to distinguish the operable area. The theme editor sample follows the height of the content itself, aligned to the top; the control column does not stretch the sample.

### Chips

Neutral chips use secondary surface, main text, and circular format. The default height is 32px and the small is 24px. Semantic variables combine state text with tonal background to 16%. Variants outlined and text remove fillout. Actionable chips maintain visible focus; removal is a control of its own.

### Navigation

Side navigation uses compact labels grouped by family. Hover changes the surface and text; current item combines soft primary background and weight 650, with `aria-current`. The search has a visible label. On mobile, the general shortcuts remain above the document and the search reveals the corresponding families.

### Tabs and status controls

`SUITabs.Vertical` has a list and grid panel, with a side column of 140–180px; the horizontal orientation keeps the track rollable. Vertical selection uses soft background and initial edge, while horizontal uses underlined. Arrows follow orientation and Home/End reach extremes. When changing the horizontal selection, the track reveals the active tab without moving the page. Switch focus bypasses complete control when your internal input gets visible focus. Closed compact drawer becomes inert, avoiding focus on hidden controls.

### Demonstration, code and themes

Each page combines real preview, expandable Razor code, copy action and parameter table. The code area has secondary background and maximum height of 24rem, with scrolling. The playground allows you to adjust the button, icon button, chip and tabs and copy the corresponding Razor configuration. Copy code and export theme use generated content, including the Razor expressions of icons.

The editor combines presets, appearance, density, typographical family, text size, spacing unit, sucesso/erro semantic rays and colors. The fillable sample retains its values by changing appearance. Invalid colors receive a message next to the field. The verification presents contrast ratios for defined opaque pairs, not a whole screen certification. Light and dark previews are in isolated iframes; each document includes its provider and hosts. C# export represents the current appearance.

The operational composition demonstrates search, selection, tabs, editing and feedback using fictitious data. Fields display their own validation; the pending changes bar appears only when there is a difference in relation to the saved value. Saving and canceling end this state. The documentation identifies the assembly information version of the library and distinguishes local development builds. These patterns belong to the window; consumer applications maintain their own flows and data.

## Do's and Don'ts

### Do:

- **Do** use theme tokens for colors and controls, maintaining consistent interface and portals.
- **Do** preserve the difference between primary accent and filled action surface.
- **Do** show focus, textual error and states disabled in real examples.
- **Do** keep code and tables accessible by keyboard and with local scrolling.
- **Do** respect the rules of touch and movement reduced by varying density.

### Don't:

- **Don't** replace the blue library pattern with the window-specific amber.
- **Don't** treat preset tokens as fixed colors for all modes.
- **Don't** present nested providers as local theme isolation.
- **Don't** use disabled text to reduce the emphasis of readable instructions.
- **Don't** transform document composition or inferred descriptions into approved brand rules.

### Button ratio

Large increases target and internal spacing, maintaining medium typography. in the display preset: Small 28 px, Medium 40 px and Large 44 px; 12/14/14 px text and automatic icon 15/17,5/17,5 px. In touch, minimum target of 44 px prevails. IconSizeExplicit Value in SUIButton remains independent. IconButton limits the design to 1,5em; the scale of the isolated SUIIcon remains available.

Filled maintains opaque filling with discrete gradient, 500 weight, 1,25×base radius, short shadow and edge derived from action and its contrast. The orange in the window does not replace the colours of consumers. Soft continues as a separate tonal option, with more presence. The playground uses Primary explicitly in IconButton to create item; the API neutral pattern remains available.

### Identity and composition of actions

The filled keeps the window identity orange (`#c2410c`), with discrete vertical gradient of the color itself until a black overlap of 6,67%. Hover/active conserves gradient and contrast is verified at both extremes. Other brands follow his tokens.

Action sets use `SUIStack Row Wrap`, which keeps gap when breaking lines. An external stack separates related groups: the SUIButton demo uses Spacing=4 between groups and the default gap within the line. Do not add global margins to buttons or item compensations.
