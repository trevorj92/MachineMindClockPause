# Machine Mind Clock Pause

BepInEx 5 Mono plugin for Machine Mind 1.5.1. Press **F8** to pause or resume the day counter and day/night cycle. **Time Paused** appears at the bottom center while the clock is paused. Change the hotkey in `BepInEx/config/trevorj92.machinemind.clockpause.cfg`.

The plugin calls the game's `DayNightManager.SetStopDayLoop(bool)` API and preserves pauses initiated by the game.

## Requirements

- Machine Mind 1.5.1
- BepInEx 5 Mono (tested against stable v5.4.23.6)
- .NET SDK

## Build

Build from this directory, supplying the game's `Managed` folder and install directory:

```powershell
dotnet build -c Release `
  -p:GameManagedDir="C:\path\to\MachineMind_Data\Managed" `
  -p:BepInExDir="C:\path\to\MachineMind"
```

Copy `bin\Release\netstandard2.1\MachineMindClockPause.dll` to `BepInEx\plugins`.
