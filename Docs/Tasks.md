# Review queue

## D05 · Coffee readability · approved

Simplify coffee's reference display; make command terminals distinguishable and correlate their hover with machine parts and recipe rows. Show busy/wait/send states and preserve failure explanations. Acceptance: inspect idle/hover/run/result/reset states, verify all four terminal bindings and repeated operations, preserve the D04 reference solution and dungeon transition. Record actual editor checks separately from physical pointer/human readability testing.

## Confirmed behavior awaiting implementation approval

The owner clarified these rules on 15 December 2026. See [acceptance scenarios](Testing.md) for proposed verification. None of the following changes was implemented in this documentation pass.

| Work item | Acceptance boundary |
|---|---|
| Retry | Keep all wires and device positions. Reset simulation state, including pending actions and presentation. |
| Rice cooker | A new activation while running restarts the full duration. The old deadline cannot fire. |
| Blocked hero | Wait at the blocked junction, then play a sleeping animation there. |

## Open design questions

- Should Reset have the same effect as Retry, or should it clear the player's arrangement? Which edits are allowed during execution?
- How long before sleep, and how should opening a path affect a waiting or sleeping hero? How should a permanent dead end be handled?
- How should simultaneous signals, paused cooker activation and repeated candle activation behave?
- When should an attempt be declared unsuccessful, and how should early, late, misplaced and absent detonations be explained?
- Which information belongs on the CRT, in the field book or on a possible timeline? Which events warrant spoken reactions?

## Scope for later review

The proposed progression starts with basic timing, adds dungeon manipulation and ends with interacting devices. Review existing puzzles before commissioning the planned count. Treat the mechanical monkey, battery, teleporter rules and storybook presentation as separate scope decisions. Optional mysteries and developer tools such as known-solution replay remain exploratory. See [the brief](GameDesignDocument.md) §§9–15.

## M1 confirmed issues and implementation status

Use [Testing](Testing.md) for invocation details and [ProjectState](ProjectState.md) for paths. All cases use Assets/Scenes/lightingImprove.unity. A, B, D and E refer to dungeon folders in loader order. Script paths are indexed in [Architecture](Architecture.md). Severity describes impact. P0 is baseline priority, P1 follows and P2 covers supporting assets. Resolve [design dependencies](Decisions.md) before content edits.

M1-01 is implemented and verified in Play Mode. Remaining items are proposals awaiting review.

### M1-01 · Escape repeats · High severity · P0 · Verified

- **Reproduce** — A, Start unwired, watch E.
- **Expected** — One loss per attempt.
- **Observed** — 144 HeroEscaped records by the following Start.
- **Scope** — EscapeCheck, HeroTarget, SimulationManager.
- **Implemented** — HeroTarget latches escape before event dispatch and clears the latch on journey start or target reset. EscapeCheck retains enter and stay detection without repetitive debug logs. See [verification](Testing.md).
- **Risk** — Suppressing the next attempt or other heroes.
- **Acceptance** — One escape, one menu reaction, no further entries while stationary.
- **Verify** — Wait at E, Retry and lose again. Count each run separately.

### M1-02 · Scene route preview crashes · High severity · P0

- **Reproduce** — Enter play before loading.
- **Expected** — Preview traversal terminates safely.
- **Observed** — NullReferenceException at RouteManager.cs:112.
- **Scope** — RouteManager, Dungeon/Route/E in scene.
- **Approach** — Verify E is terminal before correcting its empty transition. Keep invalid-edge diagnostics.
- **Risk** — Silently hiding a real missing branch.
- **Acceptance** — No startup route exception and valid branches retained.
- **Verify** — Fresh play and compare route endpoints.

### M1-03 · Reset before selection throws · High severity · P0

- **Reproduce** — Click Reset before LoadLevel.
- **Expected** — Safe idle state.
- **Observed** — NullReferenceException at levelLoader.cs:45.
- **Scope** — LevelLoader.ResetAndLoadHero, Reset button.
- **Approach** — Guard the entire pre-load path or disable until ready.
- **Risk** — Preventing valid retries.
- **Acceptance** — Repeated pre-load resets leave index −1 and first load works.
- **Verify** — Reset twice, then load A and win.

### M1-04 · DungeonA preview lacks a root · High severity · P0

- **Reproduce** — Load A.
- **Expected** — Valid route display initialization.
- **Observed** — UnassignedReferenceException at RouteManager.cs:174.
- **Scope** — DungeonA/DungeonDeco.prefab, RouteManager.
- **Approach** — Confirm preview ownership, then assign the proper root or skip redundant rendering.
- **Risk** — Duplicate previews or clearing unrelated children.
- **Acceptance** — No unassigned root or duplicate route rendering.
- **Verify** — Load A twice in separate runs and compare preview and win.

### M1-05 · Outputs retain destroyed targets · High severity · P0

- **Reproduce** — Reset A, Retry after loss, or advance A→B. Wait two frames.
- **Expected** — Each output references a live target from the current generation.
- **Observed** — Unity-null targets despite some successful managed event delivery.
- **Scope** — LevelLoader.InstantiateOutput, InstantiateBomb, EndTimer, EndParent.
- **Approach** — Resolve against newly spawned bomb and current dungeon targets only.
- **Risk** — Duplicate names, missed doors, stale listeners.
- **Acceptance** — Every configured output matches a live intended object after destruction.
- **Verify** — Inspect object identity after Reset, Retry and all four loads. Fire each output once.

### M1-06 · Clock and history cross attempts · High severity · P1

- **Reproduce** — Reset after win, Retry after loss, load E during D run.
- **Expected** — Each new attempt starts idle with zero elapsed and clean history.
- **Observed** — 2.003828 and 5.428679 retained. Clock ran through D→E.
- **Scope** — LevelLoader, SimulationManager.ResetSimulation.
- **Approach** — Use existing reset at attempt boundaries and check pending callbacks.
- **Risk** — Late previous-run events or lost results before review.
- **Acceptance** — Zero elapsed, idle and empty history until Start. No old events leak.
- **Verify** — Repeat all three transitions and sample after frames.

### M1-07 · Runner moves after death · Medium severity · P1

- **Reproduce** — Win A and wait for E.
- **Expected** — A dead hero ceases route traversal.
- **Observed** — Runner remained active at C and reached E.
- **Scope** — HeroTarget.KillHero, HeroRunner2, Mage.prefab.
- **Approach** — Stop traversal at death without restarting the journey.
- **Risk** — Changing collision order or final pose.
- **Acceptance** — Death once and no subsequent junction advance.
- **Verify** — Compare position and junction at death and three seconds later.

### M1-08 · Barrier initialization order · High severity · P1

- **Reproduce** — Load D then E.
- **Expected** — Initial barrier matches configured door state.
- **Observed** — Rotate throws at DoorOpenBarrier.cs:37 twice on D and once on E.
- **Scope** — DoorTarget.Awake, DoorOpenBarrier.Start, Door.prefab.
- **Approach** — Ensure renderer and original material values are ready before first Toggle.
- **Risk** — Reversed visual state or shared material changes.
- **Acceptance** — No exceptions and barrier matches edge at load and after toggles.
- **Verify** — Observe initial state, two toggles and reset on both prefabs.

### M1-09 · Blocked route never rechecked · High severity · P1

- **Reproduce** — Start D unwired, wait at F, fire Door2 output.
- **Expected** — An available path can release a waiting hero.
- **Observed** — F-G active, runner still stopped at F.
- **Scope** — HeroRunner2, RouteManager, DoorTarget, DungeonD/DungeonDeco4.prefab.
- **Approach** — Recheck eligible exits while blocked after confirming wake timing. Defer sleep animation.
- **Risk** — Restarting terminal heroes or switching mid-edge.
- **Acceptance** — Stay at F while closed, then traverse once under approved release rule.
- **Verify** — Compare late and early Door2 toggles and terminal E on A.

### M1-10 · Unsupported second output · Medium severity · P1

- **Reproduce** — Load B and trigger second EndTimer.
- **Expected** — Output type accepted by an intended receiver.
- **Observed** — DoorOpen addressed to BombTarget, no door handler.
- **Scope** — level1.asset, DungeonB/DungeonDeco2.prefab, BombTarget, DoorTarget.
- **Approach** — Request intended action before correcting that slot.
- **Risk** — Changing puzzle inventory or solution.
- **Acceptance** — Approved receiver handles that event once.
- **Verify** — Inspect target and handler, then activate both slots separately.

### M1-11 · D1-G duration unmatched · High severity · P1

- **Reproduce** — Load D, inspect D1 outgoing edge and routeTimes.
- **Expected** — Authored transition has an explicit matching duration.
- **Observed** — D1-G resolves to 0 with D1-D2 supplied.
- **Scope** — level1 2.asset, DungeonD/DungeonDeco4.prefab, DungeonRoot.
- **Approach** — Confirm topology and duration before aligning keys.
- **Risk** — Changing branch arrival timing.
- **Acceptance** — Approved transition resolves explicitly with no accidental fallback.
- **Verify** — Compare loaded edge to approved data and trace Door1 branch.

### M1-12 · DungeonE cannot open bomb path · Critical severity · P0

- **Reproduce** — Load E, trigger Door1 and inspect C.
- **Expected** — Door state controls matching edge.
- **Observed** — All IDs blank, C-D inactive even with Door1 open.
- **Scope** — level1 3.asset, DungeonE/DungeonDeco5.prefab, Junction, DoorTarget.
- **Approach** — Obtain approved IDs, timings and D→E policy before reconciling graph and data.
- **Risk** — Changing loop timing or bypassing intended gate.
- **Acceptance** — Every edge maps intentionally, C-D toggles and approved bomb and exit paths are demonstrable.
- **Verify** — Inspect IDs then run closed and open branches, check D and E.

### M1-13 · Missing scene prefab instances · Medium severity · P2

- **Reproduce** — Enter play and inspect scene-open diagnostics.
- **Expected** — Scene instances resolve.
- **Observed** — Seven unresolved GUIDs plus two torchWall instance diagnostics.
- **Scope** — lightingImprove.unity, torchWall.prefab and props listed in Testing.
- **Approach** — Trace source GUIDs and nested overrides. Seek approval before restoring or retiring props.
- **Risk** — Broken overrides or removal of book content.
- **Acceptance** — No missing-instance diagnostics and retained intended props.
- **Verify** — Reopen scene, compare hierarchy and Console before and after play.

## Separate design and verification queue

[Decisions](Decisions.md) tracks scene approval, unresolved endings, timing and control rules. M1-10 through M1-12 describe verified configuration mismatches. Their fixes depend on design approval. Wire and position preservation on Retry needs the moved-device check before scoping a fix. The final loader reload is observed behavior with no approved ending.

**Optional technical improvements** include an asset consistency check, a recorded known solution and automated regression coverage. None is required to reproduce the bugs or authorized as part of M1.

## UI2 scene usability - authorized 29 December 2026

Owner requested UI2 artwork, editor-authored CRT hierarchy, compact controls and hover pointers. Subsequent owner feedback stopped visual iteration and prioritized functionality. Scene placement, shared button states and the pointer controller are implemented; visual approval remains outstanding. See [change record](UI2Changes.md). Puzzle rules, timings and build settings were outside scope.

## Coffee vertical slice · authorized 31 December 2026

Implement D04: an interchangeable, editor-authored machine prefab, generic ordered/timed recipe asset, existing EndTimer operation terminals, and one complete coffee sample between dungeon orders. Acceptance: the six-step recipe runs through actual timer wires; wrong order, busy input and missing input give readable failures; Retry resets coffee; subsequent dungeon loads and the original first-dungeon success/loss continue working. Document authoring, actual verification and unverified pointer/build behavior. Preserve existing dungeon assets and build settings.

**Status 31 December 2026:** implemented and verified in Play Mode for the coffee slice; see [machine.md §15](machine.md#15-delivered-coffee-slice--31-december-2026) for authoring steps, actual results and unverified physical-pointer/build/later-puzzle items. Marble and the broad scheduler roadmap remain proposals.
