# ControllerFix

ControllerFix is a C# WinUI 3 desktop app for testing Xbox/XInput controllers, tuning stick deadzones, masking stick drift, testing vibration motors, and running a global ViGEm + HidHide correction workflow.

## Screenshots

### Tester

![Controller tester](docs/screenshots/tester.png)

### Deadzone

![Deadzone editor](docs/screenshots/deadzone.png)

### Global Fix

![Global fix](docs/screenshots/global-fix.png)

### Vibration

![Vibration tests](docs/screenshots/vibration.png)

## Features

- WinUI 3 UI only, no WPF, WinForms, Avalonia, or MAUI.
- Xbox controller visualizer with live button, trigger, D-pad, and stick state.
- Separate left and right stick deadzone settings.
- Center-lock filtering for stick drift that does not return cleanly to zero.
- Auto-calibration for resting stick drift.
- Local vibration tests for body motors and trigger impulse motors where supported.
- Global correction mode using ViGEmBus and HidHide.
- Polish and English UI with first-run language detection from the system UI culture.

## Build

```powershell
dotnet restore
dotnet build ControllerFix.sln -p:Platform=x64
dotnet test ControllerFix.sln -p:Platform=x64
```

## Release Build

```powershell
dotnet build src\ControllerFix.App\ControllerFix.App.csproj -c Release -p:Platform=x64 -r win-x64 -p:PublishTrimmed=false -p:PublishReadyToRun=false
```

For a runnable unpackaged WinUI 3 build, copy the full output folder from:

```text
src\ControllerFix.App\bin\x64\Release\net10.0-windows10.0.19041.0\win-x64
```

The app needs the generated `.pri` and `.xbf` files next to the executable.

## Global Fix

Global Fix requires:

- ViGEmBus for the virtual Xbox 360 controller.
- HidHide for hiding the physical controller from games.

The app can download matching installers from GitHub releases and start them through UAC. Windows may require administrator approval and, depending on the driver installer, a restart.

When Global Fix is enabled, ControllerFix creates a virtual Xbox 360 controller, applies the active deadzone profile, adds the app process to HidHide's allow list, hides the selected physical controller, and removes only the entries it added when the session stops.

## Asset Attribution

The controller visualizer uses `Xbox_Controller.svg` from Wikimedia Commons, CC0, by Jishenaz:

https://commons.wikimedia.org/wiki/File:Xbox_Controller.svg
