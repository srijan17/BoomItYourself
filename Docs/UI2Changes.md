# UI2 usability change record — 29 December 2026

Authorized by the owner's UI request and later instruction to finish functionality and stop visual iteration. Baseline: revision 5c5b900, Unity 6000.5.6f1, lightingImprove active, clean in Edit Mode. Opening remains the build entry. Existing modified scripts, scene, HUD prefab, documentation and untracked artwork were preserved.

## Edited in this pass

- Assets/Scenes/lightingImprove.unity: scene-owned CRT controls and reference monitor; transport, Menu and Field Notes within the TV hierarchy; map canvas placed at its reference mount in Edit Mode; shared UI2 button states; pointer controller with assigned camera and cursor texture. HUD scene instance unpacked, retaining authored values rather than its prefab connection. Existing prefab sources were not rewritten. Legacy decoration retained inactive.
- Assets/UI/UIElements.png and metadata, plus Assets/UI.meta: copy of supplied UIElements sheet, imported into named sprite slices.
- Assets/UI/PointerHand.png and metadata: small hand cursor asset, generated once in Edit Mode.
- Assets/Scripts/TestScripts/WorkbenchPointer.cs and metadata: cursor selection for enabled UI controls and workbench interaction components, with default-cursor restoration.
- Assets/Scripts/TestScripts/WorkbenchHud.cs: removed runtime MountStation layout method.
- Assets/Scripts/TestScripts/SimpleStartMenu.cs: removed runtime mount call; retained existing button bindings and gameplay flow.
- Assets/Scripts/Book/WorkbenchReferences.cs: removed runtime map reparenting and transform resets; retained tab/book behaviors.
- Docs/UIHierarchy.md, Docs/Tasks.md and this file: hierarchy, authorization, edit list and verification.

Other dirty files shown by Git were present before this pass. No dependency upgrades, build setting changes, puzzle data or timings were introduced.

## Actual verification

C# compiled in the live Editor; Console contained existing obsolete API and nullable-context warnings. Baseline Console also contained Unity account/AI subscription diagnostics. Final runtime Console sample contained route/timer logs without exceptions.

Integrated lightingImprove Play Mode: Skip invoked directly reached index 0. EventSystem raycasts at Run, Reset, Menu, Field Notes and Logs each hit the intended button. Direct button callback invocation verified Logs/Map selection, Field Notes open/close and Menu/Resume. Scripted EventSystem pointer-click dispatch on Run produced one StartSimulation record; dispatch on Reset restored idle and zero history. A later check after deferred destruction found one EndTimer with a live target. The scene contains one pointer controller.

These are scripted checks, not physical mouse input. Cursor appearance, hover transitions, scrolling, device picking, full win/loss/Retry/progression flows, other resolutions and a player build were not verified in this pass. No automated test cases were added or run. Logs intentionally retains its existing offline placeholder rather than implementing an event history feature.

Play Mode stopped. Scene saved. Git diff reviewed; diff-check reports Unity YAML trailing spaces, including pre-existing HUD prefab changes. Current styling is not approved: the owner rejected the visual direction and requested functional completion. Further aesthetic work is deferred.

## Unified station framing follow-up

Owner reauthorized visual work to combine the security CRT and computing display into one unit. The supplied sheet is in conceptArt/UI2 (no conceptArt/u2 folder exists). The prior imported frame had zero slicing borders, which stretched the full heavy surround across the footage. Added Assets/UI/StationFrame.asset and its metadata: a persistent sprite referencing the unchanged UIElements texture, with explicit slicing borders. The scene uses a hollow nine-sliced outer frame, a shared control rail, a narrow divider and lower chassis. Map and Logs share a 279-unit display height aligned to the CRT aperture. The old independent side bezel is inactive. All framing is authored in Edit Mode under TV / CRT controls.

This follow-up changes lightingImprove, adds StationFrame.asset and metadata, and updates this record plus UIHierarchy.md and UnifiedStation.png. No scripts or gameplay rules changed. Inspected the integrated Game view after directly skipping training; the frame no longer covers footage. EventSystem raycasts hit Run, Reset, Menu, Field Notes and Logs. Callback checks passed Map/Logs, Field Notes open/close and pause/resume. Physical input and alternate resolutions remain unverified. Play Mode stopped and scene saved.

[Unified station preview](UnifiedStation.png)
