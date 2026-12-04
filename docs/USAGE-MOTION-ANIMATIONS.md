# Animations (`SUIAnimation`)

A single enum standardizes the library animations. It's `[Flags]`: Match types with `|`, or use `None` to turn it off.

| Tipo | What do you do? |
|---|---|
| `None` | No animation. |
| `Enter` | Comes up with fade and light climb. |
| `Loading` | Skeleton with brightness while loading (without the flag, the skeleton stands still). |
| `ValueChange` | Short highlight when a displayed value changes. |
| `CountUp` | Entire numbers count from pre-new value (~0,5 s). |
| `Hover` | Light lift and shadow as you pass the pointer. only when explicitly requested; outside the `Default`. |
| `EnterFade` | Input variation: only appears with fade. |
| `EnterRise` | Input change: up a few pixels. |
| `EnterZoom` | Input change: Grows from 96% to 100%. |
| `LoadingPulse` | Charging variation: the skeleton "breathes" (opacity). |
| `ValueFlash` | Change change: the card blinks in its own color. |
| `ValueGlow` | Variation of change: the number shines. |
| `Default` | `Enter`, `Loading`, `ValueChange` and `CountUp` (without `Hover`: the card does not go up when passing the mouse). |

## Variations add up

Each variation moves on a different property (opacity, displacement, scale, text brightness, color layer), so any combination touches together:

- `Enter` alone = `EnterFade | EnterRise` (the original look). `Enter | EnterZoom` = fade + ascent + zoom.
- `Loading | LoadingPulse` = glow running + breathing.
- `ValueChange` (number jump), `ValueGlow` and `ValueFlash` combine with `CountUp`.

```razor
<SUIStat Value="@Total" Label="Recebidas"
         Animation="SUIAnimation.EnterFade | SUIAnimation.EnterZoom | SUIAnimation.CountUp | SUIAnimation.ValueFlash" />
```

## Application pattern

```csharp
builder.Services.AddSufficitUI(options => options.Animations = SUIAnimation.Enter | SUIAnimation.Loading);
// ou: options.Animations = SUIAnimation.None;
```

It is registered as `SUIAnimationPolicy` (singleton). No registration, `Default`.

## Per component

```razor
<SUIStat Value="12" Label="Chamadas" Animation="SUIAnimation.None" />
<SUIStat Value="@Total" Label="Recebidas" Animation="SUIAnimation.CountUp | SUIAnimation.ValueChange" />
```

The component parameter beats the application pattern.

## Reduced movement

`prefers-reduced-motion: reduce` continues to shut down all animation and CSS transition (central policy in `sui-foundations.css`), even with flags connected. `CountUp` swaps text on the server and is not affected by the media query; for users who ask for less movement, the application can register a default without `CountUp`.

## Components that already respect

- `SUIStat` (all types).

New animated components should expose `SUIAnimation? Animation` and resolve with `SUIAnimationPolicy.Resolve(...)`.

## Delayed entrance and fading exit (`SUIPresence`)

`SUIPresence` shows its content while `Visible` is true. `ShowDelay` keeps a state that ends quickly from
flashing on screen: the content appears only if `Visible` is still true after the delay. When `Visible`
turns false the content stays rendered, fades out for the `Exit` step (`None`, `Fast` 200 ms,
`Normal` 600 ms, `Slow` 1.5 s) and then leaves the DOM, raising `OnExited`. The steps are classes, not
inline styles, so the motion survives a strict Content-Security-Policy; reduced motion turns it off.
The content still follows its parent while fading: keep the final text yourself if it would change.

```razor
<SUIPresence Visible="@_transcribing" ShowDelay="TimeSpan.FromMilliseconds(800)" Exit="SUIPresenceExit.Slow">
    <div class="my-progress-toast">Transcribing…</div>
</SUIPresence>
```

