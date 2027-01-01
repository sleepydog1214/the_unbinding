# Run Chapter 6 greybox

The Mirror Coast is a first playable slice reached by locking Chapter 5’s heading after releasing the Clockwork Foundry flywheel. It also launches directly with Bramble, Orin, and Vesper initialized as following companions.

## What you need

Use Godot 4.8 .NET and the .NET 10 SDK. Setup and the project build are in the [README](../README.md) and [CONTRIBUTING.md](../CONTRIBUTING.md).

## Start from Chapter 5

1. Complete the old-network ledger, safe steam diversion, and flywheel release.
2. Walk to the Mirror Coast heading at the end of the foundry walkway.
3. Interact once to read it, then a second time to lock the heading and start Chapter 6.

Regular Chapter 5 verify (`UNBINDING_VERIFY_CH5=1`) still ends in the Foundry. The separate `UNBINDING_VERIFY_CH5_TO_CH6=1` mode verifies the Foundry milestone and follows its heading into Chapter 6.

## Launch Chapter 6 directly

From the Godot editor, open `scenes/chapter_06/mirror_coast_greybox.tscn` and run the current scene.

From a terminal, after the C# project has been built once:

```bash
dotnet build TheUnbinding.sln
godot --path . res://scenes/chapter_06/mirror_coast_greybox.tscn
```

## Play notes

1. Skip the short arrival settle with confirm, or wait. Bramble, Orin, and Vesper follow the captain.
2. Read the tide marker by the shore path. It explains the waterline and the mirror’s three reflections.
3. Turn the shore mirror three times. The angle, progress label, and reflection path change; the first two reflections are deliberately misleading, and the third aligns the path.
4. Stabilize the crossing after the mirror is aligned. Trying it early gives guidance without failing or resetting the milestone.
5. Orin’s nearby hint is optional and does not advance the mechanism. Repeated interactions are safe after completion.
6. After the crossing is stable, read the Tollstone heading on the far shore, then interact again to lock it and start Chapter 7. Before then it only says to stabilize the crossing first.

## Automated verify runs

```bash
dotnet build TheUnbinding.sln -c Debug
UNBINDING_VERIFY_CH6=1 godot --headless --path . res://scenes/chapter_06/mirror_coast_greybox.tscn
echo $?
```

| Variable | Values | What it does |
| --- | --- | --- |
| `UNBINDING_VERIFY_CH6` | `1` | Plays the arrival, tide marker, three mirror turns, and crossing stabilization, then quits |
| `UNBINDING_VERIFY_CH6_HINT` | `0`, `1` | Skip the optional hint (default), or ask Orin before the tide marker |
| `UNBINDING_VERIFY_CH5_TO_CH6` | `1` | Verifies the Foundry milestone, locks its heading, then runs Chapter 6 |
| `UNBINDING_VERIFY_CH6_TO_CH7` | `1` | Verifies the coast milestone, locks the Tollstone heading, then runs Chapter 7 (see [chapter-07-run.md](chapter-07-run.md)) |
| `UNBINDING_VERIFY_TIMEOUT` | seconds | Watchdog limit (default `300`) |

Exit code `0` means the crew and mechanism completed, `1` means a beat was missing, and `2` means the run did not finish before the watchdog limit. The Chapter 5 watchdog is scoped to the Foundry scene and cannot interrupt the coast after handoff.

Run the Chapter 6 hint variations and the automated Chapter 5-to-6 handoff with one command:

```bash
tools/run-chapter6-regression.sh
```