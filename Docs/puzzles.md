# Boom It Yourself · Puzzle bank

**30 proposed work orders · 15-level campaign at the end.** These are fresh designs for the current workbench. The times below are predictions for a designer to test. No level assets have been built or playtested for this document.

[Candles](#candles-and-reading-the-map) · [Doors and laps](#doors-detours-and-laps) · [Music box](#the-music-box) · [Traffic light](#the-traffic-light) · [Homemade clocks](#reuse-and-homemade-clocks) · [Clock and dungeon](#clock-and-dungeon-together) · [Extra orders](#extra-work-orders-for-specific-discoveries) · [Clock recipes](#clock-recipes-worth-keeping-on-the-designers-desk) · [Campaign order](#recommended-first-campaign--15-work-orders)

The through line is **who has to wait?** First the intern delays the bomb. Then they make the hero take the long way round. Finally they build a repeating clock and decide which beats the machines and the dungeon will hear.

Give the player the map, inventory and a view of the initial door states. Keep the wiring and timing notes below on the designer's side. The puzzle IDs stay fixed when the campaign order changes.

## How to read a work order

- All numbers are seconds from Run. `C2` is a two-second candle, `R2` a rice cooker, `M2` a music box and `G2` a traffic light on the desk. Letters such as `A` and `B` distinguish physical copies. Every listed machine is supplied once unless the inventory says otherwise.
- `Run → C2 → Bomb` means wire the plunger to Start on the candle, then Complete on the candle to the bomb terminal. Braces mean separate wires from one output. `C2 → {Door, M5.pause}` flips the dungeon door and pauses the music box together. A second wire to the music box's Start resumes it.
- `G.switch` is the traffic light's Pause socket. It flips red/green **0.3 seconds later**. A Start on red is discarded. A Start on green begins the printed delay. Turning red during that delay does not cancel it. The dungeon door terminal flips its route immediately.
- Every map has one hero, one bomb and a safe continuation from the bomb to an exit two seconds farther on. A listed bypass goes to an escape trigger away from the blast. A fork checks the door-controlled edge first and always has a second, active route. A hero already on an edge finishes it.
- A lap returns to the **same fork**. Draw it as a visible circuit with an up stair, a gallery and a down stair. A four-second lap might be `1 + 2 + 1`. This keeps the map's merged corridors from hiding a return path. A permanently looping miss needs manual Reset.
- A line such as **Bomb at 9** means the intended first blast coincides with the hero at the bomb. The game checks physical overlap. The number alone does not award a win.

## Candles and reading the map

### W1 · Probationary Period

**Bench** — C2. **Map** — Two seconds from the entrance to the bomb.

**Discovery** — A wire carries an instruction immediately. The machine supplies the wait. Start with the candle off to one side so the intern can move it into place during training.

**Solution** — `Run → C2 → Bomb`. **Bomb at 2.** A direct wire lights up the empty room while the hero is still at the entrance. This is the simplest place to teach removing one wire and trying again.

### W2 · Some Assembly Required

**Bench** — C2, C3, C4. **Map** — A two-second hall followed by three seconds of stairs to the bomb.

**Discovery** — The map splits the journey at the stairs. The player must add both labels.

**Solution** — `Run → C2 → C3 → Bomb`. **Bomb at 5.** Reversing the candles also works. Starting both together gives two early signals. The single four-second candle gives a particularly clear near miss.

### W3 · Equal Opportunities

**Bench** — C1, C3, C4. **Map** — Three seconds downstairs, then a one-second walk to the bomb.

**Discovery** — A circuit need only match the total. It can look quite different from the map.

**Solution** — `Run → C4 → Bomb` or `Run → C3 → C1 → Bomb`. **Bomb at 4.** Ask a player who found one answer to find the other without using any of the same candles. A short confidence puzzle if W2 was difficult.

## Doors, detours and laps

### D1 · Visitor Access

**Bench** — C5. **Map** — At 2, a closed door leads to the bomb in 3. The open bypass escapes in 2.

**Discovery** — A single output can do two jobs. Put the door terminal beside the bomb terminal and let hover identify the matching door.

**Solution** — `Run → {Door, C5}` and `C5 → Bomb`. The door opens at 0, two seconds before the decision. **Bomb at 5.** Wiring the door after the candle lets the hero escape before it opens.

### D2 · Shortcut Cancelled

**Bench** — C2, C5. **Map** — Fork at 3. The initially open shortcut reaches the bomb in 1. The longer stairway takes 4.

**Discovery** — The same key can close a door. There is no four-second delay on this desk.

**Solution** — `Run → C2 → {Door, C5}` and `C5 → Bomb`. Close at 2, take the stairs at 3. **Bomb at 7.** Closing at Run is equally good. If the shortcut stays open the hero passes the bomb at 4.

### D3 · Two Approved Routes

**Bench** — C2, C3, C4. **Map** — Fork at 2. A closed express door gives a two-second route to the bomb. The public corridor takes 4.

**Discovery** — Change either the machine schedule or the route. This is a deliberate two-solution puzzle.

**Solution** — Leave the door alone and chain C2 into C4 for **6**. Alternatively, `Run → {Door, C4}` and `C4 → Bomb` for **4**. Both branches must visibly rejoin at the same bomb.

### D4 · Staff Entrance Only

**Bench** — Two C3 candles, A and B. **Map** — At 2, closed Door A guards the gallery. Its bypass escapes. Two seconds inside the gallery, open Door B leads straight to escape. The alternative takes 2 to the bomb.

**Discovery** — Opening every door loses. Identify the two doors by hovering their terminals before wiring.

**Solution** — `Run → {Door A, A}`, `A → {Door B, B}`, `B → Bomb`. Enter at 2, shut the escape door at 3, turn at 4. **Bomb at 6.** Flipping both doors at Run is a valid simplification.

### D5 · Please Go Around

**Bench** — C3, C6. **Map** — Fork at 2. A closed door leads to the bomb in 3. Otherwise the hero takes a four-second lap.

**Discovery** — Keep the door closed on purpose. This is the first room where the hero supplies part of the delay.

**Solution** — `Run → C3 → {Door, C6}` and `C6 → Bomb`. The hero commits to the lap at 2. Opening at 3 cannot turn them around. They come back at 6. **Bomb at 9.** Opening immediately gives an unreachable arrival at 5.

### D6 · Mandatory Exercise

**Bench** — C5, C7. **Map** — Fork at 2, closed door, four-second lap, two seconds from fork to bomb.

**Discovery** — The order of two candles usually makes no difference. Here their midpoint controls the number of laps.

**Solution** — `Run → C7 → {Door, C5}` and `C5 → Bomb`. Keep the door closed at 2 and 6. Open at 7 for the visit at 10. **Bomb at 12.** Reverse the candles and the blast still fires at 12, but the hero arrived at 8 and escaped at 10.

## The music box

### M1 · Unpaid Break

**Bench** — M3, C1, C4. **Map** — Six seconds to the bomb.

**Discovery** — The music box remembers how much it has already played. No sum of whole machines gives six.

**Solution** — Run starts all three. `C1 → M3.pause`, `C4 → M3.start`, `M3 → Bomb`. Play from 0 to 1, rest until 4, then play the remaining 2. **Bomb at 6.** Starting the box for the first time at 4 gives 7 instead.

### M2 · Hold Music

**Bench** — M5, C2, C5. **Map** — Fork at 2, closed door, four-second lap, two seconds from fork to bomb.

**Discovery** — Resume the music and admit the hero with the very same signal.

**Solution** — Run starts all three. `C2 → M5.pause`, `C5 → {Door, M5.start}`, `M5 → Bomb`. The music plays for 2, rests for 3 and plays for 3 more. The door opens at 5 for the return at 6. **Bomb at 8.** The pause and first fork visit at 2 are independent.

### M3 · Split Shift

**Bench** — M7, C3, C4, C6, C10. **Map** — Twelve seconds to the bomb.

**Discovery** — A single tune can have two breaks. Put the pause candles on one side of the box and the resume candles on the other.

**Solution** — Start all five at Run. C3 and C6 feed Pause. C4 and C10 feed Start. The box feeds the bomb. The audible stretches are 0–3, 4–6 and 10–12. **Bomb at 12.** Missing the first break changes how much music remains after the second.

## The traffic light

### G1 · Green Means Go

**Bench** — C2, G3. **Map** — Five seconds to the bomb.

**Discovery** — The traffic light has a control input, a separate Start input and a delay of its own.

**Solution** — `Run → {G.switch, C2}`, `C2 → G.start`, `G → Bomb`. Green at 0.3, admitted at 2, **bomb at 5**. Sending both signals to the light at Run leaves it green with no countdown. Let the player see that state.

### G2 · Approved After Review

**Bench** — M3, C1, C4, G4. **Map** — Ten seconds to the bomb.

**Discovery** — Reuse the six-second tune from M1 to start a second machine. There is no need to turn the light green at the start of the shift.

**Solution** — Run starts the music and both candles. C1 pauses the music. C4 resumes it and also feeds G.switch. The light goes green at 4.3. `M3 → G.start` at 6, then `G → Bomb`. **Bomb at 10.** Opening the light at Run also works.

### G3 · Access Pending

**Bench** — C2, G3, C6. **Map** — Fork at 3, closed door, four-second lap, four seconds from fork to bomb.

**Discovery** — Use the light's completion as the moment to open a physical door. The light and the door have independent states.

**Solution** — Run arms the light and starts C2. C2 starts G3. `G3 → {Door, C6}` at 5. The hero takes the lap at 3 and exits it at 7. `C6 → Bomb` gives **11**. Moving the door wire to C2 releases the hero a whole lap early.

## Reuse and homemade clocks

### R1 · Second Helping

**Bench** — R2, C4, C6. **Map** — Fork at 3, initially **open** door, five-second lap, two seconds from fork to bomb.

**Discovery** — A cooker can do the same job twice. This time the two finishes need opposite results.

**Solution** — `Run → {R2, C4}`, `R2 → Door`, `C4 → {R2, C6}`, `C6 → Bomb`. The cooker closes the door at 2, then starts a fresh batch at 4 and reopens it at 6. The hero takes the lap at 3 and leaves at 8. **Bomb at 10.**

**Shortcut to watch** — Run can close the door and C4 can reopen it. Accept that answer. Use the two batches as a second-solution challenge. The next room gives reuse a stronger purpose.

### R2 · The Office Clock

**Bench** — Two R2 cookers, A and B, and G3. **Map** — Nine seconds to the bomb. All the printed delays together give only seven.

**Discovery** — One cooker cannot wire to itself. Two can keep each other going. Only the first cooker receives Run.

~~~text
Run ──► A ──► B ──┐
        ▲         │
        └─────────┘

A also feeds G.start      at 2, 6, 10, …
B also feeds G.switch     at 4, 8, 12, …
G feeds Bomb
~~~

**Solution** — At 2 the light discards the first Start. At 4.3 it turns green. At 6 the next Start gets through. At 8.3 it turns red again, but the admitted countdown continues. **Bomb at 9.** This is the first proof that a circuit can run longer than the sum of its parts.

**Hint if stuck** — “The rice department operates in shifts. Who starts the next one?”

### R3 · Every Other Verse

**Bench** — Two R2 cookers, A and B, and M7. **Map** — Thirteen seconds to the bomb.

**Discovery** — Use the two halves of the clock to give the music box regular breaks. The music box counts only the time it spends playing.

**Solution** — Start M7 and A at Run. Wire `A → {B, M7.pause}` and `B → {A, M7.start}`. Only the music box drives the bomb.

| Music plays | Progress at the end | What happens next |
|---|---:|---|
| 0–2 | 2 of 7 | A pauses it until 4 |
| 4–6 | 4 of 7 | A pauses it until 8 |
| 8–10 | 6 of 7 | A pauses it until 12 |
| 12–13 | 7 of 7 | **Bomb at 13** |

The last verse lasts one second. A raw cooker output only lands on even seconds, so wiring the clock straight to the bomb misses the intended moment.

### R4 · Long Lunch

**Bench** — R2 named A, R3 named B, M5. **Map** — Eleven seconds to the bomb.

**Discovery** — Change the two halves of the clock independently. Starting with the other cooker changes the answer even though a full cycle still takes five seconds.

**Solution** — Start A and M5. A starts B and pauses the music at 2 and 7. B restarts A and resumes the music at 5 and 10. The box plays 0–2, 5–7 and 10–11. **Bomb at 11.** For comparison, start with B and swap the pause and resume wires. The box plays for 3, rests for 2 and finishes at 7.

### R5 · Skeleton Crew

**Bench** — One R2, G3, M5. **Map** — Eleven seconds to the bomb.

**Discovery** — Take one cooker away after R4. What else on the desk can finish repeatedly? Keep the traffic light green and it can take the missing cooker's shift.

**Solution** — `Run → {G.switch, R2, M5}`. `R2 → {G.start, M5.pause}`. `G → {R2, M5.start}`. `M5 → Bomb`. Green at 0.3, pause at 2 and 7, resume at 5 and 10. **Bomb at 11.** Compare the two circuits side by side after solving.

### R6 · No Visitors Before Seven

**Bench** — Two R2 cookers, A and B, C7, G2. **Map** — Twelve seconds to the bomb.

**Discovery** — Let a short clock run immediately and use a long candle to decide when to listen.

**Solution** — Run starts A and C7. A and B start each other. A also feeds G.start. C7 feeds G.switch. The light rejects the beats at 2 and 6, opens at 7.3 and accepts 10. `G → Bomb` gives **12**. Listening to B instead admits 8 and fires at 10.

### R7 · Double Time

**Bench** — Two R3 cookers, A and B, G2, M9. **Map** — Sixteen seconds to the bomb.

**Discovery** — One cooker finishes every six seconds. Listen to **both** and the interval falls to three seconds. A permanently green light turns each tick into a two-second burst of music.

**Solution** — Run starts A and switches the light green. Each cooker starts the other and also sends its completion to **both** M9.start and G.start. G feeds M9.pause. M9 feeds the bomb. Leave the music off at Run.

| Source | Start music and light | Light pauses music | Total music played |
|---|---|---|---:|
| A | 3 | 5 | 2 |
| B | 6 | 8 | 4 |
| A | 9 | 11 | 6 |
| B | 12 | 14 | 8 |
| A | 15 | The tune finishes first | 9 at **16** |

With only A connected to the music and light, each two-second burst is followed by four seconds of silence. Ask the player to halve the interval without changing either cooker.

### R8 · Conflicting Calendars

**Bench** — A and B are R2 cookers. U and V are R3 cookers. One G1. **Map** — Sixteen seconds to the bomb.

**Discovery** — Give one clock the switch and the other the Start port. Their first useful meeting happens late in the run.

**Solution** — Run starts A and U. Build `A → B → A` and `U → V → U`. B also feeds G.switch and U also feeds G.start. G feeds the bomb.

- B flips the light at 4.3, 8.3 and 12.3.
- U attempts admission at 3, 9 and 15. The first is too early. The second lands in the red interval. The third gets in.
- **Bomb at 16.** The two clocks never have to complete on the same frame for the solution to work.

Use this as an optional expert room. Four identical machines are hard to follow. Group each pair together and check that the player can tell which pair operates the switch by watching one cycle.

## Clock and dungeon together

### X1 · Revolving Door

**Bench** — Two R4 cookers, A and B, G9. **Map** — First fork visit at 7, six-second lap, initially open door, two seconds from fork to bomb.

**Discovery** — The door can open several times without letting the hero through. What matters is its state at each visit. Make the hero do two full laps.

**Solution** — Run starts A. Wire `A → {B, Door, G.start}` and `B → {A, Door, G.switch}`. G drives the bomb.

| Time | Door and hero | Traffic light |
|---:|---|---|
| 4 | A closes the door | First Start rejected |
| 7 | Closed, take lap one | Red |
| 8 | B opens it behind the hero | Green at 8.3 |
| 12 | A closes it again | Start accepted, nine seconds left |
| 13 | Closed, take lap two | Counting |
| 16 | B opens the door | Red at 16.3, still counting |
| 19 | Open, hero takes the bomb corridor | Two seconds left |
| 20 | A closes the door behind the hero | New Start rejected |
| 21 | Hero reaches bomb | **Bomb at 21** |

Disconnect B from the door and it opens at 12, releasing the hero at 13. That single-wire change makes a useful demonstration of why the faster clock matters. This is the longest proposed run. Keep it optional if a missed attempt feels expensive.

### X2 · Final Sign-Off

**Bench** — Two R2 cookers, A and B, M7. **Map** — Door A starts closed at the first fork. Door B starts open at the second.

~~~text
Entrance ──3──► F ── Door A, 2 ──► J ── Door B, 3 ──► Bomb ──2──► Exit
                │                  │
                └─ fallback ► Exit └─ 5-second lap ─► J
~~~

**Discovery** — Bring back the clock from R3 with the same music. This time each beat also has a job in the dungeon. The intern can predict the blast before solving the route.

**Solution** — Run starts A and M7. `A → {B, M7.pause, Door A}`. `B → {A, M7.start, Door B}`. `M7 → Bomb`.

- At 2, A opens the first door. The hero enters at 3.
- At 4, B closes the second door. The hero arrives at 5 and takes the lap.
- At 8, B reopens the second door. The hero returns at 10. A's simultaneous change to the first door is now irrelevant.
- At 12, B closes the second door behind the hero and resumes the last second of music. **Bomb at 13.**

The best wrong answer leaves Door B alone. The hero reaches the bomb at 8 and escapes at 10 while the tune is still playing. This is a route mistake the player can diagnose without counting all the wires.

## Extra work orders for specific discoveries

### E1 · Shift Change

**Bench** — M5, M7, C2, C4. **Map** — Ten seconds to the bomb.

**Discovery** — One music box can take over while the other rests. Give the two boxes separate places on the desk.

**Solution** — Start all four. C2 pauses M5. C4 resumes M5 and pauses M7. At 7, M5 has played its five seconds and starts M7 again. M7 has three seconds left. **Bomb at 10.** A simpler answer pauses M5 at 2 and resumes it when an uninterrupted M7 finishes. Ask for a version where both tunes take a break as an optional challenge.

### E2 · Stop the Clock

**Bench** — R2, G2, C5, C8. **Map** — Fork at 3, initially open door, eight-second lap, two seconds from fork to bomb.

**Discovery** — After learning how to build a clock, work out how to stop one. The door must stay open long enough for a slow hero to come back.

**Solution** — Run starts R2, C5 and switches G2 green. `R2 → {Door, G2.start}` and `G2 → R2` form the clock. `C5 → {G2.switch, C8}`, `C8 → Bomb`.

The cooker closes the door at 2. The light starts a second batch at 4. At 5.3 the light turns red. The batch finishes at 6 and opens the door, but the light refuses to start another cycle. The hero returns at 11. **Bomb at 13.** Without the brake, the door closes again at 10. As in R1, a direct pair of door signals also works. Offer the self-stopping clock as a challenge, not a required wiring pattern.

### E3 · Alternating Shifts

**Bench** — Two cooker pairs, A1 with B7 and U5 with V3, plus M7. **Map** — Fifteen seconds to the bomb.

**Discovery** — Two clocks with the same eight-second period can do twice as much work by starting their useful beats four seconds apart.

**Solution** — Run starts A, U and the music. A and B restart each other. U and V restart each other. A pauses the music at 1 and 9. U resumes it at 5 and 13. The tune plays 0–1, 5–9 and 13–15. **Bomb at 15.** B and V both finish at 8, but they drive separate machines. Their order cannot change the answer.

Compare this to R7. There, the player takes two signals from one clock. Here, they take one signal from each of two clocks. The second recipe lets them choose the first beat separately from the gap between beats.

### E4 · The Missing Verse

**Bench** — Two R3 cookers, A and B, G1, M6. **Map** — Twenty seconds to the bomb.

**Discovery** — Use the light to **skip a resume**. The machine remembers its remaining time through an entire missed shift.

**Solution** — Run starts A and M6. A starts B, pauses the box and switches the light. B starts A and sends Start to the light. G1 resumes the box. M6 drives the bomb.

| Time | What the player should be able to explain |
|---:|---|
| 3 | Music pauses with three seconds left. The light goes green at 3.3. |
| 6–7 | B is admitted. The light resumes the music at 7. |
| 9 | Music pauses with one second left. The light goes red at 9.3. |
| 12 | B is rejected. The music stays silent. |
| 15 | Pausing an already paused box has no effect. Green returns at 15.3. |
| 18–20 | B is admitted. The last second plays from 19 to **20**. |

Try this only if players can read a paused box on the desk. Otherwise the long silence will look like a broken machine.

### E5 · One Keyring

**Bench** — C3, C7. **Map** — First fork at 2, closed Door A, four-second lap. Through A, walk 2 to a second fork. Open Door B leads to escape. Its fallback takes 2 to the bomb.

**Discovery** — One signal can open a door near the hero and close another far ahead. Mark both on the survey.

**Solution** — `Run → C3 → {Door A, Door B, C7}`. `C7 → Bomb`. The hero starts the lap at 2. At 3, the doors exchange states. At 6, the hero takes A. At 8, the hero avoids B. **Bomb at 10.** Opening A at Run brings the hero through four seconds too soon.

## Clock recipes worth keeping on the designer's desk

| Desired rhythm | Wiring | First useful signals |
|---|---|---|
| One beat every 4 seconds | Run starts A. Two R2 cookers A and B restart each other. Listen to A. | 2, 6, 10, 14 |
| Twice that frequency | Also listen to B at the same destination. | 2, 4, 6, 8 |
| Twice as fast again | Both cookers also start a third R1. Feed the original two outputs and the third output to one destination. Keep R1 out of the feedback loop. | 2, 3, 4, 5, 6, 7 |
| A slower clock | Replace the second R2 with R3. Listen to A only. | 2, 7, 12, 17 |
| Every other beat | Two R3 cookers alternate. A switches G1 and B sends Start to G1. Listen to G1. | 7, 19, 31 |
| A clock that stops | Put an armed light inside the loop. Switch it red before the next Start. | E2 gives exactly two cooker finishes |

Adding another device **in series** lengthens the cycle. To increase frequency, use another output between existing beats. Keep a little space between a machine finishing and its next Start. The recipes never depend on starting a busy cooker.

## What to verify before building a campaign

These proposals use the [design brief](GameDesignDocument.md), [owner decisions](Decisions.md) and the current scripts. The examples fit the five timer slots and three output slots in `lightingImprove`. Every door uses its own DoorToggle terminal. All routes have positive durations. No monkey, battery, teleporter, new port or scripted intervention is needed.

- **Timing check.** A separate ideal-time calculation traced the 30 example circuits to their first blast and checked the listed door states at decision times. It assumes fixed wires before Run. It does not simulate Unity frames, colliders, input, animation or player reasoning. It does not prove uniqueness.
- **Machine rules.** [TimerPort](../Assets/Scripts/TimerNodes/TimerNodeBase/TimerPort.cs) rejects same-machine links. [ReusableTimer](../Assets/Scripts/TimerNodes/ReusableTimer/ReusabaleTimer.cs) ignores a running Start today. The intended restart rule differs. [GateTimer](../Assets/Scripts/TimerNodes/GateTimer/GateTimer.cs) samples admission on Start. [PausableTimer](../Assets/Scripts/TimerNodes/PausableTimer/PausableTimer.cs) retains progress. Never count on a spent candle or finished tune providing a fresh delay.
- **Route checks.** Match each door's route ID to the outgoing edge and its target name to the correct terminal. Verify the physical barrier agrees with the route on load and Retry. [RouteManager](../Assets/Scripts/Dungeon/Route/RouteManager.cs) selects the first active edge. [HeroRunner2](../Assets/Scripts/Dungeon/Route/HeroRunner2.cs) does not resume from a dead end when a door opens later. Always provide that fallback. See [known door risks](Tasks.md).
- **Real timing.** Check every solution against a moving hero, especially after laps. The runner finishes a segment within 0.1 world units and discards carryover time. [BombTarget](../Assets/Scripts/Dungeon/Target/BombTarget/BombTarget.cs) enables the hit check briefly. Keep unrelated corridors out of the blast radius. Check one early and one late attempt and repeat at different frame rates.
- **Shortcuts.** Try Run directly to each door, every simple chain, and a repeating cooker directly to the bomb. The current bomb handler can receive another Explode after a miss. Repeated blasts may bypass some clock lessons. All proposed solutions aim for a clean first hit. Accept clever alternate wins and flag any puzzle where the easiest answer consistently hides the lesson.
- **Readability and Retry.** Keep the existing single time label on each uninterrupted stretch. Ask a player to point to the next fork, name the door state at that visit and predict the next signal. On a miss, check whether they know which wire to change. Rebuilding currently costs wiring effort, so trial the longest circuits as optional rooms before putting them on the main path.

## Recommended first campaign · 15 work orders

Each group starts with a small experiment, puts it beside a familiar rule, then changes what the player uses it for. The last column is a question to ask after a playtest, not a solution to print on the work order.

| Level | Work order | Teaching purpose | What should the intern be able to explain? |
|---:|---|---|---|
| 01 | W1 · Probationary Period | Introduce one delay | Why did the direct wire miss? |
| 02 | W2 · Some Assembly Required | Add corridor and stair times | Why do the candles have to be in series? |
| 03 | D1 · Visitor Access | Split one signal between room and bench | What can start at the same time? |
| 04 | D2 · Shortcut Cancelled | Reverse the job of a door | Why would we close the shortest path? |
| 05 | D5 · Please Go Around | Use a lap as a delay | How can a door open at 3 and still cost the hero four seconds? |
| 06 | M1 · Unpaid Break | Pause and resume a tune | How much music is left at the pause? |
| 07 | M2 · Hold Music | Reuse one signal across both systems | What resumes when the door opens? |
| 08 | G1 · Green Means Go | Separate permission from Start | Why is the light green but idle? |
| 09 | G2 · Approved After Review | Pass a paused tune through a light | When must the light be green? |
| 10 | R1 · Second Helping | Reuse a completed machine | Can the same appliance close and reopen the door? |
| 11 | R2 · The Office Clock | Build feedback and filter its first beat | How did seven seconds of machinery last nine? |
| 12 | R3 · Every Other Verse | Turn beats into accumulated play time | Why does the last verse take only one second? |
| 13 | R7 · Double Time | Double frequency by using both outputs | How can one clock give two different rhythms? |
| 14 | X1 · Revolving Door | Match a repeating signal to repeated visits | Which openings did the hero actually see? |
| 15 | X2 · Final Sign-Off | Reuse a familiar circuit to run the whole dungeon | Can you fix the route without changing the tune? |

**Swaps after playtesting.** If the first lap is confusing, put D6 immediately after D5. If the jump to clocks is steep, use R6 after R2 and R4 after R3. If X1 feels too slow, replace it with E5 to rehearse the two-door finale. W3 and D3 make short alternative-solution challenges. D4, G3, M3, R5, R8 and E1–E4 are extra practice or expert orders.
