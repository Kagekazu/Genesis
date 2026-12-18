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
- `Theme.SetAccent` changes the accent colour; gold is the default.
- `Theme.UseDalamudTheme` takes every colour from the player's own Dalamud theme.

Design ideas from the Underlings V2 UI by Knightmore (no code copied).
