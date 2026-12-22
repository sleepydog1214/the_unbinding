# The Unbinding

A fantasy and space adventure in third-person 3D. You travel the severed realms aboard the last Wayfarer ship, **The Lantern**, with companions at your side.

This repository is a **Godot 4 C# starter** for a small, playable Chapter 1 greybox. It is a foundation, not the finished game.

## Prerequisites

- [Godot 4.8 .NET](https://godotengine.org/download) (the **.NET / C#** editor, not the standard GDScript-only build)
- [.NET 10 SDK](https://dotnet.microsoft.com/download) or later (64-bit)
- [JetBrains Rider](https://www.jetbrains.com/rider/) 2024.2 or later (Godot support is built in)

Confirm the SDK:

```bash
dotnet --list-sdks
```

You should see a `10.0.x` entry.

## Open and run

### Godot

1. Launch the **Godot 4.8 .NET** editor.
2. Import or open this folder (the directory that contains `project.godot`).
3. If prompted, let Godot build the C# solution.
4. Press **Play**. The main scene is `scenes/chapter_01/sky_port_greybox.tscn`.

### JetBrains Rider

1. Open `TheUnbinding.sln` in Rider.
2. In Godot: **Editor → Editor Settings → Dotnet → Editor → External Editor** and choose **JetBrains Rider**.
3. In Rider, set the MSBuild version to **.NET Core**.
4. Build the solution, then run the game from Godot (or attach Rider’s debugger to the Godot editor process).

First open generates `.godot/` locally. That folder is gitignored.

## Controls

| Action | Keyboard / mouse | Gamepad |
| --- | --- | --- |
| Move | WASD or arrow keys | Left stick |
| Look | Mouse | — |
| Sprint | Shift | Right trigger / R2 |
| Jump | Space | A / Cross |
| Free or recapture cursor | Esc, then click | — |

If you walk off the greybox, the captain respawns in the alley. Story mode stays forgiving.

## Folder layout

```
docs/                         Game concept, 10-chapter arc, Chapter 1 script and storyboard
scenes/chapter_01/            Chapter 1 greybox (main scene)
scenes/player/                Third-person player
scenes/companions/            Companion placeholder that follows the player
scenes/ui/                    Greybox HUD
scripts/player/               Movement and camera look
scripts/companions/           Follow behaviour for later crew
scripts/world/                Greybox geometry and scene root
scripts/ui/                   HUD
scripts/core/                 Shared helpers
project.godot                 Godot project
TheUnbinding.csproj           C# project (Godot.NET.Sdk 4.8.0, net10.0)
TheUnbinding.sln              Solution for Rider
```

## What the greybox includes

- Placeholder Cloud-Port Alley, a railed catwalk, and a Berth Nine pad with a blockout of **The Lantern**
- Third-person captain with walk, sprint, jump, and mouse look
- A companion slot that trails the player (ready to become Bramble)
- Labels for Chapter 1 scenes 1–3 so later set dressing has a clear map

Dialogue, puzzles, ship flight, and the rest of the campaign are documented in `docs/` and are not implemented yet.

## Design docs

- [Game concept](docs/game-concept.md)
- [Ten-chapter story arc](docs/story-arc.md)
- [Chapter 1 gameplay script](docs/chapter-01-script.md)
- [Chapter 1 storyboard](docs/chapter-01-storyboard.md)
