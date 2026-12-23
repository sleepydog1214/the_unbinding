# Chapter 1 — The Sky-Port Escape

Playable gameplay script for the first chapter. Target length once built: **15 to 20 minutes**.

| | |
| --- | --- |
| **Setting** | Vespera Sky-Port, Outer Rim |
| **Perspective** | Third-person 3D, over-the-shoulder camera |
| **Companion met** | Bramble, porcelain-and-brass ship construct |
| **Core fantasy** | Swashbuckling escape, ship awakening, first planar jump |
| **Difficulty** | Heroic story mode. No grinding, no fail walls. |

**Design goal:** teach movement, camera, branching dialogue, and a gentle Myst-style mechanism inside one escape, then land the player on the hub ship ready for Chapter 2.

Every choice shifts flavour, pacing, or lore. Progress is never locked out.

## Flow

1. Scene 1: Cloud-Port Alley — ambush and first dialogue wheel  
2. Scene 2: Swaying Catwalks — chase, then zip-trolley **or** drawbridge  
3. Scene 3: Berth Nine — three-lock mooring puzzle  
4. Scene 4: Helm — Bramble awakens, heroic repel  
5. Scene 5: Closing Gate — planar jump into starlit mist  

---

## Scene 1 — The Cloud-Port Alley

**Goal:** Escape Captain Vane’s Gilded Syndicate ambush in the upper market alley.  
**Mechanics:** Free camera look, relaxed movement, first branching dialogue wheel.

### Beats

1. **Opening panorama.** Camera glides past wind-chimes and moored sky-skiffs, then settles behind the captain browsing a relic stall. A small brass compass key starts humming.
2. **The cornering.** Three Gilded Syndicate ruffians step out of the fog, led by Captain Vane. They want the compass key found in the old ruins.
3. **Heroic first move.** Pick an opening line. Whether the captain bluffs, jokes, or kicks over a barrel of luminous dye, Vane’s crew stumbles back and the alley gate opens toward the catwalks.

> “Hand over the Wayfarer key, friend. You have no idea what you are holding, and I hate ruining a good coat over paperwork.”  
> — Captain Vane, Gilded Syndicate

### Dialogue choices

| Voice | Line / action | Result |
| --- | --- | --- |
| Dashing Swashbuckler | Toss the key, catch it: “Come take it, Captain.” | Flashy flourish. Vane laughs and orders a chase without drawing heavy weapons. |
| Curious Explorer | “Wait—you called this a Wayfarer key? What does it open?” | Vane slips and mentions the derelict ship in Berth Nine. Adds journal lore. |
| Direct & Pragmatic | Kick the dye-cask into the lantern braziers and bolt. | Harmless golden smoke. Clean head start. |

---

## Scene 2 — The Swaying Catwalks

**Goal:** Cross the suspended harbor walkways and reach Berth Nine ahead of the Syndicate.  
**Mechanics:** Sprint, forgiving auto-vaulting, interactive environment triggers.

### Beats

1. **Fluid traversal.** Run the wooden sky-bridges. Low crates and gaps auto-vault when sprinting. No pixel-perfect platforming, no falling deaths.
2. **Swashbuckling set piece.** A cargo crane blocks the bridge. Use the brass counterweight pulley to swing a sail-boom across the path, knocking two scouts harmlessly into wool bales.
3. **The forked crossing.** Cut the winch rope to drop a drawbridge, or ride a brass zip-trolley onto the drydock roof.

> “Grab the line! Wait—no, not the wool bales again!”  
> — Syndicate Scout, mid-tumble

### Route choices

| Route | Action | Result |
| --- | --- | --- |
| Zip-trolley (scenic) | Ride the brass trolley across the harbor gap | Camera swoop over the sky-port. Lands beside the gangplank. |
| Drawbridge (calm) | Release the counterweight to raise the drawbridge | Vane is stranded on the far pier. Berth Nine can be explored unhurried. |

Both routes lead to Scene 3.

---

## Scene 3 — Berth Nine and The Lantern

**Goal:** Board the derelict Wayfarer sloop and release its three ancient anchor locks.  
**Mechanics:** Myst-style tactile inspection and a gentle three-point mooring puzzle.

### Beats

1. **First sight of home.** Berth Nine is a forgotten conservatory dock. Vines curl around a brass-and-timber sloop. The compass key pulses with the hull.
2. **The three mooring locks.** Three glowing bronze winches hold the ship. Each uses a visual symbol matching the hull rings. Rotate them into alignment (about 60 seconds) with chimes and light when a lock clicks.
3. **Crossing the gangplank.** The last lock releases. Amber deck-lanterns ignite one by one. Vane’s skiff approaches as the captain steps aboard.

> “She has been asleep for a hundred years—and she just lit every lantern on deck for you.”  
> — Dockmaster’s log, carved beside the helm

### Optional approach

| Voice | Action | Result |
| --- | --- | --- |
| Curious Explorer | Inspect the dockmaster’s logbook before boarding | Reveals the ship’s name, The Lantern, and hints at a dormant crewman below. Codex entry. |
| Direct & Pragmatic | Vault onto the deck as the gangplank rises | Immediate launch while Vane’s crew pounds on the shutters. |

---

## Scene 4 — The Helm and Bramble

**Goal:** Slot the compass key into the helm and wake the ship’s construct.  
**Mechanics:** Companion introduction, ship interaction, first heroic defense.

### Beats

1. **Slotting the key.** Insert the compass key into the astrolabe pedestal. Star-rings spin up. The ship lifts off the drydock cradle.
2. **Meet Bramble.** An alcove opens. Bramble, a tall porcelain-and-brass automaton, dusts off his lapel and greets the new Captain.
3. **Boarding party repelled.** Two Syndicate boarders grapple the rear rail. Bramble raises the arcane pulse-shield. One heroic repel burst sends them floating safely onto Vane’s skiff on gravity cushions.

> “Good evening, Captain. We appear to be one hundred and twelve years behind schedule, and there are uninvited gentlemen scraping the varnish.”  
> — Bramble, Ship’s Construct

### Dialogue choices

| Voice | Line | Result |
| --- | --- | --- |
| Trusting / Explorer | “Glad you’re awake, Bramble—take navigation while I hold the helm.” | Bramble plots a smooth arc toward the planar gate. Builds rapport. |
| Playful / Swashbuckler | “Don’t worry about the varnish—let’s see what this ship can really do.” | Dry brace, then a dramatic barrel-roll out of the drydock. |

---

## Scene 5 — Through the Closing Gate

**Goal:** Fly The Lantern out of Vespera’s airspace and through the unstable planar gate.  
**Mechanics:** Breezy steering set piece (impossible to crash), then calm hub-ship exploration.

### Beats

1. **Breaking free of the port.** Steer through floating lantern buoys while Vane’s skiff falls behind. Friendly wind-currents keep the ship aligned.
2. **The planar jump.** The gate ring shimmers ahead. The Lantern slips through in golden dust. The portal closes. The Syndicate is stranded.
3. **Quiet after the thrill.** Music softens. The ship floats in starlit mist. Bramble points to the Chart Table and a faint distress beacon from Chapter 2: The Sunken Library.

> “Well flown, Captain. Only three minor structural complaints—none of which I shall mention until after tea.”  
> — Bramble, after the jump

### After the jump

| Voice | Action | Result |
| --- | --- | --- |
| Curious Explorer | Walk The Lantern and inspect the Chart Room | Hub-ship downtime. Chat with Bramble about the Unbinding. |
| Eager / Pragmatic | Lock in the distress beacon | Chapter 1 ends with the heading set. Normal play then enters Chapter 2. |

---

## Forgiving gameplay rules

| Area | How The Unbinding handles it |
| --- | --- |
| Combat | Heroic, stylish encounters. Abilities feel empowering and story-driven. |
| Puzzles | Clear visual cues. Optional gentle hints from Bramble or Orin on request. |
| Traversal | Smooth auto-vaulting and guardrails on high catwalks. No fall deaths. |
| Progression | Milestone upgrades from exploration, relics, and story choices. No XP farming. |

## Dialogue tone guide

- **Dashing Swashbuckler** — witty, bold, theatrical. Dramatic escapes and banter with Vane and Vesper.
- **Curious Explorer** — observant and lore-hungry. Extra backstory from Bramble, Orin, and inscriptions.
- **Direct & Pragmatic** — decisive and resourceful. Mechanical solutions and fast getaways.

## Greybox mapping

The starter scene `scenes/chapter_01/sky_port_greybox.tscn` now plays Scene 1 through Scene 5 on the greybox. Locking the distress beacon starts Chapter 2, The Sunken Library.

**Scene 1 in the current build**

1. The camera settles behind the captain at the relic stall while the compass key hums. Skip with one confirm: Space, click, Enter, E, or gamepad A / X.
2. Captain Vane and three Gilded Syndicate placeholders corner the captain. Advance each line with the same single confirm. No rapid input.
3. The dialogue wheel offers the three script voices. Click a line, or highlight with move / look and confirm. Every choice opens the alley gate toward the catwalks. Curious Explorer adds a short journal note about Berth Nine. Direct & Pragmatic kicks the dye-cask and fills the alley with harmless golden smoke.
4. After the gate opens, walk through onto the swaying catwalks. Scene 2 begins.

**Scene 2 in the current build**

1. The Syndicate chases across the timber catwalks. The chase never catches the captain and never fails the scene. Guardrails keep the path forgiving. Low crates and the small gap auto-vault when the captain moves into them. No precise timing.
2. A cargo crane blocks the bridge. One interact on the brass counterweight pulley swings the sail-boom and knocks two scouts harmlessly into wool bales.
3. The fork offers both routes to Berth Nine. The zip-trolley is one interact, a camera swoop, and a landing beside the gangplank. The drawbridge is one interact to release the counterweight; after the captain reaches the far pier, the bridge rises and Vane is stranded. Berth Nine can be explored unhurried.
4. Landing at Berth Nine ends Scene 2 and starts Scene 3. Neither route locks progress.

**Scene 3 in the current build**

1. From either Scene 2 route, a short low-angle reveal frames The Lantern in the forgotten drydock. The compass key pulses with the hull. Skip with one confirm, or wait.
2. Three bronze mooring locks use visual symbol matching. Each lock shows Star, Wave, or Lantern. One interact press turns the dial one step. No precise timing, dragging, or rapid input. A lock chimes and lights when it matches its hull ring.
3. An optional hint plaque uses the same interact press. The first hint explains the matching and does not solve a lock. A later ask can name the next symbol, and asking again can turn one lock one gentle step.
4. Optional flavour never locks progress. The dockmaster’s logbook names The Lantern and a dormant crewman; Curious Explorer also receives a codex note. Direct & Pragmatic can board promptly once the locks release.
5. The last lock lights the amber deck lanterns and opens the gangplank. The captain boards The Lantern. Vane’s skiff may approach. Scene 3 ends on the deck and Scene 4 begins.

**Scene 4 in the current build**

1. After boarding, walk the compact bridge to the astrolabe helm. One interact press slots the compass key. Star-rings spin up and The Lantern lifts off the drydock cradle. No precise timing.
2. An alcove opens. Bramble, a tall porcelain-and-brass placeholder, greets the captain. The companion slot becomes Bramble and follows.
3. The dialogue wheel offers both Scene 4 voices even if Scene 1 used a different voice. Curious Explorer / trusting lets Bramble take navigation and plot a smooth arc. Dashing Swashbuckler / playful braces, then barrel-rolls out of the drydock. Either choice continues. Neither locks progress.
4. Two Syndicate boarders grapple the rear rail. One interact with Bramble’s pulse-shield sends them safely onto Vane’s skiff. No fail wall, no rapid input, no death.
5. Scene 4 ends with the ship ready to leave. Scene 5 begins.

**Scene 5 in the current build**

1. After the Scene 4 repel, The Lantern flies forward on its own. Steer with A/D, arrows, the left stick, or a gentle mouse nudge. Friendly wind and a wide lane keep the ship aligned. The ship cannot crash. No precise or rapid input.
2. Fly through the lantern buoys while Vane’s skiff falls behind. Placeholder buoys, wind ribbons, and a cyan gate ring are enough.
3. The Lantern slips through the planar gate in golden dust. The portal closes. The Syndicate is left behind.
4. After the jump, starlit mist settles. Bramble speaks, the Chart Table appears, and a distress beacon points to Chapter 2, The Sunken Library. Deck control returns.
5. Optional flavour never locks progress. Curious Explorer can walk the deck and inspect the Chart Room for a short chat about the Unbinding. Direct & Pragmatic locks the beacon on the first interact. Any other voice can read the beacon, then interact again to lock it. In normal play, locking the beacon starts Chapter 2. Scene 5 headless verify still ends Chapter 1 on the quiet deck. Leaving the beacon unlocked never blocks the Chapter 1 ending.

A practice plaque near the alley spawn still tests the interact prompt and does not start story beats.

How to open and run this pre-alpha, including the Windows build, is in [chapter-01-run.md](chapter-01-run.md). The playtest list is [chapter-01-pre-alpha-checklist.md](chapter-01-pre-alpha-checklist.md).
