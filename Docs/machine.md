# Machines between work orders

**For the current implementation, start with the [coffee machine developer guide](CoffeeMachine.md).** It covers the saved right-side layout, code flow, reference circuit, troubleshooting and extension examples. The earlier proposals below include systems that have not been built.

**Implementation proposal and delivered coffee slice · 31 December 2026**

The CRT becomes a window onto the current assignment: a dungeon, a mystical coffee apparatus, or a marble machine. The player continues building timing circuits on the same physical workbench. Coffee and marble assignments are interleaved with dungeon assignments in one campaign.

This document fulfils the owner's request for planning and concept art. The architecture, example timings, failure rules, campaign placement and production tasks below were written as recommendations for review, not implemented features or approved changes to existing puzzles.

**Delivered under D04:** the coffee machine vertical slice is now implemented in `lightingImprove` and the six-level campaign. The broad architecture, marble design, scheduler rewrite and roadmap below remain proposals and were not implemented; see [§15](#15-delivered-coffee-slice--31-december-2026) for the actual implementation, authoring instructions, verification evidence and unverified items.

## 1. Design summary

Build **one shared work-order lifecycle with separate simulation backends**:

| Layer | Shared responsibility | Specialization |
|---|---|---|
| Work order | Inventory, identity, briefing, progression, Run, Retry, result | Dungeon / coffee / marble |
| Circuit | Existing physical timers, directional wires, command terminals and sensor outputs | Which terminals a level supplies |
| Simulation | Attempt identity, clock, cancellation, command delivery, terminal outcome | Hero routes / brew operations / marble transport |
| Objective | A verified success or failure with a useful explanation | Hero outcome / ordered recipe / ball in goal |
| Presentation | Existing CRT, reference monitor, assistant, result card | Machine view, recipe card, transport schematic |

**Recommended first implementation:** one coffee chassis, one six-step recipe, one marble chassis, one ball, three actuators and one goal, placed between existing dungeon assets in a development campaign. Prove Retry and cross-type transitions before producing many levels.

The desired extensibility is concrete:

- A second coffee order changes a ScriptableObject recipe and inventory, not C#.
- A second marble order changes route, actuator parameters, initial state and objective data using existing components.
- A new physical system, such as a traffic junction, reuses lifecycle, ports, clock, results and presentation integration, but supplies its own domain rules. “Extensible” does not imply that arbitrary future machinery needs no new component.

## 2. Instructions, evidence and current-project fit

### 2.1 Authority and baseline

Reviewed [AGENTS.md](../AGENTS.md), every Markdown document currently in `Docs`, the current loader/timer/event/pressure-plate/menu source, serialized loader configuration and project settings. Key references:

- [Original design](GameDesignDocument.md): physical contraptions, supplied inventory, predictable outcomes, readable CRT, easy experimentation and Evil Inc. tone.
- [Decisions](Decisions.md), [Tasks](Tasks.md), [Workflow](Workflow.md): separate proposals from authorized implementation; preserve puzzle timings, GUIDs, versions and existing work.
- [Architecture](Architecture.md), [Gameplay systems](GameplaySystems.md), [Project state](ProjectState.md), [Technical debt](TechnicalDebt.md), [Unity setup](UnitySetup.md): integration map and historical limitations.
- [UI hierarchy](UIHierarchy.md), [UI2 changes](UI2Changes.md): current scene-owned unified station; editor-first UI.
- [Pressure plate](PressurePlate.md), [Story sequences](StorySequences.md): existing world-to-circuit signals and inter-order narrative.
- [Puzzle bank](puzzles.md), [Intern's handbook](puzzle2.md), [assistant plan](assistantPlan.md): proposals and design vocabulary, not shipping feature inventories.
- [Testing](Testing.md): evidence standards and regression procedure.

| Planning baseline | Observed value / limit |
|---|---|
| Revision | `8813b6fdb00eae23bb79bc5502af297dcf2b2b11` (`ui revamp`) |
| Branch / working tree | `bigger-machines`; clean at start |
| Unity version file | `6000.5.6f1` |
| Enabled build scenes | `Opening`, then `lightingImprove`; `SampleScene` disabled |
| Last saved editor scene setup | `Library/LastSceneManagerSetup.txt` records `lightingImprove` loaded and active |
| Live Editor, dirty flag, Play Mode and Console | Not verified; no connected Unity inspection tool was available in tool discovery. Saved setup is not live-state evidence. |
| Work performed | Static analysis, this plan and original SVG concept boards |
| Runtime reproduction / compile / test discovery / tests | Not performed in this documentation task |

**Important reconciliation:** several onboarding documents describe four levels, LevelBasic as build entry, runtime-created HUD, and uncleared history on Retry. Those are historical snapshots. Current settings use Opening; current scene owns the station; `SimpleStartMenu.Retry` clears simulation history before rebuilding; the current scene loader has **five** entries. Do not turn an old finding into a new fix without reproducing it.

### 2.2 Current integration points

Paths below are relative to `Assets/Scripts`.

| Existing code | What it currently does | Consequence for this plan |
|---|---|---|
| `LevelLoader/LevelData.cs` | One ScriptableObject contains inventory plus dungeon, heroes, starts, bomb and route times | Retain asset identity; add optional scenario payload rather than replacing all level assets |
| `LevelLoader/levelLoader.cs` | `LoadLevelAt` always instantiates `dungeonPrefab`, accesses `DungeonRoot`, spawns plates, heroes and bomb | A machine prefab cannot simply be dropped into the current dungeon field |
| Same loader | Even timer/output creation requires a `DungeonRoot`; outputs use named `ITarget` searches | Extract inventory loading from dungeon requirements; use local, stable endpoint IDs for new machines |
| `TimerNodes/TimerNodeBase/TimerPort.cs` | `Complete → Start/Pause`, mediated by `ITimerNode`; same-node links rejected | Add small timer-compatible command/sensor adapters instead of rewriting wiring |
| `TimerNodes/EndTimer/EndTimer.cs` | Publishes a named `SimulationEventType`; `onComplete` means the terminal fired | Do not interpret terminal completion as “coffee operation finished” |
| `TimerNodes/PlateSignal.cs`, `Dungeon/Target/PressurePlate.cs` | World trigger creates a workbench source and emits `onComplete` | Existing precedent for machine feedback; separate source adapter from hero-only trigger |
| `Dungeon/SimulationManager.cs` | Event history and elapsed clock; synchronous dispatch before running flag update | History is not a scheduler; establish explicit machine attempt startup and clock ownership |
| Same manager | Start/output events can use `Time.time`; hero events use elapsed time; only displayed clock uses `simulationTimeScale` | Current timestamps cannot support exact recipe-window diagnosis or deterministic marble timing |
| `Dungeon/LevelChecker.cs` | Maps HeroDied/HeroEscaped to `ShowMenu` | Introduce a general result path; coffee success must not impersonate hero death |
| `TestScripts/SimpleStartMenu.cs` | Run, Retry, progression, picker, pause, result and story transitions | Preserve one navigation owner; add scenario-aware reset and result presentation |
| Same menu | Win presentation waits `HeroTarget.TumbleDuration` and optionally frames a hero | Machine victory needs its own presentation duration/focus |
| `MapPreviewer/MapDrawer.cs` | Projects dungeon junctions and targets | Machine references need recipe/transport views; do not invent fake dungeon nodes to feed the map |
| `Assistant/AssistantController.cs` | Existing docs describe hero-based tracking and dungeon reactions | Resolve a focus supplied by the active scenario: hero, vessel, marble or active actuator |

Serialized capacity in `lightingImprove`: **five timer positions, three command-output positions, two plate/source positions**. Coffee requires four distinct commands. Expanding the physical terminal rack and its authoring capacity is a real task, not an assumption that current slots already suffice.

The five loader references should be resolved and named in the implementation baseline. Preserve their relative order and asset references when inserting machine orders. The older four-level tables are insufficient for planning a migration.

## 3. Concept art and physical identity

### Coffee department

![Coffee machine concept: a boiler, ingredient hoppers and stirrer around one brew vessel, with a recipe strip and circuit terminals](machine-coffee.svg)

[Open editable coffee concept board](machine-coffee.svg).

A single imposing apparatus fills the CRT: a brass boiler, an oversized glass brew chamber, coffee and sugar hoppers, a motorized spoon and an unnecessary quantity of inspection gauges. The intern operates a magical coffee/potion station remotely. A moving cup shuttle or multi-vessel conveyor is a later variant; the first chassis processes one batch in one vessel.

The repeated boil returns to the same boiler. Repeated stir returns to the same stirrer. There are **four commands**, not six step-specific buttons. The recipe strip belongs on the adjacent reference display; the machinery remains large on the footage display.

Suggested brief: “Management requires the usual. Management has revised the usual.”

### Marble transfer department

![Marble machine concept: launch plunger, catching cradle, pedal flipper, timed gate and receiving cup with a failure chute](machine-marble.svg)

[Open editable marble concept board](machine-marble.svg).

A heavy frame holds rails, a spring plunger, a pedal-operated flipper, a sliding gate and a goal cup. The ball rolls, rattles, squashes its supports and lands with apparent weight. The timing logic uses authored transport and actuator states so the player can reason about it.

Suggested brief: “Transfer one ball bearing. Facilities has declined the simpler method.”

### Art direction and limits

- Keep the current unified CRT/reference housing shown in [UnifiedStation.png](UnifiedStation.png).
- Low-poly silhouettes, warm workshop light, dark enamel, aged brass, cream labels and restrained magical glow.
- Red command inputs and blue source outputs also carry words/icons and directional marks; never rely on color alone.
- Physical labels match terminal labels. Hovering a terminal highlights the corresponding mechanism.
- Use steam for boil, a visible measured ingredient pour, a large paddle movement for stir, and a catch/launch pose for marble actuators.
- Decorative vibration and ball spin cannot obscure or change the logical state.
- These SVGs are original editable schematic concept art, not Unity screenshots or approved production UI. The external image-generation request failed authentication; no generated raster image was produced.

## 4. Proposed data model

### 4.1 Preserve `LevelData` as the work-order envelope

Add optional scenario content while leaving existing dungeon fields serialized in place:

```text
LevelData (existing asset, extended)
  existing levelName, timerNodes, outputSignals, dungeon fields
  stableWorkOrderId
  displayTitle / department / brief
  ScenarioDefinition scenario       // null = legacy dungeon during migration
  WorkbenchLayout layout            // authored rack and placement profile
  presentation / reference content

ScenarioDefinition : ScriptableObject
  scenarioPrefab                   // authored, complete machine hierarchy
  commandBindings[]
  sensorBindings[]
  presentationProfile

CoffeeScenarioDefinition
  CoffeeRecipe recipe
  operation settings / initial batch state

MarbleScenarioDefinition
  transport configuration
  actuator settings / initial state
  goal and failure rules
```

The example field names are proposed, not existing APIs. Use Unity-compatible serializable records and ScriptableObject references; avoid interface fields that the standard Inspector cannot serialize. Concrete runtime components may implement interfaces behind a serialized `MonoBehaviour`/base-class reference.

`scenario == null` selects a `DungeonScenarioAdapter` that reads the existing dungeon fields. This makes rollout additive: existing LevelData assets, story rules and their GUIDs continue identifying the same work orders. A dedicated DungeonScenarioDefinition can be considered after the migration is proven; it is not a prerequisite.

Each scenario contains a complete authored prefab. Reusing that prefab across assets is encouraged. Recipe/transport assets hold configuration; mutable progress belongs only to the current runtime instance. Never write counters, ball positions or recipe indices back into ScriptableObjects.

### 4.2 Commands and sensors

```text
CommandBinding
  terminalId                       // stable within work order
  endpointId                       // stable component ID in scenario
  actionId                         // e.g. boil, addCoffee, stir, addSugar
  label / icon / terminal prefab / authored slot

SensorBinding
  terminalId
  endpointId
  eventId                          // e.g. operationFinished, cradleEntered
  label / icon / source prefab / authored slot
```

IDs are independent of hierarchy names, display labels and instance IDs. Resolve within the **current scenario instance**, never with a scene-global “first matching target” search. Reject duplicates and missing actions during validation.

Prefer separate endpoints for independent machines (`boilerA`, `boilerB`) and a small action catalogue per backend. Do not expand `SimulationEventType` with every ingredient, recipe step, door and future traffic signal.

All physically existing operations may be recorded in diagnostics, but **only the source terminals listed in the work order are available to the player's circuit**. This is important to puzzle design: giving every operation a completion output can make a timing puzzle a trivial sequence chain.

### 4.3 Runtime boundaries

Proposed lightweight responsibilities:

| Type | Responsibility |
|---|---|
| `ScenarioHost` | Own active runtime, load generation, binding registry and lifecycle |
| `IScenarioRuntime` | Initialize, begin, advance, reset, stop, dispose; expose reference view and focus |
| `AttemptContext` | Attempt ID, current clock, command queue, cancellation and terminal latch |
| `MachineCommandTerminal : ITimerNode` | `StartTimer` submits one configured command |
| `MachineSensorTerminal : ITimerNode` | Receives a machine fact and emits existing `onComplete` |
| `ScenarioEndpoint` | Stable ID and supported actions/events |
| `WorkOrderResult` | Success/failure, reason, elapsed time, evidence and presentation profile |
| `CoffeeRuntime` / `RecipeEvaluator` | Run operations and validate ordered completions |
| `MarbleRuntime` / actuator components | Advance ball and mechanisms; publish crossings and outcomes |
| `DungeonScenarioAdapter` | Retain dungeon construction and current outcome semantics |

Keep these as focused components; do not build a visual programming engine or universal state-machine editor for the first slice.

## 5. Circuit and simulation integration

### 5.1 Command path

```text
Run / machine sensor
  → existing Complete port
  → existing WireConnection
  → supplied timer Start/Pause
  → timer Complete
  → MachineCommandTerminal.StartTimer
  → current attempt queue
  → endpoint accepts or rejects command
  → logical operation / actuator change
  → confirmed fact
  → objective evaluator + visuals + optional sensor terminal
```

Machine adapters implement the existing `ITimerNode` surface and reuse `TimerPort`/`WireNode`. Give each command and sensor its own adapter identity: putting every port under one `ITimerNode` would trigger the existing same-timer connection rejection and conflate independent events.

The command terminal is a red-input device. Its “fired” feedback means a request was sent. A separate blue sensor means an operation actually finished. Do not wire operation-finished sensors to `EndTimer.onComplete`, which fires immediately on command dispatch.

Define unsupported `PauseTimer` on command-only adapters as unavailable in their prefab rather than pretending a command can pause. Reset adapters clear feedback without firing a source signal.

### 5.2 Time and determinism: an explicit engineering dependency

The new machine worlds should be predictable, but placing a deterministic ball on the end of frame-based timers does **not** make the whole puzzle deterministic.

Recommended staged approach:

1. Introduce an attempt-local, monotonic clock and ordered scheduler for machine orders.
2. Route machine-mode timer progression through the same clock. Reuse timer identities, ports and renderers; add a narrow injected timing driver or explicit machine-mode progression path after auditing each timer's state rules.
3. Retain the existing timer progression path for legacy dungeon orders during rollout. Do not run a coroutine and a new driver on the same timer.
4. Normalize machine telemetry to attempt-relative time. Preserve legacy event timestamps until separately migrated.
5. Claim deterministic circuit-driven behavior only after complete-circuit replay tests pass.

Use authored durations represented as integer ticks in the machine runtime (for example a proposed 10 ms logical unit, subject to review). Render smoothly between logical states. This is a local simulation clock, **not** a request to change Unity's global fixed timestep, project physics settings or dungeon travel times.

For new machine-mode timers preserve the intended device state rules explicitly:

- Candle is one-shot per attempt; completed reactivation cannot become an accidental zero-time loop.
- Cooker resets its active deadline on running activation, matching the owner-confirmed rule; cancel the old deadline.
- Music box preserves elapsed progress when paused.
- Gate preserves its documented admission behavior and delayed switch; closing does not revoke an admitted countdown.

These are proposed machine-mode semantics, not claims that the existing subclasses already meet them. Machine-mode implementation and any rollout of fixes to dungeon timers need a separately scoped approval and regression pass. The first sample circuits below use one-shot candles only.

### 5.3 Event ordering and startup

At Run:

1. Confirm a fully bound scenario and valid workbench inventory.
2. Establish a new active attempt and clock zero.
3. Initialize the simulation state before emitting the Begin output.
4. Publish one start observation and release the Begin pulse.

Today `SimulationManager` invokes listeners before setting its running flag. A machine adapter must not rely on that flag already being true inside a StartSimulation callback. Add an explicit startup boundary rather than patching around it in every receiver.

Recommended ordering for machine events sharing a logical tick:

1. Apply previously scheduled operation completions and actuator transitions.
2. Collect timer commands due at that tick.
3. Validate and apply the command batch.
4. Resolve ball crossings and other world checkpoints at that tick.
5. Emit resulting sensor pulses into a queued propagation wave.
6. Finalize the objective and commit at most one result after relevant events for the tick.

Order within independent actions uses stable authored IDs. Competing coffee commands in the same batch fail as simultaneous operations; never let Unity listener insertion order select the recipe. Sensor feedback cannot retroactively change a checkpoint already crossed. Zero-delay propagation uses bounded queued waves, not recursive immediate calls; invalid feedback cycles produce a diagnostic and a recoverable result.

Use inclusive start and exclusive end for actuator windows: `activeFrom <= tick < activeUntil`. Define recipe-window boundaries explicitly (recommended inclusive minimum and maximum). At a completion/deadline tie, completion is evaluated before timeout. At a goal/drain conflict for the same ball, classify the authored layout as invalid; do not hide ambiguity with arbitrary success priority.

Pause freezes clock, scheduled work and progress. A presentation animation may continue only if cosmetic and visibly unrelated to elapsed mechanics. Terminal outcome stops logical timers, world updates and sensor delivery; only the chosen result animation may finish.

## 6. Coffee machine: ordered physical operations

### 6.1 Player-facing rule

The player builds a circuit that sends:

**Boil → Add Coffee → Stir → Boil → Add Sugar → Stir**

Each `1` in the requested recipe means **one completed operation/dose**, not one second. Operation durations and allowed timing windows are separate, visible authored values.

Two layers make this a timing puzzle:

- **Recipe correctness:** right operations, right quantities, right order.
- **Machine timing:** an operation occupies time; the next request must arrive after readiness and, where authored, before its window closes.

Start with one batch and a single shared busy resource. Later chassis may permit independent resources, but parallelism must be explicit data, not an accidental coroutine overlap.

### 6.2 Declarative recipe schema

```text
CoffeeRecipe : ScriptableObject
  recipeId / displayName
  steps[]
    operationId
    count                          // positive integer; author enters 1 for each example row
    startWindow
      reference                    // AttemptStart or PreviousOperationCompleted
      minimumDelay
      maximumDelay                 // optional; explicit "unbounded" rather than magic negative time
  attemptDeadline
  completionMode                   // AutoOnLastCompletion for first slice

CoffeeOperationDefinition
  operationId
  duration
  doseUnits                        // applicable to ingredient operations
  visual action / sound cue reference
  supported endpoint
```

Store windows per expanded operation when `count > 1`: a counted row means consecutive repeated operations, each receiving the row's window relative to the previous completion. Validate this interpretation in the Inspector and show the expanded checklist. A second boil later in the recipe remains a separate row; totals alone cannot express order.

Human-readable authoring example, **not a Unity YAML asset**:

```yaml
recipeId: management-usual
steps:
  - { operation: boil,      count: 1 }
  - { operation: addCoffee, count: 1 }
  - { operation: stir,      count: 1 }
  - { operation: boil,      count: 1 }
  - { operation: addSugar,  count: 1 }
  - { operation: stir,      count: 1 }
completion: last-operation-completed
```

An author may create any finite number of steps and any number of recipe assets; validate empty recipes, unsupported operations and practical CRT/reference-page length. Use a scrollable or paginated reference list with authored row presentation, not a six-element hard-coded evaluator.

### 6.3 Evaluator and machine state

```text
Planning → ReadyToRun → AwaitingOperation
                         ↓ accepted request
                       Operating
                         ↓ completion
                    Validate / advance
                     ↙              ↘
           AwaitingOperation       Success

wrong / early / late / busy / timeout → Failure
Retry from any active/result state → ReadyToRun
```

Recommended strict behavior:

1. Validate attempt identity, command identity, current state and expected operation.
2. Check the allowed start interval. A correct command sent too soon is still too soon.
3. Reserve the operation; publish Accepted and Started separately from Completed.
4. Run the authored duration, then apply the dose/stir/heat-cycle effect.
5. On completion, mark exactly one expected operation and open the next start window.
6. Complete the work order after the final operation completes.

Wrong commands and commands received while busy fail the batch with a specific reason. Do not buffer premature commands: an automatic queue would perform the timing for the player. Do not silently ignore extra coffee or sugar.

A duplicate pulse is a second request, not the same request magically deduplicated. Transport-level event identity prevents accidental double delivery; two genuinely distinct source pulses still count twice and can fail.

After a terminal result, later pulses are ignored and recorded as suppressed diagnostics. For simultaneous final-completion and extra-command events, evaluate the full command batch before committing success. An optional “Serve” command may later make endpoint evaluation more explicit, but adds another terminal and is outside the four-command slice.

### 6.4 Worked timing example and feasible inventory

**Proposed new-level tuning only; not approved puzzle values.**

- Operation durations: Boil **2 s**; Coffee **1 s**; Stir **1 s**; Sugar **1 s**.
- First operation starts within **0–1 s** of Run.
- Every later operation starts **0.5–1.5 s after the previous completion**.
- Attempt deadline: **16 s**.
- Inventory: five one-shot candles **3, 2, 2, 3, 2 s**, four command terminals.
- No completion-feedback terminals supplied in this introductory recipe.

| Tick time in seconds | Command | Finishes | Expected row |
|---:|---|---:|---:|
| 0 | Boil | 2 | 1 |
| 3 | Add Coffee | 4 | 2 |
| 5 | Stir | 6 | 3 |
| 7 | Boil | 9 | 4 |
| 10 | Add Sugar | 11 | 5 |
| 12 | Stir | 13 | 6 |

Designer reference circuit:

```text
Run ─┬→ BOIL
     └→ C3a ─┬→ COFFEE
             └→ C2a ─┬→ STIR
                     └→ C2b ─┬→ BOIL
                             └→ C3b ─┬→ SUGAR
                                     └→ C2c → STIR
```

This fits the current five timer positions but needs a fourth command position. Two sources feed the same Boil input and two feed the same Stir input; these are distinct wires, not duplicate links. The reference solution avoids spent-candle reactivation and running-cooker behavior.

The durations leave a one-second gap after each completion. Window tolerance protects readability and avoids requiring a one-frame coincidence. A logical timeline calculation supports this trace; it has not been played in Unity.

### 6.5 Feedback and progression variants

Always show:

- Full desired sequence, with current operation highlighted and completed operations checked.
- Busy/ready state and remaining operation duration.
- “Expected STIR; received SUGAR” or “COFFEE arrived while BOIL had 0.4 s remaining.”
- An actual sequence trace separate from the requested recipe.

Do not add temperature simulation, fluid mixing or continuous chemistry to the slice. A boil means one authored heat cycle. If a later order requires cooling, make a visible timed state with explicit rules instead of an invisible floating-point temperature threshold.

Data-only follow-ups:

1. **Black Coffee:** Boil → Coffee → Stir; teach ordered commands.
2. **Management's Usual:** the requested six operations; reuse the same inputs at different times.
3. **Double Allocation:** a counted Coffee row; teach repeated activations.
4. **Quality Control:** supply one operation-finished source and require a delayed follow-up; teach feedback.
5. **Potion Shift:** different presentation and recipe on supported operations; new chemistry behavior still requires implementation.

## 7. Marble machine: believable weight, authored timing

### 7.1 Recommended motion model

Use **deterministic transport segments with physical presentation**, rather than letting unconstrained Rigidbody collisions decide the puzzle.

| Option | Advantage | Cost / recommendation |
|---|---|---|
| Free Rigidbody simulation | Emergent motion and natural contacts | Tuning sensitivity and replay drift; not the default |
| Authored transport + visual motion | Predictable travel times, clear failure windows and reproducible Retry | Recommended first backend |
| Hybrid capture zones + free flight | Richer motion with controlled checkpoints | Later experiment only if it preserves all accepted solutions |

A ball has a logical state: `InHopper`, `InTransit(segment, elapsed)`, `InCradle`, `InFlight`, `CapturedAtGoal`, `Lost`. The visual ball samples authored curves and adds rotation proportional to distance travelled. Rails, flippers and gates are real editable objects. Springs compress and supports recoil on logical events.

Unity colliders may support picking, visual contacts or diagnostics, but they are not a second competing win/route authority. No invisible physics randomness changes the goal.

### 7.2 Declarative transport data

```text
MarbleScenarioDefinition
  initialBallCheckpointId
  segments[]
    segmentId / fromCheckpointId / toCheckpointId
    duration / motionProfileId
  decisions[]
    checkpointId
    condition endpoint/state
    successSegmentId / fallbackSegmentId
  actuators[]
    endpointId / type
    initialState
    windup / activeDuration / recovery
    occupiedCatchBehavior / invalidInputPolicy
  goalCheckpointId
  attemptDeadline
```

Geometry and animation curves live on the authored prefab; scenario data references stable segment/checkpoint IDs and overrides approved durations/state. Reusing a frame with different settings should not require copying meshes or writing a new controller.

Use inspector-authored checkpoints and spline/curve control points, with editor gizmos for directions, crossing times, catches and drains. Validate every outgoing branch and duration. For the first slice, one ball avoids ambiguous occupancy, collisions between balls and multi-ball objective logic.

### 7.3 Actuator contracts

| Actuator | Command | Logical behavior | Feedback |
|---|---|---|---|
| Launch plunger | `Launch` | If a ball is seated and ready, launch once after configured windup; otherwise fail or reject according to explicit level rule | Compression, release, ball departure |
| Pedal/flipper | `Kick` | With ball in cradle, transfer to authored launch arc; recovery prevents another kick | Mechanical foot depresses and flipper snaps |
| Sliding door | `OpenPulse` | After windup, open for a configured interval, then close | Countdown/bar and visible opening |
| Later door variant | `SetOpen` / `SetClosed` | Explicit latched state with separate commands | Clear state, no assumed toggle |
| Sensor | no input | Emit on logical entry/crossing, once per visit | Lamp and optional table source pulse |

Recommended first-slice rules: a dry plunger or kick fails with “no ball seated”; a pulse while an actuator is recovering fails with “actuator busy”; a gate samples its state when the ball reaches the gate checkpoint. The ball already committed to a segment finishes that segment. These policies remain review choices.

Give `OpenPulse` an explicit refresh policy. Recommended initial rule: a second pulse while opening/open does not extend the window and reports a rejected command; author levels not to depend on refresh until that feature is approved. Do not inherit `DoorToggle` semantics by accident.

Closed gate behavior is authored per checkpoint: `Hold`, `Divert`, or `Lose`. For a timed crossing puzzle choose Divert/Lose; a permanently safe hold gate could make early opening and arbitrary waiting trivial. If Hold is used, release is re-evaluated when the gate changes, without borrowing the current hero runner's blocked-state behavior.

### 7.4 Worked marble level

**Proposed values for a new work order:**

```text
Hopper → plunger → 2 s rail → cradle
                               |
                         pedal kick
                               ↓
                           2 s arc
                               ↓
                    gate checkpoint → 1 s rail → goal
                               └→ drain when closed
```

- Run begins the attempt but does not fire the plunger automatically.
- Plunger launch at **0 s** places the ball in the cradle at **2 s**.
- Cradle holds until a kick; an authored inactivity/deadline rule prevents infinite unattended runs.
- Kick at **3 s** sends the ball to the gate at **5 s**.
- Gate pulse at **4 s**, **0.25 s** windup, **1.5 s** open duration: open on **[4.25, 5.75)**.
- Ball passes at **5 s**, reaches the goal at **6 s**; one success.
- Inventory: C3 and C1, plus Launch, Kick and OpenPulse terminals.

Reference circuit: `Run → {Launch, C3}`, `C3 → {Kick, C1}`, `C1 → OpenPulse`.

Failures are easy to see: Kick at 0 has no ball; never kicking leaves it seated until the deadline; gate pulse at 0 closes long before the crossing; missing gate pulse sends the ball to the drain. Two balls are not spawned by repeated Launch.

Later data-driven levels can expose `cradleEntered` as a blue source, add a hold gate, combine two independently timed doors, or use an existing lift actuator once implemented. Introduce one new interaction at a time between familiar dungeon work orders.

### 7.5 Crossing and ball-state correctness

- Process every checkpoint crossed in a simulation advance; do not use “distance < epsilon this frame” as the only trigger.
- Carry excess elapsed time across segments, including a long frame that crosses several segments.
- Sample gate state at the authoritative crossing tick, not at the rendered transform's approximate arrival.
- Identify sensor events by ball ID, checkpoint ID and visit count. Retry clears visits; a later legitimate lap may trigger again.
- Goal capture latches once, stops logical transport and plays a decorative settling animation.
- Invalid IDs, zero-duration transport loops or missing fallbacks are authoring errors surfaced before Run.
- Author curves to meet at shared endpoints. Avoid teleporting at the handoff even when the state transition is correct.

## 8. Lifecycle, Retry and results

### 8.1 Load a work order

1. Block Run and invalidate the previous attempt before deactivation or destruction.
2. Stop previous timers, queued commands, sensor subscriptions and presentation jobs.
3. Remove old wiring only when loading a different work order; invalidate old world bindings first.
4. Resolve `LevelData` and choose legacy dungeon or a machine definition.
5. Activate the authored scenario instance and inventory layout.
6. Initialize endpoint registry and all actor/actuator state before enabling command delivery.
7. Bind command/sensor terminals only to the current instance.
8. Select CRT framing, reference content, briefing and assistant focus.
9. Validate capacities/references, publish LevelReady, enable Run.

The existing loader can remain the public facade used by serialized buttons. Extract dungeon-specific work behind the adapter incrementally. Avoid renaming methods referenced by persistent UnityEvents during the first integration.

### 8.2 Retry preserves the player's circuit

This is owner-confirmed intent and remains incomplete in the current rebuilding path.

Recommended implementation: keep timer and terminal instances alive for the same work order. Reset their state in place. Keep wires, subscriptions and placed transforms; reset the machine scenario in place as well.

Reset order:

1. Mark attempt obsolete, reject new commands and increment attempt identity.
2. Stop timer work, scheduled transitions, pending output delivery and result/story jobs owned by that attempt.
3. Reset machine actors, ingredient counts, recipe cursor, actuator states, ball position, visits and presentation.
4. Reset every timer and terminal without emitting completion.
5. Clear elapsed time and attempt history; retain a separate last-result summary only if displayed.
6. Restore planning with identical wire endpoints and device transforms.

If a world prefab must be recreated, retain workbench terminals and rebind their stable IDs to the new world after initialization. Verify bindings after deferred destruction. Do not keep stale component references just because the visible wire survives.

Never call `RemoveAllListeners` on timers to achieve cleanup: it can erase persistent renderer or authored listeners. Each owner removes exactly the runtime subscriptions it added.

Reset versus Retry remains a project-wide open design question. Proposed machine behavior makes the existing Reset control an in-place attempt reset too; confirm before changing the shared controls. A separate “Clear circuit” command is not part of this plan.

### 8.3 One result authority

Add `TryCompleteAttempt(WorkOrderResult)` with an attempt ID and terminal latch. Route dungeon facts through an adapter and machine evaluator outcomes through the same result sink.

- Dungeon: keep actual HeroDied/HeroEscaped facts; translate them once.
- Coffee: RecipeCompleted, WrongOperation, Busy, TooEarly, TooLate, Deadline.
- Marble: GoalCaptured, BallLost, InvalidActuation, Deadline.
- Authoring failure: show a diagnostic and block Run; do not count it as a player failure.

Remove the duplicate direct menu path when routing `LevelChecker` through this sink. Do not leave both old and new listeners calling `ShowMenu`.

Result presentation supplies a focus object and short duration. Dungeon retains its existing tumble presentation; coffee uses cup/approval seal; marble uses goal settling. Actual simulation stops before presentation begins. `SimpleStartMenu` continues owning Retry, Next Level and Play Again.

Story transitions continue receiving the completed **LevelData reference**, not a positional index. A coffee success must not raise HeroDied; a marble loss must not inflate hero-escape counts. Add general result observations deliberately and scope any machine failure counters.

## 9. CRT, editor-first authoring and reference views

### 9.1 Scene and prefab layout

Proposed additions, authored in Edit Mode:

```text
Systems
  ScenarioHost                     [new component/reference on an authored object]

ScenarioStage                      [authored mount, assigned to host]
  CoffeeAssembly                   [prefab instance, initially inactive]
    Boiler / CoffeeHopper / SugarHopper / Stirrer / Vessel / Cup
    Endpoints
    Feedback                       [steam, lamps, result seal initially hidden]
  MarbleAssembly                   [prefab instance, initially inactive]
    Frame / Rails / Plunger / Pedal / Gate / Goal / Drain
    Checkpoints / MotionProfiles
    Ball                           [initial seated pose]

PlayerLair / WorkBench / TV / CRT controls
  existing footage and transport
  Reference monitor
    existing Live route / Survey mount / MapDrawer
    Coffee recipe                  [new authored panel, initially hidden]
    Marble plan                    [new authored panel, initially hidden]

PlayerLair / WorkBench / TV / Workbench UI
  existing menus, picker and result report

MachineTerminalRack                 [authored layout/prefab instance]
  Boil / Coffee / Stir / Sugar      [inputs, enabled by active layout]
  Sensor slots                     [optional sources, initially hidden]
```

Final hierarchy paths must be reconciled against the live scene before edits. Source prefabs proposed under `Assets/Prefabs/Machines/Coffee`, `Marble`, `Shared` and `Workbench`.

For the slice, preplace both complete chassis and terminal racks in the scene, initially inactive, and assign them explicitly. Additional per-level chassis may be loaded as complete prefab instances when needed; geometry, controls, text styles, colliders and initial visibility remain authored. Do not build a machine from primitive objects in `Start`.

Runtime generation remains appropriate for player wires and data-dependent recipe rows/route graphics using an authored row/line template. Frames, buttons, labels, effects and common apparatus are editable before Play Mode. Preserve existing scene overrides and document any moved object with source, path and initial active state.

### 9.2 Camera and reference ownership

Reuse the existing CRT RenderTexture and footage camera route. Supply a scenario camera pose/orthographic size or framing bounds; restore dungeon framing on return. Ensure inactive worlds cannot render, emit signals or be found by old hero lookups.

The adjacent reference display changes content by scenario:

- Dungeon: existing map and travel-time projection.
- Coffee: desired sequence, operation durations and permitted windows.
- Marble: track schematic, travel times, initial states, gate windows and sensor markers.

Keep reference content visible enough to reason without repeatedly opening the book. Field Notes adds reusable machine rules. The current Logs display is a placeholder; a full timeline is separate scope. A compact “last failed operation” label is enough for the slice.

For longer recipes, retain a readable current/next view plus access to the complete sequence. Do not compress arbitrary step counts into six tiny icons.

The assistant tracks the scenario's supplied focus. Present machine result expressions via general outcomes and suppress dungeon-specific hero commentary. FirstAssignmentTraining remains attached to its intended dungeon asset; insertion of levels must not accidentally turn every machine Run into “detonate the bomb” training.

## 10. Mixed campaign and authoring workflows

### 10.1 Insertion policy

Keep `LevelLoader.levels` as the initial ordered campaign list. Each entry is still a LevelData asset, regardless of scenario. Avoid parallel dungeon and machine indices.

Illustrative sequence, **not an approved reorder**:

```text
Existing first dungeon / orientation
→ Existing second dungeon
→ Coffee: Black Coffee
→ Next existing dungeon
→ Marble: Transfer One
→ Remaining existing dungeon orders, in their original relative order
→ Coffee: Management's Usual
→ Later dungeon / marble / coffee combinations after playtesting
```

Insert a short coffee introduction before the six-operation recipe. Place the first marble level after the player has learned fan-out and timed world commands. Later return to the same apparatus to reinforce familiar timing concepts rather than introduce a new mini-game every time.

The serialized picker uses authored choices: supply enough buttons and map each to the corresponding work order. A computed level count alone does not create UI capacity. Stable asset identity drives stories, training and any future saves; display position is only the number on the current campaign sheet.

Check that HRMemo and DeskPhone still follow their original assets and prerequisite flags after insertions. Session story flags retaining across Play Again is current behavior; this plan does not imply a new persistent save system.

### 10.2 Create a new coffee level after implementation

1. Create/duplicate a CoffeeRecipe asset; edit the ordered operation list and counts.
2. Choose operation durations and timing windows; validate the expanded sequence.
3. Create a CoffeeScenarioDefinition referencing the shared chassis and recipe.
4. Select command terminals and optional sensors; confirm physical rack capacity.
5. Create a LevelData asset, assign the scenario, inventory, layout and brief.
6. Enter a designer-only reference circuit and expected event trace in verification notes.
7. Add the asset to the campaign and an authored picker choice at the reviewed position.
8. Test success, wrong order, missing action, duplicate action, Retry and transition back to dungeon.

### 10.3 Create a new marble level after implementation

1. Select an existing chassis or author a prefab variant in Edit Mode.
2. Place rails, checkpoints, curves, mechanisms, goal and drain; preview from the CRT camera.
3. Author transport durations, initial gate states, windows and fallback paths.
4. Configure one ball, a goal, timeout and explicitly exposed command/sensor bindings.
5. Assign inventory and scene-authored workbench layout through LevelData.
6. Validate IDs, geometry continuity, path reachability and slot capacity.
7. Record a timed reference run and deliberate early/late variants.
8. Insert between existing assignments, then test both neighboring transitions.

### 10.4 A future traffic system

A traffic work order uses the same command terminals (`SetNorthGreen`, `SetEastGreen`), sensor sources (`CarAtStopLine`), attempt clock, result interface and authored reference panel. A `TrafficRuntime` advances cars on defined lanes and applies right-of-way rules. Its evaluator might require all cars delivered within a deadline without conflicting green states.

This needs new traffic components and content, but not new wiring, Run/Retry, campaign, story, result or CRT infrastructure. The workbench `GateTimer` remains a timing device; it is not automatically the traffic-world controller.

## 11. Implementation roadmap

Each MC item is a proposed future task. Obtain approval for a bounded implementation batch and its tuning before editing gameplay.

| Phase | Work / main files | Acceptance gate | Rough solo engineering effort |
|---|---|---|---|
| MC0 · Baseline and rules | Live inspection, current five-level binding map, confirm timing and input policies | Record Console/scene/dirty baseline; reproduce first dungeon win/loss, Retry and plate signal; resolve decisions in §13 | 1–2 days |
| MC1 · Scenario seam | Extend `LevelData`; add ScenarioDefinition/Host/runtime interface; extract dungeon adapter and inventory path from `levelLoader.cs` | Legacy assets load via null scenario; no new dungeon timings; empty machine host loads without DungeonRoot/hero/bomb access | 2–4 days |
| MC2 · Attempt lifecycle | Attempt context, outcome sink, same-order in-place reset, menu/result integration | Exactly one start/result; moved devices and wires survive Retry; no stale work after transition | 3–5 days |
| MC3 · Clock and ports | Command/sensor adapters, stable registry, machine scheduler and opt-in timer timing integration | Full circuit replay agrees across frame rates; cooker cancellation/pause/gate boundaries documented; legacy timing path intact | 3–6 days |
| MC4 · Coffee vertical slice | Recipe assets/evaluator/runtime, authored apparatus and four-command rack, recipe view | Requested six-operation recipe succeeds; wrong order/busy/late fail usefully; second recipe is data-only | 3–5 days |
| MC5 · Marble vertical slice | Transport runtime, plunger/pedal/gate, authored frame and plan view | Reference run hits goal once; early kick and closed gate fail; second level reuses components | 4–7 days |
| MC6 · Mixed campaign | Picker capacity, story/training/focus integration, reference switching, regression | Dungeon → coffee → dungeon → marble → dungeon works; final Play Again returns correctly | 2–4 days |
| MC7 · Authoring and playtest | Validation, preview gizmos, content docs and readability revisions | Another author makes one recipe and one marble variant without changing runtime scripts | 3–5 days |

**Estimate: 21–38 engineering days**, excluding production modeling/animation/audio, independent legacy fixes, review delays and campaign-wide content. Begin with MC0–MC4 as the first delivery milestone; use the coffee slice to validate the shared foundation before constructing marble content.

Dependency order: MC0 → MC1 → MC2 → MC3 → MC4 → MC5 → MC6 → MC7. Review architecture at MC1, actual timing reliability at MC3 and player comprehension at MC4. Shared infrastructure is justified by these two real backends, not hypothetical factories.

### Proposed file map

```text
Assets/Scripts/Scenarios/
  ScenarioDefinition.cs, ScenarioHost.cs, IScenarioRuntime.cs
  AttemptContext.cs, MachineClock.cs, WorkOrderResult.cs
  DungeonScenarioAdapter.cs
  Ports/ScenarioEndpoint.cs
  Ports/MachineCommandTerminal.cs, MachineSensorTerminal.cs
  Coffee/CoffeeScenarioDefinition.cs, CoffeeRecipe.cs
  Coffee/CoffeeRuntime.cs, RecipeEvaluator.cs
  Marble/MarbleScenarioDefinition.cs, MarbleRuntime.cs
  Marble/TransportSegment.cs, MarbleActuator.cs

Assets/Editor/Machines/
  MachineContentValidator.cs
  MachinePreviewGizmos.cs

Assets/Levels/Machines/Coffee/
Assets/Levels/Machines/Marble/
Assets/Prefabs/Machines/{Coffee,Marble,Shared}/
```

Modify existing loader, LevelData, SimulationManager, LevelChecker, timer timing paths, SimpleStartMenu, WorkbenchHud, reference bindings, assistant focus and training eligibility only where the approved phase requires it. Keep existing filenames and `.meta` identities; new files receive new identities. Never edit generated `PlayerInput.cs`.

## 12. Verification and acceptance

### 12.1 Content validation

An editor validator should report asset and field path for:

- Missing scenario prefab/runtime, command endpoint or source binding.
- Duplicate work-order/endpoint/terminal IDs; unsupported action or event.
- Insufficient timer, command, source or picker slots.
- Missing camera/reference/result presentation references.
- Empty recipe, nonpositive count, negative/invalid durations, reversed windows, impossible deadline lower bound.
- Recipe operation unsupported by the chassis; unavailable command terminal.
- Missing marble checkpoints/segments, invalid fallback, disconnected goal, zero-time cycle or conflicting capture/drain definitions.
- Invalid initial actuator/ball occupancy and missing required sensor.
- Machine content accidentally requiring a DungeonRoot.

Structural validation cannot prove that an inventory has a valid solution or that a puzzle is enjoyable. Keep a reference trace plus human playtesting.

### 12.2 Focused automated checks to add during implementation

| Area | Required checks |
|---|---|
| Recipe | Exact six-operation order; repeated counts; wrong order; duplicate pulse; busy request; empty recipe rejected; completion rather than request advances progress |
| Windows | Minimum/maximum boundaries, one tick outside, timeout tie, final completion plus extra same-tick command |
| Clock/circuit | Identical complete-circuit traces with 30/60/144 fps render deltas and a long frame; pause; cooker superseded deadline; gate delayed admission; no zero-time recursive loop |
| Marble | Excess-time carryover; one sensor per visit; gate opening/closing boundary; failed kick; occupied launch; goal latch; drain; timeout |
| Lifecycle | Retry mid-boil/mid-flight/on result; keep positions and directed wire links; old attempt commands rejected; zero state until Run; no listener growth after repeated Retry |
| Serialization | Existing LevelData assets remain loadable without migration; new data validates after reload |

Use Edit Mode tests for pure state/evaluation/scheduling logic and Play Mode tests for object lifetimes, real port propagation, coroutine/driver separation, pause and binding cleanup. Direct evaluator calls are not a substitute for real circuit runs.

### 12.3 Integrated Play Mode matrix

Use `Assets/Scenes/lightingImprove.unity` and the actual shared HUD:

1. Baseline dungeon: unwired loss; known two-second first-level success; Retry and Next.
2. Coffee: reference circuit → six Accepted, six Started, six Completed, one Start, one Success, zero Failure.
3. Coffee wrong order: one Failure, no later accepted operations, one result card.
4. Retry during operation: zero stale completions; next run begins at row one with the same wires and transforms.
5. Marble: reference circuit → one launch, one cradle entry, one kick, one gate pass, one goal, one Success.
6. Marble closed gate → one drain and one Failure; no later goal.
7. Pause during boil, flight and gate windup: no logical progress; resume continues from the same state.
8. Each machine → dungeon transition: no old sensor listeners, no lingering machine image/reference, correct hero focus and output targets.
9. Dungeon → machine: no hero spawn/bomb lookup/MapDrawer null path; correct rack and reference view.
10. Repeated same-order Retry: inspect identities and counts immediately, after one frame and after two frames.
11. Picker, story continuation, skipped orientation, final Play Again, reference-open result and mid-run Reset.
12. Real pointer wiring, hover highlights, cancel/delete, movable nodes and all ports at actual CRT/table camera poses.

Record compilation, test discovery, actual automated test runs, direct method calls, EventSystem dispatch, physical pointer interaction and human playtesting separately. Reproduce existing route/barrier errors before assigning them to this work.

Stop any Play Mode session started for implementation, check scene dirty state, review Git diff and preserve unrelated changes. Do not save incidental scene modifications or change build settings.

### 12.4 Human acceptance

Ask unfamiliar players to:

- Read the coffee recipe and distinguish quantities from durations.
- Explain why the second boil uses the same terminal.
- Predict when the ball reaches the gate and identify its open window.
- Diagnose one failure from visible evidence without Console access.
- Retry without rebuilding their circuit.
- Return to a dungeon and recognize that they are still playing the same timing game.

Review pacing, humor, apparatus scale, label readability and whether feedback terminals trivialize a puzzle. Prefer interesting alternate circuits over enforcing the exact reference wiring.

## 13. Decisions to confirm before coding

| Decision | Recommended default |
|---|---|
| Machine control during execution | New machine orders lock circuit edits/movement while running; retain Run/Reset/pause access. Scope this policy explicitly rather than silently changing dungeon controls. |
| Coffee correctness | Strict ordered operations; no hidden input queue; busy/wrong inputs fail |
| Coffee completion | Automatic after final operation completes; no extra Serve terminal in first slice |
| Recipe timing | Per-operation duration plus explicit relative windows; quantity is separate |
| Exposed feedback | Per-level inventory choice; introductory six-step recipe has none |
| Marble authority | Authored transport/state simulation with physical-looking presentation |
| Marble actuators | Named pulse/set commands with explicit windup/window/recovery; no implicit toggle |
| Retry / Reset | Preserve same-order wires and positions, reset simulation in place; confirm shared Reset policy |
| Shared clock rollout | Machine orders first, opt-in timer driver; dungeon migration is separate |
| Campaign placement | Preserve existing relative order; review each insertion against teaching/pacing |
| Art | Treat the two concept boards as apparatus direction, with current CRT housing retained |
| Production scope | One brew vessel, one marble, limited actuator catalogue before expanding |

### Main risks and mitigations

- **Hidden dungeon assumptions:** extract/load through a tested scenario seam; check maps, training, gaze, results and hero searches, not just the loader.
- **Frame-based source drift:** integrate the circuit clock, not only the machine motion; test full traces.
- **Recipe becomes automatic sequencing:** expose only authored feedback sources and retain timing constraints.
- **Four-command clutter:** prototype an editor-authored rack at actual workbench scale before final art.
- **Stale targets and late events:** local registries, attempt IDs, owned subscriptions and deferred-destruction checks.
- **Physics looks fake:** animate acceleration, spin, catch recoil and contact sound from the logical motion; playtest believability separately from correctness.
- **Large shared refactor:** keep legacy adapters and serialized entry points; deliver one machine type before generalizing further.
- **Historical docs mislead implementation:** use this revision's source and live reproduction as baseline; update architecture/testing records after each implemented phase.

## 14. Deliverable status

Created this plan and the linked editable SVG concept boards. Existing gameplay source, scenes, level assets, packages and build configuration were not edited. No Unity compilation, runtime verification or puzzle playtest was performed for the proposed mechanics.

Documentation checks passed: both SVGs parse as XML, all Markdown file links resolve, and arithmetic checks confirm the coffee reference windows/13-second finish and marble gate crossing/6-second finish. These checks do not simulate Unity or establish puzzle quality. Final Git status contains only the three new documentation/art files.

**Next implementation unit:** MC0–MC1, followed by a coffee vertical slice through MC4. Its exit criterion is the requested six-operation recipe solved by the existing physical timer-and-wire interaction, with a readable CRT and reliable Retry.

## 15. Delivered coffee slice · 31 December 2026

### Readability revision (D05)

**1 January 2027 · Workbench and CRT.** The toolbar RUN button starts the simulation. The blue RUN / START SIGNAL port sends one pulse at that instant. Wire it directly to an input for an immediate action, or through candles for delayed actions. The four red ports receive signals. The dungeon BeginTimer still dispatches StartSimulation, but its model and socket stay hidden on orders with a dedicated source.

Coffee uses the shared right-side `EndTimerNodeSpawnPoints` for BOIL, COFFEE, STIR and SUGAR. The RUN source uses its own anchor plus `runSourceOffset`. The five staggered candles use `machineTimerSpawnPoints`. The shared prefabs under `Assets/Prefabs/Machines/Shared` hold the signs, sockets and hit areas. The loader binds each operation by target name. Retry leaves the layout and wires intact.

In `Assets/Prefabs/Machines/Coffee/CoffeeMachine.prefab`, move each complete assembly using `Boiler`, `CoffeeHopper`, `Stirrer` or `SugarHopper`. The corresponding `Operation_*` child holds the visible readout, label and initially hidden Focus frame. The animated pieces keep their own local motion. MachineTarget references the actual renderers to light, including the vessel for STIR. Hover lights them amber and underlines matching recipe rows. While operating they light green, with ON on the CRT and remaining time on both signs. The assistant stays beside the machine. The scripts update materials, visibility, mechanism motion and text during play.

**1 January 2027 follow-up.** The recipe monitor matches the four workbench labels and aligns each duration on the right. The arrow marks the current step, OK marks completed steps and X marks the failed step. Hover underlines all matching rows and shows the part description below the rules. START is measured from RUN, WORK is the duration beside each step, and WAIT begins when work ends. Chain candles to delay signals and reuse the same input for repeated steps. Retry keeps the wiring.

The existing inactive Coffee recipe panel and its four text bindings remain in place. Edit the wiring and hover tips on MachineRecipeView and the Retry reminder on the CoffeeMachine prefab. No new UI objects or runtime layout generation were added.

The initial slice had dense repeated timing text, identical bomb-shaped inputs and no machine `HighLightable` bindings. Two inputs were obscured by candles. D05 replaces that presentation with:

- Six short numbered recipe rows. Working durations and the shared **finish → wait → next pulse** rule are explicitly distinguished.
- Live **WORKING / WAIT / SEND / MISSED** guidance, remaining operation time and order deadline. A late pulse after a result no longer overwrites the original failure explanation.
- `MachineOperationInput.prefab`: authored, named placards with existing EndTimer/TimerPort interaction; input labels and working countdowns are bound by `MachineTerminalView`.
- The original four front-row markers were repurposed as candle markers and a fifth was added. Find them under `PlayerLair/WorkBench/Machine timer spawns`. The inputs now use the same end points as dungeon orders.
- Larger coffee apparatus, an authored RUN label and authored hover labels/outlines on all four machine targets. Existing workbench hover activates the matching part and underlines all matching recipe rows, including repeated Boil/Stir operations.
- Scene-authored `Coffee recipe/Rules and hover` text. Static geometry, UI and labels remain editable in prefabs/the scene; runtime updates text and visibility only.

Recipe durations, timing windows, deadline and reference solution are unchanged. Authoring for future machines: supply `HighLightable` with an initially hidden authored highlight on each operation, set descriptive target text, and use the operation-input prefab for outputs. Recipe rows and waiting rules come from the recipe asset; descriptions should not hard-code recipe step numbers.

Verification: compilation clean before authoring; clean Edit Mode baseline on Unity 6000.5.6f1; live coffee load and label bindings inspected, front-row/enlarged-machine screenshots reviewed, Boil hover linked to its outline and rows 1/4. Inputs were invoked through MCP/script calls, not a human pointer. Final reference-run result is recorded in `Testing.md`. Physical pointer wiring, other aspect ratios, human puzzle comprehension, standalone build and the full D04 failure/dungeon regression matrix were not re-tested in this readability pass.

This section records the smaller implementation approved as [D04](Decisions.md) and replaces §14's planning-only status for the coffee slice. Marble, the global scenario/scheduler rewrite and the proposed `ScenarioHost`/endpoint abstractions were not implemented. Existing dungeon LevelData assets, dungeon prefabs, timings, build settings and package versions were kept intact.

### 15.1 Implemented runtime and data

| File / component | Implemented responsibility |
|---|---|
| `Assets/Scripts/Machine/MachineRecipe.cs` | `MachineRecipe : ScriptableObject` (`Create > BIY > Machine > Recipe`) with `recipeName`, `description`, optional `attemptTimeout` (0 disables the deadline) and ordered `steps`. Each `MachineStepDefinition` has `stepName`, `stepId`, `duration`, `minDelay` and `maxDelay`. The first window is measured from Run; later windows from the previous step's completion. Windows are inclusive with a 0.0001 s tolerance. |
| `Assets/Scripts/Machine/MachineRoot.cs` | Authored `MachineRoot` on a machine prefab. Holds `recipe`, `operations` (`MachineTarget` list), result texts and `onResultShown`/`onReset` events. `BuildLookup` validates missing/duplicate operation IDs, missing recipe/empty steps, missing recipe-to-operation links, negative/invalid timeout and invalid durations/windows; invalid configuration blocks `CanRun`/`BeginAttempt` and logs errors. Evaluates strictly ordered commands, reports wrong step, busy, early, late, timeout, outside-run and success, advances operation durations with `Time.deltaTime * SimulationManager.simulationTimeScale`, and latches one result per attempt. |
| `Assets/Scripts/Machine/MachineTarget.cs` | `MachineTarget : ITarget` operation terminal. `targetName` matches `operationId`; existing `EndTimer` outputs send `SimulationEventType.DoorToggle` to it. Each target has display/feedback data and an authored `mechanism` with active offset/rotation/scale/spin and effect duration. Reset cancels effects and restores the mechanism pose. |
| `Assets/Scripts/Machine/MachineRunSource.cs` | `MachineRunSource : ITimerNode` RUN source. Listens for `SimulationManager.onNewEvent(StartSimulation)`, pulses its authored `pulse` object and emits the normal `onStart`/`onComplete` timer pulse so existing wires and timers can be driven from RUN. Reset clears state and pulse. |
| `Assets/Scripts/Machine/MachineRecipeView.cs` | Binds the scene-authored recipe panel's title, steps and status labels. Marks completed and current rows and shows waiting/busy/ready/rejected/approved messages. It only updates authored labels; it does not generate UI objects. |
| `Assets/Scripts/LevelLoader/LevelData.cs` | Existing envelope extended with optional `machinePrefab`, `recipeOverride`, `machineOffset` and `runSourcePrefab`. `machinePrefab == null` keeps the original dungeon load path. Existing fields and serialized asset identities are preserved. |
| `Assets/Scripts/LevelLoader/levelLoader.cs` | Machine branch instantiates the authored machine prefab under `levelParent` with its offset, applies an optional recipe override, resets the machine, instantiates the level's timer and output assets into the existing workbench roots, mounts `runSourcePrefab` at `machineRunSourceSpawnPoint`, removes old heroes and skips dungeon map/junction code. Machine Retry/Reset resets timers, outputs, RUN source and machine in place, preserving wires, timer instances and moved timer transforms. `HaltActiveTimers` stops running timers and resets outputs at a result while leaving wires/transforms in place. Dungeon loading, hero spawning, map and outputs use the original path. |
| `Assets/Scripts/TestScripts/SimpleStartMenu.cs` | Shows/hides/binds `recipeView` when a machine is loaded, subscribes to `MachineRoot.onResultShown`, pre-establishes the attempt at Run before `BeginTimer` fires, blocks the workbench at a result, halts timers, shows the machine result card and skips hero tumble/camera framing. Handles the synchronous StartSimulation failure flag case and cleans up its listener in `OnDestroy`; picker/progression/story flow remains shared. |
| `Assets/Scripts/TestScripts/WorkbenchHud.cs` | Added `ShowMachineResult` with outcome-specific failure headlines, success/failure copy and last-level `PLAY AGAIN` label. Existing `ShowResult` remains for dungeons. |
| `Assets/Scripts/TimerNodes/TesterTimer/TesterTimerNode.cs` | `Reset()` now clears the cached timer and reset coroutine references after `StopAllCoroutines()` so a timer reset in place (coffee Retry/Reset) can start its coroutine again. No timing values changed. |

### 15.2 Delivered coffee content and scene authoring

- **Recipe:** `Assets/Levels/Machines/Coffee/ManagementUsual.asset` — name **Management's Usual**, timeout 16 s, steps `boil` 2 s (0–1 s after RUN), `addCoffee` 1 s (0.5–1.5 s), `stir` 1 s (0.5–1.5 s), `boil` 2 s (0.5–1.5 s), `addSugar` 1 s (0.5–1.5 s), `stir` 1 s (0.5–1.5 s).
- **Machine prefab:** `Assets/Prefabs/Machines/Coffee/CoffeeMachine.prefab` — root `CoffeeMachine` with `MachineRoot` and four `MachineTarget` children:
  - `Operation_Boil` → `operationId`/`targetName` `boil`, display **Boil**
  - `Operation_Coffee` → `addCoffee`, **Add Coffee**
  - `Operation_Stir` → `stir`, **Stir**
  - `Operation_Sugar` → `addSugar`, **Add Sugar**
  The greybox apparatus is authored as ordinary prefab primitives/TMP labels/materials: chassis, backplate, boiler with cap and gauge, coffee and sugar hoppers, glass brew vessel/serving cup, stirrer shaft/paddle, pipes, indicator lamps, labels `BOIL`/`COFFEE`/`STIR`/`SUGAR` and an authored `MachineKeyLight` (directional, culling mask layer 31). Materials live in `Assets/Materials/Machines/Coffee/`.
- **RUN source prefab:** `Assets/Prefabs/Machines/Shared/MachineRunSource.prefab` — authored from the existing `PlateSignal` visual/port, using `MachineRunSource` with `pulse` wired and `TimerPort.timer` pointing at the source.
- **Level asset:** `Assets/Levels/coffee.asset` — machine prefab, recipe, RUN source, five authored `TimerNodes` using `Assets/TimerNodes/SimpleTimer.asset` (`Candle 3s A`, `Candle 2s A`, `Candle 2s B`, `Candle 3s B`, `Candle 2s C` with durations 3, 2, 2, 3, 2 s) and four `MachineOperationInput.prefab` outputs all of type `DoorToggle` targeting `boil`, `addCoffee`, `stir`, `addSugar`.
- **Scene (`Assets/Scenes/lightingImprove.unity`), authored in Edit Mode:**
  - `PlayerLair/WorkBench/EndTimerSpawns/spawn_machine` at local `(10.32, 0.31, 4.6)`, appended as the fourth `EndTimerNodeSpawnPoints` entry.
  - `LevelLoader.machineRunSourceSpawnPoint` = `PlayerLair/WorkBench/BeginTimerSpawns/spawn1` (previously unused workbench source position).
  - `PlayerLair/WorkBench/TV/CRT controls/Reference monitor/Coffee recipe` — authored opaque panel with `Title`, `Steps`, `Status` TMP labels and `MachineRecipeView`, initially inactive, bound to `SimpleStartMenu.recipeView`. It is shown only while a machine level is active.
  - `PlayerLair/WorkBench/TV/Workbench UI/Game frame/Level picker/Orders/LEVEL 06` authored as a sixth picker button; all five level buttons plus `LEVEL 06` were laid out in two columns at `(±118, 85/10/-65)` with `CLOSE` at `(0, -150)`, and `WorkbenchHud.choices` now has six entries.
  - `LevelLoader.levels` order is: `level0`, `coffee`, `levelP`, `level1`, `level1 2`, `level1 3` (existing five dungeon assets keep their relative order and asset references).
- **Reference circuit (11 wires, no completion-feedback terminals):**
  `Run → BOIL`, `Run → C3a`; `C3a → COFFEE, C2a`; `C2a → STIR, C2b`; `C2b → BOIL, C3b`; `C3b → SUGAR, C2c`; `C2c → STIR`.

### 15.3 Creating or editing a machine level (authoring workflow)

1. **Recipe:** Create a `MachineRecipe` with `Create > BIY > Machine > Recipe` under `Assets/Levels/Machines/<Machine>/`. Set `recipeName`, `description`, optional `attemptTimeout` (0 disables; otherwise attempt ends at that elapsed time) and the ordered `steps`. `stepId` must match a `MachineTarget.operationId` on the chosen prefab; repeat a `stepId` for repeated operations. `duration` is how long that operation occupies the machine; `minDelay`/`maxDelay` are relative to Run for step 1 and to the previous step's completion for later steps. Keep the recipe asset editable; no code change is needed for new timings or orders using existing operations. Invalid recipes/operation maps log errors and block Run.
2. **Machine prefab:** Author a prefab with a `MachineRoot` and `MachineTarget` components, assign its default `recipe` and populate the `operations` list. Set each target's `operationId` and matching `targetName`, display/feedback text, and optional `mechanism` pose/offset/spin. Keep static apparatus, labels, effects and lights as prefab objects authored in Edit Mode. Add one `MachineTarget` per command the level exposes; the command receives `DoorToggle` with the target's name from an `EndTimer`.
3. **LevelData:** Create/duplicate a `LevelData` asset. Assign `machinePrefab` (a non-null value selects the machine path), optionally `recipeOverride` (empty uses the prefab's own recipe), `machineOffset` (local offset from `levelParent`; keep prefab coordinates) and `runSourcePrefab` if the level should supply a blue RUN source. Fill `timerNodes` using `TimerNodeDefinition` assets with names and durations, and `outputSignals` with `MachineOperationInput.prefab`, `outputType = DoorToggle` and `targetName` matching a machine target. Leave dungeon-only fields empty; do not edit existing dungeon LevelData assets to add machines.
4. **Workbench capacity and scene references:** In `lightingImprove`, machine candles need existing `machineTimerSpawnPoints` entries (currently five), outputs need `EndTimerNodeSpawnPoints` entries (currently four after `spawn_machine`), and `runSourcePrefab` needs `LevelLoader.machineRunSourceSpawnPoint`. For more devices, add authored spawn transforms and list entries in Edit Mode rather than generating them at runtime. Add the new level asset to `LevelLoader.levels` at the intended index, add a matching authored picker button and assign it in `WorkbenchHud.choices`; if the level uses the recipe monitor, assign the scene-authored `MachineRecipeView` to `SimpleStartMenu.recipeView`. Existing hand-authored panel paths and initial visibility remain in the scene.
5. **Validate and playtest:** Enter Play Mode on `lightingImprove`, open the level through the picker (or progression), check the recipe panel and operation labels/terminals, then exercise reference success, wrong order, busy, early/late, missing wire/timeout, Reset/Retry (wires and moved timers must survive) and transitions to neighboring levels. Structural validation runs at `MachineRoot` load/configure and logs errors to the Console; there is no separate Editor validator menu in this slice.

### 15.4 Actual verification (31 December 2026)

**Environment:** Unity 6000.5.6f1, active scene `Assets/Scenes/lightingImprove.unity`, branch `bigger-machine-test`. No NUnit/Unity Test Framework tests were added or run; checks used live Play Mode script calls through MCP, `Button.onClick` dispatch for HUD controls and reflection calls to `WireManager.StartWire`/`CompleteWire` for scripted wiring. This is not physical pointer input in a built player. Build scenes, timings of existing dungeons, package versions and existing dungeon assets were not changed.

**Compilation and scene:** final scripts compile cleanly in the Editor after the temporary authoring/bridge scripts were removed; `lightingImprove` was left not playing and not dirty. Existing pre-session missing-prefab/scene diagnostics and historical log entries remain; no new runtime exception was observed during the final coffee checks.

**Play Mode results:**

| Check | Observed result |
|---|---|
| Coffee reference success (11 scripted wires, HUD Run click) | One attempt ran through all six wired operations: outcome `Success`, completed 6/6, elapsed **13.02 s**, simulation stopped (`isSimulationRunning=false`), overlay headline **Order complete**, check shown/cross hidden, retry hidden, **NEXT LEVEL** visible, recipe status **APPROVED / Order complete: 6 of 6 steps in 13.02 s.**, all **11 wires** remained. |
| Unwired timeout | At 16.00 s: outcome `Timeout`, completed 0, detail **Order timed out at 16.00 s on Boil.**, headline **Order expired**, check hidden/cross shown, retry visible/next hidden, simulation stopped. |
| Missing input (10 wires, final `C2c → STIR` omitted) | Steps 1–5 completed; at 16.00 s outcome `Timeout`, detail **Order timed out at 16.00 s on Stir.**, headline **Order expired**, retry visible, 10 wires retained. |
| Busy command (Run wired to Boil and Add Coffee simultaneously) | Synchronous at Run: outcome `Busy`, completed 0, detail **Add Coffee arrived while Boil had 2.0 s remaining.**, headline **Machine busy**, simulation stopped, one result; later timers stayed Idle and no later result/overlay change. `SimpleStartMenu.Run` cleared the shared running flag after the synchronous StartSimulation dispatch. |
| Wrong operation (Run wired to Add Coffee only) | Outcome `WrongStep`, completed 0, detail **Expected Boil; received Add Coffee.**, headline **Wrong operation**, simulation stopped, one wire retained; no later accepted operations. |
| Early / late / outside-run (direct `MachineRoot` calls, not real wiring) | Early: `Early`, **Add Coffee arrived too early: 0.00 s after the previous completion; wait 0.50-1.50 s.** / headline **Too early**. Late at 1.60 s after completion: `Late`, **Add Coffee arrived too late: 1.60 s after the previous completion; the window was 0.50-1.50 s.** / **Too late**. Idle command: `OutsideRun`, **Boil arrived while the machine was idle. Press RUN first.**, no result overlay. These confirm evaluator diagnostics only. |
| Retry after result and mid-operation Reset | After timeout, busy and wrong-step results, clicking Retry hid the overlay, reset the machine to waiting, re-enabled Run and retained wires, moved timer transforms and same machine/timer instances. Mid-operation Reset during Boil (1.28 s elapsed, Candle 3s A running, 11 wires, Candle 2s A moved to local `(5.00, 0.63, 0.55)`) reset all timers/RUN source to Idle, elapsed/history to zero, simulation stopped, and preserved 11 wires and the moved position; a following Run completed 6/6 successfully with no stale completions. |
| Coffee → dungeon transition | Next Level after coffee success loaded index 2 (`levelP`, HUD `03 / 06`): one hero, no machine/RUN source, recipe panel hidden, 0 wires, 3 timers, 2 outputs with live `BombTarget`/`DoorTarget`, map present, overlay hidden, Run enabled. |
| Picker / return to coffee | Coffee selected from picker gave index 1, `02 / 06`, zero wires/heroes, one machine, recipe panel shown, 5 timers, 4 outputs and RUN source. Returning from dungeon via picker reloaded the same clean coffee state. Picker showed six authored buttons (`LEVEL 01`–`LEVEL 06`) plus `CLOSE` in the authored layout; selecting `LEVEL 06` loaded index 5 (`level1 3`, HUD `06 / 06`) with one hero, four timers, two live outputs and no recipe panel. |
| Original first dungeon regression | Selecting `LEVEL 01` loaded `level0` (`01 / 06`, one hero, recipe hidden). Unwired Run logged `StartSimulation` + `HeroEscaped`, HUD **Hero escaped**. Retry preserved clean state; wiring Begin → Candle 2 s → Explode and running produced `StartSimulation`, `Explode` on `BombTarget`, `HeroDied`, HUD **Level complete** at 2.005 s, Next Level visible. Next Level entered the existing level-0 story overlay (**Welcome aboard**, Continue), then reached coffee index 1 clean. |
| Visual capture | Game view 1366×624 and CRT RenderTexture 1920×1080 reviewed for coffee idle state: recipe panel readable in the reference monitor without covering the CRT, machine labels `BOIL`/`COFFEE`/`STIR`/`SUGAR` readable on the CRT apparatus, five timer terminals, four output terminals and RUN source visible. Greybox artwork only; no human readability playtest. |

**Unverified / remaining risks:**

- **Physical pointer and keyboard input:** wiring, moving/deleting wires, hover highlights, real cursor clicks, Escape/F8 and scroll were not exercised by a person or synthetic OS pointer in this pass. HUD button callbacks and `WireManager` methods were invoked programmatically.
- **Player build:** no standalone build or player run was performed; build settings/scenes were intentionally untouched.
- **Final-level and later dungeon solutions:** `level1 3` was loaded only; its puzzle win and the final `PLAY AGAIN` wrap were not solved in this pass. The three middle dungeon solutions were not re-solved here; only `level0` win/loss/Retry/Next and the `levelP` transition were exercised.
- **Puzzle quality / accessibility / art:** no human playtesting of readability, pacing, humour, colour-only distinction, timing fairness or alternate valid circuits; greybox labels/TMP and static recipe text at other aspect ratios/fonts are not tested. Recipe panel is readable at 1366×624 and 1920×1080 captures only.
- **Frame rate / determinism / pause:** existing timers remain coroutine/frame-based and `MachineRoot` uses `Time.deltaTime`; no 30/60/144 fps replay, long-frame, pause/resume or exact-boundary tests were run. No global clock/scheduler rewrite was made.
- **Extensibility beyond coffee:** recipe/operation model is generic in code, but a second recipe, second machine prefab or marble level was not authored or play-tested. Runtime validation logs configuration problems but no Editor authoring validator/gizmo tool was added.
- **Pre-existing project diagnostics:** missing prefab/scene warnings, earlier M1 items and historical Console entries remain outside this slice.

