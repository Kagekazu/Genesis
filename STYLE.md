# Style

```csharp
Theme.SetLook((Trio.Default with { Accent = myColor }).Look);
```

A plugin gets the default look without any code. The line above keeps the base and gives it its own accent.

## The three themes

Every plugin lets the user choose: **Default** (the plugin's own look), **Dalamud** (the user's Dalamud colors) or **Punish** (the Puni.sh look).

```csharp
Theme.Choice = config.Theme;      // when the plugin starts; config.Theme is a ThemeChoice

if (Widgets.ThemeRow())           // in the settings window
{
    config.Theme = Theme.Choice;
    config.Save();
}
```

Always take colors from `Theme.Colors`, never from `Trio` or `Puni`, or they won't follow the choice.

## The three colors

| Share | Color | Hex | Where |
|---|---|---|---|
| about 60% | Base | `#090E19` | window, title bar |
| about 30% | Surface | `#151E2E` | cards, popups, table headers |
| about 10% or less | Accent | `#E0B255` | what is on, selected, or the one main action |

Text, borders, buttons and hovers are mixed from Surface and ivory in `Trio.cs`. Don't add a grey by hand: use `Theme.Colors`, or `Trio.Mix`.
The shares are about visual weight, not measured pixels.

## Every plugin its own center

Reliquary is the example to follow. What makes it feel finished is not the colors but the job and stage grid: no other plugin could have it.

1. **Start with the one thing only this plugin does**, and make that the window. Not a grid of cards with an icon, a title and a switch: that is what makes a window look generated.
2. **State before settings.** Show what is going on now, then what can be changed.
3. **Click a thing, get its details below.** One main button there.
4. **Green is done, the accent is now, grey is not yet.** `Theme.Good`, `Theme.Warning` and `Theme.Danger` are the same in every plugin.

`Widgets.BlockGrid` and `Widgets.Block` are Reliquary's grid, `Widgets.Check` is a tick box for options inside a detail panel.

## Why these colors

- **Dark navy steps back, gold steps forward.** They are near opposites on the color wheel and far apart in lightness, so a little gold is enough. Gold on titles, borders and icons at once looks cheap.
- **Gold works in the grid.** It stays clear of the green for done and of the empty blocks. Silver faded into the empty ones, teal came too close to the green.
- **The two mains share one hue**, so window and cards belong together. Text is ivory instead of pure white, which ties it to the gold.
- **Plugins keep their own character.** Saucy, Tidy Chat and BOCCHI set their own accent or look; the structure is what they share.

## Rules

1. **The accent means something.** On, selected, progress, or the main button. Not titles, borders, idle icons or decoration.
2. **One `PrimaryButton` per screen.** Everything else is a normal button.
3. **Depth is a lighter shade**, not a shadow or a glow. No gradients.
4. **Cards are for details, not for layout.** Never a card in a card. A list or grid needs no card.
5. **Hierarchy comes from `Text` and `Muted`** first. Explanations are muted, values are not.
6. **Red is only for danger**, and never the only sign: the label says what happens.
7. **Rounding follows size:** window 10, card 8, popup 6, control 5. Pills only for chips and switches.
8. **Spacing in steps of 4**, more between groups than inside them.
9. **One icon set** (FontAwesome), only where it helps find something. No emoji.
10. **Write what it does.** "Skip cutscenes", not "Enhance your experience". Sentence case.

## Changing a color

- Hue is the color itself, chroma how strong it is, lightness how bright. Keep both mains on nearly the same hue with low chroma, so only the accent is colorful.
- Mixing happens in OKLab, where equal steps look equal. Plain RGB mixes turn muddy.
- Check with `Trio.Contrast`: at least 4.5 for text, 3 for icons and controls. `Default` passes everywhere.
- Hues here are OKLCH hues: red about 25, yellow 85, green 150, blue 250, purple 290.
