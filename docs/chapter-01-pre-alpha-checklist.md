# Chapter 1 pre-alpha test checklist

Use this list while playing **The Sky-Port Escape** from the alley through the closing gate. Placeholder art and greybox geometry are expected.

Play from the Godot editor or from the Windows build. How to open and run the project is in the [README](../README.md) and in [chapter-01-run.md](chapter-01-run.md).

Locking the distress beacon starts Chapter 2. Leaving it unlocked still lets Chapter 1 rest. Scene 5 headless verify still ends on the quiet deck.

## Before you start

- [ ] The project opens in **Godot 4.8 .NET**, or `TheUnbinding.sln` opens in **JetBrains Rider**.
- [ ] Play starts in the Cloud-Port Alley. The main scene is `scenes/chapter_01/sky_port_greybox.tscn`.
- [ ] Keyboard and mouse work. A gamepad is optional.

## Comfortable controls

- [ ] Walk with WASD or the arrow keys. Look with the mouse.
- [ ] Looking around does not leave a wall or prop between the camera and the captain. The camera pulls in immediately and eases back out.
- [ ] Sprint is a **toggle**: press Shift or L1 once to sprint, press again to walk. You do not hold the key.
- [ ] Jump is one press of Space or A / Cross.
- [ ] Interacting in mid-jump never leaves the captain floating. They settle to the floor while dialogue plays.
- [ ] Interact is one press of E or X / Square. A prompt appears when something can be used. The range is generous.
- [ ] Confirm is one press of Space, Enter, E, click, or gamepad A / X. Dialogue never needs rapid or repeated tapping.
- [ ] Stick deadzones feel generous. Small drift does not walk the captain.
- [ ] If the captain walks off the greybox, they recover to the last safe footing. There are no fall deaths.

## No fail walls

- [ ] The Scene 2 chase never catches the captain and never fails the scene.
- [ ] Low crates and the small catwalk gap auto-vault. Guardrails keep the crossing forgiving.
- [ ] Scene 5 flight cannot crash. Friendly wind keeps The Lantern in a wide lane. The ship flies forward even if you do not steer.
- [ ] Boarders in Scene 4 are sent safely onto Vane’s skiff. There is no death and no fail state.
- [ ] Optional flavour never blocks the ending: logbook, Chart Room, and an unlocked beacon can be skipped.

## Optional hints

- [ ] Scene 3 has a brass hint plaque. Asking is optional.
- [ ] The first hint explains the symbol matching and does not solve a lock.
- [ ] A later ask can name the next lock. Asking again can turn one lock one gentle step.
- [ ] You can finish the three locks without asking for a hint.

## Three dialogue voices never lock progress

- [ ] Scene 1 offers **Dashing Swashbuckler**, **Curious Explorer**, and **Direct & Pragmatic**.
- [ ] Every Scene 1 choice opens the alley gate. Curious Explorer adds a journal note. Direct & Pragmatic kicks the dye-cask into harmless golden smoke.
- [ ] Scene 4 offers Curious Explorer and Dashing Swashbuckler even if Scene 1 used a different voice. Either choice continues.
- [ ] Scene 5 optional flavour follows the Scene 1 voice and never blocks the ending. Direct & Pragmatic locks the beacon on the first interact. Any other voice reads it first, then can lock it on a second interact.

## Placeholder art

- [ ] Characters, ships, locks, buoys, and the gate are greybox or labelled placeholders.
- [ ] Scene labels 1–5 are readable enough to follow the escape.
- [ ] Missing finished art, music, or animation is expected for this pre-alpha.

## Scene 1 — Cloud-Port Alley

- [ ] The camera settles behind the captain at the relic stall. Skip with one confirm, or wait.
- [ ] Captain Vane and three Syndicate placeholders corner the captain. Confirm through the lines.
- [ ] Pick any of the three voices. The alley gate opens.
- [ ] Walk through the opened gate onto the swaying catwalks. Scene 2 begins.
- [ ] Only the chase crew follows. No second Captain Vane or scouts stay behind in the alley.

## Scene 2 — Swaying Catwalks

- [ ] The Syndicate chases without catching the captain.
- [ ] One interact on the brass pulley swings the sail-boom and knocks two scouts into wool bales.
- [ ] The zip-trolley **or** the drawbridge reaches Berth Nine. You can look at both sides of the fork first.
- [ ] Landing at Berth Nine starts Scene 3.

## Scene 3 — Berth Nine and The Lantern

- [ ] A short reveal frames The Lantern. Skip with confirm, or wait.
- [ ] Three bronze locks turn one step per interact. Match Star, Wave, or Lantern to the hull ring. There is no timing or dragging.
- [ ] The optional hint plaque and dockmaster’s log work if you want them.
- [ ] The last lock lights the deck lanterns and opens the gangplank. Walk aboard. Scene 4 begins.

## Scene 4 — The Helm and Bramble

- [ ] One interact slots the compass key. The Lantern lifts. There is no precise timing.
- [ ] Bramble wakes, greets the captain, and follows.
- [ ] Pick either voice. Both stay available.
- [ ] Walk aft and press interact once. Bramble’s pulse-shield sends the boarders safely away. Scene 5 begins.

## Scene 5 — Through the Closing Gate

- [ ] Steer with A/D, the arrow keys, the left stick, or a gentle mouse nudge. The ship cannot crash.
- [ ] Fly through the lantern buoys. Vane’s skiff falls behind, with the boarders still aboard it.
- [ ] The Lantern slips through the planar gate. The portal closes.
- [ ] After the jump, confirm through Bramble’s line. Walk and look return on the quiet deck.
- [ ] The Chart Table and the Chapter 2 distress beacon are on deck.
- [ ] Leaving the beacon unlocked still lets Chapter 1 rest. Locking it sets the heading and starts Chapter 2 in normal play.

## After the run

- [ ] You reached the Scene 5 ending without a fail wall.
- [ ] No choice locked you out of a later scene.
- [ ] Controls stayed comfortable for the whole escape.
