# Chapter 2 — The Sunken Library

Playable gameplay script for the second chapter. Target length once built: **15 to 20 minutes**.

| | |
| --- | --- |
| **Setting** | The Sunken Library, a flooded archive realm |
| **Perspective** | Third-person 3D, over-the-shoulder camera |
| **Companion met** | Orin, the archivist |
| **Core fantasy** | Follow a distress beacon, restore a quiet archive, take a librarian aboard |
| **Difficulty** | Heroic story mode. No grinding, no fail walls. |

**Design goal:** arrive from Chapter 1’s distress beacon, meet Orin, play a gentle Myst-style library puzzle, and leave with Orin following beside Bramble. Locking the Twilight heading starts Chapter 3.

Every choice shifts flavour, pacing, or lore. Progress is never locked out.

## Flow

1. Scene 1: Arrival Dock — The Lantern, Bramble, first steps on the quay  
2. Scene 2: Flooded Archive Hall — walkways, lore plaques, water recovery  
3. Scene 3: Meet Orin — three-voice greeting  
4. Scene 4: Archive Lenses — gentle matching puzzle with optional hints  
5. Scene 5: Waystone — Orin joins, heading toward the Twilight Bazaar  

---

## Scene 1 — Arrival Dock

**Goal:** Moor The Lantern at the Sunken Library and step onto the quay.  
**Mechanics:** Short skippable settle, free look, Bramble already following.

### Beats

1. **Quiet arrival.** The camera frames The Lantern at a stone-and-brass dock. Skip with one confirm, or wait.
2. **Bramble aboard.** The companion slot is Bramble. He follows as soon as walk and look return.
3. **Open quay.** A practice plaque sits near spawn. The flooded hall is ahead. Nothing here fails.

> “The distress beacon is quiet now. The library is listening.”  
> — Bramble, after the jump

---

## Scene 2 — Flooded Archive Hall

**Goal:** Cross the raised walkways and read the drowned stacks.  
**Mechanics:** Guardrails, generous interact, fall recovery. Optional lore.

### Beats

1. **Raised walkways.** Timber spans cross shallow water. Rails keep the path forgiving.
2. **Water recovery.** If the captain steps into the water, story mode returns them to the last safe footing. There are no fall deaths.
3. **Lore plaques.** Optional plaques name the flooded stacks, Orin’s beacon, and the sleeping waystone. Curious Explorer also receives a codex note. Skipping them never blocks the meeting.

---

## Scene 3 — Meet Orin

**Goal:** Speak with Orin, the archivist who sent the beacon.  
**Mechanics:** First Chapter 2 branching conversation. Three voices, every choice continues.

### Beats

1. **The lectern.** Orin looks up from a floating folio in a dry alcove.
2. **Three greetings.** Pick Dashing Swashbuckler, Curious Explorer, or Direct & Pragmatic.
3. **The gallery opens.** Every choice leads to the archive lenses.

> “You followed the beacon. Good. I am Orin. The Sunken Library still remembers the old network, if we can wake its lenses.”  
> — Orin, Archivist

### Dialogue choices

| Voice | Line | Result |
| --- | --- | --- |
| Dashing Swashbuckler | “A library underwater? Then let’s make a splash of an entrance.” | Orin allows the flourish, then points to the lenses. |
| Curious Explorer | “What happened here? Who sent the distress beacon?” | Orin explains the drowned stacks. Adds a journal note. |
| Direct & Pragmatic | “We followed the beacon. What do you need?” | Orin names the three lenses at once. Clean start. |

---

## Scene 4 — Archive Lenses

**Goal:** Align three archive lenses with the waystone rings and wake the planar waystone.  
**Mechanics:** Myst-style tactile matching. One press turns a lens one step. Optional escalating hints from Orin.

### Beats

1. **Three lenses.** Tide, Codex, and Waystone. Match each lens to the glowing ring beside it.
2. **Readable clicks.** A lens chimes and lights when it aligns. There is no timing, dragging, or rapid input.
3. **Optional hints.** Ask Orin at the hint lectern. The first ask explains the matching and does not solve a lens. A later ask names the next symbol. Asking again can turn one lens one gentle step.
4. **The waystone wakes.** The last lens opens the archive gate. There is no fail state.

---

## Scene 5 — Orin Joins

**Goal:** Take Orin aboard and read the next heading.  
**Mechanics:** Second companion follows beside Bramble. Locking the Twilight heading starts Chapter 3.

### Beats

1. **Orin joins.** Confirm through the join lines. Orin becomes a following companion on the captain’s other side.
2. **Bramble stays.** Both companions follow. Neither replaces the other.
3. **Twilight heading.** The waystone writes a heading toward the Twilight Bazaar and Vesper. The first interact reads the heading. A second interact locks it and starts Chapter 3. Leaving it unlocked never blocks the Chapter 2 ending.

> “If you will have me, Captain, I can follow, keep the lore straight, and offer a hint when a mechanism goes quiet.”  
> — Orin, asking to join

---

## Forgiving gameplay rules

| Area | How Chapter 2 handles it |
| --- | --- |
| Puzzles | Clear visual cues. Optional gentle hints from Orin on request. |
| Traversal | Wide halls, guardrails, water recovery. No fall deaths. |
| Dialogue | Three voices. Every greeting opens the gallery. |
| Companions | Bramble follows from arrival. Orin follows after the puzzle. |
| Progression | Optional plaques and an unread heading never block the milestone. |

## Dialogue tone guide

- **Dashing Swashbuckler** — witty, bold, theatrical.
- **Curious Explorer** — observant and lore-hungry. Extra backstory from Orin and the plaques.
- **Direct & Pragmatic** — decisive and resourceful. Names the work and gets to it.

## Greybox mapping

The starter scene `scenes/chapter_02/sunken_library_greybox.tscn` plays Scene 1 through Scene 5 on the greybox. Geometry is assembled in code by `SunkenLibraryLevel`. Locking the Twilight heading starts Chapter 3, The Twilight Bazaar.

How to open Chapter 2 from Chapter 1, or launch it directly, is in [chapter-02-run.md](chapter-02-run.md). The playtest list is [chapter-02-pre-alpha-checklist.md](chapter-02-pre-alpha-checklist.md).
