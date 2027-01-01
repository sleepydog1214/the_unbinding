# Run Chapter 7 greybox

The Syndicate Ambush is a first playable slice reached by locking Chapter 6’s Tollstone heading after the Mirror Coast crossing is stable. It also launches directly with Bramble, Orin, and Vesper initialized as following companions.

The story beats are in [chapter-07-script.md](chapter-07-script.md). The play checklist is [chapter-07-pre-alpha-checklist.md](chapter-07-pre-alpha-checklist.md).

## What you need

Use Godot 4.8 .NET and the .NET 10 SDK. Setup and the project build are in the [README](../README.md) and [CONTRIBUTING.md](../CONTRIBUTING.md).

## Start from Chapter 6

1. Read the tide marker, turn the shore mirror three times, and stabilize the crossing.
2. Walk to the Tollstone heading on the far shore.
3. Interact once to read it, then a second time to lock the heading and start Chapter 7.

Regular Chapter 6 verify (`UNBINDING_VERIFY_CH6=1`) still ends on the coast. The separate `UNBINDING_VERIFY_CH6_TO_CH7=1` mode verifies the coast milestone and follows its heading into Chapter 7.

## Launch Chapter 7 directly

From the Godot editor, open `scenes/chapter_07/tollstone_greybox.tscn` and run the current scene.

From a terminal, after the C# project has been built once:

```bash
dotnet build TheUnbinding.sln
godot --path . res://scenes/chapter_07/tollstone_greybox.tscn
```

## Play notes

1. Skip the arrival settle with confirm, or wait. Vane hails at once.
2. Advance Vane’s lines with confirm and pick any of the three voices with the wheel, the mouse, or the 1, 2, and 3 keys.
3. Walk to Vesper’s mark in front of the boarders and interact once.
4. Skip the snare cutscene with confirm, or watch The Lantern leave.
5. Read the drift log, set the bow, keel, and stern anchors in any order, then light the distress beacon at the toll-light.
6. Orin’s hint lectern near the arrival rail is optional and never advances the mechanism.
7. Once the beacon burns, look over the toll-barge at the stern rail, then interact again to cast off into Chapter 8. Before then it only says to light the beacon first.

## Automated verify runs

```bash
dotnet build TheUnbinding.sln -c Debug
UNBINDING_VERIFY_CH7=1 godot --headless --path . res://scenes/chapter_07/tollstone_greybox.tscn
echo $?
```

| Variable | Values | What it does |
| --- | --- | --- |
| `UNBINDING_VERIFY_CH7` | `1` | Plays the arrival, Vane’s hail, the repel, the snare, the drift log, three anchors, and the beacon, then quits |
| `UNBINDING_VERIFY_CH7_CHOICE` | `0`, `1`, `2` | Swashbuckler, Curious Explorer (default), or Direct & Pragmatic |
| `UNBINDING_VERIFY_CH7_HINT` | `0`, `1` | Skip the optional hint (default), or ask Orin before the drift log |
| `UNBINDING_VERIFY_CH6_TO_CH7` | `1` | Verifies the Mirror Coast milestone, locks the Tollstone heading, then runs Chapter 7 |
| `UNBINDING_VERIFY_CH7_TO_CH8` | `1` | Verifies the Tollstone milestone, boards the toll-barge, then runs Chapter 8 (see [chapter-08-run.md](chapter-08-run.md)) |
| `UNBINDING_VERIFY_TIMEOUT` | seconds | Watchdog limit (default `300`) |

Exit code `0` means every beat completed with the whole crew, `1` means a beat was missing, and `2` means the run did not finish before the watchdog limit. The Chapter 6 watchdog stands down once its scene is gone, so it cannot interrupt Chapter 7 after the handoff.

Run all three voices, the hint variation, and the Chapter 6-to-7 handoff with one command:

```bash
tools/run-chapter7-regression.sh
```
