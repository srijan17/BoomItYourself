# Boom It Yourself

## Implementation and verification

1. Read [Decisions](Docs/Decisions.md) and select an approved [task](Docs/Tasks.md). Confirm its scope, expected behavior and acceptance checks. Preserve existing changes. M1 authorizes investigation and documentation only.
2. Record Git status, revision, Unity version, active scene, dirty state and Console baseline. Use lightingImprove for the integrated reproduction. Opening is the build entry. Obtain explicit approval before changing build settings, timings or intended puzzle solutions.
3. Reproduce before editing. For an approved fix, change only the relevant code or serialized data. Keep asset GUIDs, Unity and package versions stable. Avoid saving unrelated scene changes.
4. Verify compilation, repeat the original reproduction, then exercise adjacent success, failure, Retry and progression paths in [Testing](Docs/Testing.md). Record event counts and inspect bindings after deferred destruction. Distinguish direct method calls from real pointer input.
5. Stop Play Mode, check scene state and Git diff, document remaining risks and report actual results. Keep unresolved design questions separate from bug fixes.

## Editor-first authoring

Prefer editable scene objects and prefab instances for static content. Place them in the scene hierarchy before Play Mode, including UI, menus, frames, buttons, labels, tutorial pages and effects that start hidden. Keep layout, styling, text and references editable in the Inspector. Preserve scene overrides.

Use scripts to bind behavior, switch visibility and update live values. Reserve runtime generation for content that depends on play, such as player-drawn wires and level-specific map routes. When moving content, document its hierarchy path, prefab source, initial visibility and any remaining runtime generation.

## Design authority

Read [the original design document](Docs/GameDesignDocument.md) for lore, tone and intended play. [Game design](Docs/GameDesign.md) records subsequent owner decisions. [Gameplay systems](Docs/GameplaySystems.md) describes the inspected implementation. When these differ, preserve the difference in documentation and seek approval before changing behavior.

- The Evil Inc. intern solves handcrafted work orders using supplied machines and predefined dungeon routes. Keep experimentation easy, outcomes predictable and the physical workbench readable.
- Confirmed targets include retaining wires and positions on Retry, restarting a running rice cooker on activation, and waiting followed by sleep when blocked. Treat these as pending implementation.
- Label historical concepts and optional ideas explicitly. A feature list does not authorize implementation. Preserve functioning systems and seek human playtesting for puzzle quality, pacing, humour and readability.

## Repository baseline

Start with [Project state](Docs/ProjectState.md), [architecture](Docs/Architecture.md) and [workflow](Docs/Workflow.md). The onboarding baseline is commit 08f3d14. Check Git status before work and preserve unrelated edits, including local package changes.

- Unity 6000.5.6f1. Check the actual active scene and build list. Opening loads lightingImprove. LevelBasic remains on disk for comparison.
- Trace serialized UnityEvents, prefab overrides, active flags and script subscriptions before changing gameplay. Names and filenames differ in several places. Keep .meta identities intact.
- PlayerInput.cs is generated. Check Assets/PlayerInput.inputactions and Workbench bindings when tracing input.
- For verification, use [Testing](Docs/Testing.md). Report compilation, test discovery, actual runs and unverified behavior separately.
- [Tasks](Docs/Tasks.md) lists proposals awaiting review. The onboarding assignment ends with documentation. It does not authorize implementing fixes, changing scenes or upgrading dependencies.
