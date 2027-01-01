# Run Chapter 4 greybox

The Glass Garden is a first playable slice reached by locking Chapter 3’s signal-arch heading. It also launches directly with Bramble, Orin, and Vesper already initialized as following companions.

## What you need

Use Godot 4.8 .NET and the .NET 10 SDK. Setup and the project build are in the [README](../README.md) and [CONTRIBUTING.md](../CONTRIBUTING.md).

## Start from Chapter 3

1. Finish the Twilight Bazaar encounter and Vesper’s join dialogue.
2. Walk to the signal arch and interact once to read the Glass Garden heading.
3. Interact a second time to lock the heading. The Lantern sets course and Chapter 4 starts.
4. After the Glass Garden heart milestone, follow the path to the Clockwork Foundry heading. Read it once, then interact again to lock it and enter Chapter 5.

Chapter 3 verify (`UNBINDING_VERIFY_CH3=1`) still ends at the bazaar signal arch. Regular Chapter 4 verify (`UNBINDING_VERIFY_CH4=1`) still ends in the Glass Garden; the separate `UNBINDING_VERIFY_CH4_TO_CH5=1` mode verifies the garden milestone and then tests the heading handoff.

## Launch Chapter 4 directly

From the Godot editor, open `scenes/chapter_04/glass_garden_greybox.tscn` and run the current scene.

From a terminal, after the C# project has been built once:

```bash
dotnet build TheUnbinding.sln
godot --path . res://scenes/chapter_04/glass_garden_greybox.tscn
```

## Play notes

1. Skip the short arrival settle with confirm, or wait. Bramble, Orin, and Vesper follow the captain.
2. Follow the open garden path to the glowing heart beneath the glass canopy.
3. Interact with the heart three times, at your own pace. Each touch answers one quiet pulse; extra touches after completion do not restart it.
4. Ask Orin at the nearby lectern for optional guidance. A hint explains the three pulses but never advances the mechanism.
5. The third pulse wakes the garden canopy and completes the Chapter 4 milestone. There is no fail state.

Controls remain the same: toggle sprint, single-press interact and confirm, and generous interaction range.

## Automated verify runs

```bash
dotnet build TheUnbinding.sln -c Debug
UNBINDING_VERIFY_CH4=1 godot --headless --path . res://scenes/chapter_04/glass_garden_greybox.tscn
echo $?
```

| Variable | Values | What it does |
| --- | --- | --- |
| `UNBINDING_VERIFY_CH4` | `1` | Plays the Chapter 4 arrival, mechanism, and completion path, then quits |
| `UNBINDING_VERIFY_CH4_HINT` | `0`, `1` | Skip the optional hint (default), or ask Orin before the mechanism |
| `UNBINDING_VERIFY_TIMEOUT` | seconds | Watchdog limit (default `300`) |

Exit code `0` means the crew and mechanism completed, `1` means a beat was missing, and `2` means the run did not finish before the watchdog limit.

Run both hint variations and the automated Chapter 3-to-4 scene handoff with one command:

```bash
tools/run-chapter4-regression.sh
```