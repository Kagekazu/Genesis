# Style

**Kage** is the one palette for every plugin. The word means shadow: two near-black colors, and violet as the only light. A plugin gets it without any code, and does not call `Theme.SetLook` or `Theme.SetAccent`.

## The three themes

Every plugin lets the user choose: **Kage** (the default), **Dalamud** (the user's Dalamud colors) or **Punish** (the Puni.sh look: warm greys, one orange accent, as flat and quiet as Kage). Plugins on the Puni.sh main repo start with Punish. `Theme.SetPunishLook` gives a plugin its own Punish look (Saucy keeps its purple and gold), or none with `null` (Tidy Chat, which is not on the Puni.sh repo).

```csharp
Theme.Choice = config.Theme;      // when the plugin starts; config.Theme is a ThemeChoice

if (Widgets.ThemeRow())           // in the settings window
{
    config.Theme = Theme.Choice;
    config.Save();
}
```

`Widgets.ThemeDots()` is the same choice as three dots, for the right end of a tab row. Reserve `Widgets.ThemeDotsWidth` for it.

Always take colors from `Theme.Colors`, never from `Trio` or `Puni`, or they won't follow the choice.

## The three colors

| Share | Color | Hex | Where |
|---|---|---|---|
| about 60% | Base | `#0A0A0C` | window, title bar |
| about 30% | Surface | `#1B1B1F` | cards, popups, table headers |
| about 10% or less | Accent | `#9E73DF` | what is on, selected, or the one main action |

Text, borders, buttons and hovers are mixed from Surface and near-white in `Trio.cs`. Don't add a grey by hand: use `Theme.Colors`, or `Trio.Mix`.
The shares are about visual weight, not measured pixels.

## Every plugin its own center

Reliquary is the example to follow. What makes it feel finished is not the colors but the job and stage grid: no other plugin could have it.

1. **Start with the one thing only this plugin does**, and make that the window. Not a grid of cards with an icon, a title and a switch: that is what makes a window look generated.
2. **State before settings.** Show what is going on now, then what can be changed.
3. **Click a thing, get its details below.** One main button there.
4. **Misty grey with a tick is done, the accent is now, dark is not yet.** Use `done: true` on `Widgets.Block`. `Theme.Warning` and `Theme.Danger` are the same in every plugin, and only for those two things. Warning is yellow in Punish, because the accent there is orange.

Text follows one rule, in every plugin:

| Text | For |
|---|---|
| Accent | what is on now or selected, with its row and column name |
| White | headings, values and normal buttons |
| Grey | everything else, also other row and column names |

Progress is a thin line under the text of a block, never a fill behind it.

What each plugin is built around:

| Plugin | Main view | Click something to |
|---|---|---|
| Reliquary | jobs and relic stages | see the step and do it |
| QuickTransfer | which window is open, and which key | change that shortcut |
| Saucy | the GATE schedule, with every game below it | start or stop that game |
| Questionable | the quest as a path of steps | see what it is doing now |
| BOCCHI | what is up in the zone, and how far along | see where it is going |
| Tidy Chat | a preview of the chat, hidden lines crossed out | show or hide that kind of line |

`Widgets.BlockGrid` and `Widgets.Block` are Reliquary's grid, `Widgets.Check` is a tick box for options inside a detail panel.

## Why these colors

- **The mains are almost neutral.** That is what makes it a shadow, and it lets game icons keep their own colors.
- **Violet is the only light.** It is easy to tell from warning and danger, also for color-blind users. It is kept deep: a pale, glowing purple on black is the usual generated look.
- **No green for done.** It clashes with the violet. A grid full of misty grey blocks stays quiet, so the current one stands out.
- **A plugin is recognised by its center, not by its color.** The colors say who made it.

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

- Hue is the color itself, chroma how strong it is, lightness how bright. Keep both mains almost neutral, so only the accent is colorful.
- Mixing happens in OKLab, where equal steps look equal. Plain RGB mixes turn muddy.
- Check with `Trio.Contrast`: at least 4.5 for text, 3 for icons and controls. `Kage` passes everywhere. The violet is close to the limit as text on a card, so don't make it darker.
- Hues here are OKLCH hues: red about 25, yellow 85, green 150, blue 250, purple 290.
