# Chapter 3 pre-alpha test checklist

Use this list while playing **The Twilight Bazaar** from the arrival dock through the Glass Garden heading handoff. Placeholder art and greybox geometry are expected.

Play from Chapter 2’s locked Twilight heading, or launch `scenes/chapter_03/twilight_bazaar_greybox.tscn` directly. How to run it is in [chapter-03-run.md](chapter-03-run.md).

After Vesper joins, read the Glass Garden heading at the signal arch, then interact again to start Chapter 4. Chapter 3 verify still ends on the Bazaar side.

## Before you start

- [ ] Chapter 3 opens on the arrival dock with The Lantern, Bramble, and Orin.
- [ ] Direct launch works from the Chapter 3 scene, `UNBINDING_CHAPTER3=1`, or `--chapter3`.
- [ ] Keyboard and mouse work. A gamepad is optional.

## Comfortable controls

- [ ] Walk, look, toggle sprint, jump, interact, and confirm match Chapter 1.
- [ ] Interact and confirm stay single-press. Dialogue never needs rapid tapping.
- [ ] If the captain steps off the bazaar walkway, they recover to the last safe footing.

## No fail walls

- [ ] Walkways have guardrails. Fall recovery never kills the captain.
- [ ] Vesper’s flourish has no fail state. One press clears the ruffians.
- [ ] The broker-shutter puzzle has no fail state. A wrong lantern can be turned again.
- [ ] Optional plaques, hints, and the unread Glass Garden heading never block the milestone.

## Optional hints

- [ ] Orin’s hint lectern is optional.
- [ ] The first hint explains the matching and does not solve a shutter.
- [ ] A later ask can name the next shutter. Asking again can turn one shutter one gentle step.
- [ ] You can finish the three shutters without asking for a hint.

## Three dialogue voices never lock progress

- [ ] Vesper offers **Dashing Swashbuckler**, **Curious Explorer**, and **Direct & Pragmatic**.
- [ ] Every greeting opens the vault lane. Curious Explorer adds a journal note. Direct & Pragmatic names the flourish and shutter work at once.

## Placeholder art

- [ ] The Lantern, Vesper, Bramble, Orin, shutters, and the signal arch are greybox or labelled placeholders.
- [ ] Scene labels 1–5 are readable enough to follow the visit.

## Scene 1 — Arrival Dock

- [ ] The camera settles on The Lantern at the quay. Skip with confirm, or wait.
- [ ] Bramble and Orin follow after walk and look return.

## Scene 2 — Bazaar Walkways

- [ ] Raised walkways reach Vesper’s stall.
- [ ] Optional lore plaques can be read or skipped.

## Scene 3 — Meet Vesper

- [ ] Speaking with Vesper starts the three-voice greeting.
- [ ] Every choice continues to the vault lane.

## Scene 4 — Vault and Ruffians

- [ ] One press calls Vesper’s flourish and drives the ruffians into spice sacks.
- [ ] Three shutters turn one step per interact and match Dawn, Dusk, or Twilight.
- [ ] The last shutter wakes the signal arch and opens the broker vault.

## Scene 5 — Vesper Joins

- [ ] Vesper joins and follows behind Bramble and Orin without crowding the camera.
- [ ] The first signal-arch interaction reads the Glass Garden heading; the second locks it and starts Chapter 4.

## After the run

- [ ] You reached the Chapter 3 milestone without a fail wall.
- [ ] `UNBINDING_VERIFY_CH3=1` still finishes at the Bazaar signal arch.
- [ ] No choice locked you out of a later beat.
- [ ] Controls stayed comfortable for the whole visit.
