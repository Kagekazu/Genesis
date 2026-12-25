# Style

**Kage** is the one palette for every plugin. The word means shadow: two near-black colors, and violet as the only light. A plugin gets it without any code, and does not call `Theme.SetLook` or `Theme.SetAccent`.

## The three themes

Every plugin lets the user choose: **Kage** (the default) or **Dalamud** (the user's Dalamud colors). A plugin can offer a third look, or leave it out.

```csharp
Theme.Choice = config.Theme;      // when the plugin starts; config.Theme is a ThemeChoice

if (Widgets.ThemeDotsRight())     // at the top of the main window
{
    config.Theme = Theme.Choice;
    config.Save();
}
```

The choice is a row of dots at the right edge, so the settings need no theme option. Whatever shares that line must leave `Widgets.ThemeDotsWidth` free. `Widgets.ThemeDots()` draws the same dots at the cursor.

Always take colors from `Theme.Colors`, never from a palette directly, or they won't follow the choice.

## The three colors

| Share | Color | Hex | Where |
|---|---|---|---|
| about 60% | Base | `#0A0A0C` | window, title bar |
| about 30% | Surface | `#1B1B1F` | cards, popups, table headers |
| about 10% or less | Accent | `#9E73DF` | what is on, selected, or the one main action |

Text, borders, buttons and hovers are mixed from Surface and near-white in `Trio.cs`. Don't add a grey by hand: use `Theme.Colors`, or `Trio.Mix`.
The shares are about visual weight, not measured pixels.

## Every plugin its own center

What makes a plugin feel finished is not the colors but a main view that no other plugin could have.

1. **Start with the one thing only this plugin does**, and make that the window. Not a grid of cards with an icon, a title and a switch: that is what makes a window look generated.
2. **State before settings.** Show what is going on now, then what can be changed.
3. **Click a thing, get its details below.** One main button there.
4. **Misty grey with a tick is done, the accent is now, dark is not yet.** Use `done: true` on `Widgets.Block`. `Theme.Warning` and `Theme.Danger` are the same in every plugin, and only for those two things. Warning turns yellow in a look with an orange accent.

Text follows one rule, in every plugin:

| Text | For |
|---|---|
| Accent | what is on now or selected, with its row and column name |
| White | headings, values and normal buttons |
| Grey | everything else, also other row and column names |

Progress is a thin line under the text of a block, never a fill behind it.

Also shared, so don't write them again:

| Use | For |
|---|---|
| `DrawTitleBarVersion(version)` in a `ThemedWindow` | the version in the title bar |
| `Widgets.LanguageRow` | the language setting, without languages the font can't show |
| `Widgets.Tooltip` | a tooltip on the last item that wraps |
| `Widgets.TextWrapped(text, color)` | wrapped text in a color |

`Widgets.BlockGrid` and `Widgets.Block` make a grid with one row per thing and one column per stage.

An on/off setting is one of two:

| Use | For | Example |
|---|---|---|
| `Widgets.SwitchRow` | something the plugin then does by itself | Farm tomestones when you are short |
| `Widgets.CheckRow` | what is shown, or how something is done | Hide Physeos |

`Widgets.Check` is the same tick box for options next to each other.

## Why these colors

- **The mains are almost neutral.** That is what makes it a shadow, and it lets game icons keep their own colors.
- **Violet is the only light.** It is easy to tell from warning and danger, also for color-blind users. It is kept deep: a pale, glowing purple on black is the usual generated look.
- **No green for done.** It clashes with the violet. A grid full of misty grey blocks stays quiet, so the current one stands out.
- **A plugin is recognised by its center, not by its color.** The colors say who made it.

## Rules

1. **The accent means something.** On, selected, progress, or the main button. Not titles, borders, idle icons or decoration.
2. **One `PrimaryButton` per screen.** Everything else is a normal button.
3. **Depth is a lighter shade**, not a shadow or a glow. No gradients.
4. **A card is only for the details of what was clicked, or for a warning.** Settings, lists and numbers get a `Widgets.Section`: a title with a line. What is rarely needed goes in a `Widgets.FoldSection`, not under a `CollapsingHeader`. Never a card in a card, and not several under each other: one card with sections in it.
5. **Hierarchy comes from `Text` and `Muted`** first. Explanations are muted, values are not.
6. **Red is only for danger**, and never the only sign: the label says what happens.
7. **One shape: the block.** Corners are 2 everywhere, in every theme. Only the switch and the theme dots are round. No pills around text, no icon in a tile. `Widgets.Chip` is for a status on its own; in a row of a list the status is plain text. A theme only changes colors.
8. **Spacing in steps of 4**, more between groups than inside them.
9. **One icon set** (FontAwesome), only where it does a job: a menu that folds to icons, a tile, an icon button. Not in front of every row. No emoji.
10. **Write what it does.** "Skip cutscenes", not "Enhance your experience". Sentence case.

## Changing a color

- Hue is the color itself, chroma how strong it is, lightness how bright. Keep both mains almost neutral, so only the accent is colorful.
- Mixing happens in OKLab, where equal steps look equal. Plain RGB mixes turn muddy.
- Check with `Trio.Contrast`: at least 4.5 for text, 3 for icons and controls. `Kage` passes everywhere. The violet is close to the limit as text on a card, so don't make it darker.
- Hues here are OKLCH hues: red about 25, yellow 85, green 150, blue 250, purple 290.
