# Evil Inc. HR manager — training flow and editing guide

Open [lightingImprove](../Assets/Scenes/lightingImprove.unity) and enter Play Mode to preview the welcome. The enabled build scene is still LevelBasic. This guide covers the first-assignment implementation in the working tree based on `4af799f`. The wider [assistant plan](../Docs/assistantPlan.md) describes future features.

## Where to make a change

| I want to change… | Start here |
|---|---|
| Welcome, controls or button wording | [FirstAssignmentTraining.cs](../Assets/Scripts/Tutorial/FirstAssignmentTraining.cs) → `Initialize` and `Next` |
| Practical instructions and completion copy | Same file → `RefreshPrompt`, `ShowCompletion` and `ShowResult` |
| Which actions count | Same file → `OnMoved`, `BoardStep`, `TryLink`, `SimulationStarted` and `OnDetonated` |
| Card colours, sizes, layout, font and buttons | [TrainingCard.cs](../Assets/Scripts/Tutorial/TrainingCard.cs) → constructor and UI helpers |
| Character art, gaze and reactions | Active Assistant object in lightingImprove and [AssistantController.cs](../Assets/Scripts/Assistant/AssistantController.cs) |
| When training starts or control returns | [SimpleStartMenu.cs](../Assets/Scripts/TestScripts/SimpleStartMenu.cs) and [TutorialDirector.cs](../Assets/Scripts/Tutorial/TutorialDirector.cs) |
| Standard result screen and toolbar | [WorkbenchHUD.prefab](../Assets/Resources/WorkbenchHUD.prefab) and [WorkbenchHud.cs](../Assets/Scripts/TestScripts/WorkbenchHud.cs) |

**The welcome and practical are currently written in C#.** TrainingCard builds their UI at runtime. Editing a TutorialSequence asset or the existing presentation overlay won't change these cards. The practical uses the existing CRT expressions and text without recorded dialogue.

## What the player experiences

| Step | Player action | What advances the lesson |
|---|---|---|
| Welcome | Read the Evil Inc. premise and goal. Click Controls. | The manager introduces herself while the loader is still at index −1. |
| Controls | Read the mouse controls. Click Begin Training. | The briefing closes, workbench controls return and the first assignment loads. |
| Move | Scroll to the desk. Left-click a candle body, move it and click again to place. | A placed root under the current timer root must move more than 0.01 world units. Cancellation and unchanged placement do not count. |
| Connect | Click the plunger's blue output and a candle's red input. | A live player-editable wire binds Begin Complete to a timer Start under the current timer root. |
| Finish circuit | Connect that candle's blue output to the bomb control's red input. | The **same timer** must connect to an EndTimer configured for Explode and targeting the current bomb. |
| Run | Click Run and watch the monitor. | StartSimulation snapshots whether the practical was ready. The prompt hides while the simulation runs. |
| Complete | Watch the bomb go off. | The current bomb's Detonated callback credits training if the circuit was ready at Run. |
| Result | Retry after escape or advance after a win. | The standard result screen owns progression. The manager changes its message for the practical. |

**Training completion and winning the puzzle are separate.** A qualifying detonation completes training even if the hero escapes. The player still has to win to advance. An early Run is allowed. A run started without a qualifying setup cannot earn training credit from a later edit during that run.

The first board supplies only candles. The code recognizes a timer by its location under `timerRoot`, so a future mixed inventory needs a more specific device check. The moved candle and the wired candle can differ. The two wires must share a candle. The lesson leaves the choice of delay to the player.

### Skip, Retry and interruption rules

- Skip Training on either welcome page enters Level 01 immediately. Skip during a practical hides the lesson without loading the board again.
- Right-click cancels movement or a wire in progress, or removes an editable wire. Connection edits re-evaluate the live bindings. Wiring done before the movement step can count when placement finishes.
- Opening the book or map hides the instructions. Closing it restores the applicable prompt. A run can continue under a reference panel.
- Reset and Retry resolve the current bomb again and clear readiness for the previous run. The movement milestone survives Retry. Wires are checked against the current board. Training does not preserve or rebuild the player's arrangement.
- Completion and skipping last for the lifetime of the runtime HUD. Leaving level index 0 retires the lesson, including for Play Again. A fresh Play Mode session starts over. There is no persistent completion record.

## How the implementation fits together

1. `SimpleStartMenu.Start` instantiates WorkbenchHUD and attaches the normal controls. With no level selected it asks `TutorialDirector.BeginOrientation` for a lesson. If a level is already selected it refreshes that board instead.
2. The director attaches `FirstAssignmentTraining` to the runtime HUD. It declines when a testing Start Sequence is assigned, another sequence is playing or the ambient assistant is unavailable. The menu falls back to ordinary loading if no lesson starts. **Keep Start Sequence empty to test this welcome.**
3. During the briefing the menu blocks wiring and camera motion. `Enter` consumes its workshop callback once. `EnterWorkshop` releases the block and calls the existing Advance path. The practical leaves the pointer and Run available.
4. [WireManager](../Assets/Scripts/WiringSystem/WireManager.cs) publishes `Moved` on changed placement and `Edited` on edits. The lesson checks active [WireConnection](../Assets/Scripts/WiringSystem/WireConnection.cs) instances for `isDestructable`, `HasTimerBinding` and matching [TimerPort](../Assets/Scripts/TimerNodes/TimerNodeBase/TimerPort.cs) endpoints. Preview wires and permanent setup links do not qualify. The scripted `MakeCompleteWire` helper creates permanent links and bypasses the usual edit event.
5. The menu forwards simulation start and accepted results. [BombTarget](../Assets/Scripts/Dungeon/Target/BombTarget/BombTarget.cs) publishes `Detonated` when its explosion routine starts. This avoids awarding credit from a button press or a visual effect. The lesson does not infer an early or late miss.
6. `LevelReady` resets attention, releases the old bomb subscription, then resolves the current target. Missing bomb targets log a warning and skip the lesson. `Unbind` hides the card and releases the bomb. `OnDestroy` also removes wire listeners.

The director's ordinary `PlayAsync` path stays separate. The practical leaves `IsPlaying` free so the eye can watch the pointer, blink and react while waiting. Avoid launching competing sequences during these steps.

## Adding another flow

### Example 1 — Add a third briefing page

Suppose HR wants a short “Read the work order” page between Controls and the practical.

1. In FirstAssignmentTraining add `WorkOrder` after `Controls` in the Step enum. Change the Controls page button caption to `NEXT`.
2. In `Next`, replace the branch that enters the workshop immediately after Controls with the following example.

```csharp
else if (step == Step.Controls)
{
    step = Step.WorkOrder;
    assistant.Play(AssistantExpression.LookAround);
    card.Briefing("03   /   WORK ORDER", "Check the route",
        "The dungeon map shows the hero's route and travel times.",
        "Open it from the desk whenever you want a second look.",
        "BEGIN TRAINING");
}
else if (step == Step.WorkOrder)
{
    Enter();
}
```

3. Keep the existing Next listener. `Briefing` updates the same five fields in place. Update any checks that distinguish briefing steps, including `SetReading`. Avoid calling Advance directly because Enter also clears the card and consumes the callback.
4. Test Next and Skip from every page. Check that the level index changes from −1 to 0 once and the toolbar returns.

### Example 2 — Ask the player to open the map

This needs a new observed action. The existing reading callback reports a Boolean shared by both reference views. It fires before [WorkbenchReferences.Open](../Assets/Scripts/Book/WorkbenchReferences.cs) activates the chosen view.

1. Add an event to WorkbenchReferences for a successful map opening. Publish it after the panel becomes active when `showBook` is false. Keep the existing reading callback for visibility and input.
2. Subscribe once in the lesson's Initialize and unsubscribe in OnDestroy. Store a `mapSeen` flag for the current lesson. Decide whether an earlier opening should count.
3. Insert `InspectMap` before `Move` in Step. Return it first in BoardStep while the flag is false. Add its text to the RefreshPrompt switch. Use an instruction like “Open Dungeon Map and find the marked room.”
4. Set the flag on actual map opening. Keep the card hidden while reading. On close, the existing `SetReading(false)` path rechecks the board. Test opening the book first, opening the map, closing it and retrying.
5. Review `OnMoved` and `OnEdited` guards if early work should count. The current movement handler only credits movement during Step.Move. Enum order also controls the approving expression when a step advances.

### Example 3 — Introduce a device on a later assignment

For a second independent practical, first separate the one-time welcome from lesson selection. Currently `LevelReady` retires the first lesson at any nonzero index. Simply changing the prompt text will not start another lesson.

1. Have the menu or director select a module after `RefreshLevel` using [LevelLoader.currLevelData](../Assets/Scripts/LevelLoader/levelLoader.cs) and a [LevelData](../Assets/Scripts/LevelLoader/LevelData.cs) asset reference. Display names repeat. Keep one active module and one card.
2. Reuse TrainingCard's Briefing, Prompt and Hide methods. Supply next and dismiss callbacks appropriate to a board that is already loaded. A later lesson's dismissal should return to that board without calling Advance.
3. Resolve the supplied device from the new board. For a completion lesson, subscribe to that instance's [ITimerNode.onComplete](../Assets/Scripts/TimerNodes/TimerNodeBase/ITimerNode.cs). For a wiring lesson, validate the requested port roles and actual bound endpoints. Verify the device's behaviour before writing the instruction.
4. Release old subscriptions on Retry, replacement, skip and destruction. Re-resolve fresh targets on the next LevelReady. Keep per-module completion separate from per-attempt evidence. Missing optional content should leave normal gameplay available.
5. When several lessons repeat the same structure, move the wording, expression, target and supported condition into serialized records. The proposed AssistantLevelContent and general condition editor in the plan are future work.

### When an existing sequence asset is enough

For an illustration, pause or voiced announcement, use **Create → BIY → Tutorial → Sequence**. Add ShowOverlay, ShowImage with Left, Center or Right, Speak with an expression and clip, WaitSeconds and HideOverlay as needed. Preview through the director's Start Sequence field in a temporary test setup and restore it to empty afterward.

[TutorialSequence](../Assets/Scripts/Tutorial/TutorialSequence.cs) uses [TutorialVisualStage](../Assets/Scripts/Tutorial/TutorialVisualStage.cs) and [AssistantVoice](../Assets/Scripts/Assistant/AssistantVO/AssistantVoice.cs). Speak without a clip completes immediately. WaitForEvent requires a real publisher in [TutorialEventHub](../Assets/Scripts/Tutorial/TutorialEventHub.cs). The first practical's movement and binding checks are direct C# observations. Creating a sequence alone will not reproduce them.

## Changing the look

### Preview before editing

In Play Mode, expand the instantiated WorkbenchHUD in the Hierarchy. Inspect **HR orientation → Induction file** for the central card and **Practical** for the upper-left prompt. Try changes to RectTransform, Image and TextMeshPro fields there. Record the values you like before stopping Play Mode. Runtime changes disappear on exit. Apply permanent values in TrainingCard.cs.

| Visual element | Current setting and edit location |
|---|---|
| Palette | TrainingCard fields `Ink` #163433, `Paper` #FFF3D1 and `Gold` #FFCA69. Change the Color32 values once to recolour shared elements. |
| Dim background | The `HR orientation` Block uses RGBA (7, 18, 23, 178). Lower the last value to show more workshop. This is the full-screen raycast blocker. |
| Main card | `Induction file` is 756 × 398 canvas units. The header, portrait frame, text boxes, rule and buttons are positioned relative to its centre. If resizing it, update the fit margins in SetPortrait, currently 790 × 430. |
| Practical | The panel is 326 × 156, anchored top left with centre at (177, −92). Increase X to move right, decrease Y to move down. Keep clear of the CRT and ports. |
| Typography | The constructor takes `hud.runLabel.font`. Label sets TMP alignment and auto-sizing from 75% to 100% of the supplied size. Edit the specific Label call for one heading or the helper for all labels. Longer copy may need a taller box or a second page. |
| Buttons | Button creates a coloured Image, Button component and centred label. Width comes from each call. Height is 46. Edit the helper for shared styling and the specific call for position and colours. |
| Placeholder art | Block creates a plain Image. Assign a Sprite to a decorative Image and set preserveAspect for illustrations. Use Image.Type.Sliced for a bordered panel with a correctly sliced sprite. Use white tint to preserve the sprite's original colours. |
| Results | WorkbenchHud.ShowResult sets headline, message, seal and buttons. FirstAssignmentTraining.ShowResult then overrides the message for qualifying training outcomes. Edit the appropriate owner. |

The Rect helper takes parent, name, X, Y, width and height. Most elements use centred anchors. The cover stretches to the canvas and Practical uses its own anchor. Keep decorative Images and TMP labels non-raycast. During practice only the Skip button needs to receive pointer events on the card.

### Character art and emoting

- Select the active **Assistant** with AssistantController and a UI Image. There is also an inactive legacy Assistant with AssistantAnimator. Check the component before editing.
- The [Animator controller](../Assets/Assistant/Assistant.controller) drives Normal, Blink, LookAround and Laugh using clips in [Assets/Assistant](../Assets/Assistant/). Keep state names aligned with the controller's hashed names. Preview with AssistantTest.
- Glance left/right, concentrating, skeptical, delighted and surprised are serialized sprite overrides from [retro.png](../Assets/Assistant/retro.png). Replace a single Inspector reference to try new artwork. Preserve existing sprite IDs when editing the sheet.
- `ApproveTrainingStep` shows delight for 0.85 seconds and suppresses ordinary edit reactions for 1.6 seconds. `OnEdit` and `OnSimulation` choose the other temporary reactions. `LateUpdate` controls gaze, bobbing, tilt and position. Blink intervals are Inspector fields. These are visual settings independent of puzzle timing.
- The large portrait and small icon mirror `AssistantController.Portrait` through `SetPortrait`. Assigning a static sprite to either runtime Image will be overwritten. To use a separate illustration, add another Image or make portrait mirroring optional.

### Making future styling Inspector-editable

For frequent visual iteration, consider a dedicated TrainingCard prefab containing the cover, page and practical panel with serialized TMP, Image and Button references. Build it in Edit Mode, reference it from WorkbenchHud and instantiate it once under the runtime canvas. Replace the constructor's layout creation with reference binding. Preserve Briefing, Prompt, SetPortrait and Hide and wire each button once. This is an optional refactor. The current implementation has no separate training prefab.

## Verification checklist

- Start fresh, advance normally, then repeat with Skip from each briefing page and the practical.
- Test an unchanged placement, cancellation, a real move, early wiring, unrelated wires, mismatched candles, removal and reconnection.
- Open and close both reference panels. Check the prompt never covers them. Run before completing training and Retry after escape.
- Verify one qualifying detonation with a win and one with escape. Check the training message and immediate result controls in both cases.
- Reset mid-run, advance to Level 02 and inspect live targets after at least two frames. Confirm no stale portrait, prompt or repeated callback.
- Check both camera positions and multiple aspect ratios. Test physical mouse input separately from scripted calls.

See [Testing.md](../Docs/Testing.md) for actual results and outstanding manual checks. The recorded Play Mode run used scripted movement and wiring. Physical mouse operation and detonation followed by escape still need verification.
