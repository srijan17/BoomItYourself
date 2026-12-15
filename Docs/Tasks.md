# Review queue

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

## Technical priorities

All items are proposals. No implementation has started.

1. **Choose the intended entry scene.** Compare LevelBasic and lightingImprove with the owner. Record expected startup, progression and final-level behavior.
2. **Reproduce initialization failures.** Capture first-load, pre-load Reset, barrier startup and terminal event stack traces. Document the first failing reference for each case.
3. **Confirm puzzle data.** Resolve the intended level1 second output, DungeonD D1-G duration and DungeonE route IDs, loop exit and door behavior. Require a demonstrated path to an outcome for each level.
4. **Check retry and outcome handling.** Compare two retries with the retained layout against a fresh run using the same solution. Investigate repeated escape, death and time targets.
5. **Check timer semantics.** Compare the current cooker guard against the confirmed restart rule. Review feedback loops, pause behavior and the simulation clock using the [test matrix](Testing.md).
6. **Clarify presentation scope.** Confirm whether portals, blueprint content, event timeline, tutorial triggers and map controls are intended for this milestone. Verify the CRT material and book controls in the chosen scene.
7. **Plan regression coverage.** Prioritize level asset validation and Play Mode checks for load, wiring, outcome and retry. Review package reproducibility separately.
