## Summary

<!-- What changed, and why. -->

## How to test

- [ ] `dotnet build TheUnbinding.sln`
- [ ] `dotnet test TheUnbinding.sln`
- [ ] `tools/run-chapter1-regression.sh` (needs Godot 4.8 .NET on PATH or `GODOT_BIN`)
- [ ] Play the affected Chapter 1 scenes if the change is player-facing

## Checklist

- [ ] Gameplay stays Chapter 1 only. Chapter 2 is not started.
- [ ] Godot scene edits are limited to the scenes this change needs.
- [ ] `.godot/`, `bin/`, `obj/`, `.idea/`, and personal Rider files are not committed.
- [ ] CI is expected to pass: build, unit tests, regression, and the Windows artifact.
