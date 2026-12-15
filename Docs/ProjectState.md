# Onboarding report · 15 December 2026

## Design reconciliation

[GameDesignDocument.md](GameDesignDocument.md) is the creative brief. [GameDesign.md](GameDesign.md) records owner clarifications. The earlier technical audit remains the evidence for current behavior. This documentation pass also rechecked the cooker guard, route arrival logic, simulation flag usage, tutorial signal calls and assistant animation assets.

| Status | Scope |
|---|---|
| Implemented in inspected code | Authored inventory, directional wiring, timed nodes, map projection, route selection, door toggles, collision-based outcomes and CRT rendering. |
| Partial | Retry, running cooker retrigger, blocked traversal, outcome explanation, assistant reactions and field book. See [mechanical differences](GameplaySystems.md). |
| Confirmed design, pending implementation | Retain wires and positions on retry, restart an active cooker, wait and eventually sleep at a blocked junction. |
| Planned or proposed | Storybook orientation, richer reference content, timeline board, teleportation, mechanical monkey and battery. No release commitment inferred. |
| Experimental | Environmental mysteries, optional puzzles, distributed clues and additional objectives. |
| Historical or undecided | Wizard name candidates, green connector conventions, extra logic devices and execution editing rules. No system was declared obsolete solely because it was inactive. |

## Original repository snapshot

Initial Git status on ai-branch tracking origin/ai-branch at 08f3d14 showed one modified file. Packages/manifest.json already added Coplay Unity MCP from Git main. No existing root AGENTS.md or Docs directory was present.

**Verified** means inspected source, serialized data, Unity MCP editor objects or compiler output. **Inferred** describes expected play behavior from that evidence. **Partial** means code or assets exist with an integration gap. **Missing** means no implementation located in the audited first-party sources and assets. Recommendations are proposals.

## Readiness

| Area | Evidence and limits |
|---|---|
| Level selection | Implemented button-driven loader and four LevelData assets in lightingImprove. Enabled build scene lacks this loader. |
| Wiring and timers | Implemented event binding, movement, removal and four timed variants. No play verification of repeat firing or feedback cycles. |
| Dungeon | Directed traversal, door toggles, collision-based death and escape implemented. Broken ID matches in two levels. No distinct teleporter action found. |
| Outcome and reset | Partial. Menu reacts to individual events. Retry reconstructs objects without clearing simulation history. |
| Presentation | CRT render path, map drawing, page flips and assistant sequences present. Book control inactive in inspected hierarchy. No playable event timeline found. |
| Verification | Both local C# assemblies compiled under cached editor settings. No individual automated cases discovered. No Play Mode, player build or scene save performed. |

The most complete integration appears to be lightingImprove. Which scene should ship remains unresolved. See [setup](UnitySetup.md), [design](GameDesign.md), [architecture](Architecture.md), [gameplay](GameplaySystems.md), [risks](TechnicalDebt.md), [verification](Testing.md) and [review queue](Tasks.md).
