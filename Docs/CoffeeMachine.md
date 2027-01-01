# Coffee machine developer guide

This guide follows the working coffee order in Unity 6000.5.6f1. Open [lightingImprove](../Assets/Scenes/lightingImprove.unity) to inspect the workbench. In Play Mode, choose **LEVEL 02**. The normal build starts in Opening. Coffee is the second entry in the six-level campaign, at index 1 in code.

**Start with the change you want to make.**

| I want to change | Start here |
|---|---|
| Which steps the player must perform, how long they take or how long to wait | [ManagementUsual.asset](../Assets/Levels/Machines/Coffee/ManagementUsual.asset) |
| Which candles and terminals the player gets | [coffee.asset](../Assets/Levels/coffee.asset) |
| Where things appear on the workbench | [Scene positions](#scene-positions) |
| What moves, lights up or appears on hover | [CoffeeMachine.prefab](../Assets/Prefabs/Machines/Coffee/CoffeeMachine.prefab) and [visual feedback](#visual-feedback) |
| How a signal becomes a command | [Follow one signal](#follow-one-signal) |
| Which commands count as success or failure | [MachineRoot.cs](../Assets/Scripts/Machine/MachineRoot.cs) |
| How to add content | [New recipes, operations and machines](#new-recipes-operations-and-machines) |
| Why an order is failing | [Debugging checklist](#debugging-checklist) |

## What the player sees

![Saved coffee workbench with the RUN source on the left, five candles in the middle and four operation inputs on the right](coffee-workbench.png)

The player builds a circuit before starting the order. The toolbar **RUN** button starts the clock. The blue **RUN / START SIGNAL** socket sends a single pulse into every wire connected to it. A candle waits for its printed number of seconds, then sends a pulse along each outgoing wire. A red socket on the right tells the apparatus to do one job.

The code calls the right-hand devices `outputSignals` because they send commands **out of the circuit**. Their signs say **IN** because they receive wires **into the machine**. Both names refer to the same devices. The current coffee machine has no separate wire that fires when a machine part finishes working.

### The three things Unity stores

1. **The level** is a `LevelData` asset. It chooses a machine, an optional recipe override, a starting signal and a set of devices. Think of it as the equipment list for one order.
2. **The recipe** is a `MachineRecipe` asset. It lists the required operations in order, including repeats. It also stores the deadline and the allowed delay before each operation.
3. **The apparatus** is a prefab, a reusable group of Unity objects. Its `MachineRoot` checks the recipe. Each `MachineTarget` represents one operation such as BOIL. The prefab holds the physical parts, signs, materials and effects.

The first two are ScriptableObjects, which are editable data files in the Project window. Unity creates a working copy of the apparatus when it loads the order. The elapsed time, current operation and result belong to that copy. Editing an object during Play Mode usually changes only that temporary copy. Save permanent layout changes in Edit Mode.

## Scene positions

Select **Systems → LevelLoader** in `lightingImprove`. The lists on this component determine which transform Unity uses for each item. A transform here is an empty location marker. Moving a marker changes the starting position on the next load. The number at the end of its name has no effect on placement.

| Inspector field | Hierarchy under `PlayerLair/WorkBench` | Purpose |
|---|---|---|
| `machineRunSourceSpawnPoint` | `BeginTimerSpawns/spawn1` | Starting position for the blue source. The loader adds `coffee.asset → runSourceOffset` in world units. |
| `machineTimerSpawnPoints` | `Machine timer spawns/Timer 1` through `Timer 5` | Staggered candle positions for machine levels. List index matches `timerNodes`. |
| `TimerNodeSpawnPoints` | Existing dungeon candle markers | Dungeon positions. Also the fallback when the whole machine timer list is empty. |
| `EndTimerNodeSpawnPoints` | `EndTimerSpawns` | Shared right-side end positions for both dungeon and machine orders. List index matches `outputSignals`. |
| `SimpleStartMenu.recipeView` | `TV/CRT controls/Reference monitor/Coffee recipe` | Initially hidden panel with Title, Steps, Status and Rules and hover. Shown when a machine loads. |

**The order of the end markers differs from their order on screen.** Keep the existing slots in place for dungeons. Reorder the coffee asset's output entries if only coffee should change.

| Array index | End marker | Coffee input | Command ID | Assembly in CoffeeMachine |
|---|---|---|---|---|
| 0 | `spawn1` | BOIL | `boil` | `Boiler/Operation_Boil` |
| 1 | `spawn1 (1)` | COFFEE | `addCoffee` | `CoffeeHopper/Operation_Coffee` |
| 2 | `spawn1 (2)` | STIR | `stir` | `Stirrer/Operation_Stir` |
| 3 | `spawn_machine` | SUGAR | `addSugar` | `SugarHopper/Operation_Sugar` |

The apparatus itself is placed under `LevelLoader.levelParent` using `LevelData.machineOffset`. This controls the CRT image. It does not move the workbench sockets. The signs, frames and sockets are authored in prefabs. The loader places copies for each level. Wires are created as the player connects ports.

## Follow one signal

The easiest way to understand the code is to follow the second step, COFFEE, from loading the level to finishing the operation.

### 1. Load the order

[`SimpleStartMenu.LoadOrder`](../Assets/Scripts/TestScripts/SimpleStartMenu.cs) resets the previous simulation and calls [`LevelLoader.LoadLevelAt`](../Assets/Scripts/LevelLoader/levelLoader.cs). The loader checks `levelData.machinePrefab`. An assigned prefab selects the machine path. Otherwise the loader follows the dungeon path.

For coffee, the loader removes the previous level and hero, creates the apparatus and calls `MachineRoot.Configure` if a recipe override exists. `BuildLookup` creates a dictionary so the code can find a part by its ID. It checks for duplicate IDs, unknown recipe steps, an empty recipe and invalid timing ranges. An invalid setup blocks RUN.

`InstantiateTimerNodes` assigns each candle's `maxDuration`. `InstantiateOutput` finds the apparatus target whose `targetName` matches the level entry. It assigns that target to the terminal's `EndTimer`, connects its `HighLighter` and calls `MachineTerminalView.Bind`. The loader also creates the RUN source and clears the dungeon map.

`RefreshLevel` connects the result listener, displays the recipe and hides the dungeon starter when the level supplies its own source. The menu keeps a reference to the original `BeginTimer` so it can still start the simulation.

### 2. Connect the circuit

The player draws a wire from RUN to a three-second candle, then another from the candle to COFFEE. Each wire connects a **Complete** port to a **Start** port.

- [WireManager](../Assets/Scripts/WiringSystem/WireManager.cs) handles pointer input and the start and end of a wire.
- [WireNode](../Assets/Scripts/WiringSystem/WireNode.cs) and [TimerPort](../Assets/Scripts/TimerNodes/TimerNodeBase/TimerPort.cs) check whether the two ports can connect. A timer cannot connect to itself. The timer system also supports Pause inputs where provided.
- [WireConnection.BindTimerConnection](../Assets/Scripts/WiringSystem/WireConnection.cs) registers a listener. A listener is a method Unity calls when something happens. Here the source's `onComplete` calls `HandleSourceActivated`, which plays the wire pulse and calls the destination's `StartTimer`. Removing the wire removes its listener.

### 3. Press RUN

`SimpleStartMenu.Run` checks `CanRun` and calls `MachineRoot.BeginAttempt` **before** calling [`BeginTimer.StartTimer`](../Assets/Scripts/TimerNodes/BeginTimer/BeginTimer.cs). The order matters because RUN may connect straight to BOIL and deliver a command immediately.

[SimulationManager](../Assets/Scripts/Dungeon/SimulationManager.cs) records `StartSimulation` and calls its listeners. [MachineRunSource](../Assets/Scripts/Machine/MachineRunSource.cs) receives that event, flashes its indicator and fires `onComplete` immediately. Its flash is cosmetic. Both BOIL and the first candle start on this pulse in the reference circuit.

### 4. Deliver COFFEE

After three seconds, [TesterTimer](../Assets/Scripts/TimerNodes/TesterTimer/TesterTimerNode.cs) fires `onComplete`. The wire calls [`EndTimer.StartTimer`](../Assets/Scripts/TimerNodes/EndTimer/EndTimer.cs). The terminal sends a `DoorToggle` event carrying the target name `addCoffee`. Coffee reuses this existing event type. No door is required.

Each enabled [MachineTarget](../Assets/Scripts/Machine/MachineTarget.cs) listens to the shared event stream. Only the target with the matching name handles that command. It calls `MachineRoot.ReceiveCommand(this)`. At this point the terminal has delivered its signal. The coffee hopper still needs one second to finish working.

### 5. Check the timing and finish

`MachineRoot` checks whether the attempt is running, whether a part is already busy, whether this is the expected step and whether the signal arrived in time. On acceptance it calls `BeginOperation(step.duration)`. Each frame, `AdvanceAttempt` advances the clock and reduces the active part's remaining time.

When the part finishes, `CompletedSteps` increases and `TimeSinceLastStep` goes back to zero. The next wait starts here. After the final STIR finishes, the order succeeds automatically. There is no Serve command.

![COFFEE working during a wired run. The hopper is green and the input and CRT show the time remaining.](coffee-working.png)

## Timing and the reference circuit

**Work time** is how long a part stays busy. **Wait time** is the gap after it finishes. **Candle time** is the delay from the incoming wire pulse. A candle that starts alongside an operation must cover both the work and the intended wait.

For example, BOIL starts at 0 s and takes 2 s. COFFEE may arrive 0.5 to 1.5 s after BOIL finishes, so the valid arrival range is 2.5 to 3.5 s. A three-second candle lands in the middle. A two-second candle would leave no waiting time.

The following is one working solution for the supplied order. Each destination in a row gets its own wire from the same source. The times are ideal simulation seconds. Small differences are normal because Unity processes frames.

| Source | Wire to this operation | Also wire to this candle | Operation starts | Finishes |
|---|---|---|---:|---:|
| RUN | BOIL | Candle 3s A | 0 | 2 |
| Candle 3s A | COFFEE | Candle 2s A | 3 | 4 |
| Candle 2s A | STIR | Candle 2s B | 5 | 6 |
| Candle 2s B | BOIL | Candle 3s B | 7 | 9 |
| Candle 3s B | SUGAR | Candle 2s C | 10 | 11 |
| Candle 2s C | STIR | — | 12 | 13 |

This uses 11 wires and four operation inputs. Repeated recipe steps reuse BOIL and STIR. The first command must arrive within 0–1 s of RUN. The order deadline is 16 s.

## Visual feedback

- **Hover.** `WireManager.UpdateHover` finds a [HighLighter](../Assets/Scripts/Highlight/HighLighter.cs) on the terminal or a parent of its wire port. That points to a [HighLightable](../Assets/Scripts/Highlight/HighLightable.cs) on the matching operation. It shows the authored Focus frame. `MachineTarget` applies the amber material to the assigned renderers. [MachineRecipeView](../Assets/Scripts/Machine/MachineRecipeView.cs) underlines every matching recipe row, including both BOIL rows.
- **Working.** The green material takes priority over amber. `partLabel` on the CRT shows the operation and time remaining. [MachineTerminalView](../Assets/Scripts/Machine/MachineTerminalView.cs) changes the small right-side tag from IN or CRT to a countdown. Both displays read the same `TimeRemaining`. The assistant stays beside the machine so the labels remain visible.
- **Movement.** Move the complete assembly, such as `CoffeeHopper`, in Prefab Mode. Its label and frame move with it. The `mechanism` field points to the smaller moving piece, such as `CoffeeHopperBody`. This keeps the label steady while the mechanism animates. `litParts` can include other related renderers, such as the vessel for STIR.
- **Reset.** `ResetTarget` stops movement, restores the original pose and materials and clears the highlight. `effectDuration` controls the motion into and out of the active pose. Change the recipe's `duration` to change how long the machine is busy.

## Results, Retry and Next

| Outcome | Meaning | What to inspect |
|---|---|---|
| `Busy` | A second command arrived during work | Look for simultaneous wires or a candle shorter than the work time. |
| `WrongStep` | The expected and received operations differ | Check the next recipe row and the destination socket. |
| `Early` / `Late` | The correct command arrived outside its window | Measure from the previous finish, or RUN for step one. |
| `Timeout` | The deadline expired before completion | Trace the first missing signal. A missing wire may display MISSED before the deadline. |
| `OutsideRun` | A command reached an idle machine | This is a diagnostic. It does not open a result card. |
| `Success` | The last operation finished | Check the completed count and the Next Level button. |

`MachineRoot.ShowResult` records one result, stops the attempt and invokes `onResultShown`. Later pulses cannot replace the result. `SimpleStartMenu.OnMachineResult` stops remaining timers, blocks editing and asks [WorkbenchHud.ShowMachineResult](../Assets/Scripts/TestScripts/WorkbenchHud.cs) to show the result card. A wrong first wire can fail during the RUN button call itself. The menu checks the running flag again after startup for this reason.

**Retry and Reset** clear simulation history and call `LevelLoader.ResetAndLoadHero`. Its machine branch resets the existing candles, terminals, source and apparatus in place. Keeping these objects preserves the wires and moved candle positions. **Next Level** goes through the result and story flow, then loads a new level. Old device references can survive until Unity finishes the frame. Inspect the next level after that cleanup.

## New recipes, operations and machines

### A. Add a recipe using the existing parts

1. Duplicate [ManagementUsual.asset](../Assets/Levels/Machines/Coffee/ManagementUsual.asset) in Unity or choose **Create → BIY → Machine → Recipe**. Give the copy a distinct name.
2. Set `recipeName`, `attemptTimeout` and `steps`. Each step has a readable name, an exact `stepId`, a `duration`, a `minDelay` and a `maxDelay`. A timeout of zero disables the deadline. With no deadline, missing signals can leave the attempt waiting until Reset.
3. Duplicate [coffee.asset](../Assets/Levels/coffee.asset). Assign the new recipe to `recipeOverride`. Leaving the override empty uses the prefab's default recipe. Give the copy the candles and operation inputs needed for the order.
4. For an isolated test, use a separate test scene or a temporary level assignment in a disposable scene copy. For an approved campaign addition, add the asset to **Systems → LevelLoader → levels** and supply the matching button in `WorkbenchHud.choices`. All six current buttons are in use. Check the neighboring story and progression paths.
5. Build a reference circuit and test success and failure. Check that the recipe fits the monitor. Unequal wait windows add per-row text and can require more space.

**Example for a new test asset.** A short black coffee order could use `boil`, `addCoffee`, `stir` with the first three rows of the current recipe. Supply one three-second and one two-second candle. Wire RUN to BOIL and the first candle, that candle to COFFEE and the second candle, and the second candle to STIR. It should finish around six seconds. This example has not been added to the campaign.

### B. Add an operation such as milk

Use a copy of the apparatus and level while developing. A simple timed action can use the existing evaluator.

1. In Prefab Mode, duplicate a comparable assembly such as `SugarHopper`. Rename the housing and operation child. Assign the copied mechanism, label, frame and renderers. Check that no references still point to the sugar assembly. Keep the CRT objects on the machine camera's layer, currently 31.
2. Use the same case-sensitive ID, for example `addMilk`, for the four fields below. Renaming the GameObject alone does not connect anything.

   | Field | How the code uses it |
   |---|---|
   | `MachineTarget.operationId` | Key in the root's operation dictionary |
   | `MachineTarget.targetName` | Name matched against incoming simulation events |
   | `LevelData.outputSignals[i].targetName` | Name the loader uses to find the terminal's target |
   | `MachineRecipe.steps[i].stepId` | Operation expected at this point in the recipe |

3. Set `displayName` to Add Milk, `feedbackText` to MILK and choose a short description and readable color. Add the new target to `MachineRoot.operations` once. Repeated milk steps reuse the same entry.
4. Add an output entry with [MachineOperationInput.prefab](../Assets/Prefabs/Machines/Shared/MachineOperationInput.prefab), type `DoorToggle` and target name `addMilk`. A fifth simultaneous input needs a fifth authored end marker and a matching list entry. Alternatively, a test order using four operations can replace an unused output on the copied level.
5. Add the recipe step and check that the supplied candles can reach its window. Test the label, port, amber hover, green operation, expiry and Retry. A valid recipe can still be impossible to wire.

### C. Add custom behavior

For a visual effect, start with `MachineTarget.onOperationStarted`, `onOperationFinished` and `onOperationRejected`. For example, place an inactive steam effect under the boiler, then use Inspector events to show it on start and hide it on finish. Also hide it on `MachineRoot.onReset` and `onResultShown`. A canceled operation can stop without firing its finish event. Keep those event handlers idempotent, meaning a second call leaves the same visible state.

For a new rule, decide what determines success. If the machine still follows timed commands in order, reuse `MachineRoot` and give a new prefab its own targets and recipe. If an order must wait for a physical event, such as a ball crossing a sensor, the current evaluator cannot infer that from a completed timer. Define the new success condition, failure condition and reset behavior before extending the evaluator. Keep that decision separate from labels and animation.

## Debugging checklist

1. **Wrong kind of level.** Check `Systems → LevelLoader → levels`, `currentLevelIndex`, `machinePrefab` and the active recipe override. Coffee is index 1.
2. **Missing terminal or candle.** Compare the inventory count with its spawn list. Check for null slots, a missing prefab and an exact target name. Inspect the device after loading. A missing candle slot can silently skip a candle.
3. **Wire draws but does nothing.** Inspect `WireConnection.HasTimerBinding`, both `TimerPort.timer` references and the source and destination port types. Then check `SimulationManager.SimulationEvents`. A complete run records one `StartSimulation` and six named `DoorToggle` commands. Candle completions travel through wire listeners.
4. **Command logged but ignored.** Compare all four ID fields, check that the target is enabled and inspect `MachineRoot.ActiveOperation`, `CompletedSteps`, `TimeSinceLastStep`, `LastOutcome` and `LastDetail`. Check the Console for configuration errors. The root validates recipe IDs but cannot confirm every wire or level binding.
5. **Wrong highlight or blocked connector.** Check the sign collider and `HighLighter.highLightable`, then the target's `highlightObject`, `partLabel` and `litParts`. Inspect from TableCam. Confirm the wire anchor lies inside `WireInteractionBoundary` and that another candle does not hide it.
6. **Timing varies.** The machine clock uses `Time.deltaTime * simulationTimeScale`. The supplied candle coroutine uses `Time.deltaTime`. Test at the intended speed and leave some room inside each window. Exact boundary timing can depend on frame order.

For the recorded checks, see [Testing](Testing.md). For earlier design proposals and the history of the implementation, see [Machines between work orders](machine.md).
