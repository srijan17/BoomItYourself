# Onboarding report · 15 December 2026

## M1 baseline · e64cf1c

Started clean on ai-branch with Unity 6000.5.6f1. [Decision D01](Decisions.md) recommends Assets/Scenes/lightingImprove.unity for integrated gameplay. Approval is pending. The project remains playable through a scripted first win with significant reset, routing and progression defects. No production asset, script, package or build-setting edits were made.

| Inspected in Edit Mode | LevelBasic | lightingImprove |
|---|---|---|
| Active setup | Preplaced BombTarget, Rogue_Hooded HeroTarget, two HeroRunner2 components, SimpleTimer, BeginTimer and EndTimer | BeginTimer active. Loader at −1 with no current asset, five timer and three output slots. LoadLevel, Reset and Start active. |
| Wiring | Systems WireManager, TableCam, WirePrefab, InteractionPlane, Systems audio, no pulse prefab | Same references. Runtime creation and removal verified through methods. |
| Simulation and outcome | SimulationManager without tutorial hub. Enabled LevelChecker without simpleStartMenu. No LevelLoader or SimpleStartMenu found. | Systems SimulationManager links TutorialDirector. LevelChecker disabled but assigned. SimpleStartMenu present. Both outcome button states observed in play. |
| CRT and routes | DungeonCam targets CRT, TableCam, RouteManager with duration text and RouteRender | Same camera targets and RouteRender. Scroll-driven CameraMover. Duration text empty. Route preview throws on startup. |
| Guidance | No equivalent tutorial director, map drawer or book control found | TutorialDirector, reaction router, MapDrawer and BookShowHide present. BookToggle and MapViewer inactive. |
| Build | Only enabled scene in ProjectSettings/EditorBuildSettings.asset | Absent from build list. |

LevelBasic was inspected in a temporary preview scene, including ancestor active flags and serialized references. Only lightingImprove was run. See [Play Mode record](Testing.md) for interaction limits and [backlog](Tasks.md) for confirmed faults.

## Four-level review

Loader order under Assets/Levels. Dungeon paths are relative to Assets/Prefabs/Dungeons. The following paths combine runtime edge inspection and nearest EscapeCheck location. They are candidate paths, not validated solutions. Each level starts Mage at A. All configured timer prefab references resolved. All output names have matching intended objects, but some runtime bindings became stale.

| Index and asset | Observed graph, bomb and exit | Configuration finding |
|---|---|---|
| 0 · level0.asset · DungeonA/DungeonDeco | A→B→C (bomb)→D→E (exit), one second per edge | Explode → BombTarget. Both death and escape reached. Prefab RouteManager lacks MappingRouteRoot. |
| 1 · level1.asset · DungeonB/DungeonDeco2 | A→B→C (bomb)→D→E→F→G (exit), one second each | Internal name repeats level0. Explode and DoorOpen both name BombTarget. No DoorTarget found. DoorOpen was logged without a matching handler. |
| 2 · level1 2.asset · DungeonD/DungeonDeco4 | A→B→B1→E→F, then Door2 permits G (bomb)→H (exit). Door1 permits B→C→D→D1→G. | Explode plus DoorToggle for Door2 and Door1. D1-G receives 0 because data specifies D1-D2. Both doors start closed. F remained blocked after a late toggle. |
| 3 · level1 3.asset · DungeonE/DungeonDeco5 | A→B→C→CA→CB→CC→CD→CE→B. C→D (bomb) and D→E (exit) inactive. | Explode plus DoorToggle for Door1. All edge IDs blank. Each resolved to 1 from the first matching blank timing row. Door1 uses C-D and cannot change that edge. Loading again recreated index 3. |

No durations, routes, intended alternate solutions or campaign ending were chosen. Historical audit notes below predate this run.

## Design reconciliation

[GameDesignDocument.md](GameDesignDocument.md) is the creative brief. [GameDesign.md](GameDesign.md) records owner clarifications. The earlier technical audit remains the evidence for current behavior. This documentation pass also rechecked the cooker guard, route arrival logic, simulation flag usage, tutorial signal calls and assistant animation assets.

| Status | Scope |
|---|---|
| Implemented in inspected code | Authored inventory, directional wiring, timed nodes, map projection, route selection, door toggles, collision-based outcomes and CRT rendering. |
| Partial | Retry, running cooker retrigger, blocked traversal, outcome explanation, assistant reactions and field book. See [mechanical differences](GameplaySystems.md). |
| Confirmed design, pending implementation | Retain wires and positions on retry, restart an active cooker, wait and eventually sleep at a blocked junction. |
| Planned or proposed | Storybook orientation, richer reference content, timeline board, teleportation, mechanical monkey and battery. No release commitment inferred. |
| Experimental | Environmental mysteries, optional puzzles, distributed clues and additional objectives. |
| Historical or undecided | Wizard name candidates, green connector conventions, extra logic devices and execution editing rules. No system was declared obsolete solely because it was inactive. |

## Original repository snapshot

Initial Git status on ai-branch tracking origin/ai-branch at 08f3d14 showed one modified file. Packages/manifest.json already added Coplay Unity MCP from Git main. No existing root AGENTS.md or Docs directory was present.

**Verified** means inspected source, serialized data, Unity MCP editor objects or compiler output. **Inferred** describes expected play behavior from that evidence. **Partial** means code or assets exist with an integration gap. **Missing** means no implementation located in the audited first-party sources and assets. Recommendations are proposals.

## Readiness

| Area | Evidence and limits |
|---|---|
| Level selection | Implemented button-driven loader and four LevelData assets in lightingImprove. Enabled build scene lacks this loader. |
| Wiring and timers | Implemented event binding, movement, removal and four timed variants. No play verification of repeat firing or feedback cycles. |
| Dungeon | Directed traversal, door toggles, collision-based death and escape implemented. Broken ID matches in two levels. No distinct teleporter action found. |
| Outcome and reset | Partial. Menu reacts to individual events. Retry reconstructs objects without clearing simulation history. |
| Presentation | CRT render path, map drawing, page flips and assistant sequences present. Book control inactive in inspected hierarchy. No playable event timeline found. |
| Verification | Onboarding compiled both local assemblies with cached editor settings. M1 subsequently exercised Play Mode. No individual automated cases discovered, player build or scene save performed. |

The most complete integration appears to be lightingImprove. Which scene should ship remains unresolved. See [setup](UnitySetup.md), [design](GameDesign.md), [architecture](Architecture.md), [gameplay](GameplaySystems.md), [risks](TechnicalDebt.md), [verification](Testing.md) and [review queue](Tasks.md).
