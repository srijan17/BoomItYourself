# Verification record and proposed tests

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
| Inspect presentation | Scroll TV/table, compare map labels to actual edges, check Mock on escape and overlay cleanup. In bookTest exercise first/last page and rapid reversal. Record inaccessible controls separately. |

Potential automated coverage includes asset consistency in Edit Mode and listener removal, trigger timing, repeated retry and outcome counts in Play Mode. No test code was added.
