# Story between work orders

Open **lightingImprove → TutorialDirector → Stories**. Each entry pairs a completed work order with a TutorialSequence asset. Click Next Level or Play Again on a win, or Retry on a loss, to evaluate the list. The first matching entry plays while the workbench stays blocked. The original transition continues when the sequence finishes. Reset, level selection and initial training bypass this list.

| After Order | Sequence | Condition | Sets on completion |
| --- | --- | --- | --- |
| 01 (level0.asset) | HRMemo | Win | hr.read |
| 02 (level1.asset) | DeskPhone | Win and hr.read | phone.answered |

The call uses two text pages. Jumping straight to 02 skips the call unless you remove its **Require Flag**. Both examples play once per scene session. Play Again retains flags and completed entries. Reloading the scene clears them.

## Add a follow-up

1. In **Assets/Assistant/TutorialSequence**, duplicate HRMemo or use **Create → BIY → Tutorial → Sequence**. Name it FacilitiesFollowUp.
2. Add a **Message** step. Fill **Sender**, **Title**, **Body** and **Reply**. Try “FACILITIES”, “Invoice enclosed”, “One ceiling tile. One phone. Two deductions.” and “FILE IT”. Keep the body to two short lines. A blank reply displays CONTINUE. Each reply advances one page.
3. Add an entry under **Stories**. Drag in the third LevelData from LevelLoader and your sequence. Leave **On Failure** off and **Minimum Signals** at zero. Set **Require Flag** to `phone.answered`, **Set Flag** to `invoice.filed` and check **Only Once**. Clear any other copied conditions.
4. Save the scene and asset. Test a full run and a fresh session starting directly at 03. Only the full run should show the invoice.

## Conditions and presentation

- All conditions on a rule must match. Put specific rules above fallbacks. **Exclude Flag** blocks a rule once that flag exists. Flags are case-sensitive and set only after successful playback. **Only Once** applies to the rule, even if another rule uses the same asset.
- For a failure hint, check **On Failure**, choose **Other Failure** and enter **2** for **Minimum Signals**. This counts hero escapes across the scene session, including previous orders. Other signal names need a gameplay publisher to register counts. Zero disables this check.
- Use **Message** in Stories only. Keep **Start Sequence** empty for normal training. Existing Speak, image and timed steps can accompany messages. Message hides the art overlay to allow clicks. Show Overlay again for subsequent art. Avoid Wait For Event during transitions. Gameplay is blocked and the Director aborts that sequence to allow progression.
- Edit layout in **Assets/Resources/WorkbenchHUD.prefab → WorkbenchHUD → Game frame → Result**. This initially hidden card shares the result seal, text fields and Next button with the normal outcome screen. Layout edits affect both. No story UI is generated at runtime.

## Verification

Unity 6000.5.6f1, lightingImprove. Scripted Skip and ShowMenu calls with EventSystem pointer-click dispatch exercised 01 → HR → 02 → Answer → Hang Up → 03 → 04 → Play Again → 01 → 02. The memo did not repeat. Direct Retry button invocation returned to the same order. After deferred cleanup on 03 one hero remained and all three EndTimer targets were live. Simulation history stayed at zero because results were injected. No physical mouse, real puzzle solutions or player build tested.

Console diagnostics included missing bookD, unassigned RouteManager.MappingRouteRoot and null references in DoorOpenBarrier.Rotate. These remain separate from story authoring.
