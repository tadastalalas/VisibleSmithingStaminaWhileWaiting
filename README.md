# Visible Smithing Stamina While Waiting

A mod for Mount & Blade II: Bannerlord. Tells you when your party's smithing stamina is full again. Stamina can also recover while travelling, and waiting in town can stop by itself when it is full.

The mod stores one flag and a pending notification in the save. It can be added anytime. Before removing it, dismiss any pending round popup notification and save.

- **Download:** [Nexus Mods](https://www.nexusmods.com/mountandblade2bannerlord/mods/7561)
- **Game version:** 1.5.8
- **Required:** nothing
- **Optional:** [Mod Configuration Menu](https://www.nexusmods.com/mountandblade2bannerlord/mods/612), for changing the settings in game

## Features

All features are described on the [Nexus page](https://www.nexusmods.com/mountandblade2bannerlord/mods/7561).

## Building

Create a file `supported-game-versions.txt` one folder above this one, with the single line `v1.5.8`. Then:

```
dotnet build VisibleSmithingStaminaWhileWaiting.csproj -c Release
```

## License

MIT, see [LICENSE.txt](_Module/LICENSE.txt).
