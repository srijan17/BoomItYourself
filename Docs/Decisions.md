# BIY decision record

## D01 · Integrated gameplay scene · proposed 15 December 2026

Recommend Assets/Scenes/lightingImprove.unity for development and eventual build entry. It owns the four-level progression path, configured menu, CRT, assistant and map references. A scripted first win, escape, Retry and NextLevel all reached their handlers. [Comparison](ProjectState.md) and [runtime evidence](Testing.md) cover the remaining defects.

**Approval pending.** Keep Assets/Scenes/LevelBasic.unity as the only enabled build scene until the owner approves a build-list change. Preserve LevelBasic as a comparison scene. No build changes were made or tested.

## D02 · Confirmed owner rules from onboarding

Retry retains wires and device positions and resets simulation state. A running cooker restarts its countdown on activation. A blocked hero waits and eventually sleeps. These are design decisions. No implementation was approved by this investigation.

## D03 · Open design decisions

- Confirm Reset versus Retry, execution-time editing and whether LoadLevel should be available outside progression.
- Identify the intended second output for level1.asset, the D1-G duration and any intended D1-D2 connection, and the DungeonE edge IDs, times and D→E exit condition. Preserve existing data until approved.
- Define wake timing, permanent dead ends, and how a final win should end the campaign. The observed final reload is current behavior only.
- Decide whether missing prop instances should be restored or retired, and which route preview owns the display.

See [tasks](Tasks.md) for small implementation proposals. This record grants no authority to modify content.
