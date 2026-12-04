---
target: Styling for SUIButton and SUIIconButton
total_score: 13
max_score: 20
na_heuristics: 3,5,7,9,10
p0_count: 0
p1_count: 0
timestamp: 2026-09-08T17-08-18Z
slug: src-styles-sui-buttons-css
---
# Sufficit Button Finish Proposal

Independent evaluation on two fronts: A, visual review; B, detector and navigator measurements. Target: src/styles/sui-buttons.css and the SUIButton/SUIIconButton demonstrations. Operate Mode; the display is evidence of the components, not an entire operational product. User adopted preferences: preserve orange, avoid gross or tonal look excessively pale, maintain proportions and automatic organization. No interface changes performed in this evaluation.

## Printing and specificity

The orange identifies Sufficit, but the family still has variations in shape and weight that do not correspond to the functions. The biggest gain is to standardize the finish and give clear roles to the variants. The main action can keep the orange filled and the existing gradient; the smoothness must also come from geometry, hierarchy and visual response.

## Applicable Heuristics

| Heuristics | Nota | Evidence |
| --- | --- | --- |
| 1. Status visibility | 3/4 | Counter, focus and disabled present; Outlined/Text active equals hover |
| 2. Correspondence with Real World | 3/4 | recognisable actions; icons depend on context |
| 3. Control and freedom | n/a | No reversible flow on this target |
| 4. Consistency | 2/4 | Different rays, weights and colors in comparison of equivalent buttons |
| 5. Error prevention | n/a | No actual operation |
| 6. Reconhecimento | 3/4 | Clear text; Isolated icon wins with contextual help |
| 7. Efficiency | n/a | Out of restricted visual review |
| 8. Estética/minimalismo | 2/4 | Intensity jump between Filled/Soft and geometry variation |
| 9. Error recovery | n/a | No scenario observed |
| 10. Help and documentation | n/a | Out of sight target |
| Total | 13/20 | Heuristic evaluation limited to controls, without product certification |

## What to preserve

- Proportion: text 14 px and textual icon 17,5 px in Medium/Large; 40/44 px desktop area. IconButton uses 21 px for drawing. Mobile respects 44 px.
- Automatic spacing with gap/wrap; visible focus, native disabled and feedback on the counter.
- Main color configured by the theme, with contrast verified in the observed state.

## Prioridades

1. P2 — Unify form and weight. Filled/Soft/Outlined/Text of the textual button has 10/14/8/8 px rays; IconButton is 8 px in the four variants. Outlined/Text use weight600 and Filled/Soft500, making secondary actions look heavier. Proposal: common radius equivalent to 10px in the current theme and weight500; Keep explicit circular choices. Suggested execution command: impeccable polish.
2. P2 — Define hierarchy and identity. Filled text uses orange #c2410c; the equivalent IconButton uses Default almost black, because the example does not pass Primary. Soft textual starts at12% of ink, creating large jump until filled. Proposal: Explicit primary for brand action in the example; neutral utilities; tonal background more present, initially18%, with discrete edge and dark text. Validate claro/escuro before fixing the new values. Command: impeccable colorize.
3. P2 — Complete the pressured state. Outlined/Text have the same bottom in hover and active. Proposal: Different pressure response using cor/borda/sombra and the existing transition of160ms; preserve focus by keyboard and reduced movement. Command: impeccable animate, followed by polish.

## Proposed visual recipe

| Papel | Tratamento |
| --- | --- |
| Principal | Brand Orange, existing discrete gradient, short shade |
| Secundária | Neutral surface, fine contour and text weighing 500 |
| Tonal/Soft | Orange background most present, discreet edge, dark orange text |
| Icon | Same geometry and color of the equivalent action; neutral for auxiliary tool |

The steering uses existing SUI tokens. Open Props serves as a reference for organizing radius, shadow and motion scales (https://open-props.style/), without introducing dependency or changing the brand.

## Evidence B

Desktop measures: SUIButton Medium116×40px; IconButton40×40px. Mobile390px: both with height44px. Text Soft: #f8e8e2 at rest, #f4ddd3 at hover and #f2d5ca pressed; #8c3415 text. Stable approximate contrasts6,74/6,16/5,79:1. Textal Filled: #c2410c with #fff7ed text, approximate ratio4,88:1 before darkening gradient. These data justify experiencing a more present tonal, do not dispense validation of the proposal.

CLI detector in three explicit Razor returned zero findings. Limit: there is no understanding of Razor; directory scan does not include this extension. Overlay run on two pages generated only one generic font warning per page, without evidence to change the typography. Manual reading and measurements support the above findings.

## Personalities and observations

For frequent use, equal pressure states reduce the perception of response. For beginners, the isolated icon depends on the context: tooltip and accessible name should follow ambiguous actions. For mobile use, the minimum area has already been confirmed, without defect to be corrected in this regard. Low cognitive load in individual control; do not apply form options limits to the variant demonstrative list.

The long file label is fixture of resistance and must continue exercising breakage; It's not a copy recommendation for real actions. Catches B include focus: the ring in them is not a permanent edge.

Questions dispensed by the explicit instruction of autonomy and the preferences already defined. The proposal does not alter or publish code.
