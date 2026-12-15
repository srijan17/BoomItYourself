# Regression risks

## M1-01 update

Repeated escape delivery was fixed and [verified](Testing.md) for two successive attempts. EscapeCheck still handles enter and stay. HeroTarget now suppresses repeat notifications per journey. Historical escape counts below describe the original reproduction. Movement after death and retained history remain open.

## M1 findings superseding the static predictions below

[Runtime log](Testing.md) records exact counts and execution limits. [Tasks](Tasks.md) separates independent fixes. All paths below are under Assets/Scripts unless specified.

- **Two independent route failures.** Systems RouteManager.Awake:44 traverses the scene's Dungeon/Route/A through E. E has a connection with no destination. Recursion dereferences null at Dungeon/Route/RouteManager.cs:112. After LoadLevel, DungeonA's own RouteManager.Awake:47 reaches RenderRoutesWithRouteParents:174 with no MappingRouteRoot. Neither stopped the first scripted win.
- **Startup references.** Seven prop GUIDs in lightingImprove did not resolve. The two torchWall diagnostics reference a GUID that does resolve to Assets/Prefabs/Dungeons/torchWall.prefab. Investigate nested references before treating the asset as deleted. Book prop names alone do not prove the field book is broken.
- **Terminal events.** EscapeCheck handles enter and stay. HeroTarget.Escape checks death only. HeroEscaped accumulated 144 entries across the failure and retry boundary. Death emitted once, yet the hero moved from C to E after the clock stopped. No duplicated death observed.
- **Attempt boundaries.** Reset before load throws. Reset and Retry leave history and time intact. A running clock also crossed a level change. Rebuilding endpoints removed the wired solution on Reset. Retry with moved devices remains a manual check.
- **Output lifetime.** Old objects persisted during synchronous lookups. After destruction, EndTimer.Target compared Unity-null on both reset paths and subsequent levels. Repeated names and first-match selection are the likely mechanism. Managed targetName still allowed observed events. A guaranteed exception or broken delivery on every retry would overstate the evidence.
- **Dungeon progression.** DoorOpenBarrier starts using its renderer before Start initializes it. Errors occurred twice on D and once per E load. Door2 later changed F-G correctly, yet movement did not resume. Door1 on E changed its flag without changing C-D. The final bomb path remains closed under the tested toggle. See [four-level review](ProjectState.md).
- **Still unverified.** Whether frame rate changes the two-second solution, whether D1-G visually skips a segment, mouse-level playability, actual final victory handling, LevelBasic terminal exceptions and standalone behavior. No confirmed failure for these paths.

## Historical onboarding predictions

## Where current behavior conflicts with confirmed design

| Priority | Verified mismatch | Regression to watch |
|---|---|---|
| High | Retry replaces timers and outputs. WireConnection cleans up when endpoints disappear. | Preserving visible wire geometry alone could leave a disconnected circuit or duplicate listeners. Check position, endpoints and actual event count after repeated retries. |
| High | ReusableTimer ignores running starts. | A restart must supersede the previous deadline. Overlapping coroutines could emit twice, or the cooker animation could show the earlier deadline. Existing puzzle solutions may change. |
| High | HeroRunner2 stops after selecting no edge. | A temporarily blocked hero needs to remain distinguishable from a finished route or an invalid graph. Verify the hero stays at the junction and sleep does not produce a terminal event. |

## Design risks requiring evidence

- A timeline based only on SimulationEvents would omit intermediate signals and arrivals and mix clock origins. A plausible-looking comparison could teach incorrect timing.
- An early or missed detonation can be followed by other events. Agree on the point at which feedback becomes final before classifying failures.
- The design emphasizes reasoning over reflexes. Determine which controls are available during execution before accepting solutions that depend on live edits.
- Audio-first guidance needs pacing. Repeated escape notifications and missing tutorial signals could cause repetitive reactions or indefinite waits. Confirm with playtesting.
- The proposed monkey, battery, portal behavior and storybook are scope questions. Their absence alone is not a regression.

## Technical audit

Evidence is static or from Edit Mode. Consequences below are predictions to reproduce, not observed Play Mode exceptions.

## Potential blockers

| Evidence | Likely consequence and first check |
|---|---|
| LevelBasic is the only enabled build scene. Its LevelChecker YAML lacks simpleStartMenu and SimulationManager lacks tutorialEventHub. Both are dereferenced on outcome paths. | Build may start a different puzzle and throw on terminal events. Check both scenes independently. |
| DungeonA/DungeonDeco.prefab has an enabled RouteManager with A assigned and MappingRouteRoot null. Awake calls RenderRoutesWithRouteParents which iterates MappingRouteRoot.transform. | First load likely throws during preview initialization. Capture the first stack trace before attributing a failure to wiring. |
| DoorTarget.Awake calls DoorOpenBarrier.Toggle for configured doors. Its coroutine uses rend immediately. DoorOpenBarrier initializes rend in Start. | Door startup can fail before the visual is ready. Compare barrier appearance and logical state on D and E. |
| DungeonD uses D1-G. level1 2.asset supplies D1-D2 instead. Unmatched edge times become zero. | HeroRunner2 divides by zero on that branch, potentially skipping a segment. |
| DungeonE edges have blank IDs. Door1 tries C-D. C→D starts inactive and C→CA leads through CB, CC, CD, CE and back to B. D→E also starts inactive. | ToggleRoute cannot match C-D. Blank times resolve to the first matching blank record. Hero may loop indefinitely without reaching D. |
| Reset is active before initial load. Only ResetHero is inside the null guard. ResetAndLoadHero subsequently reads currLevelData.bombNode. | Reset before LoadLevel can throw. Check the initial UI before gameplay. |

## State and timing

- Load and retry call Destroy and then search descendants immediately. Old and new targets can coexist during binding. Inspect EndTimer.Target after the frame boundary. Missing matches leave an unassigned target that completed() dereferences. The loader also assumes paired arrays, valid components and sufficient output slots.
- level1.asset duplicates the level0 display name. Its second output sends DoorOpen to BombTarget. BombTarget ignores this and DoorTarget only handles DoorToggle. Output highlighting looks for HighLightable on EndTimer, absent on inspected output prefabs.
- ResetSimulation is called from manager Awake. Retry retains history and elapsed time. HeroTarget.ResetTarget does not clear isDead. Escape can repeat on trigger stay. KillHero does not stop movement. No terminal arbitration across heroes, explicit timeout or stalled-route failure found.
- A short trigger window, segment threshold, frame rounding and different clocks can shift results near junctions. The serialized explosionRadius field does not determine the live hit check. Preserve collider settings when comparing runs.
- Timer state persists differently across types. TesterTimer.Reset stops coroutines without clearing the handle. Completed timers can fire immediately on re-entry. Longer cycles lack a graph-wide guard. Avoid uncontrolled feedback tests in the working editor.
- The singleton must exist when targets subscribe. No matching unsubscribe found on scene event consumers. SimulationManager dispatches before updating flags. Verify repeated loads for stale references and duplicate notifications.
- RouteManager builds previews in Awake before later loader assignments. Changing startingJunction does not explicitly rebuild the preview. MapDrawer divides by coordinate ranges. Flat layouts and inactive branches need comparison against actual traversal.

## Presentation and maintenance

MapViewer uses legacy input under Input System settings. Tutorial event producers are sparse. Center and right art references look swapped by name. Rapid book navigation can overlap coroutines. Serialized content depends on enum order, exact target and junction strings, active children and asset GUIDs. Similar DungeonDeco filenames and mismatched script filenames increase editing risk. The locally added MCP Git branch and untracked lock state limit reproducibility across machines.
