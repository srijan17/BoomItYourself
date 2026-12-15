# Working with this checkout

## Reconcile a design change

1. Read the relevant section of [the brief](GameDesignDocument.md) and the dated decisions in [GameDesign.md](GameDesign.md). Preserve the original wording of the design source unless asked to revise it.
2. State the player-visible rule in concrete terms. For example, a second activation should move the running cooker's deadline. Trace the configured prefab, component, guard, event and renderer before describing what happens today.
3. Record intended and observed behavior side by side in [GameplaySystems.md](GameplaySystems.md). Update [ProjectState.md](ProjectState.md) and [Tasks.md](Tasks.md) when scope or confidence changes. Distinguish confirmed intent from an approved coding task.
4. For a puzzle review, record the supplied inventory, route options, travel times, hypothesis, outcome and retry experience. Allow alternate valid solutions. Record unintended shortcuts separately from creative solutions.
5. For narrative review, keep Evil Inc. terminology consistent, the wizard unnamed and the assistant in-world. Ask a human playtester whether the feedback was useful, the interruption justified and the joke effective.

## Checkout and inspection

1. Record git status -sb, git log -1 --oneline and git diff -- Packages/manifest.json. Preserve pre-existing changes. Distinguish tracked Test player output from actual test sources.
2. Match ProjectSettings/ProjectVersion.txt. Check [Unity setup](UnitySetup.md) before choosing a scene. Verify MCP instance, editor state, active scene and dirty flag before inspection. Keep unsaved editor work intact.
3. Follow a button from its persistent target and method through [gameplay](GameplaySystems.md). Check class and path in [architecture](Architecture.md). Resolve prefab GUIDs, overrides, enabled flags and runtime lookups. An empty TimerPort.timer can be intentional because Awake resolves the parent.
4. For level reviews compare the ordered list, hero/start pairs, bomb junction, edge IDs and durations, target names and event types, timer definitions and spawn capacity. Check the nested dungeon folder rather than relying on the prefab basename.
5. Separate compile evidence from play evidence. Capture scene, level index, input sequence, first error, outcome and retry behavior using [Testing](Testing.md). Review Git status and diff afterward. Keep generated outputs outside Assets.
6. Submit findings with uncertainties. The current audit stops at review. Proposed changes are listed in [Tasks](Tasks.md).
