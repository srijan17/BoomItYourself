# Boom It Yourself · The intern’s handbook

**38 work orders, from orientation to the final shift.** Proposed full campaign for Evil Inc. The map, stock and one-line order are player-facing. Keep the wiring and failure notes behind the designer’s desk. These are paper designs. The [first bank](puzzles.md) supplied the starting ideas for the candle, door and clock lessons.

## Reading the plans

- C is a candle, R a reusable rice cooker, M a music box, G a traffic light, A an accumulator and S a synchroniser. A number is the printed delay in seconds except on A, where it counts inputs. Each listed copy occupies one timer slot. X, Y, U and V name individual copies. P and Q are plate outputs. Door and Bomb are dungeon terminals.
- Run → {Door, C2} means two separate wires from the plunger. An unmarked machine input is Start. An outgoing wire always leaves Complete. M.pause and G.switch use the modifier socket. Several sources can share a destination. Each pair of sockets takes one wire.
- Put one hero on each map. A door controls the first choice at its fork. The always-open second path is the fallback. The hero finishes an edge already chosen. Door changes are immediate. A lap returns to the same junction. Draw the return on its own stair or gallery so the map keeps it legible.
- Unless shown otherwise, put the exit two seconds beyond Bomb. Keep every bypass and earlier lap clear of the blast. A solution aims for the first explosion during physical overlap. Other valid clears count. Time alone does not award a win.
- The clocks below use the current cooker behaviour. They send a fresh Start after completion. None needs an active cooker to restart. Do not assume a spent candle or a completed music box can provide a fresh full delay.

## Shift 1 · Orientation

Show the route before the first wire. Let the intern hear the click of a connection and see the pulse travel. Keep unused sockets off the first few desks by choosing simple inventories. Every time is measured from Run unless an entry says “later”.

### 01 · Sign Here

*One hero. One plunger. Initial the crater.*

**Bench** — C3. **Map** — Start → 3 → Bomb.

**Teach** — A wire carries an event. A candle makes it arrive later.

**Solution** — Run → C3 → Bomb. The first blast lands at **3**. A direct wire fires while the hero is still at the entrance. Show both the hero and the spent candle on the same screen.

### 02 · The Long Hall

*Facilities insists the staircase counts as a room.*

**Bench** — C2, C3. **Map** — Start → 2 → landing → 3 → Bomb.

**Teach** — Two consecutive rooms call for two consecutive delays.

**Solution** — Run → C2 → C3 → Bomb at **5**. Reverse order also works. Starting both from Run produces two early finishes. Make the landing easy to spot when C2 burns out.

### 03 · Surplus Stock

*You may return unused candles. You may not return used heroes.*

**Bench** — C2, C4, C5. **Map** — Start → 3 → bridge → 3 → Bomb.

**Teach** — The sum matters even when no candle matches a room.

**Solution** — Run → C4 → C2 → Bomb at **6**. Leave C5 on the shelf. The tempting longest candle alone finishes one second early.

### 04 · Staff Entrance

*The short route is for authorised personnel. You have a key.*

**Bench** — C4, Door. **Map** — Fork at 2. The closed staff door leads to Bomb in 2. The public route exits safely.

**Teach** — Split a single output. Hover over the door terminal to find its gate.

**Solution** — Run → {Door, C4}. C4 → Bomb at **4**. The door opens at 0. Wiring it after C4 leaves the hero on the public route.

### 05 · Out of Order

*The shortcut is perfectly safe. Please correct this.*

**Bench** — C2, C5, Door. **Map** — Fork at 3. An open shortcut reaches Bomb in 1. The stairs take 4.

**Teach** — A door signal toggles the current state. An open door can be a problem.

**Solution** — Run → C2 → {Door, C5}. C5 → Bomb at **7**. The shortcut closes at 2. Closing it at Run is equally good. With the shortcut open the hero arrives at 4, a sum this bench cannot make.

### 06 · Security Clearance

*Security has issued two identical keys. One opens the wrong door.*

**Bench** — C3, C4, Door A, Door B. **Map** — At 2 closed A guards the stairs. Its fallback escapes. At 5 open B leads to the exit. Its fallback takes 2 to Bomb.

**Stretch** — Read two initial states and identify the terminals by hovering. The same pulse can open the first and close the second.

**Solution** — Run → {Door A, Door B, C3}. C3 → C4 → Bomb. Take the stairs at 2 and avoid the exit at 5. **Blast at 7**. For a second answer send C3 to Door B instead. Sending C3 to A is one second too late.

### 07 · No Re-entry

*Admit one visitor. Lock up behind them.*

**Bench** — C3, C5, Door. **Map** — Fork at 2. The closed door admits the hero to a four-second gallery returning to this fork. The other path takes 2 to Bomb.

**Teach** — A door can change while the hero is in transit. The same fork can have two answers.

**Solution** — Run → {Door, C3}. C3 → {Door, C5}. C5 → Bomb at **8**. Enter at 2, close at 3, leave at 6. Never opening gives arrival 4. Never closing sends the hero round again. Draw the gallery as a visible loop with a stair at each end.

## Shift 2 · The machine shop

### 08 · Hold Music

*Please keep the hero on the line.*

**Bench** — M6, C2, C5. **Map** — Straight walk to Bomb in 9.

**Teach** — The music box remembers how much of the tune has played. Introduce its two input colours here.

**Solution** — Run → {M6.start, C2, C5}. C2 → M6.pause. C5 → M6.start. M6 → Bomb. Play 2, wait 3, play the remaining 4. **Blast at 9**. A fresh six-second tune from 5 would end at 11.

### 09 · Mandatory Breaks

*Two breaks are compulsory. The second is longer than the shift.*

**Bench** — M6, C2, C4, C7, C13. **Map** — Bomb at 14. Put a landing at 7 so the player can see the second interruption.

**Stretch** — Keep the same tune alive through two pauses.

**Solution** — Start all five at Run. C2 and C7 → M6.pause. C4 and C13 → M6.start. M6 → Bomb. The three audible stretches are 0–2, 4–7 and 13–14. Only one second of music remains during the long silence. **Blast at 14**. If this is a steep jump, reveal the first pause wire in the hint.

### 10 · Second Helping

*The kitchen issued one cooker. The gate needs two deliveries.*

**Bench** — R2, C4, C6, Door. **Map** — At 3 an open door leads to Bomb in 2. Closing it forces a five-second lap.

**Teach** — A finished cooker can cook again. Borrowed from the original bank.

**Solution** — Run → {R2, C4}. R2 → Door. C4 → {R2, C6}. C6 → Bomb. Close at 2, lap at 3, reopen at 6, leave at 8, **blast at 10**. Also accept two independent door wires. Ask for a replay with just one wire entering Door to reveal the cooker trick.

### 11 · The Lunch Bell

*Lunch is served every five seconds. The tune is five seconds long.*

**Bench** — R2, R3, M5. **Map** — Bomb at 11.

**Teach** — Turn two reusable machines into a clock. Read the gap between their outputs.

**Solution** — Run → {R2, M5.start}. R2 → {R3, M5.pause}. R3 → {R2, M5.start}. M5 → Bomb. Pause at 2 and 7. Resume at 5 and 10. The music plays for 2 + 2 + 1 seconds and ends at **11**, a second before the next pause.

### 12 · Red Means Red

*Please allow the bulb time to warm up.*

**Bench** — G3, C2. **Map** — Bomb at 5.

**Teach** — The traffic light starts red. Its switch takes 0.3 seconds to change. A signal sent too early is lost.

**Solution** — Run → {G3.switch, C2}. C2 → G3.start. G3 → Bomb. Green at 0.3, admitted at 2, **blast at 5**. Wiring Run to both sockets leaves a very pretty green light doing absolutely nothing.

### 13 · Last Orders

*Close the kitchen. Honour the last ticket.*

**Bench** — R2, G2, C5, C12, Door. **Map** — Fork at 4. An open door leads to Bomb in 5. Closed means an eight-second lap.

**Stretch** — Stop a clock without losing its last scheduled output.

**Solution** — Run → {G2.switch, R2, C5}. R2 → {Door, G2.start}. G2 → R2. C5 → {G2.switch, C12}. C12 → Bomb. The door closes at 2. The light sends a batch back at 4, then turns red at 5.3. The batch reopens the door at 6 and cannot start another cycle. Leave at 12, **blast at 17**. Without the stop wire the door closes again at 10, trapping the hero for another lap.

## Shift 3 · The dungeon writes back

Place each plate on a straight stretch. Its time is when the front of the hero’s collider **enters** the trigger. Mark that point on the map. The hero must leave the trigger before another crossing can count. P and Q are separate, named table outputs. Neither needs a wire from Run.

### 14 · Please Wipe Your Feet

*The new intern works downstairs. He has no idea.*

**Bench** — P, C3. **Map** — Start → 4 → P → 3 → Bomb.

**Teach** — Hover over the new output to identify the plate. A machine can start halfway through a journey.

**Solution** — P → C3 → Bomb at **7**. Run launches the hero with no outgoing wire. If the player starts the candle at Run the blast happens before the plate flashes.

### 15 · Wrong Side of the Glass

*One boot opens the door. The other starts the paperwork.*

**Bench** — P, C2, C4, Door. **Map** — P at 3. Closed door at 5. Through it lies Bomb at 9. The bypass escapes.

**Stretch** — Split a dungeon signal just like Run.

**Solution** — P → {Door, C2}. C2 → C4 → Bomb. The door opens at 3 and the two candles measure the remaining 6. **Blast at 9**. Starting Door from Run works too. Starting C2 from Run does not.

### 16 · Lost Property

*The hero has misplaced three seconds of music.*

**Bench** — P, M5, C2. **Map** — P at 5. Bomb at 8.

**Combine** — Resume a machine from a physical event.

**Solution** — Run → {M5.start, C2}. C2 → M5.pause. P → M5.start. M5 → Bomb. Two seconds have played when the music stops. The hero supplies the restart at 5. **Blast at 8**. Starting a fresh tune on P gives 10.

### 17 · Take a Number

*The first customer may browse. Serve the second.*

**Bench** — P, Q, G3. **Map** — P at 2, Q at 6, Bomb at 9.

**Combine** — Decide which footstep gives permission and which spends it.

**Solution** — P → G3.switch. Q → G3.start. G3 → Bomb. Green at 2.3. **Blast at 9**. Reverse the inputs and the first request is discarded. Run can grant permission too. Invite the player to leave the plunger unwired.

### 18 · The Door Behind You

*Visitors must close the gallery after entering it.*

**Bench** — P, Door, C5. **Map** — At 2 an open door takes the hero on a five-second gallery lap. P sits two seconds into that lap. The alternative takes 2 to Bomb.

**Combine** — Put the door control inside the route it controls.

**Solution** — P → {Door, C5}. C5 → Bomb. P fires at 4, too late to cancel this lap. At 7 the hero finds the gallery closed and turns towards Bomb. **Blast at 9**. Closing at Run arrives at 4 without ever generating P.

### 19 · Back Pay

*Pay the cook twice. Bill the hero once.*

**Bench** — P, Q, R2, M6. **Map** — P at 5, Q at 9, Bomb at 11.

**Combine** — Reuse the cooker for two different interruptions. The same wire always pauses the box.

**Solution** — Run → {R2, M6.start}. R2 → M6.pause. P → {M6.start, R2}. The music plays 0–2 and 5–7. It still needs a restart. Q → M6.start at 9. M6 → Bomb at **11**. Without Q the last two seconds never play.

## Shift 4 · The counting room

A3 is a battery with three charges to fill. It fires on the third input, even if the inputs are unevenly spaced. The next input shows 1/3 again. Make the gauge visible during each of these orders. No charge leaks away.

### 20 · Two Punches

*The first stamp proves attendance. The second authorises demolition.*

**Bench** — P, A2, Door, C9. **Map** — P at 2, fork at 3. The closed door leads to Bomb in 2. The alternative loops back through P after 3 seconds, then reaches the fork one second later.

**Teach** — Count crossings. Watch 1/2 persist all the way around.

**Solution** — Run → C9 → Bomb. P → A2 → Door. P charges once at 2. On the second pass at 6 the battery opens the door. Exit the fork at 7. **Blast at 9**. Wiring P straight to Door sends the hero through at 3, four seconds ahead of the candle.

### 21 · Third Time Lucky

*The kitchen bell rings three times. Ignore the first two.*

**Bench** — R2, R3, A3. **Map** — Bomb at 12.

**Stretch** — Count only one side of a clock. The printed 3 is a quantity.

**Solution** — Run → R2. R2 → {R3, A3}. R3 → R2. A3 → Bomb. Charges at 2, 7 and 12. **Blast at 12**. Feeding both cookers to the battery fires at 7. A bare cooker loop can spam the bomb. Judge this lesson by the first blast.

### 22 · Petty Cash

*One stamp is already in your pocket.*

**Bench** — R3, R2, A4, C2. **Map** — Bomb at 15.

**Stretch** — Run itself is a valid charge. The order of the cookers sets the first beat.

**Solution** — Run → {A4, R3}. R3 → {R2, A4}. R2 → R3. A4 → C2 → Bomb. The gauge ticks at 0, 3, 8 and 13. **Blast at 15**. Without the advance payment the same circuit fires at 20.

### 23 · The Odd Couple

*The porter signs in. The cook signs out.*

**Bench** — P, R3, R4, A5. **Map** — P at 5. Bomb at 10.

**Combine** — Count unlike events together.

**Solution** — Run → {R3, A5}. R3 → {R4, A5}. R4 → {R3, A5}. P → A5. A5 → Bomb. Charges arrive at **0, 3, 5, 7, 10**. Leave either the porter or the advance payment out and the battery is one charge short when the hero passes.

### 24 · Punch In, Punch Out

*Clock the hero in and out with the very same card.*

**Bench** — R2, R3, two A2 batteries X and Y, Door. **Map** — At 6 a closed door leads to Bomb in 4. Otherwise take a five-second lap.

**Combine** — Use a counter repeatedly. Watch the gauge roll back to one.

**Solution** — Run → R2. R2 → {R3, X}. R3 → {R2, X}. X → {Door, Y}. Y → Bomb. The charges at 2 and 5 open the door. Charges at 7 and 10 close it behind the hero. Y hears just 5 and 10. **Blast at 10**. Without Y the blast would precede the first fork.

### 25 · The Bouncer

*The third knock wakes the guard. The fourth gets you in.*

**Bench** — R2, R2 (X and Y), A3, G2. **Map** — Bomb at 10.

**Combine** — A count can change what happens to the next signal.

**Solution** — Run → X. X → {Y, A3, G2.start}. Y → {X, A3, G2.start}. A3 → G2.switch. G2 → Bomb. Beats at 2, 4 and 6 are rejected. The third also starts the switch. Green at 6.3, admit at 8, **blast at 10**. No wire-order trick is required. Even if the switch wire runs first at 6, red lasts another 0.3 seconds.

## Shift 5 · Office romance

S2 has a blue input and a green input. A pair within 0.2 seconds earns hearts. The **second** arrival starts a separate two-second countdown. A lone arrival expires with a recoil. The pair ignores inputs while counting down. The words blue and green below refer to sockets.

### 26 · Blind Date

*Two invitations. One appointment.*

**Bench** — S2. **Map** — Bomb at 2.

**Teach** — Find the two sockets. A single sending device may invite both guests.

**Solution** — Run → {S2.blue, S2.green}. S2 → Bomb. Hearts at 0, **blast at 2**. Pull either wire and watch the rejection. This is the simplest legal answer and a trick worth remembering.

### 27 · Separate Entrances

*One guest is taking the stairs.*

**Bench** — C2, C4, C6, S3, Door. **Map** — A closed door at 3 leads to Bomb in 6. Otherwise the hero escapes.

**Stretch** — Make equal lengths from unequal parts. Borrow an intermediate signal for the door.

**Solution** — Run → {C2, C6}. C2 → {Door, C4}. C4 → S3.blue. C6 → S3.green. S3 → Bomb. Open at 2, meet at 6, **blast at 9**. All candles have even values. The odd three-second wait is the only way to make nine with them. Also accept C6 feeding both sockets.

### 28 · A Date on the Landing

*The hero is punctual. The cook is persistent.*

**Bench** — R2, R3, P, S2. **Map** — P at 7, Bomb at 9.

**Combine** — A failed invitation leaves the synchroniser ready for another.

**Solution** — Run → R2. R2 → {R3, S2.blue}. R3 → R2. P → S2.green. S2 → Bomb. The first blue at 2 expires. At 7 the second blue meets P. **Blast at 9**. Using P for both sockets is the robust alternate. Check the two-source route against real collider entry and frame drift before using it as a hint.

### 29 · The Chaperone

*You may meet once. After that, security will escort you out.*

**Bench** — R2, R3, S2, A2, Door. **Map** — At 5 a closed door leads to Bomb in 4. The bypass escapes.

**Combine** — Use one match twice. The first opens the route. The second catches the hero.

**Solution** — Run → R2. R2 → {R3, S2.blue, S2.green}. R3 → R2. S2 → {Door, A2}. A2 → Bomb. Match at 2 and 7. The first output at 4 admits the hero at 5. The second shuts the door at 9 after the hero is through. **Blast at 9**. A simpler alternate is to open at Run and put A2 before S2. Ask what changes about the number of kisses.

### 30 · Double Booking

*One couple is already on the dance floor. Send the next pair away.*

**Bench** — R2, R2 (X and Y), S3, A2. **Map** — Bomb at 9.

**Combine** — Use the countdown itself to skip requests.

**Solution** — Run → X. X → Y and Y → X. Wire **each** cooker to both sockets of S3. S3 → A2 → Bomb. Accept at 2, ignore 4, deliver at 5. Accept at 6, ignore 8, deliver at **9**. Only wiring X to both colours yields the same clean result with fewer wires. Compare the two benches.

### 31 · Crossing Shifts

*The day crew and night crew share one lift.*

**Bench** — X = R2, Y = R3, U = R4, V = R4, S2. **Map** — Bomb at 14.

**Stretch** — Find the first shared beat of two different clocks.

**Solution** — Run → {X, U}. X → {Y, S2.blue}. Y → X. U → {V, S2.green}. V → U. S2 → Bomb. Blue at 2, 7, **12**. Green at 4, **12**. The first three invitations fail. The kiss at 12 gives a **blast at 14**. Feeding both colours from either clock alone fires too soon. This is a good place to let the player sketch two rows of ticks.

### 32 · Two Timetables

*The lift stops only when the porter and the kitchen agree.*

**Bench** — P, R4, R2, S1, C15, Door. **Map** — P at 2, fork at 4. A closed door leads to Bomb in 3. The fallback takes 2 to P and another 2 back to the fork.

**Stretch** — Match a four-second walking loop with a six-second kitchen loop. The long candle fixes the intended departure.

**Solution** — Run → {C15, R4}. C15 → Bomb. R4 → {R2, S1.blue}. R2 → R4. P → S1.green. Green arrives at 2, 6 and 10. Blue arrives at 4 and 10. S1 → Door at 11. Pass the fork at 12. **Blast at 15**. Splitting P to both inputs opens the door on the first lap. Splitting R4 opens it on the second. Both miss the long fuse.

## Shift 6 · Unauthorised uses of company property

The orders stop naming the device to use. Put the player’s best discovery in the debrief. A clean solution with fewer wires deserves credit even when it ruins the manager’s lesson.

### 33 · The Hero Is the Clock

*The clock has been repossessed. We still have legs.*

**Bench** — P, A3, C5, C9, Door. **Map** — P at 2, fork one second later. A closed door takes 3 to Bomb. The fallback takes 3 back to P, then 1 to the fork.

**Discovery** — The dungeon can generate a repeating signal and stop it by changing its own route.

**Solution** — Run → C5 → C9 → Bomb. P → A3 → Door. Steps at 2, 6 and 10. The hero loops at 3 and 7. On the third visit the door opens, the hero leaves at 11 and the pulse train ends. **Blast at 14**. Opening after only one or two steps gives arrival 6 or 10. Neither matches the long fuse.

### 34 · The Spare Key

*One key opens the vault twice. The second copy is kept inside.*

**Bench** — P, A2, R3, C4, Door. **Map** — At 4 an open door leads to Bomb in 2. A closed door sends the hero on a five-second lap with P three seconds into it.

**Discovery** — Leave one charge waiting in a battery. The hero supplies the missing pulse. The first output sets up its own replacement.

**Solution** — Run → {A2, R3}. R3 → A2. A2 → {Door, R3}. P → {A2, C4}. C4 → Bomb. Run pays the first charge. At 3 the cooker fills the battery, closes the door and starts another batch. At 6 that batch leaves one charge waiting. P at 7 fills it, reopening the door. Exit at 9, **blast at 11**. The extra batch at 10 only half-fills the battery. A simpler win closes the door at Run and reopens from P. Compare how the battery stores the first delivery.

### 35 · Silence Is Billable

*The company pays only for time spent in the gallery.*

**Bench** — P, Q, M5, C10, C4, Door. **Map** — First P at 2, Q at 4, fork at 5. Closed door leads to Bomb in 2. The fallback returns to P in 1, then follows the same two-second gallery to Q and one second to the fork.

**Discovery** — Turn the music box into a meter that counts time spent inside a room across several visits.

**Solution** — Run → C10 → Door. P → M5.start. Q → M5.pause. M5 → C4 → Bomb. The tune plays 2–4 and 6–8. P at 10 supplies the last second. The tune finishes at 11 and lights C4. The door opens at 10, so the hero leaves at 13. **Blast at 15**. Q at 12 reaches a finished box. An early exit at 9 strands the tune one second short.

### 36 · Company Merger

*Management has approved one cooker for two shifts.*

**Bench** — R2, S3, A2, M4. **Map** — Bomb at 18.

**Discovery** — The couple can be half a clock. Their waiting time replaces a second cooker. The battery can count the same beats the music box sleeps through.

**Solution** — Run → R2. R2 → {S3.blue, S3.green, A2}. S3 → {R2, M4.pause}. A2 → M4.start. M4 → Bomb. The cooker finishes at 2, 7, 12 and 17. The couple answers at 5, 10 and 15. The pause at 5 reaches an idle box. A2 starts the tune at 7. Pause at 10 with one second left. The pause at 15 changes nothing. A2 resumes it at 17. **Blast at 18**.

### 37 · The Visitor’s Pass

*This pass expires before the lift arrives. The lift is obliged to honour it.*

**Bench** — P, Q, X = R2, Y = R2, G3, M7, Door. **Map** — P at 3, Q at 7. At 11 a closed door leads to Bomb in 2. The bypass escapes.

**Discovery** — Turn a stretch of hallway into a time window. Admission survives the end of that window.

**Solution** — Run → {X, M7.start}. X → {Y, G3.start}. Y → X. P → {G3.switch, M7.pause}. Q → G3.switch. G3 → {M7.start, Door}. M7 → Bomb.

**Trace** — The requests are 2, 6, 10. The hero makes the light green from 3.3 to 7.3. Only 6 gets in. Red returns before G3 finishes at 9, opens the door and resumes the tune. The hero goes through at 11. The box plays 3 seconds before the break and 4 after. **Blast at 13**. Wire Q straight to Resume and the blast comes at 11 instead.

### 38 · Employee of the Month

*Make the hero sign their own termination papers. Payroll requires three signatures and a witness.*

**Bench** — P, R2, R3, A3, S2, C4, Door. **Map** — P at 2. Walk 3 to the fork. The closed door leads to Bomb in 3. The fallback takes 2 back to P. The complete lap takes 5. Draw P and the door on opposite sides of the gallery so the player can watch them take turns.

**Discovery** — Build the same five-second clock twice. One lives on the workbench. The other walks around the dungeon. Use a count to decide which invitation matters.

**Solution** — Run → R2. R2 → {R3, S2.blue}. R3 → R2. P → A3 → S2.green. S2 → {Door, C4}. C4 → Bomb.

| Time | Downstairs | Upstairs |
| --- | --- | --- |
| 2 | First signature | A3 holds one. Blue leans in alone. |
| 5 | Closed fork, take the lap | R3 restarts R2. |
| 7 | Second signature | A3 holds two. Another rejection. |
| 10 | Closed fork, take the lap | The cooker clock repeats. |
| 12 | Third signature | Green meets blue. The two-second wait begins. |
| 14 | Hero approaches the door | S2 opens it and lights C4. |
| 15 | Hero leaves the gallery | No fourth signature will arrive. |
| 18 | Hero reaches Bomb | **First blast.** |

**Second solution** — Leave both cookers unplugged. P → A3. Wire A3 to both S2 sockets and keep the same finish. The hero supplies the entire clock, the count and the witness. This is the intended last joke. A player who finds it first has earned the promotion. It is also the reliable solution if the two independent clocks drift apart.

## Campaign cut · 32 core orders and 6 optional contracts

Use the numbered order for a full 38-level run. For a shorter first campaign, put the six optional contracts beside their neighbours and let the player return to them. Each new shift starts with a smaller desk. Difficulty describes the reasoning required for the reference clear. A clever shortcut can lower it.

| Shift | Main path in play order | Optional | Difficulty | What the last job should prove |
| --- | --- | --- | --- | --- |
| Orientation | 01–07 | — | 1 → 2 | Predict two visits to the same fork. |
| Machine shop | 08, 10–12 | 09, 13 | 2 → 3 | Store elapsed time, make a repeating clock and admit a delayed signal. |
| Dungeon writes back | 14–16, 18–19 | 17 | 1 → 3 | Use the route as a source of timed events. |
| Counting room | 20–22, 24–25 | 23 | 2 → 4 | Distinguish the third knock from the next one. |
| Office romance | 26–27, 29–31 | 28, 32 | 1 → 4 | Make a particular pair of events meet. |
| Unauthorised uses | 33–38 | — | 3 → 5 | Build a circuit whose inputs depend on its own earlier outputs. |

**Why those six can wait.** 09 asks for five simultaneous starts early in the game. 13 rewards stopping a clock long after the initial decision. 17 gives the player a second way to learn switch order. 23 revisits precharging with an extra source. 28 and 32 depend most on physical plate placement. Keep them available to players who enjoy tuning clocks. The finale also has a solution driven entirely by the plate.

**The three callbacks to protect.** In 07 the player decides when to shut a loop. In 18 the hero does it. In 33 the hero counts their own laps before shutting the loop. Give these maps the same distinctive gallery railing so the player recognises the question before they see the inventory.

## Designer checks before building

- **Timing audit.** A separate ideal-time event model reproduced all 38 reference first-blast times with the listed plate arrivals supplied as inputs. The largest inventories use five timer slots, two plate outputs or two doors plus Bomb. No levels were built or run in Unity for this document.
- **First-blast answer key.** Times in seconds, left to right in level order. Use these to spot an early event even if a later explosion happens to win.

| Orders | First blast |
| --- | --- |
| 01–07 | 3, 5, 6, 4, 7, 7, 8 |
| 08–13 | 9, 14, 10, 11, 5, 17 |
| 14–19 | 7, 9, 8, 9, 9, 11 |
| 20–25 | 9, 12, 15, 10, 10, 10 |
| 26–32 | 2, 9, 9, 9, 9, 14, 15 |
| 33–38 | 14, 11, 15, 18, 13, 18 |

- **Physical checks.** Use a moving hero and the real plate collider. Put the trigger away from spawn, landings and neighbouring floors. Verify one flash per pass, including the return through P in 33 and both plates in 35. Test at different frame rates. For 28, 31, 32 and 38 record the actual interval between blue and green. Aim well inside the 200 ms window. The model omits physics steps, junction tolerances and accumulated frame drift.
- **Try to break the lesson.** For each door, try opening or closing at Run. For every S, try one source wired to both colours. For every battery, try precharging from Run. For every loop, try sending its first available output directly to Bomb. Record first blast, later blasts and clean alternate solutions separately. In 38 specifically, P split straight into S2 can open the first time and catch the hero at 8. Celebrate it as the shortest route. Use the three-signature order as a replay challenge if this becomes the common first clear.
- **Retry and readability.** After an early miss, a late miss and a looping miss, check that Retry clears charge, music progress, pending kisses and door state. Check the loaded plate terminals and hover matches after old objects are destroyed. Have a fresh player identify each fork, plate and return stair on the CRT and map before offering a wiring hint.

