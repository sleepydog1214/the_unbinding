# Chapter 3 — The Twilight Bazaar

Playable gameplay script for the third chapter. Target length once built: **15 to 20 minutes**.

| | |
| --- | --- |
| **Setting** | The Twilight Bazaar, a lantern-lit market realm |
| **Perspective** | Third-person 3D, over-the-shoulder camera |
| **Companion met** | Vesper, the duelist |
| **Core fantasy** | Follow the Twilight heading, clear a quiet market lane, take a duelist aboard |
| **Difficulty** | Heroic story mode. No grinding, no fail walls. |

**Design goal:** arrive from Chapter 2’s Twilight heading, meet Vesper, play a forgiving bazaar encounter and shutter puzzle, take Vesper aboard beside Bramble and Orin, then read and lock the Glass Garden heading to continue into Chapter 4.

Every choice shifts flavour, pacing, or lore. Progress is never locked out.

## Flow

1. Scene 1: Arrival Dock — The Lantern, Bramble, Orin, first steps on the quay  
2. Scene 2: Bazaar Walkways — lantern-lit stalls, lore plaques, fall recovery  
3. Scene 3: Meet Vesper — three-voice greeting  
4. Scene 4: Vault and Ruffians — stylish flourish, then broker shutters with optional hints  
5. Scene 5: Signal Arch — Vesper joins, then the Glass Garden heading launches Chapter 4

---

## Scene 1 — Arrival Dock

**Goal:** Moor The Lantern at the Twilight Bazaar and step onto the quay.  
**Mechanics:** Short skippable settle, free look, Bramble and Orin already following.

### Beats

1. **Quiet arrival.** The camera frames The Lantern at a dusk-stone dock. Skip with one confirm, or wait.
2. **Crew aboard.** Bramble and Orin follow as soon as walk and look return.
3. **Open quay.** A practice plaque sits near spawn. The market lane is ahead. Nothing here fails.

> “The Twilight heading is quiet now. The bazaar is listening.”  
> — Orin, after the jump

---

## Scene 2 — Bazaar Walkways

**Goal:** Cross the lantern-lit stalls and read the market.  
**Mechanics:** Guardrails, generous interact, fall recovery. Optional lore.

### Beats

1. **Raised walkways.** Timber spans cross the lower market. Rails keep the path forgiving.
2. **Fall recovery.** If the captain steps off the walkway, story mode returns them to the last safe footing. There are no fall deaths.
3. **Lore plaques.** Optional plaques name the stalls, the night watch, and the sleeping signal arch. Curious Explorer also receives a codex note. Skipping them never blocks the meeting.

---

## Scene 3 — Meet Vesper

**Goal:** Speak with Vesper, the duelist who kept a stall after the Unbinding.  
**Mechanics:** First Chapter 3 branching conversation. Three voices, every choice continues.

### Beats

1. **The stall.** Vesper leans on a shuttered stall in a lantern alcove.
2. **Three greetings.** Pick Dashing Swashbuckler, Curious Explorer, or Direct & Pragmatic.
3. **The vault lane opens.** Every choice leads to the ruffians and the broker shutters.

> “You followed the heading. Good. I am Vesper. The Twilight Bazaar still trades in quiet favours, if we can open the broker vault.”  
> — Vesper, Duelist

### Dialogue choices

| Voice | Line | Result |
| --- | --- | --- |
| Dashing Swashbuckler | “A twilight market and a locked vault? Sounds like my kind of evening.” | Vesper allows the flourish, then points to the ruffians and shutters. |
| Curious Explorer | “Who shuttered the broker vault, and why is the bazaar so quiet?” | Vesper explains the Syndicate night watch. Adds a journal note. |
| Direct & Pragmatic | “Ruffians on the lane. Vault behind them. What do you need?” | Vesper names the flourish and the three shutters at once. Clean start. |

---

## Scene 4 — Vault and Ruffians

**Goal:** Drive the bazaar ruffians off the vault lane, then align three broker shutters and wake the signal arch.  
**Mechanics:** One-press flourish. Myst-style tactile matching. Optional escalating hints from Orin. Stylish teamwork from Vesper.

### Beats

1. **Ruffians on the lane.** Three bazaar ruffians block the broker vault. Walk to the cue and press **E** or **X** once. Vesper’s flourish sends them harmlessly into spice sacks. There is no combat grind, rapid input, or fail wall.
2. **Three shutters.** Dawn, Dusk, and Twilight. Match each shutter to the glowing stall ring beside it.
3. **Readable clicks.** A shutter chimes and lights when it aligns. There is no timing, dragging, or rapid input.
4. **Optional hints.** Ask Orin at the hint lectern. The first ask explains the matching and does not solve a shutter. A later ask names the next lantern. Asking again can turn one shutter one gentle step.
5. **The signal arch wakes.** The last shutter opens the broker vault. There is no fail state.

---

## Scene 5 — Vesper Joins

**Goal:** Take Vesper aboard and read the next heading.  
**Mechanics:** Third companion follows behind Bramble and Orin. The heading takes two deliberate interactions: read, then lock to set course.

### Beats

1. **Vesper joins.** Confirm through the join lines. Vesper becomes a following companion behind the captain, clear of Bramble, Orin, and the camera.
2. **The crew stays.** Bramble and Orin keep following. Vesper does not replace them.
3. **Glass Garden heading.** The first interact reads the heading. A second interact locks it and starts Chapter 4. Chapter 3 verify still ends on this side of the arch.

> “If you will have me, Captain, I can follow, keep the lane clear, and take the flourish when a stall goes quiet.”  
> — Vesper, asking to join

---

## Forgiving gameplay rules

| Area | How Chapter 3 handles it |
| --- | --- |
| Encounter | One press calls Vesper’s flourish. Ruffians leave without a fail state. |
| Puzzles | Clear visual cues. Optional gentle hints from Orin on request. |
| Traversal | Wide stalls, guardrails, fall recovery. No fall deaths. |
| Dialogue | Three voices. Every greeting opens the vault lane. |
| Companions | Bramble and Orin follow from arrival. Vesper follows after the vault. |
| Progression | Optional plaques and an unread heading never block the milestone. |

## Dialogue tone guide

- **Dashing Swashbuckler** — witty, bold, theatrical.
- **Curious Explorer** — observant and lore-hungry. Extra backstory from Vesper and the plaques.
- **Direct & Pragmatic** — decisive and resourceful. Names the work and gets to it.

## Greybox mapping

The starter scene `scenes/chapter_03/twilight_bazaar_greybox.tscn` plays Scene 1 through Scene 5 on the greybox. Geometry is assembled in code by `TwilightBazaarLevel`. Locking the signal-arch heading launches [Chapter 4, The Glass Garden](chapter-04-run.md).

How to open Chapter 3 from Chapter 2, or launch it directly, is in [chapter-03-run.md](chapter-03-run.md). The playtest list is [chapter-03-pre-alpha-checklist.md](chapter-03-pre-alpha-checklist.md).
