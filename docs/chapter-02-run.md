# Run Chapter 2 greybox

The Sunken Library plays Scenes 1 through 5 on the Chapter 2 greybox. Locking the Twilight heading starts Chapter 3. Chapter 2 headless verify still ends on the library waystone.

## What you need

Same tools as Chapter 1: Godot 4.8 .NET, .NET 10 SDK, and optionally JetBrains Rider. Setup is in the [README](../README.md) and [CONTRIBUTING.md](../CONTRIBUTING.md).

## Start from Chapter 1

1. Press Play. The main scene is still `scenes/chapter_01/sky_port_greybox.tscn`.
2. Play Chapter 1 through Scene 5, or continue a run that already reached the quiet deck.
3. Walk to the distress beacon. Direct & Pragmatic locks it on the first interact. Any other voice reads it, then locks it on a second interact.
4. After the beacon locks, The Lantern sets course and Chapter 2 begins on the Sunken Library quay.

Leaving the beacon unlocked still lets Chapter 1 rest. Scene 5 headless verify (`UNBINDING_VERIFY_SCENE5=1`) still ends Chapter 1 on the quiet deck and does not enter Chapter 2.

## Launch Chapter 2 directly

From the Godot editor, open `scenes/chapter_02/sunken_library_greybox.tscn` and run the current scene.

From a terminal, after the C# project has been built once:

```bash
dotnet build TheUnbinding.sln
godot --path . res://scenes/chapter_02/sunken_library_greybox.tscn
```

Or keep the default main scene and set a launch flag:

```bash
UNBINDING_CHAPTER2=1 godot --path .
UNBINDING_START_CH2=1 godot --path .
UNBINDING_CHAPTER=2 godot --path .
godot --path . -- --chapter2
```

Chapter 1 verify flags still win, so `UNBINDING_VERIFY_SCENE5=1` never jumps to Chapter 2.

## Play notes

1. Skip the arrival settle with confirm, or wait. Bramble follows.
2. Walk the quay and the flooded hall. Optional plaques never block Orin.
3. Speak with Orin. Pick any of the three voices. Every choice opens the archive gallery.
4. Turn each lens one step per interact until it matches its ring. Ask Orin for a hint if you want one.
5. After the waystone wakes, confirm through Orin’s join. Orin follows beside Bramble. Read the Twilight heading, then lock it to set course for Chapter 3.

Controls stay the same as Chapter 1: toggle sprint, single-press interact and confirm, generous prompts, no rapid or precise input.

## Automated verify runs

```bash
dotnet build TheUnbinding.sln
UNBINDING_VERIFY_CH2=1 godot --headless --path . res://scenes/chapter_02/sunken_library_greybox.tscn
echo $?
```

| Variable | Values | What it does |
| --- | --- | --- |
| `UNBINDING_VERIFY_CH2` | `1` | Plays Chapter 2, then quits |
| `UNBINDING_VERIFY_CH2_CHOICE` | `0`, `1`, `2` | Orin voice: Dashing Swashbuckler, Curious Explorer (default), Direct & Pragmatic |
| `UNBINDING_VERIFY_CH2_HINT` | `0`, `1` | Skip hints (default), or ask Orin before solving |
| `UNBINDING_VERIFY_TIMEOUT` | seconds | Watchdog limit (default `300`) |

Exit code `0` means every beat happened, `1` means a beat was missing, and `2` means the run did not finish before the watchdog limit.

To replay the supported Chapter 2 variations in one command:

```bash
dotnet build TheUnbinding.sln
tools/run-chapter2-regression.sh
```

Chapter 1 regression stays in `tools/run-chapter1-regression.sh`. Chapter 3 launch and verify are in [chapter-03-run.md](chapter-03-run.md).
