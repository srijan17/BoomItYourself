# Verification record and proposed tests

## Saved right-side coffee layout · 1 January 2027

Unity 6000.5.6f1, revision 8813b6f with local changes. The previous Play Mode preview had not persisted. Saved the [right-side setup](CoffeeMachine.md#scene-positions) and reopened lightingImprove from disk. The scene was clean before authoring and clean again after the checks. Opening remains the build entry. Baseline and final Play Mode Console error queries returned zero. Compilation passed. Test discovery listed the Edit Mode and Play Mode suites without individual cases. No NUnit tests ran.

- On reload the level had five machine timer markers and four shared end markers. All four placard centre raycasts returned the intended target. Temporarily moving each assembly moved its frame with it. Two front candles were then shifted slightly inward for visibility. After another reload all 15 wire anchors were inside the interaction boundary and all 15 centre rays on the wire layer returned the intended port. Reviewed [idle](coffee-workbench.png) and [running](coffee-working.png) camera captures.
- Scripted WireManager connections and HUD callbacks reproduced WrongStep with two events and Busy with three events. Retry retained one and two wires respectively and cleared the event history. The final circuit retained 11 bound wires and completed six operations in 13.01 s. One StartSimulation and six DoorToggle events produced one Success. Next Level reached index 2 with one hero, one BeginTimer, live Bomb and Door targets, no machine source and no remaining wires after cleanup.
- Stopped Play Mode. The machine, source and terminal prefabs had zero missing scripts. The level and recipe references, target IDs, feedback renderers, panel bindings and inactive panel state were checked. No dirty scene or unsaved coffee prefab, level or recipe remained. No physical pointer session, standalone build or alternate display check was performed.

## Coffee node and CRT pass · 1 January 2027

Unity 6000.5.6f1, 8813b6f with local coffee changes. Live lightingImprove was dirty on entry and left unsaved. Reproduced the overlapping BeginTimer and RUN source, candle numbers behind signs and BOIL hover displaced over the hopper. Compiled successfully. Checked two Play Mode loads, camera captures, all four placard centre raycasts, HighLighter references and a temporary translation of each housing. Each frame moved with its housing. The coffee source and four inputs shared z = -6.25. Scripted hover lit the matching CRT assembly. Captured the four working states. The assistant stayed to the right after adjustment.

MCP invoked HUD callbacks and WireManager methods. Wrong first input failed. Simultaneous Boil and Coffee stopped with Busy after three events. Retry retained two wires and cleared history. The final reference run had 11 wires, one StartSimulation, six ordered DoorToggle events, 6/6 completions and one Success at 13.02 s. Next reached index 2 with live Bomb and Door, one BeginTimer, no coffee source and zero wires after destruction. Level 0 gave StartSimulation/HeroEscaped, then Retry and the two-second circuit gave StartSimulation/Explode/HeroDied. Final Play Mode Console error query returned zero. No manual pointer playtest, other aspect ratio checks, NUnit run or standalone build.

## Coffee monitor follow-up · 1 January 2027

Unity 6000.5.6f1, 8813b6f plus existing coffee edits. Live lightingImprove was dirty and stopped before and after inspection. No scene save. The initial Console included NoSubscription errors. A temporary preview reproduced disappearing timing rules on hover. The revised display kept all six rows and timing rules in bounds for all four scripted highlights. Reviewed the rendered panel separately from the workbench.

Compilation passed. Discovery showed suite entries only. No NUnit cases ran. An isolated copy of lightingImprove used scripted WireManager connections and HUD callbacks in Play Mode. Coffee first gave one WrongStep result. Retry retained one wire. After rewiring, six operations were accepted and completed in 13.02 s with one Success and 11 wires. Idle, hover, wrong, Retry, working, wait, send and finish samples showed no TMP overflow. Next reached index 2 with the recipe hidden, zero wires and no machine. Play Mode stopped with the copy clean. Unity Search logged an indexing exception during startup. Physical pointer input, whole-workbench readability, other resolutions, build and the remaining D04 regression cases were not tested in this pass.

## Coffee readability D05 · 31 December 2026

Unity 6000.5.6f1, `lightingImprove`, clean/not-playing baseline, revision 8813b6f plus existing D04 work. Compilation passed before authoring. Inspected coffee terminal labels and authored front-row layout in Play Mode; screenshots show a larger apparatus and readable operation placards. Scripted Boil hover enabled its outline and underlined recipe rows 1 and 4.

The final 11-wire reference circuit, constructed through `WireManager.StartWire/CompleteWire` and started through the HUD Run callback, completed 6/6 at **13.02 s**, `Success`, with 11 wires retained. Observed WORKING → WAIT → SEND for every operation. A post-result command preserved the original result detail. HUD Reset cleared outcome to None with 11 wires and four input views retained. No physical pointer or standalone-build verification; the full previous failure/dungeon matrix was not repeated. Play Mode stopped and temporary authoring/verification scripts removed.

## Coffee machine vertical slice · 31 December 2026

Unity 6000.5.6f1, `lightingImprove`, branch `bigger-machine-test`. D04 coffee slice compiled cleanly after removing the temporary authoring/bridge Editor scripts. No NUnit tests were added or run; checks used MCP Play Mode script calls, HUD `Button.onClick` dispatch and reflection calls to `WireManager.StartWire`/`CompleteWire` (scripted wires, not physical pointer input). See [machine.md §15](machine.md#15-delivered-coffee-slice--31-december-2026) for authoring, timings and the full table.

Six levels loaded after insertion: `level0`, `coffee`, `levelP`, `level1`, `level1 2`, `level1 3`. The authored 11-wire reference circuit completed the six-step recipe: outcome `Success`, 6/6 steps, 13.02 s, simulation stopped, overlay **Order complete**, recipe **APPROVED**, 11 wires retained. Unwired and 10-wire partial circuits timed out at 16.00 s with **Order expired** and details naming Boil and Stir. Simultaneous Boil+Add Coffee failed synchronously as **Machine busy** (`Add Coffee arrived while Boil had 2.0 s remaining.`) with `isSimulationRunning=false`; wrong first operation failed as **Wrong operation** (`Expected Boil; received Add Coffee.`). Direct evaluator calls checked early (0.00 s), late (1.60 s) and outside-run diagnostics. Retry after timeout/busy/wrong and mid-operation Reset preserved wires, moved timer positions and same machine/timer instances, reset all timers/RUN source/history and allowed a clean success rerun. Next Level after coffee loaded `levelP` with one hero and live dungeon outputs; picker reload reached clean coffee again and `LEVEL 06` loaded `level1 3`. First dungeon `level0` regression: unwired loss, Retry, scripted two-second candle win with `Explode`/`HeroDied`, Next Level story Continue, then coffee at index 1. Game view 1366×624 and CRT 1920×1080 captures inspected. No new runtime exceptions were seen; existing missing-prefab diagnostics remain. Physical mouse/pointer wiring, keyboard Escape/F8, standalone build, pause/frame-rate determinism, later dungeon solutions, actual final-level Play Again and human playtesting remain unverified.

## Editable UI hierarchy · 18 December 2026

Unity 6000.5.6f1, base 594c6a2, lightingImprove. See [the hierarchy audit](UIHierarchy.md) for edit paths and preview instructions. The original scene had no HUD in Edit Mode. The revised scene reopened clean with one HUD, a mounted MapDrawer, the CRT training prefab and the book stage. The optional tutorial sequence was unassigned as before. C# compiled.

Scripted EventSystem raycasts and click dispatch exercised both Continue buttons, the practical Skip button, book tabs, page turns, map, picker, Run, mid-run Reset, Retry and Next Level. Captures confirmed the welcome, controls and first task, book pages 1 and 3, first map and level picker. All four choices loaded with one hero and live output references after deferred destruction. One immediate picker probe was blocked during the level 4 sequence. Opening the picker after Reset succeeded. The unwired first attempt logged one StartSimulation and one HeroEscaped. After Retry and two scripted wires through the two-second candle, the next attempt logged one StartSimulation, one Explode and one HeroDied. Next Level reached index 1 with cleared history and both output references live. The final developer control bindings were checked after scene reload and Skip training reached index 0.

Existing missing prefab and scene diagnostics remain. No automated test suite, physical mouse wiring, F8 keypress, standalone build or later puzzle solutions were tested in this pass.

## Opening and options · 17 December 2026

Unity 6000.5.6f1 reported two enabled scenes, Opening followed by lightingImprove. Scripted EventSystem raycasts and clicks verified Options, mute, Back and Play. Volume stayed at zero through the scene change. Skipping orientation reached index 0 with one hero and a live bomb binding. A fresh Play Mode session retained mute. Unmute restored volume to one and Quit stopped Play Mode. Opening was left active and clean. Standalone quit and physical input were not tested.

To reuse Assets/Prefabs/OptionsMenu.prefab, place an inactive instance in a scene with an EventSystem and wire the host button to OptionsMenu.Open. The prefab includes its own overlay canvas. Back and Escape hide it. It does not pause the host simulation.

## Workbench visual pass · 17 December 2026

Base 351cbff, Unity 6000.5.6f1, lightingImprove. The original 1280×576 view exposed extra room at both sides. The camera and overlay now share a centered 16:9 frame. During live resizing the measured camera and HUD bounds matched at 1280×576 (128 px side margins), 922×576 (about 29 px top and bottom) and 1920×1080 (full frame). A raycast in the left margin hit the mask. The 60° lens and adjusted monitor angle were checked in Play Mode before applying the final scene values.

Inspected all four work orders and maps, the orientation screens, three book pages, level picker and result cards. Compiled successfully. Scripted EventSystem raycasts and clicks exercised the picker, book, map, Run, Retry and Next Level. Index 0 unwired recorded one start and one escape. After Retry, scripted wiring via the two-second candle recorded one start, one explosion and one death. Index 1 had one hero, clear history and two live output bindings after deferred destruction. Physical mouse wiring, player builds and later solutions remain unverified. LevelBasic is still the enabled build entry.

### Assets for retouch

1. **Field book** — Assets/StaticImages/simpleTimer.png, simple2.png and musicBox.png. Replace miniature script with large diagram labels. The second candle illustration should show a complete circuit. The printed 30 can be mistaken for the current timer value.
2. **Device connectors** — Assets/Prefabs/TimerNodes/StartWireNode.prefab, EndWireNode.prefab and PauseWireNode.prefab. Enlarge the visible coloured collars and add distinct input, output and pause symbols so players can identify them from above.
3. **Dungeon backdrop and exit** — Compare DungeonA/DungeonDeco and DungeonB/DungeonDeco2 with DungeonD/DungeonDeco4 and DungeonE/DungeonDeco5 under Assets/Prefabs/Dungeons. Balance the dark early backdrops and bright horizontal bands in the later rooms. Check the exit glow through Assets/Materials/TV/CRTCam.mat for smearing.
4. **Desk edges** — Extend the wall and desk surroundings in lightingImprove to cover the black triangular gaps at the sides of the overhead view.
5. **Toolbar artwork** — Separate the baked lettering and button faces in WorkbenchHUD, especially Run and the work order notice, so live states and longer labels fit cleanly.

## Victory explosion · 17 December 2026

Unity 6000.5.6f1, lightingImprove, base 4717f25. Before the change, the win overlay was visible in the HeroDied event frame and the runner continued past C. After compilation, Play Mode checks used MakeCompleteWire and HUD button callbacks with actual trigger contacts. No physical pointer input or automated test suite was used.

- BombTarget activates the nested Boom prefab on both hits and misses. Fire, Shockwave, Trails, Embers, comic lettering, flash and audio are configured on the prefab. Shockwave diameter was reduced from 21 to 7.2 world units. The trigger and fixed-step hit window are unchanged.
- Index 0, Begin → two-second candle → Explode. One StartSimulation, one Explode, one HeroDied, no escape. The clock stopped at 2.005 s. Game view captures showed the local blast and the hero tumbling clear. The overlay was hidden at 1.11 s and visible at 1.66 s after detonation. The one-second miss played the same particles and audio with no tumble or shake.
- TableCam → Camera Mover → Zoom On Victory defaults off. DungeonCam size stayed 8.26. Enabling it in Play Mode gave a close-up at 5.62 and restored 8.26 and the original position by the card. Both modes bring the TV into view.
- Next Level reached index 1 with one hero, cleared history and two live output references after deferred destruction. Unwired escape and Retry returned to index 1. Index 0 with a one-second candle logged one explosion, one escape and no death. Retry cleared history, left one hero and a live bomb binding. Rewiring the two-second candle won again.
- Play Mode stopped with the scene clean. Existing scene diagnostics include missing prefabs and an unassigned MappingRouteRoot. Audio balance, later puzzle wins and player builds remain unverified. LevelBasic remains the only enabled build scene.

## CRT orientation · 16 December 2026

Unity 6000.5.6f1 compiled the presentation changes on base 1fc83b9. In lightingImprove, Game view captures showed the briefing inside the CRT and the practical caption visible at both camera endpoints. The desk pose was set directly. EventSystem raycasts and scripted pointer clicks exercised Controls, Begin training, RUN, Retry, Next Level and Skip training. Skip entered index 0 with wiring enabled and no caption.

With explicit Editor frame stepping, the unwired attempt recorded one StartSimulation and one HeroEscaped. Retry restored Move a Candle. Direct WireManager calls moved the middle candle and connected both wires. The prompts advanced through Connect, Finish and Run. The two-second circuit recorded one StartSimulation, one Explode and one HeroDied. Next Level reached index 1 with two live EndTimer targets after a frame. After final title and portrait adjustments, rechecked both pages and Skip. Play Mode stopped with a clean scene.

No project test assemblies found under Assets. No automated suite run. Physical mouse input, scrolling and readability on other displays still need playtesting. Console history included null references and missing bookD and bookF prefabs.

## First assignment training · 16 December 2026

Tested in lightingImprove with Unity 6000.5.6f1 on base 4af799f. Start with the welcome at level index -1. Read Controls and Begin Training. Scroll to the desk, click a candle body, move it and click again to place. Click the plunger's blue output and a candle's red input, then connect the same candle's output to the bomb control. Run and watch the result. The lesson credits a detonation after the requested steps. The existing win condition still determines progression.

Unity compiled after full refresh. The Editor stayed on its initial frame during remote testing, so the checks used explicit Editor frame stepping. EventSystem raycasts and pointer-click dispatch exercised the briefing and Skip Training. Skip loaded index 0 with wiring and camera enabled. Reset during a run cleared history and left a live output. Opening the map hid the prompt and closing it restored the movement step.

An unwired run recorded one start and one escape. Retry restored the practical. Scripted calls to WireManager's movement and wire creation methods advanced the prompts through movement, first link, second link and Run. The two-second circuit recorded one StartSimulation, one Explode and one HeroDied. The HUD reported training complete. Next Level reached index 1 with two live output targets after deferred destruction.

Input System virtual mouse coordinates remained zero during remote testing. Physical mouse picking, scrolling, wire removal, cancellation, other aspect ratios and the detonation-with-escape result still need manual checks. Verify that placing without moving and connecting different candles cannot advance those steps. Discovery returned only the two mode suites. No automated test cases ran. The existing missing prefab and RouteManager preview errors (including MappingRouteRoot) were present before these changes. Play Mode stopped with a clean scene.

## Workbench reference checks

Tested in lightingImprove with Unity UI raycasts and pointer-click dispatch. Inspected the Game view at 1366 × 624. Both tabs opened on click, page navigation worked, Close restored workbench controls and a loss while reading the map replaced it with Retry. After Retry, the book opened and closed, a scripted two-second circuit won, and Next Level refreshed the map. The simulation continued beneath the overlay. Physical keyboard Escape, other aspect ratios and player builds remain unverified.

## Player flow regression check

In lightingImprove, enter play without using LoadLevel. Expect Level 01 / 04, Run and Reset. Run unwired, let the hero escape and leave the report open. Only Retry should appear. Retry, connect Begin → two-second candle → Explode, and Run. Expect a win card with Next Level only. Advance and inspect index 1 and live output references. Reset mid-run should return to idle on the same index.

Passed in Unity Play Mode with MCP EventSystem raycasts and pointer-click dispatch, scripted wire creation and real hero contacts. Game view captures checked the bottom toolbar and both result states. The retry and next-level transitions cleared the clock and history. A separate test invoked ShowMenu(true) at each index and clicked through 01→02→03→04→01, including Play Again. This did not solve the later puzzles. F8 and physical mouse input were not tested. Earlier M1 records describe the old controls.

## M1-01 regression check · 15 December 2026

Passed in lightingImprove using MCP button callbacks, real trigger contacts and scripted wire creation. Unity compiled the scripts. An initial session lost the manager singleton and showed WireManager null references during editor refresh. That session was discarded. In the replacement session an early Start before loading was cleared with ResetSimulation before the measured runs.

| Sequence | Cumulative history and observed UI |
|---|---|
| Load first puzzle, Start unwired, remain at E | One HeroEscaped, one OtherFailure signal, Retry active. |
| Retry, Start unwired, remain at E | Two HeroEscaped and two OtherFailure signals total. Counts stayed fixed across further frames. Retry appeared and later became inactive. |
| Reset, connect Begin → two-second candle → Explode, Start | One explosion, one death and still two escapes after reaching E. NextLevel appeared and later became inactive. |
| Fresh Play Mode, repeat wired win and invoke active NextLevel promptly | One explosion, one death, zero escape or failure signals. Reached index 1. Both outputs still compared Unity-null after deferred destruction (M1-05). |

The count is per hero per journey. Retry still retains prior history (M1-06), so compare deltas. No physical pointer or multi-hero test was run. Menu visibility duration remains a separate observation. Editor returned to Edit Mode with a clean scene.

## M1 Play Mode log before M1-01 · 15 December 2026

Unity 6000.5.6f1, e64cf1c, lightingImprove, one continuous session. MCP invoked active interactable Button.onClick events by object name. For connections, checked CanConnectTo then invoked WireManager.StartWire and CompleteWire by reflection. Removal called WireConnection.DestroyConnection. Diagnostic output triggers used EndTimer.StartTimer directly. No event injection, timing edits, scene saves or player build. Editor focus and queued player-loop updates helped advance slow frames. Times below are game clock samples, not wall-clock benchmarks.

| Step | Observation |
|---|---|
| Enter play | Index −1, zero elapsed, stopped, no wires. LoadLevel, Start and Reset available. Console contained RouteManager.FindAllRoutesWithTimings NullReferenceException at RouteManager.cs:112 via Awake:44 and missing prefab diagnostics. |
| Reset before loading | Button callback threw NullReferenceException in LevelLoader.ResetAndLoadHero at levelLoader.cs:45. MCP caught the exception directly. Index stayed −1. |
| LoadLevel | Index 0, one hero and Explode bound to BombTarget. UnassignedReferenceException for MappingRouteRoot at RouteManager.RenderRoutesWithRouteParents:174 via Awake:47 and levelLoader.cs:194. Play continued. |
| Create, remove and reconnect | Begin→2 s candle gave one outgoing link and one destructible connection. Destroy was deferred. Reconnection succeeded with one outgoing link. Added candle→Explode. Three objects were initially visible including pending destruction, then two remained. |
| Start wired | StartSimulation ×1 at Time.time 7.912755, Explode ×1 at 9.906968, HeroDied ×1 at simulation time 2.003828, no escape. NextLevel and Hide active. Clock stopped. Runner at C still running, later at E. |
| Hide then Reset | Old and new instances coexisted during callback. After frames, wires 2→0, output target compared Unity-null, elapsed 2.003828 and event history retained. |
| Start unwired | Hero reached E. Retry and Hide active. HeroEscaped grew from 100 to 143 while elapsed stayed 5.428679. No additional explosion or death. |
| Retry | Old and new heroes temporarily coexisted. New output again compared Unity-null. Escape count reached 144 by the next Start. No fresh clock or history. Reconnecting the same two links still produced another explosion and death. Cumulative StartSimulation 3, Explode 2, HeroDied 2, HeroEscaped 144. NextLevel active again. |
| NextLevel | Reached index 1. Wires cleared after frames. Both output targets compared Unity-null. Invoking the second output still recorded DoorOpen. No evidence of a valid door action. |
| LoadLevel to 2 | Two DoorOpenBarrier.Rotate null references at DoorOpenBarrier.cs:37 via Toggle:25. D1-G time 0. Start without wires stopped the runner at F. Invoking Door2 changed F-G to active. About one game second later the runner remained stopped and the simulation clock continued. |
| LoadLevel to 3 | A third barrier error. Running clock carried into the new level before Start. Explode and DoorToggle targets compared Unity-null. Direct DoorToggle changed Door1 to open while C→D stayed inactive. Start took the hero through CC and later CA. |
| LoadLevel at index 3 | New dungeon entity, same index 3, Door1 closed again, another barrier error. This exercised the same loader used by NextLevel. No final victory was simulated. |
| Exit | MCP stopped play. Active lightingImprove scene reported clean. |

Event totals are sampled history counts, not a fixed escape rate. The earlier inspection and preview used the same Console. Scene-open diagnostics named bookB, bookD, bookE, bookF, bookOpenB, plate_food_A, skull and two torchWall instances. AssetDatabase resolved torchWall's GUID only. See [technical debt](TechnicalDebt.md). No new exception was required to identify stale Unity objects. Their managed name remained usable during the observed run.

## Manual reproduction and remaining verification

1. Open Assets/Scenes/lightingImprove.unity, enter Play Mode, note the first error. Disable Console Error Pause if it prevents continuation. Before LoadLevel, click Reset. In a fresh run click LoadLevel once. Inspect Systems → LevelLoader index and the two distinct RouteManager stacks.
2. Scroll to the table. Left-click BeginTimer's Complete connector (EndWireNode), then a two-second Candle's Start connector (StartWireNode). Right-click the middle of the resulting wire. Check the line disappears, then reconnect it. Connect the same candle's Complete connector to the Explode output's Start connector. Click Start. Watch C on the CRT and inspect Systems → SimulationManager → Simulation Events.
3. On success, check NextLevel. For an independent loss, re-enter play, LoadLevel, leave Begin unwired and click Start. At E inspect the event list twice a second apart. Click Retry and inspect elapsed time, target references and the menu after frames. For wire retention, fail with only Begin→candle connected and move the candle first. Record positions and links before and after Retry.
4. Repeat the win and click NextLevel. Inspect both outputs under EndParent. Use LoadLevel again for DungeonD, then again for DungeonE. Check each Junction's connections in the Inspector alongside the [level table](ProjectState.md). Compare door state and edge activation. Repeat LoadLevel at the last index and check instance replacement.
5. Real cursor hit testing, UI occlusion, scroll, audio, visible CRT quality, position retention, a fully wired solution for indices 1–3 and the final win screen were not verified. Direct calls bypass pointer dispatch and may bypass presentation timing. LevelBasic received Edit Mode comparison only.

## Earlier verification and future checks

## Owner-confirmed acceptance scenarios

These are proposed tests for [the intended mechanics](GameDesign.md). They have not been run. Current code is expected to miss parts of each scenario.

| Scenario | Procedure | Intended observation |
|---|---|---|
| Retry retains the solution | Move a device, wire a chain, record positions and endpoints. Retry mid-countdown and after an outcome. Repeat twice. | Same device positions and directed links. Hero, doors, bomb, clocks, pending activity, node progress and run feedback return to initial state. Start again and count exactly one delivery per activation per connection. |
| Retrigger while running | For a two-second cooker activate at simulation times 0 and 1 under normal speed. Observe completion events and the visible countdown. | Full countdown restarts at 1. No completion at 2. One completion near 3 allowing for frame rounding. Control run with one activation completes near 2. |
| Blocked hero | Observe a junction with every outgoing path closed and no escape trigger. Leave it blocked, then open a valid route. Compare with a junction that has an active alternate edge. | While blocked, the hero stays in place and eventually sleeps without a terminal event. Record subsequent wake and movement timing for review. No specific delay assumed. |

## Player comprehension checks

- Ask a first-time player to identify the hero, bomb, travel time and connector directions, create and remove a wire, then predict the result before pressing Start. Record where assistance was needed.
- Compare repeated runs from identical setups at different frame rates. Capture edge choices, timer completions and trigger results. Separate cosmetic variation from differences that alter a solution.
- Ask the player to explain a missed detonation using only visible and audible evidence. Compare an early, late and unwired attempt. Record whether the CRT, book or assistant supplied the explanation.
- In a presentation review, check door and bomb contrast, wire crossings, active device states and whether assistant speech masks important sound cues. Check whether the player can recover travel times without constant page changes.
- For any future timeline, compare displayed events to captured run evidence. Test whether the player can revise a hypothesis without being shown a solution.

## Audit baseline

## Executed on 15 December 2026

- Unity MCP reported editor scriptCompilationFailed false. Console error query returned zero entries at inspection. Warnings included CS8632 in RouteManager and HoverableObject.
- Replayed local Library/Bee/artifacts/1900b0aE.dag/Assembly-CSharp.rsp and Assembly-CSharp-Editor.rsp separately using Unity's Data/DotNetSdk/dotnet.exe and sdk/8.0.318/Roslyn/bincore/csc.dll with /noconfig and /out and /refout redirected to a unique temporary directory. Both exited 0. Assembly-CSharp produced 13 warnings (CS8632 ×4, CS0219 ×1, CS0618 ×2, CS0414 ×2, UAC1010 ×1, UAC1009 ×2, UAC1001 ×1). Editor assembly emitted none. Cached references and editor defines were reused. This does not establish clean import or standalone player compatibility.
- MCP test discovery returned two BoomItYourself suite entries, one per mode. No individual cases or first-party test assemblies found. AssistantTest and SimpleStartMenu are runtime components. Test/BoomItYourself.exe is existing player output. No test runs, player launch, Play Mode, fresh import or builds performed.
- Compared all six scene dependency sets, persistent callbacks, active hierarchy, four LevelData references and dungeon connections. Reviewed 64 files under Assets/Scripts. See [risks](TechnicalDebt.md).

## Proposed manual checks after review

Use a disposable checkout for disruptive cases. Record first exception, frame rate, fixed timestep, event names, timestamps, active targets and visible UI. Re-enter play between independent cases.

| Exercise | What to verify |
|---|---|
| Open LevelBasic and lightingImprove separately | Record available buttons and initial references. Check Reset before load independently. Load first puzzle and inspect DungeonA preview initialization. |
| Wire Begin → two-second candle → Explode | Check valid highlighting, UI blocking, duplicate rejection, same-timer rejection, movement and boundary clamps. Cancel a preview. Delete a wire, confirm no signal, reconnect once. |
| Start with that chain, then compare an unwired run | Observe A→B→C, trigger overlap, HeroDied and NextLevel versus escape and Retry. Count terminal events and check for continued movement. |
| Retry during countdown and after both outcomes | Inspect current index, event list, elapsed time, old wires, target identities after one frame, door state and panel closure. Compare with a fresh load. |
| Advance through all four assets | Inspect the level1 second output, both DungeonD branches including D1-G, DungeonE loop and Door1 match. Confirm final NextLevel behavior. |
| Exercise timer variants | Compare repeat candle and cooker starts, music box pause/resume, gate starts before and after 0.3 seconds, and closing during countdown. Compare different frame rates. |
| Inspect presentation | Scroll TV/table, compare map labels to actual edges, check the assistant's escape reaction without a Mock overlay. In bookTest exercise first/last page and rapid reversal. Record inaccessible controls separately. |

Potential automated coverage includes asset consistency in Edit Mode and listener removal, trigger timing, repeated retry and outcome counts in Play Mode. No test code was added.
