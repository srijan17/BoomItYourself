# Architecture and source map

## Design concepts mapped to existing code

The [design document](GameDesignDocument.md) describes planning and execution as player experiences. No separate phase controller was identified. SimulationManager.isSimulationRunning gates its clock. WireManager has no active check of that flag. Whether editing should be permitted during execution remains open.

| Design responsibility | Existing code to inspect | Boundary or gap |
|---|---|---|
| Authored work order | LevelData, LevelLoader, DungeonRoot, DoorTarget | Inventory and edge times live in assets. Door defaults live on prefab components. |
| Keep the player's solution on Retry | WireNode.ConnectedNodes, WireConnection.Initialize, MovableWireObject, LevelLoader.ResetAndLoadHero | Current links refer to scene instances. Replacing endpoints also affects event listeners and positions. |
| Restart a running cooker | ReusableTimer.StartTimer and RiceCookerRenderer3d | Current running guard discards the activation before visuals receive a new start. |
| Wait and sleep | HeroRunner2.hasReachedJunction, RouteManager.GetNextJunction, Junction.ToggleRoute | Door changes affect edge flags. No blocked-state recheck or sleep transition found. |
| Diagnose a run | SimulationManager.SimulationEvents, ITimerNode events, HeroRunner2 | The manager records selected simulation events. Individual timer completions and junction arrivals are outside this history. |
| Explain a puzzle | MapDrawer, BookAnimator, PageAnimate, TutorialDirector | Map rendering, page transitions and assistant sequences exist independently. Their presence does not establish a connected reference book or orientation. |

## Runtime paths

The scene owns the managers. The level asset supplies prefab references, strings and durations. UnityEvents connect two paths at runtime.

1. Serialized buttons call LevelLoader or BeginTimer. LevelLoader builds objects under separate parents and injects route, timing and target references. DungeonRoot discovers active children in Awake.
2. WireManager constructs WireConnection instances. Each valid timer wire subscribes to one UnityEvent and calls one target action. ConnectedNodes tracks outgoing endpoints for duplicate prevention.
3. BeginTimer and EndTimer publish SimulationEvent records through SimulationManager.Instance. HeroTarget subscribes in Start. DoorTarget, BombTarget and LevelChecker subscribe in Awake. Events are appended and dispatched synchronously before the running flag changes.
4. HeroRunner2 reads the current junction through RouteManager. Physics callbacks produce outcome events. LevelChecker drives SimpleStartMenu. Escape also feeds TutorialEventHub. MapDrawer draws from the loaded graph independently of the route line preview.

See [gameplay](GameplaySystems.md) for execution order and reset boundaries. No central scheduling pass over SimulationEvents was found.

## First-party script index

All paths below are relative to Assets/Scripts. ITimerNode and ITarget are abstract MonoBehaviour bases. Assets/PlayerInput.cs is generated and supplies PlayerInputActions. Assets/TutorialInfo/Scripts/Readme.cs and Editor/ReadmeEditor.cs are template support outside gameplay.

| File | Class | Responsibility |
|---|---|---|
| Assistant/AssistantAnimator.cs | AssistantAnimator | expression clip controls |
| Assistant/AssistantController.cs | AssistantController | CRT movement, pointer and hero gaze, edit and simulation reactions, Animator states |
| Assistant/AssistantTest.cs | AssistantTest | manual expression callbacks |
| Assistant/AssistantVO/AssistantVoice.cs | AssistantVoice | await audio playback and stop |
| Assistant/Dialogue/DialogueController.cs | DialogueController | TMP panel and cancellable continue button wait |
| Assistant/Dialogue/DialogueLine.cs | DialogueLine | expression and text record |
| Assistant/Dialogue/DialogueSequence.cs | DialogueSequence | dialogue collection |
| Book/BookAnimator.cs | BookAnimator | page order and delayed visibility |
| Book/BookShowHide.cs | BookShowHide | toggle Pages root |
| Book/PageAnimate.cs | PageAnimate | forward and reverse rotation coroutines |
| Camera/CameraMover.cs | CameraMover | scroll interpolation between TV and table |
| Camera/FixedAspectRatio.cs | FixedAspectRatio | camera viewport adjustment |
| Dungeon/Blink.cs | Blink | periodic renderer toggle |
| Dungeon/DungeonRoot.cs | DungeonRoot | cache child routes and targets and allocate edge times |
| Dungeon/HeroRunner.cs | HeroRunner | alternative spline journey and knot distances |
| Dungeon/KeyRotator.cs | KeyRotator | spin key visual |
| Dungeon/LevelChecker.cs | LevelChecker | event to menu adapter |
| Dungeon/SimulationManager.cs | SimulationManager | singleton event history and elapsed clock |
| Dungeon/Route/HeroRunner2.cs | HeroRunner2 | segment interpolation and transition |
| Dungeon/Route/Junction.cs | JunctionConnection, Junction | edge records and route toggling |
| Dungeon/Route/RouteHover.cs | RouteHover | mouse enter and exit route visibility |
| Dungeon/Route/RouteManager.cs | Route, RouteManager | route enumeration, rendering and first active edge selection |
| Dungeon/Target/ITarget.cs | ITarget | abstract event receiver |
| Dungeon/Target/BombTarget/BombTarget.cs | BombTarget | blast visuals and fixed-step trigger window |
| Dungeon/Target/BombTarget/ExplosionCheck.cs | ExplosionCheck | hero contact during blast |
| Dungeon/Target/DoorTarget/DoorOpen.cs | DoorOpen | rotating door visual |
| Dungeon/Target/DoorTarget/DoorOpenBarrier.cs | DoorOpenBarrier | shader barrier animation |
| Dungeon/Target/DoorTarget/DoorTarget.cs | DoorTarget | named event to route state |
| Dungeon/Target/EscapeTarget/EscapeCheck.cs | EscapeCheck | exit contacts |
| Dungeon/Target/HeroTarget/HeroTarget.cs | HeroTarget | journey start, death and escape events |
| Highlight/HighLightable.cs | HighLightable | highlight visibility |
| Highlight/HighLighter.cs | HighLighter | forward highlight calls |
| LevelLoader/LevelData.cs | RouteTime, LevelTimerNode, LevelOutputSignal, LevelData | level configuration and records |
| LevelLoader/levelLoader.cs | LevelLoader | advance, spawn, bind and retry |
| LevelLoader/TimerNodeDefination.cs | TimerNodeDefinition | timer prefab reference |
| MapPreviewer/MapDrawer.cs | MapDrawer | graph projection, labels and icons |
| MapPreviewer/MapViewer.cs | MapViewer | legacy M key visibility |
| TestScripts/SimpleStartMenu.cs | SimpleStartMenu | outcome panel controls |
| TimerNodes/BeginTimer/BeginTimer.cs | BeginTimer | broadcast start and complete |
| TimerNodes/CandleTimer/CandleTimerRenderer.cs | CandleRenderer | candle, flame and countdown |
| TimerNodes/EndTimer/EndTimer.cs | EndTimer | publish named output event |
| TimerNodes/GateTimer/GateTimer.cs | GateTimer | gate admission and delayed toggle |
| TimerNodes/GateTimer/GateTimerRenderer.cs | GateTimerRenderer | car and signal lights |
| TimerNodes/PausableTimer/MusicBoxController.cs | MusicBoxController | rotating music box figure |
| TimerNodes/PausableTimer/MusicBoxRenderer.cs | MusicBoxRenderer | music, bobbing and countdown |
| TimerNodes/PausableTimer/PausableTimer.cs | PausableTimer | pause and resume elapsed time |
| TimerNodes/ReusableTimer/ReusabaleTimer.cs | ReusableTimer | reset on fresh start |
| TimerNodes/ReusableTimer/RiceCookerRenderer3d.cs | RiceCookerRenderer3d | cooker effects and countdown |
| TimerNodes/TesterTimer/TesterTimerNode.cs | TesterTimer | candle timer coroutine |
| TimerNodes/TimerNodeBase/ITimerNode.cs | ITimerNode | abstract timer API and events |
| TimerNodes/TimerNodeBase/TimerPort.cs | TimerPort | validate and adapt port events |
| Tutorial/TutorialDirector.cs | TutorialDirector | async sequence execution |
| Tutorial/TutorialEventHub.cs | TutorialEventHub | count and await signals |
| Tutorial/TutorialReactionRouter.cs | TutorialReactionRule, TutorialReactionRouter | reaction selection and cooldown |
| Tutorial/TutorialSequence.cs | TutorialStep, TutorialSequence | step data |
| Tutorial/TutorialVisualStage.cs | TutorialVisualStage | overlay and three art slots |
| WiringSystem/HoverableObject.cs | HoverableObject | hover text and duration metadata |
| WiringSystem/MovableObject.cs | MovableWireObject | movement root and notifications |
| WiringSystem/WireClickProxy.cs | WireClickProxy | forward mouse down |
| WiringSystem/WireCollider.cs | WireCollider | capsule segments and click event |
| WiringSystem/WireConnection.cs | WireConnection | event subscription, curve and pulse |
| WiringSystem/WireInteractionBoundary.cs | WireInteractionBoundary | collider bounds and clamping |
| WiringSystem/WireManager.cs | WireManager | pointer state, selection and creation |
| WiringSystem/WireNode.cs | WireNodeEvent, WireNode | endpoint checks and outgoing links |
