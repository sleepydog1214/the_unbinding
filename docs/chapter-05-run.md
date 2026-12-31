# Run Chapter 5 greybox

The Clockwork Foundry is a first playable slice reached by locking Chapter 4’s heading after waking the Glass Garden heart. It also launches directly with Bramble, Orin, and Vesper initialized as following companions.

## What you need

Use Godot 4.8 .NET and the .NET 10 SDK. Setup and the project build are in the [README](../README.md) and [CONTRIBUTING.md](../CONTRIBUTING.md).

## Start from Chapter 4

1. Complete the three-pulse Glass Garden heart.
2. Walk to the Clockwork Foundry heading at the end of the garden path.
3. Interact once to read it, then a second time to lock the heading and start Chapter 5.

Regular Chapter 4 verify (`UNBINDING_VERIFY_CH4=1`) still ends in the Glass Garden. The separate `UNBINDING_VERIFY_CH4_TO_CH5=1` mode verifies the garden milestone and follows the heading into Chapter 5.

After the flywheel milestone, walk to the Mirror Coast heading at the end of the foundry walkway. Interact once to read it, then a second time to lock it and start Chapter 6. Regular Chapter 5 verify (`UNBINDING_VERIFY_CH5=1`) still ends at the Foundry; `UNBINDING_VERIFY_CH5_TO_CH6=1` verifies Chapter 5 and follows the heading into Chapter 6.

## Launch Chapter 5 directly

From the Godot editor, open `scenes/chapter_05/clockwork_foundry_greybox.tscn` and run the current scene.

From a terminal, after the C# project has been built once:

```bash
dotnet build TheUnbinding.sln
godot --path . res://scenes/chapter_05/clockwork_foundry_greybox.tscn
```

## Play notes

1. Skip the short arrival settle with confirm, or wait. Bramble, Orin, and Vesper follow the captain.
2. Read the old-network ledger near the start of the brass walkway. It explains the cost of the old network before the machinery is touched.
3. Divert the steam to the quiet return pipe. Trying this before reading the ledger simply points you back to it.
4. Release the flywheel only after the steam is diverted. Trying early explains the safe order and does not cause a failure.
5. Orin’s nearby hint is optional and does not advance the mechanism. Repeat interactions are safe; the milestone completes when the flywheel turns freely.

## Automated verify runs

```bash
dotnet build TheUnbinding.sln -c Debug
UNBINDING_VERIFY_CH5=1 godot --headless --path . res://scenes/chapter_05/clockwork_foundry_greybox.tscn
echo $?
```

| Variable | Values | What it does |
| --- | --- | --- |
| `UNBINDING_VERIFY_CH5` | `1` | Plays the Chapter 5 arrival, ledger, safe steam diversion, and flywheel release, then quits |
| `UNBINDING_VERIFY_CH5_HINT` | `0`, `1` | Skip the optional hint (default), or ask Orin before the ledger |
| `UNBINDING_VERIFY_CH4_TO_CH5` | `1` | Verifies the Glass Garden milestone, locks its heading, then runs Chapter 5 |
| `UNBINDING_VERIFY_CH5_TO_CH6` | `1` | Verifies the Foundry milestone, locks its heading, then runs Chapter 6 |
| `UNBINDING_VERIFY_TIMEOUT` | seconds | Watchdog limit (default `300`) |

Exit code `0` means the crew and mechanism completed, `1` means a beat was missing, and `2` means the run did not finish before the watchdog limit.

Run the Chapter 5 hint variations and the automated Chapter 4-to-5 handoff with one command:

```bash
tools/run-chapter5-regression.sh
```