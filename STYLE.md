# Style

```csharp
Theme.SetLook(Trio.Default.Look);                                      // once, when the plugin starts
Theme.SetLook((Trio.Default with { Accent = myColor }).Look);          // same base, own accent
```

## The three colors

| Share | Color | Hex | Where |
|---|---|---|---|
| about 60% | Base | `#0C0E12` | window, title bar |
| about 30% | Surface | `#1A1F27` | cards, popups, table headers |
| about 10% or less | Accent | `#22C3A6` | what is on, selected, or the one main action |

Text, borders, buttons and hovers are mixed from Base, Surface and white in `Trio.cs`. Don't add a grey by hand: use `Theme.Colors`, or `Trio.Mix`.
The shares are about visual weight, not measured pixels.

## Rules

1. **The accent means something.** On, selected, progress, or the main button. Not titles, borders, idle icons or decoration.
2. **One `PrimaryButton` per screen.** Everything else is a normal button.
3. **Depth is a lighter shade**, not a shadow or a glow. No gradients.
4. **One card per topic**, never a card in a card. A plain list needs no card.
5. **Hierarchy comes from `Text` and `Muted`** first. Explanations are muted, values are not.
6. **Red is only for danger**, and never the only sign: the label says what happens.
7. **Rounding follows size:** window 10, card 8, popup 6, control 5. Pills only for chips and switches.
8. **Spacing in steps of 4**, more between groups than inside them.
9. **One icon set** (FontAwesome), only where it helps find something. No emoji.
10. **Write what it does.** "Skip cutscenes", not "Enhance your experience". Sentence case.

## Changing a color

- Hue is the color itself, chroma how strong it is, lightness how bright. Keep both mains on nearly the same hue with low chroma, so only the accent is colorful.
- Mixing happens in OKLab, where equal steps look equal. Plain RGB mixes turn muddy.
- Check with `Trio.Contrast`: at least 4.5 for text, 3 for icons and controls. In the default, muted text on a selected row is the tightest at 4.7.
- Avoid a red accent: it reads as `DangerButton`.
