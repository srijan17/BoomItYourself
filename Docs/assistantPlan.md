# BIY assistant and manager system

**Proposed for owner review. No implementation approved.**

| Audit baseline | Recorded value |
|---|---|
| Source revision | `cae3b190ba704a6aeabb9fedc6762732a95827c9` |
| Unity | 6000.5.6f1 |
| Integrated development scene | [lightingImprove](../Assets/Scenes/lightingImprove.unity), active in the last recorded scene setup |
| Enabled build entry | [LevelBasic](../Assets/Scenes/LevelBasic.unity) |
| Working tree | Clean before and after the planning audit |
| Evidence | Source, serialized scene and asset inspection, existing [verification records](Testing.md) |

Live Editor dirty state, Console, compilation, test discovery and Play Mode were not independently checked during this audit. Historical runtime results are identified below. All proposed behaviour, dialogue, tuning, estimates and file changes remain subject to review.

## 1. Executive summary

Keep the existing magical CRT eye and develop her into the Evil Inc. intern's HR manager. She already moves, watches the pointer and hero, blinks and reacts to edits and simulation events. The project also has a sequence director, event hub, reaction router, illustration stage and audio playback. The largest gaps are reliable observations, coordination and authored content.

Build one employee orientation in [level0.asset](../Assets/Levels/level0.asset). Teach a valid connection, leave the timing discovery to the player, react to results and offer one optional hint. Test with captions and existing art before commissioning voice or animation. Approve expansion only after human playtesting.

| Owner | Responsibility |
|---|---|
| AssistantController | Movement, attention, expressions and visual cues |
| TutorialEventHub | Scoped observations and condition waits |
| TutorialReactionRouter | Eligibility, priority, repetition and hints |
| TutorialDirector | Exclusive authored performance and cleanup |
| AssistantGameplayBridge, proposed | Translate gameplay notifications and resolve current targets |
| AssistantLevelContent, proposed | Associate authored modules, reactions and hints with a level |

## 2. Design authority and constraints

Follow [AGENTS.md](../AGENTS.md), [Decisions](Decisions.md), [Tasks](Tasks.md), [Project state](ProjectState.md), [Architecture](Architecture.md), [Workflow](Workflow.md), [Unity setup](UnitySetup.md), [Gameplay systems](GameplaySystems.md), [Technical debt](TechnicalDebt.md) and [Testing](Testing.md).

The [original design](GameDesignDocument.md) sections 2, 3, 8, 10 and 12 describe a magical assistant, contextual teaching, restrained dialogue and audio-first presentation. [Game design](GameDesign.md) describes a competent, weary CRT representative of HR. The proposed manager supervises training and evaluates performance while retaining that personality.

Preserve mouse-first experimentation, supplied machines, predefined routes, existing signal delivery and simulation behaviour. Leave the monitor, ports and controls legible. Keep Retry and advancement immediately available. Build entries, puzzle timing, intended solutions, package changes and gameplay fixes require separate decisions. AM identifiers distinguish this plan from existing M1 investigation tasks.

## 3. Implementation audit

Paths in the following tables are relative to [Assets/Scripts](../Assets/Scripts/) unless prefixed with Assets. API lists cover the relevant public surface. Scene line references use the audited revision of [lightingImprove](../Assets/Scenes/lightingImprove.unity).

### 3.1 Character and artwork

| File and type | Status, API and dependencies | Scene use, reuse and limits |
|---|---|---|
| [Assistant/AssistantController.cs](../Assets/Scripts/Assistant/AssistantController.cs) · AssistantController | Implemented. IsAmbient, Play(AssistantExpression), Show, Hide. Animator, Image, WireManager, SimulationManager, dungeon camera and TutorialDirector | Active Assistant around lines 15843–15965 has all six sprites assigned. Retain movement, gaze, blink and visual rendering. Move reaction selection to the router. |
| [Assistant/AssistantAnimator.cs](../Assets/Scripts/Assistant/AssistantAnimator.cs) · AssistantAnimator | Partially implemented legacy controller. PlayLaugh, PlayNormal, periodic laugh using Animator clips | Inactive Assistant around 9400 has empty clip references. Leave inactive. |
| [Assistant/AssistantTest.cs](../Assets/Scripts/Assistant/AssistantTest.cs) · AssistantTest | Implemented development callbacks TestNormal, TestLookAround, TestBlink, TestLaugh | Bound to active controller. Serialized test buttons include Laugh and LookAround. Reuse for previews. This is a runtime utility. |

[Assistant.controller](../Assets/Assistant/Assistant.controller) has Normal, Blink, LookAround and Laugh states with matching clips in [Assets/Assistant](../Assets/Assistant/) and exit-time returns to Normal. [retro.png](../Assets/Assistant/retro.png) supplies glanceLeft, glanceRight, concentrating, skeptical, delighted and surprised overrides. Preserve serialized enum values.

The non-raycast eye floats, tilts, bounces and tracks the pointer or hero horizontally. Blink interval is 3–7 seconds, wandering approximately 4–8 seconds and edit cooldown 1.6 seconds. Connected, removed and placed edits produce delight, skepticism and concentration. Start, door toggle, explosion, death and escape produce concentration, surprise, delight or skepticism. OnEnable and OnDisable manage subscriptions. Current tutorial playback suppresses autonomous updates even during long waits. Fixed CRT coordinates and FindFirstObjectByType hero lookup need testing during replacement and at different aspect ratios.

### 3.2 Dialogue and audio

| File and type | Status and relevant API | Integration and action |
|---|---|---|
| [Assistant/AssistantVO/AssistantVoice.cs](../Assets/Scripts/Assistant/AssistantVO/AssistantVoice.cs) · AssistantVoice | Reusable with modifications. IsSpeaking, SpeakAsync(clip, token), Stop | Active AudioSource assigned around 15070. Stops previous clip and supports cancellation. Null clips complete immediately. Add coordinated caption timing and volume. |
| [Assistant/Dialogue/DialogueController.cs](../Assets/Scripts/Assistant/Dialogue/DialogueController.cs) · DialogueController | Partially implemented. ShowLineAsync, Hide. TMP panel, Continue button, assistant | Cancellable manual wait removes button listener. No integrated instance found. Adapt as caption view and explicitly hide on cleanup. |
| [DialogueLine.cs](../Assets/Scripts/Assistant/Dialogue/DialogueLine.cs) · DialogueLine | Implemented serializable text and expression | Extend with optional voice and delivery settings. |
| [DialogueSequence.cs](../Assets/Scripts/Assistant/Dialogue/DialogueSequence.cs) · DialogueSequence | Partially implemented ScriptableObject with lines | No authored instance found. Keep TutorialSequence as the main playback format. |

WireManager uses AudioSource.PlayOneShot. [MusicBoxRenderer](../Assets/Scripts/TimerNodes/PausableTimer/MusicBoxRenderer.cs) and [RiceCookerRenderer3d](../Assets/Scripts/TimerNodes/ReusableTimer/RiceCookerRenderer3d.cs) play, pause and stop device audio. Protect those timing cues by suppressing unnecessary speech. Keep the laugh in [Mock](../Assets/Assistant/TutorialSequence/Mock/) for development pending intended-use and licensing review.

### 3.3 Tutorial stack

| File and type | Status and API | Bindings, reuse and limitations |
|---|---|---|
| [Tutorial/TutorialSequence.cs](../Assets/Scripts/Tutorial/TutorialSequence.cs) · TutorialSequence, TutorialStep | Implemented foundation. Ordered steps with voice, expression, slot, image, waitFor and seconds | Create → BIY → Tutorial → Sequence. Supports ShowOverlay, HideOverlay, ShowImage, HideImage, ShowAssistant, HideAssistant, Speak, WaitForEvent and WaitSeconds. Extend with text, conditions and targets. |
| [Tutorial/TutorialDirector.cs](../Assets/Scripts/Tutorial/TutorialDirector.cs) · TutorialDirector | Reusable with modifications. IsPlaying, PlayAsync, Stop | Around 9713 stage, assistant, voice and events are bound. startSequence empty. Sequential async playback, cancellation, unscaled waits and finally cleanup. Busy calls return immediately. Stop requests cancellation without awaiting cleanup. |
| [Tutorial/TutorialEventHub.cs](../Assets/Scripts/Tutorial/TutorialEventHub.cs) · TutorialEventHub | Partially implemented. Raised, Count, Raise, WaitForAfterAsync | Scene hub assigned to simulation, director and router. Counts and cancellable waits lack attempt scope and subject identity. |
| [Tutorial/TutorialReactionRouter.cs](../Assets/Scripts/Tutorial/TutorialReactionRouter.cs) · TutorialReactionRouter, TutorialReactionRule | Partially implemented. Rules expose trigger, sequence, onlyOnce and important. Subscribes to Raised | Around 9694 both lists are empty. Idle interval 30–50 seconds, cooldown 12 seconds. Random eligible selection, once-only by list index and one important pending slot expiring after eight seconds. Replace index identity, launch-time consumption and overwrite behaviour. |
| [Tutorial/TutorialVisualStage.cs](../Assets/Scripts/Tutorial/TutorialVisualStage.cs) · TutorialVisualStage | Implemented foundation. ShowOverlay, ShowArt, HideArt, Clear | Around 13514 CanvasGroup and left, center and right Images are assigned. Separate visibility from blocking raycasts and interaction. |

The director snapshots counts at sequence start. An event during an earlier line can satisfy a later wait. An action before sequence start needs a state query. Counts cannot validate endpoints. Impossible waits need cancellation and missing-target fallback. Disable and destruction request cancellation. Ensure stale cleanup cannot affect a replacement sequence.

Only OtherFailure has a publisher in the inspected scripts, from SimulationManager on escape. FirstWireConnected, WireConnected, MapOpened, BookOpened, SimulationStarted, SimulationEnded, BombExploded, BombTooEarly, BombTooLate, BombNeverExploded and Success are declared without publishers. Router suppression of idle speech during simulation therefore lacks its expected signals.

[Mock.asset](../Assets/Assistant/TutorialSequence/Mock/Mock.asset) experiments with overlay, art, visibility and audio. [Idke.asset](../Assets/Assistant/TutorialSequence/Idle/Idke.asset) has no steps. Neither supplies onboarding or runs automatically in the inspected scene.

### 3.4 Wiring and timer observations

| File and class | Implemented API and relationships | Reuse and gaps |
|---|---|---|
| [WiringSystem/WireManager.cs](../Assets/Scripts/WiringSystem/WireManager.cs) · WireManager | Edited, IsManipulating, MakeCompleteWire. Scene Systems manages pointer and wire prefab | Edited reports Connected, Removed or Placed without endpoints. Pointer path calls ConnectTo, initializes connection and emits edit. MakeCompleteWire follows a different path without this edit event. |
| [WireNode.cs](../Assets/Scripts/WiringSystem/WireNode.cs) · WireNode | ConnectTo, CanConnectTo, ConnectedNodes, WireAnchor, onWireSent, onWireReceived, HighlightNode | Directed graph and anchors. onWireSent precedes final binding. Renderer colour changes can conflict with hover. |
| [WireConnection.cs](../Assets/Scripts/WiringSystem/WireConnection.cs) · WireConnection | StartNode, EndNode, Initialize, DestroyConnection, PlayPulse | Wire instance binds a timer event to a target action and unbinds on destruction. Validate successful binding before credit. |
| [TimerPort.cs](../Assets/Scripts/TimerNodes/TimerNodeBase/TimerPort.cs) · TimerPort | PortType, Timer, CanConnectTo, GetSourceEvent, GetTargetAction | Requires WireNode and resolves parent timer. Assets/Prefabs/TimerNodes/EndWireNode is Complete output, StartWireNode and PauseWireNode are inputs. |
| [MovableObject.cs](../Assets/Scripts/WiringSystem/MovableObject.cs) · MovableWireObject | onPickedUp, onPlaced, onMoveCancelled, Highlight, Unhighlight | Use confirmed interaction or placement for first-use lessons. |
| [HoverableObject.cs](../Assets/Scripts/WiringSystem/HoverableObject.cs) · HoverableObject | Device descriptions, timerNode, Duration | Hover can guide attention but cannot validate a deliberate interaction. |

[ITimerNode](../Assets/Scripts/TimerNodes/TimerNodeBase/ITimerNode.cs) exposes StartTimer, PauseTimer, Reset, UpdateMaxDuration, timerState, timeElapsed, maxDuration and onNew, onReset, onStart, onComplete, onPause. Subscribe only to selected current instances for active lessons. Event coverage varies.

- [BeginTimer](../Assets/Scripts/TimerNodes/BeginTimer/BeginTimer.cs) publishes StartSimulation and invokes onComplete. A generic onStart wait would miss it.
- [EndTimer](../Assets/Scripts/TimerNodes/EndTimer/EndTimer.cs) uses Target and configured event type to publish a terminal activation.
- [TesterTimerNode](../Assets/Scripts/TimerNodes/TesterTimer/TesterTimerNode.cs), [reusable timer](../Assets/Scripts/TimerNodes/ReusableTimer/ReusabaleTimer.cs), [PausableTimer](../Assets/Scripts/TimerNodes/PausableTimer/PausableTimer.cs) and [GateTimer](../Assets/Scripts/TimerNodes/GateTimer/GateTimer.cs) implement device-specific callbacks. Verify the actual prefab and event before authoring a lesson.

### 3.5 Simulation and outcome authority

[Dungeon/SimulationManager.cs](../Assets/Scripts/Dungeon/SimulationManager.cs) implements Instance, onNewEvent, SimulationEvents, AddSimulationEvent, ResetSimulation, ClearSimulationEvents, simulationElapsedTime, isSimulationRunning, simulationTimeScale and TargetTime. The scene Systems component records TargetName, EventType and EventTime and dispatches synchronously **before** updating its running flag. Use the event type inside callbacks.

BeginTimer and EndTimer pass Time.time. HeroTarget passes simulationElapsedTime. Comparing these timestamps cannot establish early or late detonation.

| Implemented system | Relevant surface and integration |
|---|---|
| [HeroRunner2](../Assets/Scripts/Dungeon/Route/HeroRunner2.cs) | StartJourney, Reset, hasReachedJunction, currentJunction, nextJunction, timeElapsedInSegment. Loaded hero follows RouteManager. Gaze is visual only. |
| [HeroTarget](../Assets/Scripts/Dungeon/Target/HeroTarget/HeroTarget.cs) | NewEvent, KillHero, Escape, ResetTarget. Starts hero on simulation start and publishes terminal facts. |
| [BombTarget](../Assets/Scripts/Dungeon/Target/BombTarget/BombTarget.cs) and [ExplosionCheck](../Assets/Scripts/Dungeon/Target/BombTarget/ExplosionCheck.cs) | NewEvent and ResetTarget, matching target activation and Activate/Deactivate contact window. Command and contact are distinct. |
| [EscapeCheck](../Assets/Scripts/Dungeon/Target/EscapeTarget/EscapeCheck.cs) and [DoorTarget](../Assets/Scripts/Dungeon/Target/DoorTarget/DoorTarget.cs) | Escape trigger and door NewEvent/ResetTarget handling. Confirm the relevant effect before teaching it. |
| [RouteManager](../Assets/Scripts/Dungeon/Route/RouteManager.cs) | GetNextJunction and route preview. Use verified graph data for directions. |
| [LevelChecker](../Assets/Scripts/Dungeon/LevelChecker.cs) | Awake subscribes to simulation. OnSimulationEvent and CheckLevelCompletion feed SimpleStartMenu.ShowMenu. Serialized disabled around 7768. Prior results worked, live subscription needs retesting. |

Safe observations include start, committed wire edits, selected timer completion, matching explosion command, escape and accepted result. Absence of a command requires complete attempt coverage. Early or late arrival, wrong timer choice and puzzle impossibility lack sufficient evidence. Defer timing explanations until gameplay provides a shared clock and verified arrival or contact facts.

### 3.6 Levels, progression and Retry

| File and type | Implemented surface | Integration and limitations |
|---|---|---|
| [LevelLoader/LevelData.cs](../Assets/Scripts/LevelLoader/LevelData.cs) · LevelData | Dungeon, hero, routeTimes, targetTime, timerNodes and outputSignals | Add optional assistant content reference. |
| [TimerNodeDefination.cs](../Assets/Scripts/LevelLoader/TimerNodeDefination.cs) · TimerNodeDefinition | timerNode prefab and timerID | Use definitions for equipment type identification. |
| [levelLoader.cs](../Assets/Scripts/LevelLoader/levelLoader.cs) · LevelLoader | currentLevelIndex, currLevelData, levels, LoadLevel, ResetAndLoadHero, InstantiateTimerNodes, InstantiateOutput, InstantiateBomb, ResetTargets | Four scene references around 7814. Replaces objects and deactivates outgoing dungeons and bombs before deferred destruction. Invalidate subscriptions before replacement. |
| [TestScripts/SimpleStartMenu.cs](../Assets/Scripts/TestScripts/SimpleStartMenu.cs) · SimpleStartMenu | Public ShowMenu and HideMenu. Private Run, Retry, Advance, RefreshLevel and SetWorkbenchBlocked | Runtime flow owner. Instantiates HUD, initializes references, binds buttons, hides developer controls and starts first level. Observe accepted transitions here. |
| [WorkbenchHud.cs](../Assets/Scripts/TestScripts/WorkbenchHud.cs) · WorkbenchHud | ShowLevel, ShowResult and UI references | [Resources/WorkbenchHUD.prefab](../Assets/Resources/WorkbenchHUD.prefab) owns toolbar and result controls. Preserve immediate Retry and Next Level. |

| Index | Level asset | Equipment of interest |
|---|---|---|
| 0 | [level0](../Assets/Levels/level0.asset) | Three candles and one explosion output |
| 1 | [level1](../Assets/Levels/level1.asset) | Candle and cookers |
| 2 | [level1 2](../Assets/Levels/level1%202.asset) | Candles, gate and cooker |
| 3 | [level1 3](../Assets/Levels/level1%203.asset) | Gate, pausable equipment and cookers |

The first two assets share levelName level0 and timer names repeat. Use asset references and stable content IDs. Reset and Retry currently share the path through ResetSimulation and ResetAndLoadHero. Advance resets and loads. Play Again cycles to the first level. The approved Retry design retains wires and positions. Timer and output reconstruction still warrants a moved-device test. Rebind to the actual resulting arrangement.

Persistent assistant progression is **missing**. No first-party PlayerPrefs or persistentDataPath implementation was found in Assets/Scripts. Start with session records. Later store versioned completed modules, skipped introductions, introduced concepts and accessibility preferences.

### 3.7 References, input and guidance

[Book/WorkbenchReferences.cs](../Assets/Scripts/Book/WorkbenchReferences.cs) implements Initialize(MapDrawer, Action<bool>), Close, tabs, reference panels and page controls on the runtime HUD. Add successful book and map opening notifications. Reuse [MapDrawer](../Assets/Scripts/MapPreviewer/MapDrawer.cs), [BookAnimator](../Assets/Scripts/Book/BookAnimator.cs), [PageAnimate](../Assets/Scripts/Book/PageAnimate.cs) and [BookShowHide](../Assets/Scripts/Book/BookShowHide.cs) where their existing views apply. Earlier tests recorded simulation continuing beneath references and results replacing the map.

[PlayerInput.inputactions](../Assets/PlayerInput.inputactions) supplies Workbench bindings. Leave generated PlayerInput.cs untouched. WireManager checks UI pointer overlap. SimpleStartMenu blocks wiring and [CameraMover](../Assets/Scripts/Camera/CameraMover.cs) while reading or viewing results. General tutorial gating is **missing** and unnecessary for the slice. If later needed, centralize ownership with existing blocking so releasing training cannot release another panel.

[HighLightable](../Assets/Scripts/Highlight/HighLightable.cs) and [HighLighter](../Assets/Scripts/Highlight/HighLighter.cs) expose Highlight, Unhighlight and ToggleHighlight. They are **reusable with modifications**. Assets/Prefabs/Dungeons/Door.prefab and Targets/Bomb.prefab carry highlightable components. TimerNodes/EndTimer/EndTimer.prefab and DungeonToggleTimer/DungeonToggleTimer.prefab carry forwarders. InstantiateOutput looks for HighLightable on the end timer itself. Cross-object binding is **unknown pending Unity testing**. Use a separate non-raycast port ring to avoid overriding hover colours.

## 4. Architectural gaps

| Priority | Gap | Impact |
|---|---|---|
| P0 | No committed contextual wire notification | Cannot validate requested interaction |
| P0 | No unified reset, cancellation and presentation ownership | Stale work, duplicate reactions or blocked input |
| P0 | Speak depends on audio | Text-only dialogue disappears immediately |
| P1 | No level content, semantic targets or progressive hints | Per-level scripting and fragile references |
| P1 | Limited priorities and overlay visibility tied to blocking | Interruptions and obstructed interaction |
| P2 | No persistent progress or authoring validation | Repeated modules and impossible waits |
| Deferred | No authoritative timing classification | Unsupported advice must remain unavailable |

## 5. Architecture and event flow

```mermaid
flowchart TB
  W[WireManager and timer ports] --> B[AssistantGameplayBridge]
  S[SimulationManager] --> B
  L[LevelLoader and SimpleStartMenu] --> B
  H[WorkbenchReferences] --> B
  B --> E[TutorialEventHub]
  E --> R[TutorialReactionRouter]
  E --> D[TutorialDirector]
  C[AssistantLevelContent] --> R
  C --> T[TutorialSequence and DialogueLine]
  T --> D
  R --> D
  R --> A[AssistantController]
  D --> A
  D --> V[DialogueController and AssistantVoice]
  D --> P[TutorialVisualStage and AssistantGuidanceView]
  P -. resolve live targets .-> B
```

Gameplay owns simulation, progression and results. Observers never create a connection, change durations, solve a puzzle or advance a level. Keep simple TutorialSignal waits. For contextual observations include only relevant fields from signal, level asset, load generation, attempt, source, destination, player/setup/system origin, consistent elapsed time and accepted result.

Publish LevelWillChange before replacement, LevelReady after construction and HUD refresh, and AttemptReset for Retry or Reset. Publish player wire connection/removal, confirmed placement, selected device activation/completion, simulation start, matching explosion request, verified door activation, accepted outcome, book/map open and explicit hint request. Derive SimulationEnded and exactly one outcome per accepted run. Reconcile the existing OtherFailure publisher to avoid double counting.

```mermaid
sequenceDiagram
  participant P as Player
  participant W as WireManager
  participant C as WireConnection
  participant B as GameplayBridge
  participant E as EventHub
  participant D as TutorialDirector
  P->>W: Connect ports
  W->>W: Validate endpoints
  W->>C: Initialize and bind
  W->>B: Confirm successful binding and origin
  B->>E: Publish directed endpoints
  E->>D: Evaluate active condition
  alt Matches
    D->>P: Clear guidance and acknowledge
  else Another valid connection
    D->>D: Continue waiting
  end
```

```mermaid
sequenceDiagram
  participant S as SimulationManager
  participant H as LevelChecker and HUD
  participant B as Bridge and hub
  participant R as Router
  participant D as Director
  participant A as Assistant
  S->>B: StartSimulation
  B->>R: SimulationStarted
  R->>A: Concentrate and track hero
  S->>B: Matching explosion command
  B->>R: Activation observation
  R->>A: Optional silent surprise
  S->>H: HeroDied or HeroEscaped
  H->>H: Accept and display result immediately
  H->>B: Confirmed outcome
  B->>R: Attempt ended
  R->>D: Invalidate obsolete commentary
  R->>A: Outcome expression
  R->>D: Optional brief line
```

Keep selection and hint policy in the router, exclusive execution in the director and rendering in the views. No separate emotion, narrative, hint or audio manager is needed. Proposed files appear in the roadmap.

## 6. Character and performance

**Working role — Evil Inc. Employee Development and Compliance Supervisor.** An enchanted surveillance eye oversees an expendable intern. She is genuinely enthusiastic about corporate procedure, professionally competent and quietly impatient with the equipment. Every disaster seems to require another form. Growing familiarity can earn occasional sincere approval. Leave her name undecided.

Aim jokes at bureaucracy and working conditions first. Let an unusually long blink or sideways glance carry the occasional criticism. She should remain useful after repeated failure.

| Layer | Behaviour |
|---|---|
| Continuous presence | Floating, neutral movement, blinking, occasional inspection and pointer attention |
| Temporary reaction | Short, interruptible delight, skepticism, concentration or surprise selected by router |
| Authored performance | Director claims only required expression, gaze or stage controls. Keep passive movement during listening and waits. |

Speaking begins with a small settling motion and an appropriate expression. Optional magical pulse can emphasize delivery. Listening follows the target or pointer. Simulation tracking stays above the route with reduced wandering. For guidance, look toward the object, hold briefly, then add a small ring if needed. Keep the recording indicator, exit, ports and mouse targets clear.

Expose existing sprite expressions before requesting half-lidded boredom, eye roll, narrowed inspection or proud approval. Defer major character redesign and mouth animation.

## 7. Priority, conflicts and cancellation

Evaluate relevance before priority. Lifecycle invalidation always wins. A result invalidates obsolete training even when its nominal priority is higher.

| Proposed rank | Behaviour | Policy |
|---|---|---|
| Override | Retry, Reset, replacement, destruction | Immediately invalidate affected presentation |
| 100 | Essential authored sequence | Own required channels while applicable |
| 90 | Confirmed outcome | Interrupt lower ranks and obsolete training |
| 70 | Requested hint or instruction | Replace stale guidance |
| 50 | Significant reaction | May interrupt ambient speech |
| 20 | Ambient dialogue | Freely discard |
| 0 | Passive presence | Continue whenever compatible |

| Conflict | Resolution |
|---|---|
| Event during training | Record immediately, validate objective and suppress unrelated speech |
| Retry during speech | Stop voice, captions, waits and guidance. Invalidate attempt and rebind. |
| Level changes during animation | Release previous ownership and resolve new instances |
| Rapid edits | Record every commit, coalesce visual reactions and discard excess speech |
| Correct action early | Capture during dialogue, shorten obsolete instruction and acknowledge naturally |
| Action predates lesson | Query current state before waiting |
| Presentation skipped | Clear owned UI and restrictions. Record skipped separately from demonstrated mastery. |
| Hint becomes irrelevant | Cancel pending or active advice and remove highlight |
| Completion during ambient line | Stop it, display result immediately and react once |
| Result while reading | Existing HUD retains ownership |
| Run during training | Suspend or invalidate workbench instructions and observe simulation |
| Missing target or disabled assistant | Exit safely, report diagnostic and release owned restrictions |

Return Completed, Skipped, Interrupted, Invalidated or Failed. Mark the old execution obsolete, cancel its token, stop owned playback, hide owned UI and release only its restrictions. Finish cleanup before starting a revalidated replacement. Use a generation or ownership token so delayed finally blocks cannot clear newer content.

Start with one active sequence and one expiring pending significant request. Retain 1.6-second silent edit and 12-second ordinary speech cooldowns for review. Avoid consecutive identical lines. Disable ambient speech for the slice. Speak once for the introductory connection, favour silent repeat failures and allow one primary result response per attempt.

## 8. Dialogue and presentation

Extend DialogueLine with stable line ID, text, expression, optional clip, automatic/manual/reaction delivery, minimum reading time, optional focus and interruption policy. Preserve existing serialized fields during migration. TutorialSequence remains the shared format.

- Text and voice start together. Respect reading accessibility and playback completion.
- Text alone uses a configurable reading estimate and minimum duration or manual advance.
- Voice alone can play in development. Flag missing captions for review.
- Expression-only steps use visual cues. Empty speech skips safely with a validation warning.
- Advance ends a permitted line, never a gameplay requirement. Skip Training exits the module. Offer voluntary replay later.
- Develop with captions enabled and independent voice volume/mute. Protect device sound cues.

Ambient, captions, demonstrations and guided interaction normally preserve workbench access. Keep controls clickable only where needed. Use existing three-slot illustrations. Formal presentations may receive explicit restrictions later. The HUD owns result interaction.

## 9. Tutorial model

```mermaid
flowchart LR
  A[Teach one concept] --> B[Demonstrate briefly]
  B --> C[Invite interaction]
  C --> D[Observe gameplay]
  D --> E{Requirement satisfied?}
  E -->|Yes| F[Acknowledge and release guidance]
  E -->|No| G[Allow experimentation]
  G --> D
  F --> H[Return to play or next lesson]
```

Add SetExpression, FocusTarget, HighlightTarget, ClearGuidance, WaitForCondition, MarkConceptIntroduced and CompleteModule as needed. Keep sequences linear. Conditions can cover signal occurrence, directed connection presence/removal, device interaction/completion, reference opened, accepted outcome, failure threshold, introduced concept or output activation.

Example requirement is a player-created Begin Complete → any Candle Start connection in the current generation. Accept any suitable candle. Validate committed state before and during the wait. Distinguish supplied links from player work and handle replay explicitly.

Resolve roles through current loader and HUD references. Begin maps to BeginTimer, candles to active matching definitions, selected timer to observed interaction, output to Complete TimerPort, explosion output to configured EndTimer, Run and map tab to HUD, bomb to active BombTarget and named junction to current graph. Store semantic selectors in assets. Missing or ambiguous required targets log a diagnostic and release the lesson safely.

## 10. Contextual hints

Use deterministic designer-authored conditions. No puzzle solver or generative dialogue is required.

| Tier | Example |
|---|---|
| Observation | “Have a look at where the explosive is installed.” |
| Concept | “The candle sends its signal when it finishes burning.” |
| Direction | “Compare the journey to the marked room with your countdown.” |
| Explicit assistance | Owner-approved worked example only on deliberate request. Disabled for slice. |

Offer help unobtrusively after two confirmed unsuccessful attempts in planning mode. Allow dismissal. Check introduced concepts, relevant observed difficulty, current arrangement, prior delivery and higher priorities. Intentional resets do not count. Revalidate on edits and before delivery.

With complete evidence of no command, suggest inspecting the last connection. With a command and escape, suggest comparing route and countdown. Avoid claims about early or late timing.

| State | Retry | Next assignment | New session |
|---|---|---|---|
| Targets, highlights, pending work | Clear and re-resolve | Clear | Clear |
| Attempt observations | Clear | Clear | Clear |
| Confirmed failures and hint tier | Retain when relevant | Start new work order | Initially clear |
| Introduced concepts and orientation | Retain | Retain | Persist later |
| Cooldowns | May retain | Reschedule | Clear |

## 11. Content authoring

Associate an optional AssistantLevelContent asset with LevelData. Include a stable ID, introduction, training modules with triggers/prerequisites/completion policies, reaction rules with priorities/cooldowns/repetition, ordered hint groups with eligibility and outcome sequences. Use serializable lists. Keep new content under Assets/Assistant/Content with Shared/Orientation, Shared/Reactions, Level01/Training, Level01/Hints, Level01/Outcomes, Level02, Illustrations and Voice. Leave existing assets in place.

### Six example configurations

These are illustrative lines and proposed fields, not approved story content.

| Asset and trigger | Ordered steps and validation |
|---|---|
| TUT_EmployeeOrientation · first ready state on level 01 | ShowAssistant → Delighted → “Welcome to Evil Incorporated. You're our new engineering intern.” → optional badge → “Your first responsibility is to make these machines cooperate.” → hide badge → focus Begin → complete orientation. Skippable. |
| TUT_FirstConnection · introductory practical | Focus and ring Begin Complete → “Take the signal from here and connect it to a candle's input.” → wait for Begin Complete to any Candle Start → clear guidance → Delighted → “Good. They are officially on speaking terms.” → mark Wiring introduced. Accept early valid work. |
| TUT_CookerIntroduction · first supply of cooker | Focus cooker → show illustration → “Engineering has supplied a reusable timer. Catering has filed a complaint.” → highlight input → explain verified behaviour → hide image → wait for appropriate source connection → clear and record concept. Confirm running-cooker restart before teaching it. |
| REA_ExplosionAndEscape · accepted escape with matching command this attempt | Outcome priority → skeptical look → “An impressive demonstration. The visitor appears unconvinced.” Keep brief, non-blocking and repetition-limited. Separate no-command case. |
| REA_AssignmentComplete · accepted win | Clear guidance → delighted hold → “Assignment complete. I'll amend your employment status to promising.” → ambient. Next Level cancels immediately. |
| HINT_Level01_Timing · accepted help after two failures with relevant command | Planning only. “The marked room is worth another look.” → on later request “Travel time and countdown time are both measured in seconds.” → “Compare the route to that room with the delay before your signal arrives.” Cancel invalid guidance on edits. |

### Editor workflow after implementation

1. Open lightingImprove. Use Create → BIY → Tutorial → Sequence.
2. Assign a descriptive asset name and stable module ID. Add short lines, expressions and optional voice.
3. Choose semantic targets, a gameplay condition, acknowledgement and completion record.
4. Assign the sequence to AssistantLevelContent and associate it with the intended LevelData asset.
5. Validate missing targets, unreachable waits, unsupported conditions, duplicate IDs and missing captions.
6. Enter Play Mode. Test ordinary interaction, early completion, wrong actions and skipping.
7. Inspect current objective, resolved targets, last observation, origin, match result, pending reaction and input owner.
8. Retry and advance. Check cleanup after deferred destruction and tune delivery.

Begin with default Inspector fields, headers and tooltips. Add conditional fields and previews after actual authoring needs emerge. A useful diagnostic would show level, generation, attempt, mode, sequence, step, requirement, eligible targets, last event, match, pending request and input owner. Established mechanics should require no bespoke level script.

## 12. Implementation roadmap

Each unit below is a future approval candidate. Estimates assume a solo developer familiar with the project and basic verification. Major gameplay fixes, final art and recording are excluded. Existing filenames refer to the audit above. Proposed assistant runtime files belong in Assets/Scripts/Assistant unless otherwise specified.

### AM0 — Runtime confirmation and decisions

**Objective:** Confirm baseline and review scope. Static audit complete. Runtime checks pending. Small, 0.5–1 additional day.

- AM0-01 Record revision, Unity state, active scene, dirty state, Console, compilation and discovery.
- AM0-02 Inspect live CRT Animator, sprites, gaze and bounds.
- AM0-03 Exercise Mock in isolation. Record overlay, audio and cancellation.
- AM0-04 Count publishers and actual event ordering.
- AM0-05 Exercise Retry and level replacement. Inspect live identities and subscriptions after two frames.
- AM0-06 Record owner decisions and remaining questions.

Use lightingImprove, current HUD, tutorial and assistant assets. Preserve scene state. No new files, art, audio, fixes or restructuring required. Pass when runtime evidence and review decisions are recorded. Risk is relying on superseded historical findings.

### AM1 — Character ownership and lifecycle

**Objective:** Preserve presence while enabling controllable focus and safe replacement. Depends on AM0. Medium, 1–2 days.

- AM1-01 Expose existing sprite cues and preview all expressions with AssistantTest.
- AM1-02 Add temporary ownership. Interrupt a cue and verify neutral restoration.
- AM1-03 Keep passive blinking and movement during authored listening.
- AM1-04 Focus and release a live target.
- AM1-05 Add bridge and generation notifications. Verify Retry invalidates old targets.
- AM1-06 Resolve current hero explicitly. Verify gaze after replacement.
- AM1-07 Check repeated enable and disable cycles for duplicate listeners.

Modify AssistantController, LevelLoader and SimpleStartMenu minimally. Add AssistantGameplayBridge.cs on a scene systems object and bind managers. Reuse existing Animator, sprites and test controls. Keep legacy assistant inactive. Exclude new art, dialogue and hints. Pass when focus is visible, ambient behaviour survives and no stale reactions cross transitions. Risks include fixed CRT coordinates, replacement order and override conflicts.

### AM2 — Gameplay observations and reactions

**Objective:** Recognize meaningful actions exactly once. Depends on AM1. Medium to high, 2–4 days.

- AM2-01 Extend hub with scoped contextual observations. Verify endpoint identity.
- AM2-02 Publish successful player connections after binding. Distinguish programmatic setup.
- AM2-03 Observe confirmed removal and placement. Reject previews and cancelled edits.
- AM2-04 Translate simulation start and selected activations. Count each source event.
- AM2-05 Reconcile OtherFailure and accepted outcomes. Verify one result per attempt.
- AM2-06 Publish book and map openings only on successful display.
- AM2-07 Add priority and relevance checks. Verify outcome interrupts ambient behaviour.
- AM2-08 Move gameplay reaction selection from controller to router. Check for doubled cues.
- AM2-09 Scope cooldowns and pending requests. Verify Retry clears obsolete work.

Extend bridge, TutorialEventHub, TutorialReactionRouter, AssistantController, WireManager, WorkbenchReferences and result owner. Inspect WireConnection and reconcile SimulationManager publishing without changing signal delivery. Bind bridge and silent rules in Editor. Existing sprites suffice. Exclude new mechanics, new outcomes and timing diagnosis. Pass with one observation for a physical mouse connection and one failure for escape, with no backlog on rapid edits. Risks include synchronous ordering, duplicate publishers and scripted tests bypassing pointer paths.

### AM3 — Dialogue and authored performance

**Objective:** Play a short employee orientation with optional audio. Depends on AM1–2. Medium, 2–4 days.

- AM3-01 Extend DialogueLine and serialize text without a clip.
- AM3-02 Integrate DialogueController and TutorialDirector. Check expression and caption synchronization.
- AM3-03 Verify text-only fallback and reading time.
- AM3-04 Separate Advance and Skip. Ensure a click cannot satisfy a gameplay wait.
- AM3-05 Return explicit completion outcomes.
- AM3-06 Guard old cleanup against replacement playback.
- AM3-07 Separate stage visibility and blocking. Wire under a diagram.
- AM3-08 Add AssistantLevelContent.cs and optional LevelData reference. Select correct content by asset.
- AM3-09 Author and play the first orientation.

Extend existing dialogue, AssistantVoice, TutorialSequence, director and stage. Bind compact TMP captions and controls, using a new caption prefab only if necessary. Check canvas ordering and raycasts against runtime HUD. Supply 2–4 lines, optional badge and scratch audio. Exclude final recording, localization infrastructure and cinematics. Pass when text-only and voiced delivery, Skip, Retry and result interruption restore gameplay. Risks include cancellation races, UI overlap and input consumption.

### AM4 — Interactive training and guidance

**Objective:** Teach and validate a connection. Depends on AM2–3. Medium to high, 3–5 days.

- AM4-01 Resolve Begin and eligible candle ports from current instances.
- AM4-02 Add WaitForCondition. Reject unrelated valid wiring.
- AM4-03 Check existing state before waiting. Verify early completion.
- AM4-04 Add a non-raycast port ring. Verify physical clicks reach the port.
- AM4-05 Add focus, highlight and clear steps. Move a device and check tracking.
- AM4-06 Remove a required target and verify safe cancellation.
- AM4-07 Author the first practical assessment. Accept any eligible candle.
- AM4-08 Start simulation during training. Remove stale guidance.
- AM4-09 Replay the lesson with existing valid work.

Add AssistantGuidanceView.cs and a ring prefab or image. Extend TutorialSequence, director and bridge. Reuse TimerPort, WireNode anchors, WireConnection and verified highlight components. Set camera projection, canvas, anchors and raycast options. Optional arrow and diagram only. Exclude forced interaction and general puzzle validation. Pass when incorrect experimentation remains possible, early work counts and guidance never survives Retry. Risks include duplicate device names, projection and hover conflicts.

### AM5 — Contextual hints and progress

**Objective:** Offer appropriate help after observed difficulty. Depends on AM2–4. Medium, 2–3 days.

- AM5-01 Count accepted failed attempts. Exclude manual resets.
- AM5-02 Add level hint groups and test level isolation.
- AM5-03 Deliver observation and conceptual tiers deterministically.
- AM5-04 Bind voluntary help control and verify dismissal.
- AM5-05 Edit relevant wiring and check pending advice is invalidated.
- AM5-06 Track session completion and avoid orientation replay on Retry.
- AM5-07 Author one evidence-based hint for level 01.
- AM5-08 Repeat attempts, replay modules and check counters and cleanup.

Add AssistantProgress.cs. Extend router, level content and WorkbenchHUD prefab. Assign hint assets, 2–3 lines and a small icon. Check planning, result and reading modes. Exclude solutions, automatic solving and timing classification. Pass when assistance is optional, truthful and restrained. Risks include overhelping and mistaking experiments for difficulty.

**Stop for vertical-slice playtesting after AM5.**

### AM6 — Assignments, narrative and progression

**Objective:** Prove future assignments can be authored through data. Depends on positive slice review and verified later-level mechanics. Medium, 2–4 days plus writing.

- AM6-01 Trigger one briefing per applicable assignment.
- AM6-02 Remember introduced mechanics and avoid repeated explanations.
- AM6-03 Author a verified new-device lesson.
- AM6-04 Add brief reviews with immediately usable outcome controls.
- AM6-05 Optionally persist versioned completion and test relaunch.
- AM6-06 Add replay and reset-training preferences.
- AM6-07 Check every configured transition for old content.
- AM6-08 Author an optional announcement using existing steps.

Extend AssistantProgress, level content and relevant HUD views. Reuse LevelData, LevelLoader and SimpleStartMenu. Assign one profile per asset and supply short lines and optional device art. Exclude puzzle changes, ending design and branching narrative. Pass when a second assignment introduces a concept without a new MonoBehaviour. Risks include unresolved later puzzles, duplicate names and save compatibility.

### AM7 — Authoring, polish and validation

**Objective:** Support efficient production by a solo developer. Depends on stable content format and playtest feedback. Medium to high, 3–6 days excluding production assets.

- AM7-01 Validate missing targets, IDs and impossible waits.
- AM7-02 Add conditional step fields if default Inspector proves cumbersome.
- AM7-03 Inspect live sequence, event and wait diagnostics.
- AM7-04 Preview individual expressions and sequences.
- AM7-05 Verify caption, skip, mute and voice volume independence.
- AM7-06 Test camera positions, resolutions and aspect ratios.
- AM7-07 Add only expressions justified by playtest evidence.
- AM7-08 Integrate reviewed VO and check device audibility.
- AM7-09 Add focused lifecycle and condition regression tests.
- AM7-10 Document and repeat module creation from written instructions.

Propose Assets/Editor/Assistant/AssistantContentValidator.cs and optional TutorialSequenceEditor.cs. Reuse existing tests and previews where available. Configure Inspector references, final art, controls and approved clips. Exclude a visual scripting graph or cinematic framework. Pass when an author can create, validate, preview and test a module efficiently. Risks include tool maintenance, premature content lock and production costs.

## 13. Minimum viable vertical slice

Use lightingImprove and level0.asset. The route starts at A, the bomb is at C and the route segments are one second each. Two candles are configured for two seconds and one for one second. Existing testing documents a successful Begin → two-second candle → Explode arrangement and unwired escape. Keep this solution in test notes only.

1. **Arrival.** The eye notices the pointer. “Welcome to Evil Incorporated. I'm responsible for your professional development.” Pause. “Let's establish whether that's possible.” Permit Skip.
2. **Practical.** Look toward Begin and ring its output. “Connect this output to the input of any candle.” Allow free inspection and experimentation.
3. **Validation.** A committed matching connection clears the ring. “Excellent. When the candle finishes, it passes the signal along.” Leave the timing discovery open.
4. **Run.** Concentrate and track the hero silently. Optional surprise at activation.
5. **Failure.** Show the existing result immediately. Skeptical look. “The visitor has left without completing our exit procedure.” Retry clears attempt work.
6. **Help.** After repeated confirmed failures offer one voluntary observation supported by the run.
7. **Success.** Show delight and an optional review. “Your probationary survival rate has improved.” Allow immediate Next Level.
8. **Transition.** Clear prior content and acknowledge the new assignment briefly. Defer the next device lesson.

Minimum budget is one existing character, one orientation, one lesson, one start cue, one success, one or two failures, one hint, one transition, approximately 10–14 lines, one ring and one caption view. No new level, model, clip, expression sprite or recorded VO required.

## 14. Testing and acceptance

Follow [Testing](Testing.md). Report compilation, discovery, automated execution, direct calls, EventSystem dispatch, physical mouse interaction and human comprehension separately. Historical UI raycasts, scripted wiring, real contacts and progression checks do not establish future assistant behaviour.

| Cases | Action and required result |
|---|---|
| A01–03 | Enter level, idle and move pointer. One assistant and introduction, natural gaze, no interference. |
| A04–06 | Reject invalid and unrelated connections for lesson credit. Accept Begin to any valid candle once. |
| A07–09 | Complete early, replay with valid work and remove relevant wiring. Recognize valid state and cancel stale advice. |
| A10–11 | Rapidly edit then Run during training. Count commits accurately, suppress chatter and release guidance. |
| A12 | Unwired run gives one start, one escape and one confirmed failure. |
| A13 | Documented successful chain gives one accepted victory and one assistant outcome. |
| A14–16 | Retry mid-line, Reset mid-run and advance during review. No stale audio, text, guidance or false failure. |
| A17–19 | Skip orientation, open book during guidance and lose while reading map. Restore correct input owner and result UI. |
| A20–22 | Missing clip, missing target and disabled assistant. Text fallback or safe cancellation without a lock. |
| A23–25 | Repeat Retry, request eligible hint and change wiring. No growing callback counts or irrelevant hint. |
| A26 | Play Again after final level. Apply deliberate session replay policy. |

Inspect immediately, after one frame and after at least two frames on Retry and level replacement. Check output targets, timers, hero identity, listener counts and stale guidance. Move a device and record directed links before and after Retry. Distinguish gameplay retention issues from assistant regressions. Stop Play Mode and recheck scene state, Console and Git diff.

**Edit Mode candidates** include directed matching, priority, cooldowns, stable once-only rules, failure thresholds, invalidation, skip versus completion and validation. **Play Mode candidates** include cancellation while speaking, destruction during waits, early actions, same-frame events, Retry, result interruption, clickable guidance and replacement cleanup. No first-party assistant test suite was established by this audit.

### Human playtest

Recruit approximately five unfamiliar players. Where practical compare the existing experience and enabled slice. Observe time to first interaction, port understanding, timer discovery, skipped lines, help uptake, subsequent attempts, visual obstruction and perceived presence.

Ask who the eye is, what she wants, what makes a candle send its signal, why a run failed, which expression or remark was memorable, whether interruptions were inconvenient and who solved the puzzle.

Proposed acceptance targets are at least four of five completing the initial connection unaided and four of five understanding basic timer function. Players should recognize her managerial role and distinguish outcomes without audio. Most should feel ownership of the solution. Require no reproducible lock, blocked Retry or advancement, stale presentation or unsupported diagnosis. Owner evaluates humour, timing and readability.

## 15. Production requirements

Reuse sprite sheet, clips, procedural motion and existing audio. Provide compact captions, skip and help controls, non-interactive ring and optional induction card. After testing, consider a bored pose, slow disapproving blink, eye roll, listening pose, speaking pulse, proud approval, slides and subtle transitions.

Write and test text first. Verify conditions and pacing, use scratch readings, approve lines, record final voice, assign clips, review synchronization and verify mechanical cues remain audible. Voice direction should be professional, unnervingly optimistic and fully committed to unreasonable procedure. Allow pauses and silence.

## 16. Risks and technical debt

| Risk | Severity | Mitigation |
|---|---|---|
| Duplicate publishers or stale cleanup | High | Single canonical event source, scoped generation and awaited cleanup |
| Unsupported timing explanation | High | Require verified arrival/contact facts and consistent clock |
| Replaced objects or impossible waits | High | Rebind, validate targets and exit safely |
| Tutorial input or result conflict | High | Non-blocking defaults, existing HUD ownership |
| Later puzzle configuration | High for expansion | Verify independently before teaching |
| Duplicate names or serialized migration | Medium | Asset references, stable IDs, preserve enum values and fields |
| Hover, route or audio obstruction | Medium | Separate ring, viewport tests and silent simulation |
| Repetition and scope growth | Medium | Selective cues, limited vocabulary and playtest gate |

Keep wire/position retention, cooker restart, blocked waiting and sleep, route preview, later level targets and timing, ending and build entry separate. Reproduce historical issues against the current revision before treating them as active blockers.

## 17. Scope reductions

Defer generated advice, solver, large emotion state machine, replacement model, final voice recording, lip sync, cinematic tooling, branching editor, relationship simulation, performance scoring, mandatory gating, timing diagnoses, extensive custom inspectors and campaign-wide production. The first slice should establish that selective help and expressive silence improve play.

## 18. Owner decisions

| ID | Proposed decision |
|---|---|
| AD01–02 | Retain the magical eye as manager with cheerful corporate authority and restrained sarcasm. |
| AD03–04 | Extend the existing tutorial stack and use level0 in lightingImprove. |
| AD05–06 | Non-blocking instruction by default, text-first development and optional final voice. |
| AD07–08 | Voluntary help after relevant repeated failures, explicit solutions disabled initially. |
| AD09–10 | Session progress for slice and existing HUD ownership of progression. |
| AD11–12 | Defer timing diagnoses and favour silent reactions over repeated speech. |

Creative questions include name and title, reporting relationship to the wizard, growing familiarity, longer mystery, promotions, deliberate annoyance, casting and whether any later training should be mandatory. Keep separate approvals for gameplay, build and campaign decisions in [Decisions](Decisions.md).

## 19. Recommended order and estimates

```mermaid
flowchart TD
  A[AM0 Confirm baseline] --> B[AM1 Character lifecycle]
  B --> C[AM2 Observations and reactions]
  C --> D[AM3 Dialogue and orientation]
  D --> E[AM4 Interactive wiring]
  E --> F[AM5 Hint and session progress]
  F --> G{Human playtest}
  G -->|Improves experience| H[AM6 More assignments]
  G -->|Distracting or unclear| I[Revise pacing and guidance]
  I --> G
  H --> J[AM7 Tools and production polish]
```

Estimated engineering effort is **10.5–19 days through AM5** and **15.5–29 days through AM7**. Allow additional time for independent gameplay fixes, owner reviews, human tests, final art and voice.

Keep each future Codex request small. Start with expression restoration, then lifecycle cleanup, committed connections, directed validation, canonical outcomes, safe cancellation, captions, orientation, guidance, interactive lesson, optional hint and complete regression. Verify each visible result before expanding scope.

## 20. Proposed documentation changes

| Document | Update after approval |
|---|---|
| Decisions.md and Tasks.md | Accepted policies, AM units and verification criteria |
| Architecture.md and GameplaySystems.md | Ownership, observation matrix, lifecycle and cancellation |
| GameDesign.md | Manager role, personality and teaching philosophy |
| Testing.md and TechnicalDebt.md | Regression matrix, playtest, timestamps, legacy controller and binding risks |
| UnitySetup.md and ProjectState.md | Active objects, Inspector setup and actual implemented capabilities |
| AssistantAuthoring.md, proposed | Practical sequence, trigger, target, hint and debugging guide |

Preserve the original design document as historical authority. Record subsequent approvals separately.

## 21. Recommendation

Review AM0–AM5 as the initial objective. Before expanding, verify that the manager makes the workshop feel alive, helps players understand equipment while preserving discovery and remains welcome after training. No implementation is authorized by this plan.
