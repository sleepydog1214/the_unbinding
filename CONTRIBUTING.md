# Contributing to The Unbinding

This repository is the Chapter 1 pre-alpha plus first playable greyboxes of Chapters 2 through 8.

Changes reach `master` through pull requests. The repository owner reviews those pull requests before merge. Do not push directly to `master`.

## Setup

Install:

- [Godot 4.8 .NET](https://godotengine.org/download/archive/4.8-stable/) — the **.NET / C#** editor, not the GDScript-only build
- [.NET 10 SDK](https://dotnet.microsoft.com/download) 64-bit (`global.json` asks for `10.0.100` or a later 10.0 feature band)
- [JetBrains Rider](https://www.jetbrains.com/rider/) 2024.2 or later

Confirm the SDK:

```bash
dotnet --list-sdks
```

You should see a `10.0.x` entry.

### Godot

1. Launch **Godot 4.8 .NET**.
2. Import the folder that contains `project.godot`.
3. Let Godot build the C# solution, or use **Project → Tools → C# → Build Project**.
4. Press **Play**. The main scene is `scenes/chapter_01/sky_port_greybox.tscn`.

First open generates `.godot/` locally. That folder is gitignored.

### Rider

1. Open `TheUnbinding.sln`.
2. In Godot: **Editor → Editor Settings → Dotnet → Editor → External Editor**, then choose **JetBrains Rider**.
3. Set Rider’s MSBuild / .NET SDK to the installed .NET 10 SDK.
4. Build with **Build → Build Solution**, or `dotnet build TheUnbinding.sln`.
5. Run the game from Godot, or attach Rider’s debugger to the Godot editor.

Keep Godot open on this project while editing C# so the editor can reload assemblies.

Shared Rider settings live in `TheUnbinding.sln.DotSettings`. Personal files such as `.idea/` and `*.DotSettings.user` stay local and gitignored.

## Branch and pull request workflow

1. Update `master`.
2. Create a branch from `master`. Use a short descriptive name.
3. Make the change, then run the local checks below.
4. Open a pull request against `master`.
5. Wait for CI and for the repository owner’s review.
6. Address review comments on the same branch.

Do not merge your own pull request unless the owner asks you to. Do not change repository settings, rulesets, or the existing `chapter-1-prealpha` release as part of ordinary feature work.

## Local builds and tests

Restore and build the Godot configurations:

```bash
dotnet restore TheUnbinding.sln
dotnet build TheUnbinding.sln -c Debug
dotnet build TheUnbinding.sln -c ExportDebug
dotnet build TheUnbinding.sln -c ExportRelease
```

Run unit tests with one command:

```bash
dotnet test TheUnbinding.sln
```

Rider can also run the same xUnit tests from the Unit Tests tool window.

Run Chapter 1 regression with Godot 4.8 .NET on your `PATH`, or with `GODOT_BIN` set to the editor executable:

```bash
dotnet build TheUnbinding.sln -c Debug
tools/run-chapter1-regression.sh
```

The Chapter 1 regression runner plays Scenes 1 through 5 headless, including the Scene 1 voices, Scene 2 routes, Scene 4 voices, and Scene 5 flavour paths. Each case has a watchdog. A non-zero exit fails the command.

Run Chapter 2 regression the same way:

```bash
dotnet build TheUnbinding.sln -c Debug
tools/run-chapter2-regression.sh
```

Run Chapter 3 regression the same way:

```bash
dotnet build TheUnbinding.sln -c Debug
tools/run-chapter3-regression.sh
```

Run the Chapter 4 mechanism and crew checks:

```bash
dotnet build TheUnbinding.sln -c Debug
tools/run-chapter4-regression.sh
```

Run the Chapter 5 to 8 checks the same way. The Chapter 7 and 8 runners play all three voices, Orin’s optional hint, and the handoff from the chapter before:

```bash
dotnet build TheUnbinding.sln -c Debug
tools/run-chapter5-regression.sh
tools/run-chapter6-regression.sh
tools/run-chapter7-regression.sh
tools/run-chapter8-regression.sh
```

Play Chapter 2 into Chapter 3 with key presses only:

```bash
tools/run-playthrough.sh
```

The regressions place the captain at each beat. The playthrough walks there, locks the Twilight heading, and crosses into the bazaar. Run it after changes to level geometry, interactables, or the chapter handoff. Set `PLAY_SHOTS` to a folder and run the script in `tools/playthrough/` without `--headless` to save screenshots.

Single-scene verify runs are documented in [docs/chapter-01-run.md](docs/chapter-01-run.md), [docs/chapter-02-run.md](docs/chapter-02-run.md), [docs/chapter-03-run.md](docs/chapter-03-run.md), [docs/chapter-04-run.md](docs/chapter-04-run.md), [docs/chapter-05-run.md](docs/chapter-05-run.md), [docs/chapter-06-run.md](docs/chapter-06-run.md), [docs/chapter-07-run.md](docs/chapter-07-run.md), and [docs/chapter-08-run.md](docs/chapter-08-run.md).

## Godot scene conventions

Godot `.tscn` files merge poorly. These habits keep pull requests reviewable:

- Prefer editing C# when the change is behaviour, not layout.
- Touch one scene file per concern when you can. The Chapter 1 greybox is assembled in code by `GreyboxLevel`, which already reduces scene churn.
- Do not reorder nodes, rename nodes, or resave a scene unless the change needs it. A no-op resave creates noisy diffs.
- Keep node names stable. Other scripts look up nodes by path.
- Commit the matching `.cs.uid` file when you add a C# script. Godot generates it on import.
- Leave `.godot/`, imported caches, and export output out of git.

If two people must edit the same scene, split the work or land the first pull request before starting the second.

## Code conventions

- Target Godot 4.8 and .NET 10. Do not retarget the SDK without a dedicated pull request.
- Keep Chapter 1 through Chapter 8 story rules in `scripts/core/` when the rule can be tested without the Godot runtime.
- Add or update unit tests when you change those rules.
- Derive scene directors from `SceneDirector` (Chapter 1 scenes from `Chapter1Director`). It holds the shared confirm, dialogue-wheel, cutscene-camera, and set-piece helpers.
- Record choices and progress that a later Chapter 1 scene reads in `Chapter1State`, not in a public property on a director.
- Use `SetStoryLocked(true)` for dialogue; the captain still settles to the floor. Add `carried: true` when the director moves the captain itself.
- Run regression after changes to scene directors, verify flags, or greybox collision.
- Do not commit secrets, export credentials, or personal IDE state.

## CI

Pull requests and pushes to `master` run `.github/workflows/ci.yml`:

- restore and build Debug, ExportDebug, and ExportRelease
- unit tests
- headless Chapter 1 regression
- headless Chapter 2 regression
- headless Chapter 3 regression
- headless Chapter 4 mechanism and handoff regression
- headless Chapter 5 and Chapter 6 mechanism and handoff regressions
- headless Chapter 7 and Chapter 8 voices, mechanism, and handoff regressions
- a Windows Desktop export uploaded as a workflow artifact

CI does not publish or replace GitHub releases.
