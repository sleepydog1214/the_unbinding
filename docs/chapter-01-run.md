# Run Chapter 1 pre-alpha

The Sky-Port Escape plays Scenes 1 through 5 on the Chapter 1 greybox. Chapter 2 is not built.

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

## Play notes

Controls, scene-by-scene play, and the test checklist:

- [README](../README.md)
- [Chapter 1 pre-alpha test checklist](chapter-01-pre-alpha-checklist.md)
