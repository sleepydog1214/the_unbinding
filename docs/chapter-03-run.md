# Run Chapter 3 greybox

The Twilight Bazaar plays Scenes 1 through 5 on the Chapter 3 greybox. Locking its Glass Garden heading starts the Chapter 4 slice.

## What you need

Same tools as Chapter 1: Godot 4.8 .NET, .NET 10 SDK, and optionally JetBrains Rider. Setup is in the [README](../README.md) and [CONTRIBUTING.md](../CONTRIBUTING.md).

## Start from Chapter 2

1. Press Play. The main scene is still `scenes/chapter_01/sky_port_greybox.tscn`.
2. Play Chapter 2 through the waystone, or launch Chapter 2 directly and finish Orin’s join.
3. Walk to the Twilight heading. The first interact reads it. A second interact locks it.
4. After the heading locks, The Lantern sets course and Chapter 3 begins on the Twilight Bazaar dock.

Leaving the heading unlocked still lets Chapter 2 rest. Chapter 2 headless verify (`UNBINDING_VERIFY_CH2=1`) still ends Chapter 2 on the library waystone and does not enter Chapter 3.

## Launch Chapter 3 directly

From the Godot editor, open `scenes/chapter_03/twilight_bazaar_greybox.tscn` and run the current scene.

From a terminal, after the C# project has been built once:

```bash
dotnet build TheUnbinding.sln
godot --path . res://scenes/chapter_03/twilight_bazaar_greybox.tscn
```

Or keep the default main scene and set a launch flag:

```bash
UNBINDING_CHAPTER3=1 godot --path .
UNBINDING_START_CH3=1 godot --path .
UNBINDING_CHAPTER=3 godot --path .
godot --path . -- --chapter3
```

Chapter 1 verify flags still win, so `UNBINDING_VERIFY_SCENE5=1` never jumps to Chapter 3. Chapter 2 verify stays on the Sunken Library.

## Play notes

1. Skip the arrival settle with confirm, or wait. Bramble and Orin follow.
2. Walk the quay and the lantern-lit stalls. Optional plaques never block Vesper.
3. Speak with Vesper. Pick any of the three voices. Every choice opens the vault lane.
4. Call Vesper’s flourish with one press. The ruffians leave the lane.
5. Turn each shutter one step per interact until it matches its stall ring. Ask Orin for a hint if you want one.
6. After the signal arch wakes, confirm through Vesper’s join. Vesper follows behind Bramble and Orin.
7. Walk to the signal arch and interact once to read the Glass Garden heading. Interact again to lock it and start Chapter 4.

Controls stay the same as Chapter 1: toggle sprint, single-press interact and confirm, generous prompts, no rapid or precise input.

## Automated verify runs

```bash
dotnet build TheUnbinding.sln
UNBINDING_VERIFY_CH3=1 godot --headless --path . res://scenes/chapter_03/twilight_bazaar_greybox.tscn
echo $?
```

| Variable | Values | What it does |
| --- | --- | --- |
| `UNBINDING_VERIFY_CH3` | `1` | Plays Chapter 3, then quits |
| `UNBINDING_VERIFY_CH3_CHOICE` | `0`, `1`, `2` | Vesper voice: Dashing Swashbuckler, Curious Explorer (default), Direct & Pragmatic |
| `UNBINDING_VERIFY_CH3_HINT` | `0`, `1` | Skip hints (default), or ask Orin before solving |
| `UNBINDING_VERIFY_TIMEOUT` | seconds | Watchdog limit (default `300`) |

Exit code `0` means every beat happened, `1` means a beat was missing, and `2` means the run did not finish before the watchdog limit.

Chapter 3 verify completes on the Bazaar side of the arch. It does not enter Chapter 4.

To replay the supported Chapter 3 variations in one command:

```bash
dotnet build TheUnbinding.sln
tools/run-chapter3-regression.sh
```

Chapter 1 regression stays in `tools/run-chapter1-regression.sh`. Chapter 2 regression stays in `tools/run-chapter2-regression.sh`.
