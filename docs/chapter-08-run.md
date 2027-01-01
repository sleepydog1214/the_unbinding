# Run Chapter 8 greybox

The Drift Breakout is a first playable slice reached by boarding the toll-barge at the end of Chapter 7, after the distress beacon is lit. It also launches directly with Bramble, Orin, and Vesper initialized as following companions.

The story beats are in [chapter-08-script.md](chapter-08-script.md). The play checklist is [chapter-08-pre-alpha-checklist.md](chapter-08-pre-alpha-checklist.md).

## What you need

Use Godot 4.8 .NET and the .NET 10 SDK. Setup and the project build are in the [README](../README.md) and [CONTRIBUTING.md](../CONTRIBUTING.md).

## Start from Chapter 7

1. Finish the Tollstone: drift log, three drift anchors, and the distress beacon.
2. Walk to the stern rail behind the toll-light.
3. Interact once to look over the toll-barge, then a second time to cast off and start Chapter 8.

Regular Chapter 7 verify (`UNBINDING_VERIFY_CH7=1`) still ends on the Tollstone. The separate `UNBINDING_VERIFY_CH7_TO_CH8=1` mode verifies the Tollstone milestone and follows the toll-barge into Chapter 8.

## Launch Chapter 8 directly

From the Godot editor, open `scenes/chapter_08/gilded_anchorage_greybox.tscn` and run the current scene.

From a terminal, after the C# project has been built once:

```bash
dotnet build TheUnbinding.sln
godot --path . res://scenes/chapter_08/gilded_anchorage_greybox.tscn
```

## Play notes

1. Skip the arrival settle with confirm, or wait. Marrow speaks at once.
2. Advance Marrow’s lines with confirm and pick any of the three voices with the wheel, the mouse, or the 1, 2, and 3 keys.
3. Read the harbormaster’s ledger beside Marrow.
4. Release the bow, midships, and stern clamps along the east pier, in any order.
5. Take the helm at the gangway at the far end of the pier. Skip the breakout cutscene with confirm, or watch.
6. Orin’s hint lectern near the arrival steps is optional and never advances the mechanism.

## Automated verify runs

```bash
dotnet build TheUnbinding.sln -c Debug
UNBINDING_VERIFY_CH8=1 godot --headless --path . res://scenes/chapter_08/gilded_anchorage_greybox.tscn
echo $?
```

| Variable | Values | What it does |
| --- | --- | --- |
| `UNBINDING_VERIFY_CH8` | `1` | Plays the arrival, Marrow’s greeting, the ledger, three clamps, the helm, and the breakout, then quits |
| `UNBINDING_VERIFY_CH8_CHOICE` | `0`, `1`, `2` | Swashbuckler, Curious Explorer (default), or Direct & Pragmatic |
| `UNBINDING_VERIFY_CH8_HINT` | `0`, `1` | Skip the optional hint (default), or ask Orin before the ledger |
| `UNBINDING_VERIFY_CH7_TO_CH8` | `1` | Verifies the Tollstone milestone, boards the toll-barge, then runs Chapter 8 |
| `UNBINDING_VERIFY_TIMEOUT` | seconds | Watchdog limit (default `300`) |

Exit code `0` means every beat completed with the whole crew, `1` means a beat was missing, and `2` means the run did not finish before the watchdog limit. The Chapter 7 watchdog stands down once its scene is gone.

Run all three voices, the hint variation, and the Chapter 7-to-8 handoff with one command:

```bash
tools/run-chapter8-regression.sh
```
