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
| Game frame / Reference desk / Book | Physical book display, ribbon, divider, page controls and Lesson 01–03. Each lesson has editable Chapter and Lesson text. | Book and Lesson 01 on under hidden parent |
| Game frame / Reference desk / Dungeon plan | Map frame, survey number, title, paper, legend, stamp and Route mount | Off |
| Game frame / Reference desk / Dungeon plan / Route mount / MapDrawer | Existing drawing canvas, now mounted in the scene. Its old backing and sample skull remain under the inactive mapROot. | Under hidden map |
| Game frame / Result / Report | Order, headline, message, seal, Approved, Rejected, retry and next | Result off, success layout selected |

To preview the map, enable **Reference desk** and **Dungeon plan**, then disable **Book**. Place custom map decoration alongside **Route mount**. MapDrawer clears its children when it redraws. To preview a different lesson, enable only that lesson group. For more work orders, duplicate a choice in Orders, edit its label, lay it out and append its Button to **Workbench Hud → Choices** in loader order. The serialized array determines the selection index.

## CRT orientation

Source [Orientation.prefab](../Assets/Prefabs/Orientation.prefab). Find **PlayerLair / WorkBench / TV / AssistantUI / Canvas / Orientation**. TutorialDirector references its FirstAssignmentTraining component.

- **HR training tape** starts off. It contains the background, Scanlines, heading, REC indicator, rules, Presenter, Skip training, Welcome and Controls. Switch between Welcome and Controls to edit each page and Continue button. Welcome is shown when orientation begins.
- **Live captions** starts off. Enable one of Move, Connect, Finish circuit, Run or Complete. Each has a task and hint. Skip is shared and hidden at completion.
- **AssistantRoot / Assistant** is a sibling branch under the same Canvas. Its initial position, size and aspect settings are now authored in the scene. The eyes still react and move during play.

## FieldBookStage

Source [FieldBookStage.prefab](../Assets/Prefabs/Book/FieldBookStage.prefab). The scene root holds the nested Book model, page material overrides and Field book camera. The stage sits at Y = −1000 to isolate it from the gameplay cameras. Select it and press F in Scene view to inspect the model. The disabled camera renders to **Assets/Prefabs/Book/FieldBook.renderTexture** when the book opens. Enable the camera briefly for a live preview. The model, camera and render texture used to be created on the first book click.

## Other controls and runtime boundaries

The five existing F8 controls now start hidden and are assigned under **Systems → Simple Start Menu → Developer Controls**. Start, Reset and LoadLevel are under PlayerLair / WorkBench / Canvas / Panel. Laugh and LookAround are under the CRT Canvas / Panel. These are separate from the player controls.

Opening and its OptionsMenu instance were already authored in the scene. They are unchanged. Runtime code still handles button actions, visibility, current order, outcome text, the presenter sprite, page animation, selected-level highlighting and level-dependent map graphics. The dungeon, hero, devices, player wires and effects still follow gameplay. No static HUD, picker, training page or book stage is created in Play Mode.
