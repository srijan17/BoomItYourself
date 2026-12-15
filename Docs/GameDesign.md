# Boom It Yourself · Game design and current puzzles

## Creative brief

[The original game design document](GameDesignDocument.md) describes the intended experience. The owner clarified three rules on 15 December 2026. The implementation snapshot below remains separate.

BIY began with the GMTK Game Jam 2026 theme COUNTDOWN. The commercial goal is a single-player game of roughly 30–40 handcrafted puzzles in 2–3 hours. Four configured level assets were audited. Their presence says nothing about how many puzzles are finished or solvable.

### An intern at Evil Incorporated

Evil Inc. has turned fantasy villainy into routine office work. The eager, expendable new intern gets a dungeon surveillance desk, a supply of questionable household machines and a work order to dispose of an invading adventurer. The demanding wizard delegates the danger and skimps on equipment. The wizard's name is undecided. Dr. Dastardly and Lord Malachar are earlier suggestions.

The hero should be determined, occasionally oblivious and predictable enough to plan around. The intern influences the route indirectly. The assistant is an expressive magical eye on the CRT, a competent and weary representative of corporate HR. She treats the assignment as ordinary work. Keep her remarks dry, concise and in-world. A complicated success earning a perfunctory acknowledgment fits the tone. Her commentary should leave room to experiment.

### What the player does

Inspect the dungeon and machines, estimate arrival times, wire a hypothesis, run it, watch the consequences and revise. Each work order fixes the inventory, device parameters, routes, entry points and relevant mechanisms. Players may rearrange supplied devices and influence route availability. Free purchasing, drawing dungeon paths, direct combat and procedural puzzle generation fall outside the design.

Success should follow from coordinating the hero's location and detonation. Different valid solutions are welcome. Players should be able to distinguish early, late, misplaced and absent detonations from what they see and hear. These are desired explanations, not four verified outcome codes.

## Owner decisions · 15 December 2026

| Situation | Confirmed intended rule | Still open |
|---|---|---|
| Retry the same puzzle | Keep wires and device positions. Reset the simulation. | Whether the separate Reset control should have identical behavior. |
| Activate a running rice cooker | Restart the full countdown from the latest activation. | How an activation while paused should behave. |
| Hero reaches a blocked junction | Wait there. After a delay, play a sleeping animation at that location. | Sleep delay, wake cue and timing when a path opens. |

These rules take precedence over earlier tentative descriptions for design discussions. See [current behavior](GameplaySystems.md) and [proposed checks](Testing.md).

## Proposed player progression

1. **Learn the Machines.** A short storybook orientation introduces the employer and assignment. Show the workshop, CRT, hero and bomb. Let the player try a candle, connect blue output to red input, remove a wire, start the run and observe a first success. Then introduce blueprint travel times, combined delays and branching signals.
2. **The Dungeon Fights Back.** Doors and alternate paths change arrival time. Waiting and possible teleporters expand the puzzle beyond timer arithmetic.
3. **Systemic Complexity.** Combine conditional gates and retriggering with possible periodic signals and accumulation. Later puzzles should reward reuse of familiar rules.

This sequence is provisional. Environmental clues, side puzzles, secrets and alternate objectives are exploratory. The immediate focus is a compact, polished puzzle loop.

## Presentation goals

Use a warm, slightly grimy, low-poly workshop with improvised appliances, skulls, candles and absurd props. The CRT must keep doors, route choices, hero and bomb legible during effects. Distinct activation sounds, motion and light should make a running contraption easy to follow. Give success recognizable feedback and failure a useful explanation.

The Wizard's Field Book should collect blueprints, travel times, node rules, clues and lore. Frequently needed facts should remain easy to recall without repeatedly flipping pages. A proposed timeline board would help compare expected and actual events without revealing a solution.

## Audited rules and controls

**Inferred objective.** Wire the workbench so a blast overlaps the moving hero before escape. Timing and branch selection determine overlap. The inspected outcome listener treats hero death as victory and escape as failure. No score, target-time comparison or all-heroes check was found.

**Verified controls in lightingImprove.** LoadLevel advances the level list. Workbench primary clicks select and finish connections or pick up and place movable devices. Secondary cancels or removes a destructible wire. Scroll moves between TV and table views. Start triggers BeginTimer. Reset and Retry rebuild the current setup. NextLevel advances. UI visibility varies with scene state.

## Configured sequence

Assets/Levels files in loader order. Dungeon paths are relative to Assets/Prefabs/Dungeons. Every entry uses Assets/Prefabs/DungeonHeros/Mage.prefab starting at A. Durations are seconds.

| File | Internal name and dungeon prefab | Bomb | Timers in order | Output events | targetTime |
|---|---|---|---|---|---|
| level0.asset | level0 · DungeonA/DungeonDeco.prefab | C | Candle 2, 2, 1 | Explode BombTarget | 5 |
| level1.asset | level0 · DungeonB/DungeonDeco2.prefab | C | Candle 2, cooker 2, 2 | Explode BombTarget, DoorOpen BombTarget | 6 |
| level1 2.asset | level2 · DungeonD/DungeonDeco4.prefab | G | Candle 2, gate 2, cooker 2, candle 2 | Explode BombTarget, DoorToggle Door2 then Door1 in slot order | 6 |
| level1 3.asset | level3 · DungeonE/DungeonDeco5.prefab | D | Gate 1, music box 2, cooker 3, 2 | Explode BombTarget, DoorToggle Door1 | 6 |

Slot order defines placement. Wire events determine firing order. For the first puzzle A–B–C has two one-second edges, so a two-second candle is a useful test hypothesis. Collision timing, initialization and frame boundaries still need play verification. The final dungeon appears intended to offer a loop and a gated exit. Its serialized route IDs prevent the expected match. See [risks](TechnicalDebt.md).
