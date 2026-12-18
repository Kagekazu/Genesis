# Genesis

The shared look of Kage's Dalamud plugins: theme, window, cards and settings rows. Source only, and it needs nothing but Dalamud.

## Add it to a plugin
```
git submodule add https://github.com/Kagekazu/Genesis Genesis
```
```xml
<Compile Include="..\Genesis\*.cs" LinkBase="Genesis" />
```

- Let windows inherit `ThemedWindow` and draw in `DrawContent`.
- `Widgets.CardRow` puts cards next to each other at the same height.
- `Theme.SetAccent` changes the accent colour; gold is the default.
- `Theme.SetLook(Puni.Look)` uses the Puni.sh greys and coral, for plugins on the Puni.sh main repo.
- `Theme.SetLook(SaucyLook.Look)` uses Saucy's own purple and gold.
- `Widgets.Fit` keeps tables and other full-width controls inside a card.
- `Theme.UseDalamudTheme` takes every colour from the player's own Dalamud theme.

Design ideas from the Underlings V2 UI by Knightmore (no code copied).
