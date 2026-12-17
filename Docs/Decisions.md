# BIY decision record

## D01 · Opening and integrated gameplay scenes · approved 17 December 2026

The owner approved Opening as the first build scene and lightingImprove as the gameplay scene. Play loads the existing orientation and four work orders. LevelBasic remains on disk for comparison and was removed from the build list. SampleScene remains disabled.

## D02 · Confirmed owner rules from onboarding

Retry retains wires and device positions and resets simulation state. A running cooker restarts its countdown on activation. A blocked hero waits and eventually sleeps. These are design decisions. No implementation was approved by this investigation.

## D03 · Open design decisions

- Confirm Reset versus Retry, execution-time editing and whether LoadLevel should be available outside progression.
- Identify the intended second output for level1.asset, the D1-G duration and any intended D1-D2 connection, and the DungeonE edge IDs, times and D→E exit condition. Preserve existing data until approved.
- Define wake timing, permanent dead ends, and how a final win should end the campaign. The observed final reload is current behavior only.
- Decide whether missing prop instances should be restored or retired, and which route preview owns the display.

See [tasks](Tasks.md) for small implementation proposals. This record grants no authority to modify content.
