# Gameplay lifecycle

## Workbench references

Assets/Resources/WorkbenchHUD.prefab includes the non-interactive edge trim and two bottom tabs. WorkbenchReferences (Assets/Scripts/Book/WorkbenchReferences.cs) opens one view per click. Close or Escape returns to the table. SimpleStartMenu blocks wiring and camera controls and hides the toolbar while reading. Simulation time continues. A result takes priority and dismisses the reference view.

- Field Book uses Assets/Prefabs/Book/Book.prefab, BookAnimator and PageAnimate on a runtime copy. The left page contains the lesson and the right page uses existing illustrated materials. The three spreads cover the objective, wiring and music box. The book remembers its page during this session.
- Map mounts the loader's MapDrawer in the expanded HUD at runtime. It displays the current layout, route times, stairs, corridors and target icons. The old world-space paper is hidden. The map describes the configured routes and does not track live hero position.

## Current player flow in lightingImprove

SimpleStartMenu instantiates Assets/Resources/WorkbenchHUD.prefab, hides the old panel and loads index 0 automatically. WorkbenchHud shows the one-based level number and Run and Reset. Run starts BeginTimer and disables repeat runs. Reset remains available during execution. F8 toggles the old developer controls in Editor or development builds.

LevelChecker calls ShowMenu. The result card blocks wiring and camera movement until a selection. Escape offers Retry only. A win offers Next Level, or Play Again from the final index. Play Again returns to index 0. The new buttons clear simulation time and history before rebuilding. Retry and Reset still call ResetAndLoadHero and reconstruct devices and wires are lost. Old bombs and dungeon roots are deactivated before deferred destruction so active-only searches bind current outputs.

The earlier lifecycle below describes the underlying callbacks and pre-HUD behavior. Use the new toolbar for player tests.

## Design comparison

The [owner decisions](GameDesign.md) describe desired behavior. The numbered lifecycle below describes current code. No gameplay changes accompanied this comparison.

| Design term | Current evidence and difference |
|---|---|
| Blue output, red input | The design specifies colors. Compatibility uses WireNode flags and TimerPortType. Green modifier usage remains unverified. Historical signalStarted, signalEnded and signalPaused terms do not define the API. |
| Candle | TesterTimer provides the introductory delay. Completed-state reactivation needs separate testing. |
| Retriggerable rice cooker | ReusableTimer returns immediately while Running. The owner wants a fresh full countdown on every running activation. |
| Traffic light | GateTimer checks admission at start and has its own timed delay. Pause toggles admission after 0.3 seconds. It does not continuously block a signal already admitted. |
| Music box | PausableTimer preserves progress when paused. This is an implemented device despite the tentative wording about pausable timers in the design. |
| Mechanical monkey and battery | Periodic pulses and threshold accumulation are proposed. No matching dedicated gameplay classes or level definitions found. WireConnection.PlayPulse is visual feedback. |
| Splitters and other concepts | Multiple outgoing connections already support fan-out. Dedicated splitters, relays, synchronizers, counters and interruptible devices remain historical concepts pending scope decisions. |
| Waiting and sleeping | On arrival with no active edge, HeroRunner2 stops. Opening an edge later does not prompt a fresh lookup. No transition to sleeping was found. |
| Teleporters | TargetType.Portal and portal art exist. Pairing, instant transit, optional two-way travel and return protection are discussed rules without verified transfer behavior. |
| Retry | Device replacement loses the player's arrangement and connections. Desired retry retains both and clears transient state. |
| Feedback | The current escape signal is OtherFailure. No verified classification of early, late, wrong-location or absent detonations was found. |

## Reading the execution trace

Source and serialized observations below describe lightingImprove unless specified. See [source index](Architecture.md) and [level table](GameDesign.md). The sequence has not been played through.

## 1. Load and bind

LoadLevel and NextLevel buttons call LevelLoader.LoadLevel(LevelData). It increments currentLevelIndex from −1 while possible and replaces the argument with levels[index]. Repeated calls at the end reload the last entry. No automatic first load found. It schedules old level children for destruction, instantiates the dungeon and applies routeTimes when nonempty.

DungeonRoot.GetJunctionByName compares GameObject names. AllocateTimesToRoute uses the first matching routeId or zero. ResetHero pairs heroPrefabs[i] with startingNodes[i], names each instance Hero, injects HeroRunner2 references and assigns the manager's start from Routes[0]. InstantiateBomb places Bomb at bombNode. InstantiateTimerNodes resolves each TimerNodeDefinition.timerNode, calls UpdateMaxDuration and parents the result. Excess timer slots are skipped. InstantiateOutput indexes output spawn points directly and searches active ITarget children by targetName. Only a match assigns EndTimer.Target and eventType. The highlight lookup uses the EndTimer object itself.

MapDrawer clears, calibrates and draws from resolved starts, the separately discovered bomb and cached dungeon targets. It projects world X/Y, tracks visited junctions, combines compatible chains and writes accumulated duration labels using reflective time lookup. Assets/Prefabs/Map contains MapPoint.prefab and Route.prefab.

## 2. Edit the circuit

WireManager.Update reads PlayerInputActions.Workbench Point, Primary and Secondary. UI, raycast hits, the interaction plane and WireInteractionBoundary constrain selection. Primary on a source begins a curved preview and highlights candidates. A second primary attempts completion. Secondary cancels. MovableWireObject uses pick, place and cancel with a saved transform. HoverableObject supplies descriptions. HighLighter delegates to HighLightable.

WireNode checks direction and self links. TimerPort.Awake resolves the parent ITimerNode. EndWireNode.prefab carries Complete, StartWireNode.prefab carries Start and PauseWireNode.prefab carries Pause. Both endpoints must have ports if either does. Complete can drive Start or Pause on another timer. ConnectTo rejects duplicate destinations, records the edge and sends endpoint notifications. Multiple destinations and longer cycles are possible.

Assets/Prefabs/WirePrefab.prefab contains WireCollider and WireClickProxy. WireManager adds WireConnection if absent. Initialize binds onComplete to HandleSourceActivated, which starts optional visual feedback and invokes StartTimer or PauseTimer immediately. LateUpdate follows anchors and refreshes capsule hit regions. Right-click on a destructible connection calls DestroyConnection, removes the listener and outgoing link and destroys the wire. Missing endpoints cause deferred cleanup. MakeCompleteWire passes false for destructibility and supplies permanent material. No gameplay caller found.

## 3. Start and propagate

Start calls BeginTimer.StartTimer, broadcasting StartSimulation before invoking onComplete. HeroTarget starts HeroRunner2. Timer loops advance by Time.deltaTime and yield each frame. Visual renderers subscribe to onNew, onStart, onPause and onComplete. Displayed countdowns use ceiling rounding.

| Assets/TimerNodes definition | Prefab under Assets/Prefabs/TimerNodes | Behavior |
|---|---|---|
| SimpleTimer.asset | SimpleTimer/SimpleTimer.prefab | TesterTimer retains elapsed time on completion. ResetAfterCooldown has no active scheduling call. A subsequent start can complete immediately. |
| RetriggerableTimer.asset | CookerTimer/RiceCookerTimer.prefab | ReusableTimer resets on fresh start, resumes paused progress and ignores running starts. |
| PausableTimer.asset | MusicBoxTimer/MusicBoxTimer.prefab | PausableTimer stops its coroutine on pause and resumes on start. Completed elapsed time persists until reset. |
| GateTimer.asset | GateTimer/GateTimer.prefab | GateTimer resets closed. Pause schedules a toggle after 0.3 seconds. Closed starts are ignored. Closing does not stop a running countdown. |

EndTimer/EndTimer.prefab and DungeonToggleTimer/DungeonToggleTimer.prefab publish target name and event type immediately. Start and output timestamps use Time.time. Death and escape use simulationElapsedTime. Only that clock multiplies delta by simulationTimeScale. The event list is history. No playback, scrubber, scheduled dispatch or first-party Unity Timeline sequence was located.

## 4. Traverse and evaluate

HeroRunner2.StartJourney resets to the starting transform. RouteManager.GetNextJunction chooses the first active serialized edge. Update lerps by elapsed / edge time and turns toward the destination. Within 0.1 world units it selects again and discards excess time. No edge stops movement without an automatic outcome. RouteManager.Awake separately enumerates timed paths and renders lines. HeroRunner uses Splines on a separate path.

DoorTarget matches targetName and DoorToggle, flips state, animates DoorOpenBarrier and changes the first matching source edge. Current travel continues until another selection. Stairs and Normal share interpolation. Portal.prefab and Portal 1.prefab exist under Assets/Prefabs/Dungeons. No teleport transfer logic found.

BombTarget responds to Explode for BombTarget, hides the device, shows Boom and activates ExplosionCheck until WaitForFixedUpdate resumes. Trigger enter/stay looks for HeroTarget on the collider object. Mage has a SphereCollider and Rigidbody. KillHero latches isDead and publishes HeroDied. EscapeCheck calls Escape on enter/stay unless dead. LevelChecker.CheckLevelCompletion logs. Its caller requests ShowMenu(true) on death or false on escape. Neither a missed explosion nor a stalled hero directly resolves the level.

## 5. Retry

Reset and Retry call ResetAndLoadHero. It retains the dungeon and index, replaces heroes, timer nodes and bomb, resets dungeon targets and rebuilds outputs. It does not redraw the map, clear the clock, explicitly clear all wires or call HideMenu. Hide has a separate callback. SimulationManager.ResetSimulation clears running state, elapsed time and event list at manager initialization. Terminal events stop clock accumulation. Timer coroutines and hero movement have independent state.

## Presentation and assistance

- [CRT references](UnitySetup.md) trace the TV display. CameraMover reads scroll. Blink toggles a Quad renderer. MapViewer is inactive and uses legacy Input.GetKeyDown with an else branch hiding the map on the next frame.
- BookShowHide references Pages. Assets/Prefabs/Book/Book.prefab contains BookAnimator and seven PageAnimate components. BookToggle was inactive in hierarchy. NPage and PPage call NextPage and PreviousPage. Child order, page rotations and delayed visibility drive navigation. No automatic blueprint generation from circuit history found.
- TutorialDirector has no startSequence assigned. The earlier automatic OtherFailure → Mock rule was removed from lightingImprove. OtherFailure is still raised and Mock/Mock.asset remains available for explicit playback. TutorialDirector restores the ambient assistant after a sequence.

## Ambient CRT assistant

In lightingImprove, AssistantController moves AssistantRoot in the upper part of the TV's world-space canvas. The child Animator retains its own expression clips. The eyes ignore UI raycasts. The controller follows pointer movement through TableCam, then wanders and looks around after inactivity. During execution it follows the current HeroRunner2 projected through DungeonCam. Tracking assumes one active runner.

WireManager.Edited reports completed user connections, right-click removal and placement. Edits trigger short expressions with a 1.6-second cooldown. SimulationManager.onNewEvent drives concentration on start, surprise on a toggle or explosion, delight on a kill and skepticism on escape. The assistant uses the assigned retro.png sprites locally. It adds no network calls, hints, voice playback or modal panels. Scripted tutorials take priority.
