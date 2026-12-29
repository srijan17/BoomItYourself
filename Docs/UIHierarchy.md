# Editing the workbench UI

Open **Assets/Scenes/lightingImprove.unity** and leave Play Mode off. The three roots below are saved prefab instances. Edit the scene instance for a local override, or open its prefab for a shared change. Use the GameObject checkbox at the top of the Inspector to preview hidden groups. Enable their parents too. Restore the checkboxes after previewing.

## WorkbenchHUD

Source [WorkbenchHUD.prefab](../Assets/Resources/WorkbenchHUD.prefab). The instance is a scene root referenced by **Systems → Simple Start Menu → Hud**. The HUD used to be cloned on startup. The paths below are relative to this root.

| Hierarchy path | What moved or changed | Edit Mode default |
|---|---|---|
| Game frame, Left margin, Right margin, Top margin, Bottom margin | 1280 × 720 content and masks for other aspect ratios | On |
| Game frame / Brass edge | Border, corner details and tacks | On |
| Game frame / Workbench | Console, Work order, Level, run, reset and LEVELS. The LEVELS button used to be built in code. The retired Safety memo remains hidden. | On |
| Game frame / Reference tabs | Book tab, Map tab, Department banner, Lantern and Pinned brief | On |
| Game frame / Level picker / Orders | Shade, parchment, heading, LEVEL 01–04 and CLOSE. These were all created by script. | Level picker off |
| Game frame / Reference desk | Reference backdrop and closeButton | Off |
| Game frame / Reference desk / Dungeon plan | Map frame, survey number, title, paper, legend, stamp and Route mount | Off |
| Game frame / Reference desk / Dungeon plan / Route mount / MapDrawer | Existing drawing canvas, now mounted in the scene. Its old backing and sample skull remain under the inactive mapROot. | Under hidden map |
| Game frame / Result / Report | Order, headline, message, seal, Approved, Rejected, retry and next | Result off, success layout selected |

To preview the map, enable **Reference desk** and **Dungeon plan**. Place custom map decoration alongside **Route mount**. MapDrawer clears its children when it redraws. For more work orders, duplicate a choice in Orders, edit its label, lay it out and append its Button to **Workbench Hud → Choices** in loader order. The serialized array determines the selection index.

## CRT orientation

Source [Orientation.prefab](../Assets/Prefabs/Orientation.prefab). Find **PlayerLair / WorkBench / TV / AssistantUI / Canvas / Orientation**. TutorialDirector references its FirstAssignmentTraining component.

- **HR training tape** starts off. It contains the background, Scanlines, heading, REC indicator, rules, Presenter, Skip training, Welcome and Controls. Switch between Welcome and Controls to edit each page and Continue button. Welcome is shown when orientation begins.
- **Live captions** starts off. Enable one of Move, Connect, Finish circuit, Run or Complete. Each has a task and hint. Skip is shared and hidden at completion.
- **AssistantRoot / Assistant** is a sibling branch under the same Canvas. Its initial position, size and aspect settings are now authored in the scene. The eyes still react and move during play.

## FieldBookStage

[FieldBookStage.prefab](../Assets/Prefabs/Book/FieldBookStage.prefab) owns the book in lightingImprove. Under **FieldBookStage / Book / Pages**, duplicate a page with PageAnimate, change the illustrated material on its child and drag the page into reading order. Hidden pages count too. The first and last backing sheets have no PageAnimate. BookAnimator on Pages shows the camera, display and previous/next bindings. No separate list or lesson text is required.

**FieldBookStage / Book display / Frame** contains the render texture, ribbon, bindings and arrow buttons. Book display starts hidden and Field book camera starts disabled. Enable both to preview, then restore both. The model remains at Y = -1000. The workbench keeps the tab, shared backdrop and Close button. Play Mode changes visibility and animates the existing pages.

## Other controls and runtime boundaries

The five existing F8 controls now start hidden and are assigned under **Systems → Simple Start Menu → Developer Controls**. Start, Reset and LoadLevel are under PlayerLair / WorkBench / Canvas / Panel. Laugh and LookAround are under the CRT Canvas / Panel. These are separate from the player controls.

Opening and its OptionsMenu instance were already authored in the scene. They are unchanged. Runtime code still handles button actions, visibility, current order, outcome text, the presenter sprite, page animation, selected-level highlighting and level-dependent map graphics. The dungeon, hero, devices, player wires and effects still follow gameplay. No static HUD, picker, training page or book stage is created in Play Mode.

## UI2 scene controls - 29 December 2026

The current lightingImprove layout is scene-owned. Edit **PlayerLair / WorkBench / TV / CRT controls** for the transport strip, Screen bezel and Reference monitor. **Transport** contains Run, Reset, the clock, Menu and Field Notes. **Reference monitor** contains Map, Logs, Side case, Live route / Survey mount / MapDrawer, and the offline log placeholder. Both monitor frames are authored at 310 units high. Retired decoration is collapsed beneath an inactive group.

**TV / Workbench UI** owns the overlay canvas, pause menu, level picker, result report, options and reference-book backdrop. These groups retain their hidden initial states. The HUD instance was unpacked into scene objects to permit this placement; its existing property values and references were retained, but this scene instance no longer inherits future WorkbenchHUD prefab updates. The resource prefab itself was not changed in this pass. Legacy inactive decoration remains available under Game frame.

The sprite sheet is copied without pixel edits from conceptArt/UI2/UIElements.png to **Assets/UI/UIElements.png**, with named sprite slices and button state references. Menu and Field Notes use the same sprite states as the transport buttons. The border appearance remains unfinished: owner feedback rejected the visual pass, and work stopped on aesthetics to prioritize functionality. Do not treat the current styling as approved.

WorkbenchHud no longer reparents or sizes the station at startup. WorkbenchReferences no longer reparents the map canvas. Only existing visibility, labels, interactions and level-dependent map graphics update during play; static controls are scene-authored. The field-book stage remains its existing prefab instance.

WorkbenchPointer on Workbench UI uses a scene-assigned hand texture and TableCam. It checks the foremost EventSystem hit for active, interactable Selectables and otherwise checks workbench physics for wire nodes, movable devices and wire click targets. It restores the default pointer when disabled or focus is lost. Physical mouse cursor appearance and all device collider cases still need manual verification.

See [the change record](UI2Changes.md) for edits and checks.

## Unified housing

The latest framing supersedes the separate monitor surrounds above. Under **TV / CRT controls**, Screen bezel uses **Assets/UI/StationFrame.asset**, a hollow nine-sliced sprite sourced from UIElements. Shared control rail, Display divider and Lower chassis join the CRT footage and Reference monitor into one housing. Side case is inactive. Both display apertures are 279 units high; the outer frame sits beyond the footage edges. Edit these scene objects directly; there is no runtime frame construction. See [preview](UnifiedStation.png).
