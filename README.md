# The Unbinding

A fantasy and space adventure in third-person 3D. You travel the severed realms aboard the last Wayfarer ship, **The Lantern**, with companions at your side.

This repository is a Godot 4 C# greybox of The Unbinding. **Chapter 1: The Sky-Port Escape** plays Scenes 1 through 5. **Chapter 2: The Sunken Library** is a first playable milestone: arrive from the distress beacon, meet Orin, restore the archive lenses, and take Orin aboard beside Bramble. **Chapter 3: The Twilight Bazaar** is a first playable milestone: arrive from the Twilight heading, meet Vesper, clear the vault lane, and take Vesper aboard beside Bramble and Orin. **Chapter 4: The Glass Garden** is a first playable slice: arrive with all three companions and gently wake a quiet three-pulse mechanism. **Chapter 5: The Clockwork Foundry** is a first playable slice: learn the old network’s cost, safely divert steam, and release a waiting flywheel. **Chapter 6: The Mirror Coast** is a first playable slice: read the tide marker, align the shore mirror through three reflections, and stabilize a safe crossing. **Chapter 7: The Syndicate Ambush** is a first playable slice: answer Captain Vane in three voices, repel his boarders, lose The Lantern to his snare, then steady the drifting Tollstone and light its distress beacon. **Chapter 8: The Drift Breakout** is a first playable slice: ride a toll-barge to Vane’s anchorage, talk your way past a tired dockhand, open three snare clamps, and sail The Lantern out. Placeholder art is expected; Chapters 9–10 remain unbuilt.

How to open, run, and test:

- Chapter 1: [docs/chapter-01-run.md](docs/chapter-01-run.md) and [docs/chapter-01-pre-alpha-checklist.md](docs/chapter-01-pre-alpha-checklist.md)
- Chapter 2: [docs/chapter-02-run.md](docs/chapter-02-run.md) and [docs/chapter-02-pre-alpha-checklist.md](docs/chapter-02-pre-alpha-checklist.md)
- Chapter 3: [docs/chapter-03-run.md](docs/chapter-03-run.md) and [docs/chapter-03-pre-alpha-checklist.md](docs/chapter-03-pre-alpha-checklist.md)
- Chapter 4: [docs/chapter-04-run.md](docs/chapter-04-run.md)
- Chapter 5: [docs/chapter-05-run.md](docs/chapter-05-run.md)
- Chapter 6: [docs/chapter-06-run.md](docs/chapter-06-run.md)
- Chapter 7: [docs/chapter-07-run.md](docs/chapter-07-run.md) and [docs/chapter-07-pre-alpha-checklist.md](docs/chapter-07-pre-alpha-checklist.md)
- Chapter 8: [docs/chapter-08-run.md](docs/chapter-08-run.md) and [docs/chapter-08-pre-alpha-checklist.md](docs/chapter-08-pre-alpha-checklist.md)
- Contribute, including builds, unit tests, and regression: [CONTRIBUTING.md](CONTRIBUTING.md)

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

The shared Rider **Play The Unbinding** configuration builds the solution and launches the game. Choose **Run** to play or **Debug** to debug C# code; choose **Godot Editor** to open the editor. The Chapter 2 and Chapter 3 profiles launch those scenes directly. On a fresh checkout, import the project in Godot once and let the initial import finish first. The profiles use `%HOME%/Applications/Godot 4.8 .NET.app/Contents/MacOS/Godot` on macOS; update `executablePath` in `Properties/launchSettings.json` if Godot is installed elsewhere or you are on Windows. Chapters 5 and 6 can be started directly from their scenes.

First open generates `.godot/` locally. That folder is gitignored.

### Windows build

Tom can play a packaged Windows zip without installing Godot. Download [TheUnbinding-chapter1-prealpha-windows.zip](https://github.com/sleepydog1214/the_unbinding/releases/download/chapter-1-prealpha/TheUnbinding-chapter1-prealpha-windows.zip) from the [Chapter 1 pre-alpha release](https://github.com/sleepydog1214/the_unbinding/releases/tag/chapter-1-prealpha). Extract the zip, keep the `.exe` next to the exported data folder, and double-click `TheUnbinding.exe`.

The zip is not committed to git. If the download is missing, run the game from the Godot editor as described above. Full steps, including how to export again, are in [docs/chapter-01-run.md](docs/chapter-01-run.md).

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

The third-person camera pulls in front of walls and props so they do not hide the captain. It eases back out when the view is clear. The captain, companions, and triggers do not pull the camera in.

Stick deadzones are generous so small drift does not move the captain. Interaction uses a wide range and a single press. When something can be used, a prompt appears at the bottom of the screen.

During Scene 1, **confirm** advances the opening skip and dialogue. Confirm is a single press: **Space**, **Enter**, **E**, mouse click, or gamepad **A** / **X**. There is no rapid input. On the dialogue wheel, click a line, or highlight with move / look and confirm. Number keys **1**, **2**, and **3** also pick a voice.

During Scene 5 flight, **A/D**, the arrow keys, the left stick, or a gentle mouse nudge steers The Lantern. The ship flies forward on its own. Friendly wind keeps it in a wide lane, and it cannot crash.

A grey **practice plaque** stands just to the right of the alley spawn. Walk up to it, wait for the prompt, then press **E** or **X**. It only shows a short message; it does not start story beats.

If you walk off the greybox, the captain recovers to the last safe footing. Story mode stays forgiving. There are no fall deaths.

## Play Scene 1

1. Press Play. The camera settles behind the captain at the relic stall while the compass key hums. Press confirm to skip, or wait for the short settle.
2. Captain Vane and three Syndicate placeholders corner the captain. Confirm through the lines.
3. Pick any of the three voices. Every choice opens the alley gate. Curious Explorer adds a journal note about Berth Nine. Direct & Pragmatic kicks the dye-cask and fills the alley with harmless golden smoke.
4. Walk through the opened gate onto the swaying catwalks. Scene 2 begins.

Toggle sprint, gamepad look, interact, companion follow, and fall recovery stay available after the gate opens.

## Play Scene 2

1. After the alley gate opens, run the timber catwalks. The Syndicate chases without catching the captain. Low crates and the small gap auto-vault when you move into them. Guardrails keep the crossing forgiving.
2. A cargo crane blocks the bridge. Walk up to the brass pulley and press **E** or **X** once. The sail-boom swings and knocks two scouts harmlessly into wool bales.
3. At the fork, either route reaches Berth Nine:
   - **Zip-trolley:** walk to the brass trolley on the left and interact once. The camera swoops across the harbor gap and lands beside the gangplank.
   - **Drawbridge:** walk to the counterweight on the right and interact once. The drawbridge lowers. Cross at an easy pace. After you reach the far pier, the bridge rises and Vane is stranded. Berth Nine can be explored unhurried.
4. Landing at Berth Nine finishes Scene 2 and starts Scene 3.

Neither route locks progress. You can look at both sides of the fork before choosing.

## Play Scene 3

1. After either Scene 2 route, the camera tilts up to The Lantern in the forgotten drydock. The compass key pulses with the hull. Skip the short reveal with confirm, or wait.
2. Three bronze mooring locks stand at the dock edge. Each lock shows a symbol. Walk to a lock and press **E** or **X** once to turn the dial one step. Match the lock to the glowing hull ring beside it: Star, Wave, or Lantern. There is no timing, dragging, or rapid input. A lock chimes and lights when it aligns.
3. Optional hint: walk to the brass hint plaque and interact. The first ask explains the matching. A second ask names the next lock and symbol. Asking again can turn one lock one gentle step. The first hint does not solve the puzzle.
4. Optional flavour, never required:
   - Read the dockmaster’s logbook for the ship’s name, The Lantern, and a dormant crewman below. Curious Explorer also gets a codex note.
   - Direct & Pragmatic can board promptly from the gangplank once the locks release.
5. When the last lock releases, amber deck lanterns light and the gangplank ramp becomes usable. Walk aboard, or use the gangplank prompt. Vane’s skiff approaches. Scene 3 ends on the deck and Scene 4 begins.

## Play Scene 4

1. After boarding, walk the compact bridge to the astrolabe helm. Press **E** or **X** once to slot the compass key. Star-rings spin up and The Lantern lifts off the drydock cradle. There is no precise timing.
2. An alcove opens. Bramble, a tall porcelain-and-brass placeholder, greets the captain. Confirm through the lines. The companion slot becomes Bramble and follows.
3. Pick either voice. Both stay available even if Scene 1 used a different voice:
   - **Curious Explorer:** “Glad you’re awake, Bramble—take navigation while I hold the helm.” Bramble plots a smooth arc.
   - **Dashing Swashbuckler:** “Don’t worry about the varnish—let’s see what this ship can really do.” The Lantern barrel-rolls out of the drydock.
4. Two Syndicate boarders grapple the rear rail. Walk aft and press **E** or **X** once. Bramble’s pulse-shield sends them safely onto Vane’s skiff. There is no fail wall, rapid input, or death.
5. Scene 4 ends with the ship ready to leave. Scene 5 begins.

Either Scene 4 choice continues. Neither locks progress.

## Play Scene 5

1. After the Scene 4 repel, The Lantern flies forward on its own. Steer with **A/D**, the arrow keys, the left stick, or a gentle mouse nudge. Friendly wind and a wide lane keep the ship aligned. The ship cannot crash. There is no precise or rapid input.
2. Fly through the lantern buoys. Vane’s skiff falls behind.
3. The planar gate shimmers ahead. The Lantern slips through in golden dust. The portal closes, and the Syndicate is left behind.
4. After the jump, starlit mist settles. Confirm through Bramble’s line. The Chart Table and a distress beacon pointing to Chapter 2, The Sunken Library, appear on deck. Walk and look return.
5. Optional flavour, never required:
   - Walk the deck and inspect the Chart Room. Curious Explorer gets a short chat with Bramble about the Unbinding.
   - Read the distress beacon. Direct & Pragmatic locks it on the first interact. Any other voice can interact again to lock it. Locking the beacon sets course and starts Chapter 2, The Sunken Library. Leaving it unlocked never blocks the Chapter 1 ending.

The ship keeps flying even if you do not steer. Fall recovery still returns the captain to the deck after the jump.

## Pre-alpha test checklist

Use [docs/chapter-01-pre-alpha-checklist.md](docs/chapter-01-pre-alpha-checklist.md) while playing. It covers the five scenes and these design rules:

- Comfortable controls: toggle sprint, generous interact, single-press confirm, no precise or rapid input
- No fail walls: forgiving chase, auto-vault, fall recovery, flight that cannot crash
- Optional hints: Scene 3 hint plaque, never required
- Three dialogue voices that never lock progress
- Placeholder art and greybox geometry

## Folder layout

```
docs/                         Game concept, 10-chapter arc, Chapter 1–3, 7, and 8 scripts, Chapter 1–8 run notes, and test checklists
scenes/chapter_01/            Chapter 1 greybox (main scene)
scenes/chapter_02/            Chapter 2 Sunken Library greybox
scenes/chapter_03/            Chapter 3 Twilight Bazaar greybox
scenes/chapter_04/            Chapter 4 Glass Garden greybox
scenes/chapter_05/            Chapter 5 Clockwork Foundry greybox
scenes/chapter_06/            Chapter 6 Mirror Coast greybox
scenes/chapter_07/            Chapter 7 Tollstone (Syndicate Ambush) greybox
scenes/chapter_08/            Chapter 8 Gilded Anchorage (Drift Breakout) greybox
scenes/player/                Third-person player
scenes/companions/            Companion placeholder that follows the player
scenes/ui/                    Greybox HUD
scripts/player/               Movement, camera look, sprint toggle, and interaction
scripts/companions/           Follow behaviour for Bramble, Orin, Vesper, and later crew
scripts/world/                Greybox geometry, alley gate, practice interactable, Scene 2 set pieces, mooring locks, helm, archive lenses, bazaar shutters, garden/foundry/coast mechanisms, and scene roots
scripts/story/                Shared SceneDirector base, Chapter 1 scene directors, Chapter 2 library directors, and Chapter 3–8 chapter directors
scripts/ui/                   HUD, on-screen prompts, and dialogue
scripts/core/                 Shared helpers, story rules, launch flags, and input defaults
project.godot                 Godot project
export_presets.cfg            Windows Desktop export preset
TheUnbinding.csproj           C# project (Godot.NET.Sdk 4.8.0, net10.0)
TheUnbinding.sln              Solution for Rider
tests/TheUnbinding.Tests/     xUnit tests for Chapter 1–8 C# rules
tools/run-chapter1-regression.sh  Headless Chapter 1 regression runner
tools/run-chapter2-regression.sh  Headless Chapter 2 regression runner
tools/run-playthrough.sh      Key-press playthrough from Chapter 2 into Chapter 3
tools/run-chapter3-regression.sh  Headless Chapter 3 regression runner
tools/run-chapter4-regression.sh  Headless Chapter 4 mechanism and crew runner
tools/run-chapter5-regression.sh  Headless Chapter 5 mechanism and handoff runner
tools/run-chapter6-regression.sh  Headless Chapter 6 mechanism and handoff runner
tools/run-chapter7-regression.sh  Headless Chapter 7 voices, mechanism, and handoff runner
tools/run-chapter8-regression.sh  Headless Chapter 8 voices, mechanism, and handoff runner
.github/workflows/ci.yml      CI: build, unit tests, regression, Windows artifact
```

## What the greybox includes

- Placeholder Cloud-Port Alley, swaying railed catwalks, a crane deck, a forked harbor crossing, a glass-roofed Berth Nine drydock, and a walkable Lantern bridge
- Scene 1: skippable opening settle, Captain Vane ambush, three-voice dialogue wheel, and an alley gate that opens after every choice
- Scene 2: forgiving chase, auto-vault crates and a small gap, sail-boom pulley, zip-trolley or drawbridge, both routes landing at Berth Nine
- Scene 3: first sight of The Lantern, three symbol-matching mooring locks, optional hint and logbook, gangplank boarding, and Vane’s approaching skiff
- Scene 4: compass key in the astrolabe, ship lift, Bramble awakening, two-voice dialogue, and a heroic rear-rail repel
- Scene 5: forgiving flight through lantern buoys, the closing planar gate, calm starlit mist, Chart Table, and a Chapter 2 distress beacon
- Third-person captain with walk, toggle sprint, jump, mouse look, and gamepad look
- A companion slot that trails the player and becomes Bramble after he wakes
- A practice plaque with a generous interact range and an on-screen prompt
- Labels for Chapter 1 scenes 1–5 so later set dressing has a clear map

## What the Chapter 2 greybox includes

- Arrival dock with The Lantern and Bramble, then a flooded archive hall with railed walkways and water recovery
- Optional lore plaques, a meeting with Orin, and a three-voice dialogue wheel
- Three archive lenses matched to waystone rings, with optional escalating hints from Orin
- Orin joining as a following companion beside Bramble
- A waystone heading toward Chapter 3, the Twilight Bazaar. Locking the heading starts Chapter 3

Launch Chapter 2 from the locked Scene 5 beacon, by opening `scenes/chapter_02/sunken_library_greybox.tscn`, or with `UNBINDING_CHAPTER2=1`.

## What the Chapter 3 greybox includes

- Arrival dock with The Lantern, Bramble, and Orin, then lantern-lit bazaar walkways and market stalls
- Optional lore plaques, a meeting with Vesper, and a three-voice dialogue wheel
- A one-press Vesper flourish that drives bazaar ruffians off the vault lane
- Three broker shutters matched to stall rings, with optional escalating hints from Orin
- Vesper joining as a following companion beside Bramble and Orin
- A signal-arch heading toward Chapter 4, the Glass Garden. Read it, then lock it with a second interaction to set course

Launch Chapter 3 from the locked Chapter 2 heading, by opening `scenes/chapter_03/twilight_bazaar_greybox.tscn`, or with `UNBINDING_CHAPTER3=1`.

## What the Chapter 4 greybox includes

- A safe Glass Garden arrival with Bramble, Orin, and Vesper initialized as following companions, including on direct launch
- A glass canopy, open garden path, central heart, and an optional hint from Orin
- A three-pulse mechanism that advances one step per interaction, has no fail state, and ignores extra interactions after completion
- A two-interaction handoff from Chapter 3: read the Glass Garden heading, then lock it to set course

Launch Chapter 4 by opening `scenes/chapter_04/glass_garden_greybox.tscn` in Godot, or from a terminal:

```bash
godot --path . res://scenes/chapter_04/glass_garden_greybox.tscn
```

The chapter is still a greybox slice, not a complete ten-chapter campaign. Play and verify notes are in [docs/chapter-04-run.md](docs/chapter-04-run.md).

## What the Chapter 5 greybox includes

- A safe Clockwork Foundry arrival with Bramble, Orin, and Vesper initialized as following companions, including on direct launch
- An old-network ledger, safe steam diversion, and flywheel release in that order; wrong-order attempts are explained and do not fail
- An optional Orin hint that does not advance progress and repeat-safe interactions
- A two-interaction heading toward Chapter 6, available only after the flywheel milestone

Launch Chapter 5 by opening `scenes/chapter_05/clockwork_foundry_greybox.tscn` in Godot, or from a terminal:

```bash
godot --path . res://scenes/chapter_05/clockwork_foundry_greybox.tscn
```

The chapter is a playable greybox slice, not a complete campaign. Play and verify notes are in [docs/chapter-05-run.md](docs/chapter-05-run.md).

## What the Chapter 6 greybox includes

- A quiet Mirror Coast inlet with all three companions initialized on direct launch
- A tide marker, a shore mirror that visibly turns through three reflections, and a crossing that lights when stabilized
- An optional Orin hint, visible progress, and safe feedback for wrong-order or repeated interactions
- A two-interaction handoff from Chapter 5 after its flywheel milestone
- A two-interaction Tollstone heading toward Chapter 7, available only after the crossing is stable

Launch Chapter 6 by opening `scenes/chapter_06/mirror_coast_greybox.tscn` in Godot, or from a terminal:

```bash
godot --path . res://scenes/chapter_06/mirror_coast_greybox.tscn
```

The chapter is a playable greybox slice, not a complete campaign. Play and verify notes are in [docs/chapter-06-run.md](docs/chapter-06-run.md).

## What the Chapter 7 greybox includes

- The Tollstone toll-light at the edge of the Drift, with The Lantern moored at the east rail and the full crew initialized on direct launch
- Captain Vane’s hail from a gilded skiff and a three-voice dialogue wheel; every answer continues
- A one-press repel that floats three Syndicate boarders back onto the skiff, with no fail state
- A skippable cutscene in which Vane’s snare chain tows The Lantern into the fog
- A marooned mechanism: the drift log, three drift anchors in any order, and a distress beacon, with an optional Orin hint and safe wrong-order feedback
- A two-interaction toll-barge at the stern rail that carries the crew into Chapter 8 once the beacon burns

Launch Chapter 7 by opening `scenes/chapter_07/tollstone_greybox.tscn` in Godot, or from a terminal:

```bash
godot --path . res://scenes/chapter_07/tollstone_greybox.tscn
```

The chapter is a playable greybox slice, not a complete campaign. The beats are in [docs/chapter-07-script.md](docs/chapter-07-script.md), and play and verify notes are in [docs/chapter-07-run.md](docs/chapter-07-run.md).

## What the Chapter 8 greybox includes

- The Gilded Anchorage pier in the Drift, with the toll-barge at the arrival steps, The Lantern chained at the east pier, and the full crew initialized on direct launch
- Marrow, a tired Syndicate dockhand, and a three-voice dialogue wheel; every answer opens the pier
- The harbormaster’s ledger, three snare clamps in any order, and the helm, with an optional Orin hint and safe wrong-order feedback
- A skippable breakout cutscene in which The Lantern sails out of the anchorage

Launch Chapter 8 by opening `scenes/chapter_08/gilded_anchorage_greybox.tscn` in Godot, or from a terminal:

```bash
godot --path . res://scenes/chapter_08/gilded_anchorage_greybox.tscn
```

The chapter is a playable greybox slice, not a complete campaign. The beats are in [docs/chapter-08-script.md](docs/chapter-08-script.md), and play and verify notes are in [docs/chapter-08-run.md](docs/chapter-08-run.md).

## Design docs

- [Game concept](docs/game-concept.md)
- [Ten-chapter story arc](docs/story-arc.md)
- [Chapter 1 gameplay script](docs/chapter-01-script.md)
- [Chapter 1 storyboard](docs/chapter-01-storyboard.md)
- [Run Chapter 1 pre-alpha](docs/chapter-01-run.md)
- [Chapter 1 pre-alpha test checklist](docs/chapter-01-pre-alpha-checklist.md)
- [Chapter 2 gameplay script](docs/chapter-02-script.md)
- [Run Chapter 2 greybox](docs/chapter-02-run.md)
- [Chapter 2 pre-alpha test checklist](docs/chapter-02-pre-alpha-checklist.md)
- [Chapter 3 gameplay script](docs/chapter-03-script.md)
- [Run Chapter 3 greybox](docs/chapter-03-run.md)
- [Chapter 3 pre-alpha test checklist](docs/chapter-03-pre-alpha-checklist.md)
- [Run Chapter 4 greybox](docs/chapter-04-run.md)
- [Run Chapter 5 greybox](docs/chapter-05-run.md)
- [Run Chapter 6 greybox](docs/chapter-06-run.md)
- [Chapter 7 gameplay script](docs/chapter-07-script.md)
- [Run Chapter 7 greybox](docs/chapter-07-run.md)
- [Chapter 7 pre-alpha test checklist](docs/chapter-07-pre-alpha-checklist.md)
- [Chapter 8 gameplay script](docs/chapter-08-script.md)
- [Run Chapter 8 greybox](docs/chapter-08-run.md)
- [Chapter 8 pre-alpha test checklist](docs/chapter-08-pre-alpha-checklist.md)
- [Contributing](CONTRIBUTING.md)
