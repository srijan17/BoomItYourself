# Room expansion work plan

The playable room blockout and the first room discovery are implemented in lightingImprove. See the [implementation record](#implementation-record).

## Direction

Expand the wizard's workshop into a room the player can explore, then let them sit back down at the existing workbench. The table remains the core game: inspect the CRT dungeon feed and map, arrange nodes, make circuits, run the attempt, observe and revise. The room supports that loop through discoveries, items, mini puzzles and larger meta puzzles that relate back to the dungeon.

The owner has confirmed the room expansion and simple movement direction. Restricted movement between authored viewpoints is acceptable. The exact movement scheme, simulation rules while away, progression gates and item mechanics remain open. Recommendations below are proposed defaults, not approved puzzle rules.

Retain the Evil Inc. workshop tone: improvised surveillance equipment, magical machinery and mundane corporate absurdity. Room exploration should give the player a reason to return to the workbench with a new understanding. Avoid repeated travel chores between ordinary circuit attempts.

## Initial deliverable

A playable room blockout in `Assets/Scenes/lightingImprove.unity`, with:

- The existing table and CRT composition preserved.
- An obvious Leave Table action and a reliable return interaction at the chair/workbench.
- A small set of navigable room positions with readable paths and bounded views.
- One inspectable placeholder station to prove the interaction loop.
- The same loaded puzzle, completed wires and committed device positions after returning.
- Editable scene geometry, camera anchors, colliders, interaction targets and UI prompts.

Actual meta puzzles, item inventory, final environment art, multiple rooms and campaign-wide save support are later work. The first deliverable provides places and integration points for them without choosing their solutions.

## Inspected baseline and integration constraints

Planning baseline: commit `8813b6f`, clean Git status, Unity `6000.5.6f1`. Build settings list Opening first, followed by lightingImprove; SampleScene is disabled. Keep that entry flow. The Unity MCP connection was unavailable during this planning pass, so current active scene, dirty state and Console baseline were not verified. No scenes were opened or saved and no compilation or play tests were run for this document.

Sources: [design brief](GameDesignDocument.md), [owner decisions](GameDesign.md), [decision record](Decisions.md), [architecture](Architecture.md), [project state](ProjectState.md), [workflow](Workflow.md), [UI hierarchy](UIHierarchy.md), [testing](Testing.md) and current scripts. Historical audit entries are dated evidence, not guarantees about current behavior.

| Existing system | Implication for room work |
|---|---|
| `CameraMover` on TableCam | Writes the camera transform every Update, scrolls between table and CRT, and handles victory presentation. Room movement needs exclusive camera ownership. Preserve the seated scroll position across excursions. |
| DungeonCam and book render camera | These render separate views; do not repurpose them as the room camera. Both TableCam and DungeonCam have been treated as MainCamera in existing code, so use explicit references. |
| `SimpleStartMenu.SetWorkbenchBlocked` | Menus, references, training and results gate wiring/camera behavior. Closing a menu must not re-enable wiring or seated scrolling while the player is in the room. |
| `WireManager.OnDisable` | Cancels an unfinished wire and rolls a moving device back to its move-start position. Use an explicit, tested departure policy; completed circuits must remain intact. |
| `LevelLoader` | Reset/load paths replace gameplay objects. Leaving and returning must not invoke Reset, Retry, LoadLevel or instantiate a fresh board. |
| `Assets/PlayerInput.inputactions` | Currently contains Workbench Primary, Secondary, Point and Scroll. Add room actions here and regenerate `PlayerInput.cs`; never hand-edit the generated wrapper. |
| `WorkbenchCursor` and `WorkbenchPointer` | Both cursor implementations exist in source; WireManager adds WorkbenchCursor in Awake. Inspect actual scene bindings and establish one active cursor owner per context to avoid competing cursor updates. |
| CRT UI and FieldBookStage | Keep CRT UI under its existing TV hierarchy. Inspect screen-space overlays so they do not remain across the room view. Keep the physical station visible while disabling remote operation. |

## Recommended movement model

Start with an authored viewpoint graph: a few standing positions linked by short camera travel paths, with fixed facing directions or discrete turns at each position. This gives the feeling of stepping through the room without requiring a full first-person character controller, arbitrary mouse-look, stairs, jumping or physics locomotion.

Proposed controls: W/S move along available forward/back links, A/D turn between authored facings, and mouse click or E operates the focused object. Show only valid movement prompts. Entering the room uses a dedicated Leave Table button/action rather than repurposing the existing table scroll. Escape closes inspection first, then opens pause. These bindings need owner approval and must not consume existing circuit cancellation inputs accidentally.

Each position stores an Inspector-editable camera pose and named outgoing links. A link may use a small set of scene waypoints if a straight blend would cut through furniture. Repeated input during travel is ignored; the arrival click cannot also activate an object. Invalid links do nothing with clear feedback. No navigation mesh is required for this version, but every authored camera path must be checked for clipping and wall penetration.

If free walking is preferred, replace this phase with a simple bounded CharacterController and mouse-look. Keep the same seated/room transition and interaction contracts. Do not build both locomotion systems before choosing one.

## Room blockout

Keep the workbench in its current location initially. Build outward around it rather than moving the table, puzzle spawn roots and cameras together. Measure the current scene first; dimensions below are spatial relationships, not assumed meter values for the existing scaled assets.

| Zone | Blockout purpose | First-pass interaction |
|---|---|---|
| Workbench and chair | Home position, recognizable from the room; clear standing clearance behind the chair | Return to Table |
| Central aisle | Connect all destinations and keep the table easy to find | Movement only |
| Archive shelf / cabinet | Space for future notes, items and combination puzzles | Inspect a placeholder object |
| Utility panel / machinery wall | Space for future dungeon-related mechanisms | Labelled inert placeholder |
| Noticeboard / alcove | Space for future clues, progress displays and narrative | Labelled inert placeholder |
| Door / room boundary | Establish enclosure and leave room for later expansion | Inert boundary; no second room |

Suggested first graph: Chair Stand → Central Aisle → Archive, Utility Panel or Noticeboard. Every destination has a route back to the aisle and chair. Aim for two or three deliberate movements from the furthest station to the table. Start with roughly five standing viewpoints and only add more where they improve interaction or visibility.

Use simple floor, walls, ceiling, furniture boxes and collision volumes. Check seated and standing sightlines, the CRT's visibility, wall backsides, near-plane clipping and the existing lighting/shadows. Keep physically separate dungeon/book staging areas outside the navigable room and out of room-camera sightlines. Do not expose the offstage book model or allow traversal into the dungeon render setup.

## Scene authoring and hierarchy

Proposed additions, not a required restructuring of existing objects:

```text
PlayerLair
  WorkBench                         existing table and TV hierarchy retained
  RoomExpansion
    Geometry                        floor, walls, ceiling, boundary colliders
    Furniture                       blockout shelf, panel, board, door
    Navigation
      ChairStand                    pose and links
      CentralAisle
      Archive
      UtilityPanel
      Noticeboard
      Paths                         optional intermediate camera poses
    Interactions
      ReturnToTable                 target collider and seated anchor reference
      InspectPlaceholder
    Presentation
      NavigationPrompts             authored UI
      InteractionPrompt             hidden until usable target is focused
      InspectionPanel               initially hidden
Systems
  RoomSession                       proposed coordinator, scene references
```

Keep TableCam at its existing path unless an inspected dependency requires otherwise. Add the Leave Table control to the existing CRT controls group. Keep room prompts in their own small scene-authored group so they can be hidden at the table. Prefer reusable prefabs for navigation markers and interaction targets; each instance's pose, links, prompt, initial visibility and references remain editable. Group related objects into collapsible roots. Runtime code changes state, moves the camera and updates prompts; it does not construct static room/UI content.

## Transition, input and camera contract

Use a small room coordinator with location states `Seated`, `LeavingTable`, `Exploring`, `Inspecting` and `ReturningToTable`. Pause, options, training, results and story presentation are blockers layered over location, not alternate locations that discard it.

| State | Camera owner | Enabled interactions |
|---|---|---|
| Seated | Existing table camera behavior, subject to current modal/victory ownership | Circuit editing and CRT controls under existing rules; Leave Table when permitted |
| Leaving / Returning | Transition controller only | Pause/back behavior as explicitly defined; no world actions or duplicate transitions |
| Exploring | Room navigation controller | Valid movement, room targets, return target and pause |
| Inspecting | Authored inspection pose or panel | Inspection interaction and Back; no movement or table editing |

Departure sequence: validate eligibility → finish/cancel transient interaction under the agreed policy → record seated view → acquire input/camera ownership → move to Chair Stand → enable room navigation. Return sequence: validate return target → block interaction → move to saved seated pose → restore table scroll state → enable seated controls after transition and input release. Neither sequence resets the puzzle or the simulation.

Centralize the calculation of permitted controls. Releasing one blocker, such as closing Options, must not override another, such as Exploring or an active result. Use explicit references to the view camera, render cameras, raycasters and managers. Keep exactly one player-view camera/audio listener owner; leave render-texture cameras functioning. CameraMover must receive the restored seated interpolation state before it resumes, or it can snap the view back on its next Update.

Room interactions use a dedicated target layer, a distance limit and an unobstructed raycast. UI consumes pointer input first. The return target only works from the chair approach. While away, disable circuit picking, movement, wire removal, CRT button raycasts and workbench-specific hover prompts; keep their underlying objects alive. Hover feedback follows the active context and clears on transition, focus loss or disabled targets.

### Proposed departure policy for the first playable version

- Allow departure only when the attempt is idle and no training, story, result, book, picker or menu is open. Explain unavailable departure with a short reason.
- Block departure during a simulation rather than introduce new timing/pause rules. If exploration during a run is approved later, separately define offscreen outcomes, timers, sound and forced return behavior.
- Cancel an unfinished wire. Roll an uncommitted device move back using the existing cancellation path. Preserve all completed wires and committed device positions.
- Pause suspends navigation/transitions as well as gameplay; Resume restores the exact location/context. Do not use global time scale merely to enter or leave the room.
- Start seated. Introduce Leave Table after basic table orientation; its precise unlock point remains an owner decision.

These are recommendations pending review. Existing Retry preservation issues are a separate task: room travel must preserve the live board without depending on or silently changing Retry.

## Ordered implementation work

| Phase | Work and dependencies | Completion check |
|---|---|---|
| R0 — Confirm boundaries and reproduce | Resolve movement model, departure/run policy and initial access. Record Git/Unity/scene/Console baseline, current input bindings, live cursor components, table pose and a known circuit. Trace menu, training, result and camera subscriptions. | Approved rules recorded; table baseline can be reproduced; room dimensions and existing offstage content identified. |
| R1 — Block out room | Author the enclosure, zones, standing anchors and paths in lightingImprove. Preserve table layout, GUIDs, scene overrides and build settings. Depends on R0 movement choice. | All camera poses and paths fit the room; no table/CRT occlusion, unreachable destination or exposed offstage staging area. Owner reviews the blockout before art. |
| R2 — Leave and return | Implement coordinator, camera handoff, Leave Table and return target using Chair Stand only. Integrate blockers with SimpleStartMenu and tutorial/result flow. | Twenty consecutive round trips preserve node and wire identities, transforms, connections, level index and elapsed/history state; no duplicated callbacks or stuck controls. |
| R3 — Restricted navigation | Add Room input actions, regenerate wrapper, connect viewpoint graph, movement prompts, interruption handling and contextual cursor. Depends on R2. | Reach every destination and return using real input. Repeated/held actions, invalid exits, pause, focus loss and inspection cannot bypass restrictions. |
| R4 — Interaction foundation | Add one inspectable placeholder with authored focus pose/panel and a reliable Back action. Provide a small reusable interaction component with serialized prompt, availability and action references. | Inspect, close and resume movement; cannot use through walls, from another station or while a modal owns input. No actual puzzle or inventory commitment. |
| R5 — Future puzzle integration proof | After approving one example, prove a room discovery can produce a stable discovery flag and a visible table acknowledgement. Keep it informational initially. | Discovery happens once, survives seat changes, and does not alter existing dungeon routes/timings or auto-solve a circuit. |
| R6 — Regression and handoff | Run integrated table/room checks, inspect after deferred destruction, review hierarchy and diff, document limitations. Add focused tests for state handoff where practical. | Room exploration is usable and core circuit success/failure/progression still works. Scene is saved and Play Mode stopped. |

Deliver R1–R4 as the first usable expansion. R5 is a separately reviewed bridge to future content, not a prerequisite for walking around. Final art and populated meta puzzles follow blockout playtesting. Estimate effort after R0; camera/input coupling is the main uncertainty, not primitive room geometry.

## Preparing for room puzzles and items

Keep the interaction layer small. A room object should expose an authored identity, prompt, availability condition and action. Do not implement a general puzzle language, inventory grid or combination system until a concrete puzzle needs it.

Separate three lifetimes:

| State | Lifetime proposal |
|---|---|
| Navigation position / inspection | Temporary presentation; seat changes do not affect puzzle progress |
| Current board and attempt | Owned by existing gameplay; room travel preserves it, existing reset/progression operations remain separate |
| Room discoveries / solved mini puzzles / acquired items | Separate room progression state; should generally survive Retry and work-order changes, subject to owner approval |

Store discovery state outside disposable dungeon/hero/node roots. Use stable authored IDs rather than object names or scene instance IDs. Require duplicate-ID validation once persistent flags are introduced. Do not mutate shared ScriptableObject definitions to store runtime progress. Saving across app launches, save versioning and New Game reset semantics are a later explicit decision.

Start with information flowing from room → player understanding → better table hypothesis. Optional later patterns include a cabinet clue tied to a dungeon symbol, an item revealing a route annotation, or a room mechanism unlocking an authored work order. These are examples only. Any route alteration, new supplied device, timing modification or mandatory gate needs its own approved puzzle specification and visible feedback at the table. Changes must apply at a defined safe boundary, not silently during a running attempt.

Plan each future puzzle with: discovery source, prerequisite, interaction, success flag, dungeon/table consequence, reset/save lifetime, repeat-use behavior and recovery from missing an item. Required objects must remain recoverable; an essential item cannot be permanently consumed by a failed circuit attempt. Optional secrets must not unexpectedly block the core campaign. A player who takes a room detour should understand what changed on returning.

## Acceptance and regression checklist

Use [Testing](Testing.md) as the existing baseline. Record scripted invocation separately from physical keyboard/mouse input. Requirements below are future checks, not results from this planning pass.

1. Opening reaches lightingImprove, training behaves as before, and room access follows the approved unlock rule.
2. Build a circuit, move a device and record object IDs, transforms, connection endpoints and listener/event counts. Leave and return repeatedly. No reset/load callback runs, and no committed state changes.
3. Try departure with a wire preview, picked-up device, active run, book, pause/options, level picker, training, story and result. Each follows the documented rule; no hidden input leaks.
4. Navigate every edge and facing; inspect paths from both directions. Test rapid repeats, held movement, arrival clicks, pause mid-travel and focus loss. No wall clipping, invalid destination or trapped camera.
5. While exploring, point at the distant table: no wire edits, device movement or CRT button activation. Closing a room menu must not enable table input. Returning restores scrolling and hover normally.
6. Check pointer priority, nearest valid room target, occlusion and range. Inspection Back returns to its source viewpoint. Keyboard and on-screen prompts agree.
7. After a round trip, exercise the known success and failure cases, Retry, mid-run Reset and Next Level. Count start/outcome events per attempt and inspect live output targets after at least two frames of deferred destruction. Separate pre-existing failures from room regressions.
8. Room discoveries, when implemented, fire once and persist through the approved boundaries; new-game/save behavior is tested only after specified.
9. Inspect seated CRT/circuit readability and room prompts at supported aspect ratios. Check render-texture cameras, audio-listener count, input subscriptions and Console. Measure any added rendering cost before adding detailed props.
10. Human playtest: can a fresh player leave, find an object, return and resume circuit work without help? Is the table still clearly the main activity? Does travel feel purposeful rather than repetitive? Review movement comfort before committing art.

## Open questions for the owner

| Question | Proposed starting answer / when needed |
|---|---|
| Fixed viewpoints with discrete turns, or continuous free walking? Is limited look-around needed? | Viewpoint graph first; decide before R1/R3. |
| Can the player leave while a simulation runs? | Idle only for the first version; decide before R2. Running-away support needs explicit outcome/timer rules. |
| When does room access become available: immediately, after orientation, or a later story beat? | After core table orientation; decide before R2 and training edits. |
| Is cancelling an incomplete wire and rolling back an unplaced device acceptable on departure? | Yes, preserving committed work; decide before R2. |
| Should returning restore the last table/CRT zoom or always show the circuit workspace? | Restore the previous seated view; decide before R2. |
| Should the CRT remain visibly active and audible from room positions? | Keep the display alive; spatial audio/legibility need a room playtest. No new audio assets required for the blockout. |
| Are room puzzles optional, or can some gate main campaign progress? | Keep the movement slice ungated; specify each required gate before content work. |
| Do room puzzles reveal information, change dungeon mechanisms, unlock work orders, or supply circuit devices? | Prove information/discovery first; mechanical changes need authored puzzle approval. |
| Are items merely collected flags, held inspectable objects, or objects used on other objects? | Defer inventory design until the first concrete puzzle. |
| Which discoveries persist across Retry, level selection, scene reload, quit/relaunch and New Game? | Survive Retry and work-order changes; disk saving and reset policy need explicit scope. |
| Is this one compact room throughout the game, or will areas unlock later? | One room with reserved zones; no additional scenes in the first slice. |
| Keyboard/mouse only initially? Any controller, rebinding or motion-comfort requirements? | Keyboard/mouse plus clickable prompts; expose travel duration and reduced-motion choice for review. |

Only decisions needed for the next phase should block it. Content questions can stay open while the room blockout and safe table handoff are built.

## Implementation record

The first slice uses five authored viewpoints. Finish or skip training, then click **Leave table** or press **Tab** while the board is idle. **W/S/A/D** follow the destinations shown in the navigation bar. At the archive cabinet, **E** or **Inspect** opens its note. **Escape** or **Back** closes it. At the chair, **E** or **Sit at table** restores the previous table view. Departure cancels unfinished work and retains placed devices and completed circuits.

In Edit Mode, expand **PlayerLair / Room Expansion** in lightingImprove. **Geometry** and **Furniture** are gray boxes around the existing workbench. **Viewpoints** owns the camera poses, directional links and archive text. **Room controls** is a scene-authored canvas using the existing workbench button sprites and font. The leave button, navigation bar and inspection panel start hidden. **Systems / Room Session** owns the transition duration and the references to the workbench and prompts. The directional buttons are also the interaction prompts, so access is tied to the current viewpoint. The pilot uses a text inspection and does not implement free-look targeting or pickup.

The Room action map lives in PlayerInput.inputactions and Unity regenerated the wrapper. RoomSession owns the player view during travel. The workbench menu restores wiring and seated scrolling only when its current context permits it. The original CRT continues to render in the room. No runtime room or menu objects are generated.

Implementation baseline was revision `8813b6f` on Unity `6000.5.6f1`, with lightingImprove active and clean in Edit Mode. The room plan was the only untracked file. The baseline reached work order 0 after skipping orientation through its method. The Console already contained null AudioClip warnings.

R1 through R4 are implemented as a gray box. The archive can be inspected repeatedly.

### Verification

- Unity compiled the room scripts and regenerated input wrapper. Reopened the final lightingImprove scene with five viewpoint components, a linked Room Session, and a clean Edit Mode state.
- In Play Mode, orientation blocked departure. Skipping training enabled Leave Table. Scripted calls visited the chair, aisle, archive, utility panel and noticeboard, opened and closed the inspection, and returned to the table. WireManager and CameraMover were disabled while away.
- Twenty scripted round trips preserved the same two complete wire objects, moved candle position, seated camera pose, work order, clock, event count and live output target. This check used direct transition completion for repeatability. The chair view was also inspected in Game view during a regular transition.
- After returning, EventSystem pointer-click dispatch on Run produced one StartSimulation, one Explode and one HeroDied. Next Level and its story acknowledgement advanced to index 1 with two live outputs. A direct Run callback soon after progression hit a destroyed candle listener before the old wire had cleaned up. After the board settled, a fresh unwired attempt on index 0 produced one StartSimulation and one HeroEscaped. Retry returned to idle with empty history and one live output.
- Physical keyboard and mouse navigation, pause during travel, full path visibility and alternate aspect ratios still need a hands-on pass. The Editor checks used callbacks, scripted input and frame stepping. Play Mode was stopped after verification. No automated test cases were added or run.

### First discovery and follow-up verification

The archive cabinet now contains a **Dungeon Survey Memo** explaining how to read travel times in the map. Inspect it, then return to the chair and sit down. The workbench displays **Survey memo filed · Check travel times in Map** when the board is idle. The note is informational and can be reread during subsequent visits.

Edit the memo, its stable ID and its workbench message on **PlayerLair / Room Expansion / Viewpoints / Archive cabinet**. **Room controls / Discovery notice** starts hidden and owns the presentation. RoomSession records the discovery once and reports duplicate IDs at startup. The discovery lives for the current gameplay scene session, including across resets and work-order changes. It clears when the scene is reloaded.

Reproduced the original empty cabinet, compiled the updated scripts, and reopened the saved scene. Scripted Play Mode checks visited the archive twice, recorded one discovery, and showed the notice only on returning to an eligible workbench. The same work order, output target and event history survived the room visit. Inspected the seated notice in Game view. Pointer-click dispatch on Run recorded one start and blocked departure while running. Reset cleared the history, and a scripted work-order change retained the discovery and produced two live output targets after deferred cleanup. The final Console error query returned zero entries. Play Mode is off.

This completes the informational discovery step. Future room content can build on the same authored fields. Item use, disk saves and effects on dungeon mechanisms require their own design choices.
