# Visual hierarchy: in which order the screen is read

A screen is not read — it is **varrida**, and only then read in parts. Whoever designs chooses the order of this scan or lets it happen alone; there is no third option. When no one chooses, the eye takes what is bigger, darker or more isolated, and that hardly ever coincides with what matters.

This document is the visual system rule on this. It goes for every consumer of the SUI, not for a specific screen.

## The question that every panel needs to answer

> If the person looks for two seconds and leaves, what does it take?

If the answer is "depend", the panel still has no hierarchy.

## The reading papers

Each piece of text from a panel meets **um** paper. The paper decides the size, weight and position — not the taste of the one who wrote it.

| # | Purpose | O que responde | Forma |
| --- | --- | --- | --- |
| 1 | **Resposta** | "What's this?" | Largest of all, weight 600 (size separates, not weight). ♪ Alone on top ♪ |
| 2 | **Panel Title** | "What's this card about?" | `h6`, peso 600 |
| 3 | **Section Title** | "Where am I inside the card?" | **Minor of All**, 700, high box, spaced |
| 4 | **Rótulo** | "What is this field?" | Small, secondary color |
| 5 | **Valor** | "What's the answer?" | Larger than label, primary color |
| 6 | **Consequence** | "What happens if I click?" | **Block with frame and icon**, pasted in action |
| 7 | **Dica** | "How does this work?" | The smallest of the body, secondary color |
| 8 | **Limite** | "What does it NOT do?" | Backwards with neutral sidebar |

The section title being the **menor**usually sounds wrong and is not: it is street sign. Board exists to be**achada** for whom you are looking for, not read by who you are going through. Content size section title competes with content.

## The four rules

### 1. Color does not create hierarchy

Color **distinguish** two things that the eye has already found. She doesn't decide which one to find first.

An important orange-painted warning, the same size and in the same position as a neutral tip, is not a warning: it is two tips, one of them colored. And for those who don't distinguish the tones — 1 in each 12 men — it's not even that.

**Promotion is by shape:** frame, background, icon, insulation, position. The color enters last, confirming what the form has already said.

Corollary: Within a promoted block, the **text is in the normal color**. It's the frame that signals. Painting the text together does not add a sign and even worsens the reading contrast.

### 2. Minimum perceptible ratio

13px versus 14px is a difference that exists in the ruler and not in the perception. For two roles to separate without the person having to compare them side by side, the reason must be **About 1,25×** — and size alone is not enough if the smaller paper is heavier: weight and size have to point to the same side.

A scale of four sizes between 12 and 15px is not a scale — it is noise with decimal places. Less steps, farther away.

### 3. Shortness is what gives meaning

If every tip turns block with frame, no block means anything. The criterion has to be stated in a sentence, and the same sentence applies for all application:

> Wins frame what **interrupts the work** from who you are reading — restarts,
> Drop the session, erase it, snake.

The rest of you keep tipping. A panel with five controls and a single promoted block communicates more than one with five blocks.

### 4. Distance means kinship.

The eye gathers by what is near. Uniform spacing between everything destroys any grouping: the explanation of a control is as close to the next control as the control itself, and the person has no way of knowing who it belongs to.

Practical rule on very separate steps:

- inside a field (label, control, hint of it): **4px**
- between fields of the same subject: **12px**
- between subjects: **24px + a line**

What you report is **Difference** between distances, not the absolute value.

## Position: The consequence remains with the decision

A consequence warning placed at the top of the group is read **before the decision exists** — the person is still understanding the field. When she finally clicks, the warning is out of her working memory.

Correct order within an adjustment group:

```
título da seção     ← onde estou
rótulo + controle   ← o que estou mudando
dica                ← contexto, se precisar
consequência        ← o que vai acontecer   (colado no botão)
botão               ← a ação
```

## Anatomy of a field

A form field has three texts and is where the hierarchy error is most repeated — including in this system, up to 2026-08-31:

```css
.sui-field__label  { font-size: var(--sui-fs-caption); color: var(--sui-text-secondary); }
.sui-field__helper { font-size: var(--sui-fs-caption); color: var(--sui-text-secondary); }
```

Label and tip **identics**, separated only by weight, and the uniform `gap` would put the two at the same distance from the control — one above, another below. The result is a symmetrical frame: both call it the same and those who read do not know where to begin. Worse, the **value** — the only thing the person went there for — was the smallest difference of all (14px versus 12px).

The right order inside the box:

| Papel | Weight in the box | Como |
| --- | --- | --- |
| **Valor** | domina | `--sui-fs-field`, weight 500, color **primary** — the label is secondary |
| **Rótulo** | identifica | `--sui-fs-caption`, weight 500, secondary, box **basa** |
| **Dica** | opcional | 92% of `--sui-fs-caption`, **italic**, secondary, close to control and backward to text margin |

Two decisions that are often tempted and wrong:

- **Clear the tip to lower it.** Support text has contrast flooring (4,5:1). Contrast is accessibility, not a hierarchy lever — who lowers it around ends up with an illegible and yet symmetrical tip.
- **Increase the label to differentiate it from the tip.** Then it starts competing with the value. The label is not the content; He's the question whose answer is the value.
- **Leave the label bold.** This is what held this system even after the value grew: an 12px label in 600 weight next to a 15px value in 400 weight continues reading as the strongest element, and the field remains tied. The weight of the label needs to be ABAIXO of the weight of the value — it is already found by the position, just above the control.

### No pair separates by a single axis

There are three texts, so **three pairs**, and each pair needs its own differentiator. Fixing one pair moving on one shared axis breaks the other -- that's what happened here, twice in a row:

1. the label was bold to distinguish itself from the hint, and with this it won the value;
2. I took the boldness off the label, the value went on to win — and the label became practically the same thing as the tip.

The output is to give each pair a different axis:

| Par | What separates them |
| --- | --- |
| value × label | **size**(16px × 11px) and**species** (phrase × label) |
| label × tip | **box**(high × low),**size**and**alignment** (the tip backs) |
| valor × dica | size, species, alignment — the three |

### Species wins ink

The attempt that failed before this was to separate label and hint only by color. It didn't work, and the reason is already in the 1 rule: **two texts of the same size, in the same alignment and at the same rhythm are the same type of object** — painting them of different tones produces the same dyed object, not two objects.

What changes the species:

- **italics** → turns annotation; the eye classifies it as a comment before decoding, and the change is of letter shape, not of volume;
- **recuo** → comes out of the sibling's margin and belongs to the upper block;
- **moldura** → the case of the consequence, above.

Only after the species is decided is that color and weight adjust the volume.

#### High Box is the wrong tool here

It was tried and disapproved in 2026-08-31: the label in `text-transform: uppercase` solved the distinction and created two major problems — "it is disproportionate, as if it were screaming". High box works on **section caption**, which is short and serves as a board; on a field label, which is usually a long phrase with parentheses, it destroys the contour of words and becomes noise.

Rule: High box only where the text is short and the paper is to signal position, never where the text is read as phrase.

Marking the TIP costs less than shouting the label — the item you need to move away is the lowest priority, not the middle one.

### The system rule is only valid if the screen uses the component

The most expensive error of this sequence was not design: the italics entered the `.sui-field__helper` and **did not appear anywhere**, because the screen wrote the hint by hand, on a `<span>` with its own class, next to the field — instead of passing it on `HelperText`.

Every time a screen reimplements a piece of anatomy that the component already has, it comes out of the scope of the design system: the rule comes into existence in two places, one of them gets no correction, and the symptom is exactly this — to mess with the system and not to see difference.

Before concluding that a "didn't work" rule, check if the rendered HTML is even that of the component. `HelperText`/`ErrorText` exists for this.

## Art generated (`SUIArtwork`)

Art is the only place where the SUI allows decorative wealth, and so it follows the 3 rule (scars) to the letter:

- **One per screen**, featured area only: hero, login, TV panel.
- **Never behind ran text.** The quiet side (`Calm`) is under the text; The drawing lives on the opposite side. Art Card uses `SUIVariant.Glass`.
- **A highlight color**, the leading line in `--sui-primary`. The rest uses the container's text color in low opacity.
- If the art dispute attention with the answer (1 paper), it comes out.

## Anti-standards

| Antistandard | ♪ 'Cause it fails ♪ |
| --- | --- |
| Colorful warning only | Invisible in scanning; nonexistent for colorblinds |
| Label and tip equals surrounding the input | Symmetric frame: nothing commands, and the value gets squeezed |
| All in bold | If everything is promoted, nothing is |
| Title of large section | It's up to the content he should just label |
| Uniform spacing | Prevents grouping; the hint seems to belong to the bottom field |
| Consequence on top of the group | Read too soon, forgotten at click time |
| Four sizes between 12 and 15px | No step is noticeable |

## Verification

Two checks that take almost everything, and none of them need a tool:

1. **Tighten your eyes** (or blur the screenshot). What remains legible is what a person sees in the first two seconds. If it's the wrong thing, the hierarchy is reversed.
2. **Convert to grayscale.** Everything that was only distinguished by color disappears. What's missing needs shape, not tone.

## No SUI

- `SUIAlert` with `ToneValue` and `Icon` is the vehicle ready for weight consequence; for warnings embedded in a group of fields, a block with sidebar, weaned background and icon fulfills the same paper with less visual weight.
- `SUITone.Warning` signals interruption; `SUITone.Danger`, loss.
- `--sui-fs-*` tokens already form a scale. The common error is not the lack of tokens: it is to use four of them neighbors in the same block.

## Auxiliary text shared contract

TextField (including Multiline), Select, Autocomplete, NumericField and DateField use `.sui-field__helper` in `src/styles/sui-foundations.css`. Do not create exceptions by field type in CSS isolation: the pattern should evolve together. The helper uses 92% token caption (11,04px in default theme), top margin zero and field gap (`--sui-space-1`, 4px). Color, italics, indentation and association `aria-describedby` remain common. Error messages have their own rule.

The application can customize all helpers in a single rule loaded after the SUI, without changing the library, or restricting the rule to the Class of a field:

```css
.meu-formulario .sui-field__helper {
  font-size: 14px;
  margin-top: 6px; /* soma-se ao gap do campo */
}
```

To modify the theme tokens, `--sui-fs-caption` controls the scale and `--sui-space-1` controls the shared field gap (including the label). Differences in switch composition and errors are not input gaps.
