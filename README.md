# The Unbinding

A fantasy and space adventure in third-person 3D. You travel the severed realms aboard the last Wayfarer ship, **The Lantern**, with companions at your side.

This repository is a **Godot 4 C# starter** for a small, playable Chapter 1 greybox. Scene 1 of The Sky-Port Escape is playable on that greybox. It is a foundation, not the finished game.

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
2. Choose **Import**, then select this folder (the directory that contains `project.godot`). If the project is already in the list, open it instead.
3. If prompted, let Godot build the C# solution. You can also use **Project → Tools → C# → Build Project**.
4. Press **Play** (F5). The main scene is `scenes/chapter_01/sky_port_greybox.tscn`.

From a terminal, after the C# project has been built once:

```bash
dotnet build TheUnbinding.sln
godot --path . 
```

Use the Godot 4.8 .NET executable name for your install (`godot`, `godot-mono`, or the downloaded editor binary).

### JetBrains Rider

1. Open `TheUnbinding.sln` in Rider.
2. In Godot: **Editor → Editor Settings → Dotnet → Editor → External Editor** and choose **JetBrains Rider**.
3. In Rider, set the MSBuild version to **.NET Core** / the installed .NET 10 SDK.
4. Build the solution (`Build → Build Solution`, or `dotnet build TheUnbinding.sln`).
5. Run the game from Godot with **Play**, or attach Rider’s debugger to the Godot editor process.

Keep Godot open on this project while you edit C# in Rider so the editor can reload assemblies.

First open generates `.godot/` locally. That folder is gitignored.

## Controls

Sprint is a **toggle**: press once to sprint, press again to walk. You do not need to hold the key or button.

| Action | Keyboard / mouse | Gamepad |
| --- | --- | --- |
| Move | WASD or arrow keys | Left stick |
| Look | Mouse | Right stick |
| Sprint (toggle) | Shift | Left shoulder / L1 |
| Jump | Space | A / Cross |
| Interact | E | X / Square |
| Confirm (Scene 1 skip and dialogue) | Space, Enter, E, or click | A / Cross or X / Square |
| Free or recapture cursor | Esc, then click | — |

Stick deadzones are generous so small drift does not move the captain. Interaction uses a wide range and a single press. When something can be used, a prompt appears at the bottom of the screen.

During Scene 1, **confirm** advances the opening skip and dialogue. Confirm is a single press: **Space**, **Enter**, **E**, mouse click, or gamepad **A** / **X**. There is no rapid input. On the dialogue wheel, click a line, or highlight with move / look and confirm. Number keys **1**, **2**, and **3** also pick a voice.

A grey **practice plaque** stands just to the right of the alley spawn. After Scene 1, walk up to it, wait for the prompt, then press **E** or **X**. It only shows a short message; it does not start story beats.

If you walk off the greybox, the captain respawns in the alley. Story mode stays forgiving.

## Play Scene 1

1. Press Play. The camera settles behind the captain at the relic stall while the compass key hums. Press confirm to skip, or wait for the short settle.
2. Captain Vane and three Syndicate placeholders corner the captain. Confirm through the lines.
3. Pick any of the three voices. Every choice opens the alley gate. Curious Explorer adds a journal note about Berth Nine. Direct & Pragmatic kicks the dye-cask and fills the alley with harmless golden smoke.
4. Walk through the opened gate onto the existing catwalk. Scene 2 set pieces are not built yet.

Toggle sprint, gamepad look, interact, companion follow, and fall recovery stay available after the gate opens.

## Folder layout

```
docs/                         Game concept, 10-chapter arc, Chapter 1 script and storyboard
scenes/chapter_01/            Chapter 1 greybox (main scene)
scenes/player/                Third-person player
scenes/companions/            Companion placeholder that follows the player
scenes/ui/                    Greybox HUD
scripts/player/               Movement, camera look, sprint toggle, and interaction
scripts/companions/           Follow behaviour for later crew
scripts/world/                Greybox geometry, alley gate, practice interactable, and scene root
scripts/story/                Scene 1 opening, ambush, and dialogue wheel
scripts/ui/                   HUD, on-screen prompts, and dialogue
scripts/core/                 Shared helpers and input defaults
project.godot                 Godot project
TheUnbinding.csproj           C# project (Godot.NET.Sdk 4.8.0, net10.0)
TheUnbinding.sln              Solution for Rider
```

## What the greybox includes

- Placeholder Cloud-Port Alley, a railed catwalk, and a Berth Nine pad with a blockout of **The Lantern**
- Scene 1: skippable opening settle, Captain Vane ambush, three-voice dialogue wheel, and an alley gate that opens after every choice
- Third-person captain with walk, toggle sprint, jump, mouse look, and gamepad look
- A companion slot that trails the player (ready to become Bramble)
- A practice plaque with a generous interact range and an on-screen prompt
- Labels for Chapter 1 scenes 1–3 so later set dressing has a clear map

Catwalk chase set pieces, the Berth Nine puzzle, Bramble, ship flight, and the rest of the campaign are documented in `docs/` and are not implemented yet.

## Design docs

- [Game concept](docs/game-concept.md)
- [Ten-chapter story arc](docs/story-arc.md)
- [Chapter 1 gameplay script](docs/chapter-01-script.md)
- [Chapter 1 storyboard](docs/chapter-01-storyboard.md)
