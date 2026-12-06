# NoSleep

A tiny Windows tray app that presses **F15** once a minute so your PC doesn't go to sleep, turn off the screen, or show you as "away".

F15 isn't on most keyboards and apps almost never react to it, but Windows still counts it as user input and resets the idle timer.

## Features

- Runs in the system tray only. No window, no taskbar button.
- Presses F15 every 60 seconds.
- **Start with Windows** option in the tray menu (adds the app to `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`).
- Only one copy can run at a time.

## Usage

Requires the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64). If it isn't installed, Windows offers to download it the first time you run the app.

1. Run `NoSleep.exe`. An icon appears in the system tray.
2. Right-click the icon:
   - **Start with Windows**: turn auto-start at login on or off.
   - **Exit**: quit the app.

If you move the exe after turning on **Start with Windows**, turn the option off and on again so the new path is saved.

## Build

Requires Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
dotnet build
```

To publish a single small exe (the target PC needs the .NET 10 Desktop Runtime):

```powershell
dotnet publish NoSleep/NoSleep.csproj -p:PublishProfile=FolderProfile
```

The exe ends up in `NoSleep/bin/Release/net10.0-windows/publish/win-x64/`.

## Limitations

- **Locked screen:** after you lock the PC (Win+L), the simulated key press can't reach the lock screen, so Windows may still sleep based on your power settings.
- **Elevated windows:** when a window running as administrator (Task Manager, an admin terminal, ...) is in front, Windows may block the simulated key press.

## License

[MIT](LICENSE)
