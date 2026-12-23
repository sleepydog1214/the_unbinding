# Run Chapter 1 pre-alpha

The Sky-Port Escape plays Scenes 1 through 5 on the Chapter 1 greybox. Locking the Scene 5 distress beacon starts Chapter 2. Direct Chapter 2 launch is in [chapter-02-run.md](chapter-02-run.md).

## What you need

- [Godot 4.8 .NET](https://godotengine.org/download) — the **.NET / C#** editor, not the GDScript-only build
- [.NET 10 SDK](https://dotnet.microsoft.com/download) or later, 64-bit
- [JetBrains Rider](https://www.jetbrains.com/rider/) 2024.2 or later, if you want to edit C#

Confirm the SDK:

```bash
dotnet --list-sdks
```

You should see a `10.0.x` entry.

## Open in Godot 4.8 .NET

1. Launch the **Godot 4.8 .NET** editor.
2. Choose **Import**, then select the folder that contains `project.godot`. If the project is already listed, open it.
3. If prompted, let Godot build the C# solution. You can also use **Project → Tools → C# → Build Project**.
4. Press **Play** (F5). The main scene is `scenes/chapter_01/sky_port_greybox.tscn`.

From a terminal, after the C# project has been built once:

```bash
dotnet build TheUnbinding.sln
godot --path .
```

Use the Godot 4.8 .NET executable name for your install (`godot`, `godot-mono`, or the downloaded editor binary).

## Open in JetBrains Rider

1. Open `TheUnbinding.sln` in Rider.
2. In Godot: **Editor → Editor Settings → Dotnet → Editor → External Editor**, then choose **JetBrains Rider**.
3. In Rider, set the MSBuild version to **.NET Core** / the installed .NET 10 SDK.
4. Build the solution (`Build → Build Solution`, or `dotnet build TheUnbinding.sln`).
5. Run the game from Godot with **Play**, or attach Rider’s debugger to the Godot editor process.

Keep Godot open on this project while you edit C# in Rider so the editor can reload assemblies.

The shared Rider **Play The Unbinding** configuration builds the solution and launches the game. Choose **Run** to play or **Debug** to debug C# code; choose **Godot Editor** to open the editor. On a fresh checkout, import the project in Godot once and let the initial import finish first. Both configurations use the Godot executable path in `Properties/launchSettings.json`; update it there if Godot 4.8 .NET is installed elsewhere.

First open generates `.godot/` locally. That folder is gitignored.

## Run the Windows build

The Windows package is a zip. It is **not** stored in git, because the binaries are large.

1. Download [TheUnbinding-chapter1-prealpha-windows.zip](https://github.com/sleepydog1214/the_unbinding/releases/download/chapter-1-prealpha/TheUnbinding-chapter1-prealpha-windows.zip) from the [Chapter 1 pre-alpha release](https://github.com/sleepydog1214/the_unbinding/releases/tag/chapter-1-prealpha).
2. Extract the zip to a folder on the PC.
3. Keep `TheUnbinding.exe` next to the `data_TheUnbinding_windows_x86_64` folder and the other exported files.
4. Double-click `TheUnbinding.exe`. The game opens in a 1280×720 window.

The export is self-contained. Tom does not need Godot or the .NET SDK to play the Windows build.

If the zip is missing, play from the Godot editor using the steps above.

## Export a Windows build yourself

1. Install **Godot 4.8 .NET** export templates: **Editor → Manage Export Templates**.
2. Open this project in the Godot 4.8 .NET editor.
3. Use **Project → Export**, choose **Windows Desktop**, and export to `build/windows/TheUnbinding.exe`.

From a terminal, with the Godot 4.8 .NET editor on your PATH:

```bash
dotnet build TheUnbinding.sln
godot --headless --path . --export-release "Windows Desktop" build/windows/TheUnbinding.exe
```

`export_presets.cfg` is in the repository. `export_credentials.cfg` stays local and gitignored.

## Automated verify runs

Each scene director has a built-in verify mode that plays the chapter by itself and quits with an exit code. Turn it on with environment variables, then launch the game headless:

```bash
dotnet build TheUnbinding.sln
UNBINDING_VERIFY_SCENE3=1 godot --headless --path .
echo $?
```

`UNBINDING_VERIFY_SCENEn=1` plays Scenes 1 through *n* and stops after Scene *n*. Exit code `0` means every beat happened, `1` means a beat was missing, and `2` means the run did not finish before the watchdog limit.

| Variable | Values | What it does |
| --- | --- | --- |
| `UNBINDING_VERIFY_SCENE1` … `UNBINDING_VERIFY_SCENE5` | `1` | Plays through that scene, then quits |
| `UNBINDING_VERIFY_CHOICE` | `0`, `1`, `2` | Scene 1 voice: Dashing Swashbuckler, Curious Explorer (default), Direct & Pragmatic |
| `UNBINDING_VERIFY_ROUTE` | `trolley`, `drawbridge` | Scene 2 route (default `trolley`) |
| `UNBINDING_VERIFY_SCENE4_CHOICE` | `0`, `1` | Scene 4 voice: Curious Explorer (default), Dashing Swashbuckler |
| `UNBINDING_VERIFY_SCENE5_FLAVOUR` | `0`, `1` | Scene 5 optional beat: inspect the Chart Room (default), or read and lock the beacon |
| `UNBINDING_VERIFY_TIMEOUT` | seconds | Watchdog limit (default `300`) |

Normal play ignores all of these.

To replay the supported Chapter 1 variations in one command:

```bash
dotnet build TheUnbinding.sln
tools/run-chapter1-regression.sh
```

Set `GODOT_BIN` if the Godot 4.8 .NET executable is not named `godot` on your `PATH`. Unit tests for the extracted C# rules run with `dotnet test TheUnbinding.sln`. Contributor setup is in [CONTRIBUTING.md](../CONTRIBUTING.md).

## Play notes

Controls, scene-by-scene play, and the test checklist:

- [README](../README.md)
- [Chapter 1 pre-alpha test checklist](chapter-01-pre-alpha-checklist.md)
