# BIY: Boom It Yourself — Game Design Document

## 1. Game Overview

**Title:** BIY: Boom It Yourself

**Genre:** Single-player logic, timing and contraption-building puzzle game.

**Engine:** Unity 6

**Perspective:** Fixed-camera, interactive 3D workshop with a dungeon displayed through an in-world CRT monitor.

**Tone:** Whimsical dark fantasy, absurdist comedy, corporate satire and mischievous villainy.

**Target scope:** Approximately 30–40 handcrafted puzzles providing around 2–3 hours of gameplay. This is a compact commercial indie game.

**Origin:** Originally developed for the GMTK Game Jam 2026 around the theme COUNTDOWN.

### Elevator Pitch

You are a newly recruited intern working for an evil wizard. Your job is to assemble ridiculous magical timing contraptions and manipulate a dungeon to blow up unsuspecting heroes at precisely the right moment.

Connect strange household devices, manipulate doors, redirect heroes, calculate timings and watch your carefully constructed plan either succeed spectacularly or fail miserably.

Think less like a warrior and more like an evil engineer.

### Core Player Fantasy

- Being an evil genius with questionable equipment.
- Turning seemingly unrelated objects into clever machines.
- Outsmarting a hero rather than fighting them directly.
- Understanding and manipulating interconnected systems.
- Experiencing the satisfaction of watching a carefully planned contraption execute perfectly.
- Gradually becoming competent at an inherently ridiculous job.

---

## 2. Lore and Narrative

### The World

BIY takes place in a fantasy world where villainy has become commercialized.

Evil wizards no longer personally handle every invading hero. Instead, villainous activities are delegated, bureaucratized and treated like ordinary corporate work.

The organization responsible for these activities is **Evil Incorporated**, also referred to as Evil Inc.

Evil Inc. operates dungeons, traps, magical equipment and hero-disposal services. Despite its grand ambitions, its equipment is outdated, unreliable-looking and frequently improvised.

The organization treats potentially world-ending magical activities with the same seriousness as mundane office administration.

### The Player

The player is a newly hired, expendable intern at Evil Inc.

They are inexperienced, initially optimistic and eager to prove themselves.

Unfortunately, their first assignment involves disposing of heroes entering their employer's dungeon.

Instead of receiving sophisticated magical weaponry, the intern is given candles, batteries, rice cookers, mechanical toys and various other questionable devices.

The intern must assemble these into functional timing circuits capable of activating bombs and manipulating dungeon systems.

The player never directly fights the hero. Their responsibility is to plan, configure and execute the systems that will defeat the hero.

### The Evil Wizard

The player's employer is an evil wizard who owns or operates the dungeon.

The wizard represents an exaggerated incompetent employer: ambitious, demanding and unwilling to provide adequate resources.

Earlier concepts used names such as Dr. Dastardly and Lord Malachar. The final canonical name has not been established.

The wizard should primarily serve the game's comedic premise rather than require an extensive narrative or expensive character production.

### The Hero

The hero is a classic fantasy adventurer attempting to infiltrate the wizard's dungeon.

From the player's perspective, the hero is an inconvenient workplace problem.

The hero follows dungeon routes, interacts with the environment according to established rules and attempts to reach their destination.

The hero should appear determined, predictable enough for puzzle solving and occasionally comically oblivious.

The player observes the hero through the workshop's dungeon surveillance monitor.

### Narrative Tone

The comedy comes from contrasting fantasy villainy with mundane corporate culture.

Examples of the intended humour:

- Hero elimination treated as a routine work order.
- Employee orientation involving explosives.
- Ridiculous health and safety instructions.
- Ancient magical equipment held together by improvised repairs.
- An intern being blamed for management's incompetence.
- Successful hero elimination receiving an underwhelming performance acknowledgment.
- Extremely complicated machinery performing simple tasks.

The humour should feel dry, sarcastic and absurd rather than excessively random or childish.

Inspirational tones include Portal, The Stanley Parable and the TVA workplace bureaucracy from Loki.

---

## 3. The Game World and Physical Environment

### The Workshop

The primary gameplay environment is a wizard's workshop.

The player experiences the game through a fixed camera facing a physical workbench.

The workshop is both the player's workplace and the primary gameplay interface.

Rather than presenting the player with a conventional abstract circuit editor, the game represents mechanics using physical objects that exist within the world.

The environment includes:

- A central CRT monitor displaying the dungeon.
- A workbench containing circuit nodes.
- Physical wires connecting devices.
- Magical equipment and improvised machinery.
- Books, blueprints and instructional material.
- Decorative skulls.
- Candles and torches.
- Miscellaneous humorous environmental props, including a roast chicken.
- Simulation controls.
- Potential diagnostic and timeline displays.

The workshop should feel like a combination of an evil wizard's laboratory, an outdated surveillance control room and an improvised school science project.

### The Dungeon

The dungeon exists separately from the workshop and is observed through the CRT monitor.

It contains:

- Corridors.
- Junctions.
- Hero entry points.
- Bomb locations.
- Doors and gates.
- Alternative routes.
- Teleporters.
- Other interactable mechanisms as introduced by the game.

The dungeon is effectively the physical consequence of the circuit system.

Actions taken on the workbench influence what happens inside the dungeon.

The relationship between workshop and dungeon should always be understandable.

### The CRT Monitor

The CRT is a central part of the game's identity.

It is not merely a decorative screen. It provides important gameplay information.

Its responsibilities include:

- Displaying the hero's movement.
- Displaying dungeon geometry and relevant mechanisms.
- Showing doors opening or closing.
- Showing teleportation and route changes.
- Displaying bomb detonation.
- Communicating simulation outcomes.
- Supporting tutorial presentations.
- Hosting the magical assistant when appropriate.

The CRT should evoke old surveillance technology combined with magical fantasy.

Its visual effects must not compromise the readability of the dungeon.

### The Wizard's Field Book

The workshop includes a physical book containing relevant information.

Its intended responsibilities include:

- Dungeon blueprints.
- Travel-time information.
- Node descriptions.
- Mechanical rules.
- Clues.
- Lore.
- Previously introduced mechanics.
- Potential optional secrets.

The book should be a useful reference rather than a mandatory source of repetitive interaction.

Players should not need to repeatedly open and close the book simply to remember basic information.

The information architecture and interaction overhead of the book are still subject to playtesting.

---

## 4. Core Gameplay

### Fundamental Objective

The primary objective of each puzzle is to detonate a bomb when the hero is within the required location or valid detonation window.

The player achieves this by constructing timing circuits using the supplied devices and, when necessary, manipulating the hero's route.

### Core Gameplay Rules

These are fundamental design constraints.

1. Each level provides a predefined collection of circuit nodes.
2. Players do not freely purchase or place arbitrary additional nodes.
3. Players construct solutions by connecting the provided nodes.
4. Nodes have defined behaviours and timing properties.
5. The dungeon provides predefined routes and traversal conditions.
6. Players do not draw or freely construct the dungeon route.
7. Players may manipulate available routes through supported dungeon mechanisms.
8. Circuit signals can activate other devices and dungeon mechanisms.
9. The player must coordinate circuit execution with hero movement.
10. Failed attempts should be easy to reset and repeat.
11. Identical initial conditions and player inputs should produce predictable results.

The game is about solving handcrafted puzzles, not building unrestricted electronic circuits.

### Core Gameplay Loop

1. **Observe**

   Inspect the dungeon, hero route, supplied devices and available information.

2. **Understand**

   Determine how the devices behave, how long the hero takes to reach relevant locations and which mechanisms affect the route.

3. **Plan**

   Form a hypothesis about how to achieve the required timing.

4. **Construct**

   Connect devices using wires to build the intended contraption.

5. **Execute**

   Start the simulation.

6. **Observe the consequences**

   Watch devices activate, signals propagate, doors change state and the hero move.

7. **Evaluate**

   Determine whether the bomb detonated successfully or why the attempt failed.

8. **Iterate**

   Modify the circuit or strategy and try again.

9. **Succeed**

   Receive satisfying feedback and progress to the next puzzle.

### Sources of Puzzle Complexity

Puzzle complexity should emerge from combining simple, understandable rules.

Examples include:

- Combining multiple timers.
- Repeating signals.
- Counting signal activations.
- Interrupting or retriggering timers.
- Coordinating multiple signal paths.
- Manipulating the hero's route.
- Temporarily blocking the hero.
- Synchronizing circuit events with movement.
- Changing the timing of an existing route through teleportation or doors.
- Discovering unexpected uses for familiar devices.

The game should prioritize reasoning and experimentation over mechanical execution difficulty.

---

## 5. Circuit System

### Nodes

Nodes are physical objects representing different logical or timing behaviours.

Every node should have:

- A recognizable visual identity.
- Clearly identifiable connectors.
- Understandable behaviour.
- Appropriate runtime feedback.
- Defined timing or activation rules.
- Predictable reset behaviour.

Nodes should feel like physical magical machinery rather than generic electronic components.

A player's understanding of a node should eventually come from recognizing the object itself.

### Connectors

Nodes expose input and output connectors.

The established colour convention is:

- Blue: output or signal-sending connector.
- Red: input or signal-receiving connector.

Some specialized nodes may have additional connector types.

Earlier concepts included green modifier connectors. Their current usage must be verified against the implementation.

Nodes may have multiple inputs or outputs depending on their intended behaviour.

### Wires

Players create directional connections between compatible connectors.

The intended interaction model includes:

- Starting a connection from an output.
- Connecting it to a compatible input.
- Dragging or otherwise manipulating wires.
- Removing connections with right-click.
- Cancelling incomplete connections.
- Clear visual feedback for valid and invalid connections.

Exact controls should be verified against the current implementation.

Wire readability becomes particularly important as circuits become more complicated.

### Signals

Signals represent activation and timing events communicated between nodes.

Different devices may respond to signal starts, signal ends, pauses or other supported events.

Previously discussed event terminology includes:

- signalStarted
- signalEnded
- signalPaused

These names describe previously discussed behaviour and should not override the actual codebase.

Signals are the logical connection between the player's contraption and the simulated dungeon.

---

## 6. Node Catalogue

### Simple Timer — Candle

Receives an activation signal and completes after a predefined duration.

The candle is intended to be one of the earliest mechanics introduced to the player.

It teaches basic delay and timing concepts.

### Retriggerable Timer — Rice Cooker

A timer whose ongoing timing behaviour can be restarted or modified by another activation.

It introduces more complex timing relationships and allows players to manipulate an existing countdown.

The precise retriggering semantics must be verified against the implementation.

### Pulse Timer — Mechanical Monkey

Produces repeating signals according to its timing configuration.

It introduces periodic behaviour and can be combined with counters, accumulators and other devices.

### Accumulator — Battery

Accumulates incoming activations or another defined quantity until a threshold is reached.

It allows players to convert repeated events into a delayed activation.

### Gate — Traffic Light

Controls whether signals are permitted to pass.

Its behaviour depends on its current state and control inputs.

It introduces conditional signal routing.

### Additional Node Concepts

Other mechanics discussed during development include:

- Pausable timers.
- Relays.
- Signal splitters.
- Synchronizers.
- Counters.
- Interruptible timers.

These are part of the historical design vocabulary. Their actual implementation status and whether they remain in scope must be determined through project inspection.

Do not automatically implement every node listed here.

### Bomb Node

The bomb is the primary destination for the player's circuit.

When activated, it causes the corresponding dungeon bomb to detonate.

Whether the resulting explosion successfully eliminates the hero depends on the simulation state and the hero's position.

### World Interaction Nodes

Certain nodes communicate directly with dungeon mechanisms.

For example:

- Opening or closing a door.
- Changing available routes.
- Activating other environmental mechanisms.

These devices bridge the circuit simulation and dungeon simulation.

---

## 7. Dungeon Simulation

### Dungeon Structure

The dungeon is represented as a network of predefined junctions and connections.

Connections may have:

- A destination.
- A traversal duration.
- An active or inactive state.
- Conditions affecting traversal.

The hero moves through this network according to the current dungeon state and established movement rules.

The actual data model and routing implementation must be discovered from the repository.

### Hero Movement

Hero movement should be predictable enough for logical puzzle solving.

The hero can:

- Enter the dungeon.
- Traverse predefined connections.
- Reach junctions.
- Select available routes according to the implemented routing rules.
- Wait when movement is blocked.
- Interact with supported dungeon mechanisms.
- Reach the bomb location.
- Continue toward the intended destination.

The player influences movement indirectly rather than controlling the hero.

### Doors

Doors modify which dungeon connections are available.

They can be controlled by circuit signals.

Doors introduce two important puzzle dimensions:

- Where the hero goes.
- When the hero reaches a location.

A player may solve a puzzle by altering hero travel time rather than changing bomb timing.

The initial door state and activation behaviour are part of the level configuration.

### Teleporters

Teleporters allow the hero to move between predefined locations.

They can significantly change route traversal time.

Previously discussed teleporter behaviour includes:

- Paired destinations.
- Instantaneous or zero-duration traversal.
- Bidirectional connections where configured.
- Protection against unintended immediate return teleportation.

Exact runtime behaviour should be verified against the code.

### Bombs

Bombs exist at defined dungeon locations.

Detonation must be evaluated against the hero's position and the valid success conditions.

Potential outcomes include:

- Detonation too early.
- Detonation too late.
- Detonation at the wrong location.
- No detonation.
- Successful elimination.

The player should be able to understand why an attempt failed without inspecting internal game state or developer logs.

---

## 8. Simulation and Feedback

### Planning and Execution

The game has two conceptual phases:

**Planning:** The player observes information, constructs connections and prepares their solution.

**Execution:** The simulation runs and the player observes the results.

Whether particular interactions are permitted during execution depends on the current design and implementation.

Do not introduce unrestricted real-time circuit modification unless explicitly requested.

### Reset

Resetting a puzzle should restore all relevant runtime state consistently.

This includes:

- Node timers.
- Signal states.
- Accumulated values.
- Hero position.
- Door states.
- Bomb states.
- Pending events.
- Simulation-related presentation.

Preserving the player's constructed circuit across retries is desirable where supported by the gameplay design.

### Timeline Board

A timeline or event-history board has been discussed as a way of improving simulation readability.

Its potential responsibilities include:

- Showing simulation events.
- Communicating when nodes activate.
- Showing hero movement milestones.
- Comparing expected and actual timing.
- Helping players diagnose failed attempts.

This should support player reasoning without automatically revealing the solution.

Its current implementation status must be verified.

### Feedback Philosophy

Players should be able to observe:

- Which node is active.
- Where a signal is travelling.
- Which mechanism changed state.
- Why the hero selected a route.
- When the bomb detonated.
- Why the attempt succeeded or failed.

Feedback should be communicated through a combination of animation, sound, lighting, visual effects and concise information.

Successful contraptions should feel satisfying even after the player has already reasoned out the solution.

---

## 9. Level Design

### Handcrafted Puzzles

BIY is primarily a handcrafted puzzle game.

Every level provides a controlled combination of:

- Available circuit nodes.
- Node parameters.
- Dungeon layout.
- Hero entry conditions.
- Bomb locations.
- Door and mechanism states.
- Relevant information.
- Success conditions.

Players should discover solutions by understanding the system rather than guessing arbitrary combinations.

### Intended Progression

The following is a proposed progression structure, not a finalized level catalogue.

**Group 1 — Learn the Machines**

Introduce basic interaction and timing.

- Simple wiring.
- Single timer.
- Combined timers.
- Multiple inputs and outputs.
- Reading dungeon travel times.
- Simple timing deductions.

**Group 2 — The Dungeon Fights Back**

Introduce the relationship between circuit design and dungeon manipulation.

- Doors.
- Branching routes.
- Waiting.
- Teleporters.
- Changes in hero travel time.
- Alternative strategies.

**Group 3 — Systemic Complexity**

Combine previously learned mechanics in increasingly clever ways.

- Repeating signals.
- Accumulators.
- Conditional gates.
- Retriggering.
- Interdependent mechanisms.
- More sophisticated timing relationships.
- Multi-stage contraptions.

Later puzzles should derive complexity from interactions between established mechanics rather than constantly introducing new mechanics.

### Puzzle Design Philosophy

A good BIY puzzle should:

- Have a clearly understandable objective.
- Provide sufficient information.
- Allow the player to form a hypothesis.
- Encourage experimentation.
- Teach or reinforce an interesting interaction.
- Have a satisfying realization or aha moment.
- Produce understandable failure feedback.
- Avoid unnecessary repetitive actions.
- Reward understanding rather than brute-force guessing.

Alternative valid solutions are not inherently a problem.

The objective is to prevent trivial exploits and unintentionally broken puzzles, not enforce uniqueness everywhere.

### Discovery and Mystery

An additional design direction is to introduce optional mysteries and discoveries throughout the game.

Potential approaches include:

- Hidden environmental details.
- Distributed clues across multiple levels.
- Information that gains meaning later.
- Optional side puzzles.
- Small narrative revelations.
- Unexpected applications of previously understood mechanics.

These features should enrich the existing puzzle experience without transforming the game into a full exploration or Metroidvania project.

They remain exploratory design ideas.

---

## 10. Tutorial and Onboarding

### Narrative Introduction

The intended opening is a short storybook-style introduction.

It introduces:

- The fantasy world.
- The evil wizard.
- Evil Incorporated.
- The problem of invading heroes.
- The player's new employment.
- The absurdity of the equipment provided.

The introduction should be inexpensive to produce and establish the game's personality quickly.

Avoid elaborate cinematics requiring extensive animation.

### Tutorial Philosophy

The tutorial should be interactive and contextual.

Rather than explaining every rule upfront, the game should introduce mechanics when they become relevant.

The first puzzles should give the player:

- Space to experiment.
- Simple instructions.
- An achievable initial success.
- Immediate validation of correct reasoning.
- Clear feedback when an assumption is incorrect.
- An early sense that the world contains more depth than initially apparent.

Limitations should be communicated through simple examples wherever possible.

Early puzzles should encourage curiosity, not overwhelm the player.

### Intended Tutorial Sequence

1. Introduce the workshop.
2. Introduce the dungeon monitor.
3. Explain the hero and bomb objective.
4. Introduce a simple timing device.
5. Introduce input and output connectors.
6. Teach wire creation.
7. Teach wire removal.
8. Start the simulation.
9. Observe hero movement and device activation.
10. Experience a first successful detonation.
11. Introduce blueprint and travel-time information.
12. Gradually introduce additional mechanics.

More advanced behaviours should be taught through subsequent puzzles.

### The Magical Assistant

The workshop contains a magical assistant presented through the CRT.

The assistant resembles a stylized animated eye or expressive magical interface.

Her personality is inspired by a combination of:

- A sarcastic secretary.
- A femme fatale.
- An exhausted corporate employee.
- A competent magical HR representative.
- The TVA's animated interface aesthetic.
- Dry Portal-style humour.

She understands the organization better than the intern and treats absurd assignments as normal workplace activities.

She should be amusing, occasionally condescending and professionally indifferent.

She is a character within the game world, not a self-aware AI or fourth-wall-breaking narrator by default.

### Assistant Presentation

The assistant should support expressive animations, potentially including:

- Idle.
- Blinking.
- Looking around.
- Laughing.
- Happiness.
- Sly expressions.
- Sarcasm.
- Anger.
- Squinting.
- Eye rolling.
- Exaggerated sadness.

Some of these animations were previously created; others were discussed. Inspect the actual assets before implementing anything.

### Assistant Gameplay Responsibilities

The assistant may:

- Welcome the intern.
- Introduce mechanics.
- React to the first wire connection.
- Explain a failed interaction.
- React to early or late detonations.
- Celebrate successful solutions.
- Provide idle commentary.
- Deliver contextual hints.
- Introduce new work orders.
- Participate in narrative transitions.

The preferred presentation is audio-first, avoiding intrusive dialogue boxes.

Tutorial reactions should ideally be event-driven.

Repeated actions should not cause excessive repeated dialogue.

The assistant must not become an obstacle to experimentation.

---

## 11. Art Direction

### Overall Style

Whimsical, stylized, low-poly dark fantasy.

The environment should feel handmade, theatrical, slightly grimy and deliberately absurd.

Avoid realistic medieval fantasy or overly generic fantasy assets.

The intended visual identity combines:

- Magical fantasy objects.
- Outdated surveillance equipment.
- Household appliances.
- Improvised mechanical contraptions.
- Corporate villain aesthetics.
- Warm workshop lighting.
- Slightly sinister decorative elements.

The combination of magical and mundane objects is a major part of the game's charm.

### Node Design

Every device should communicate its personality and mechanical behaviour through its appearance.

Examples:

- A candle represents time passing.
- A rice cooker represents an improvised timing device.
- A mechanical monkey represents repeating behaviour.
- A battery represents accumulation.
- A traffic light represents conditional passage.

Devices should remain visually distinct even when several are visible simultaneously.

### Readability Priorities

Visual readability is more important than decorative complexity.

Known areas of concern from previous development discussions include:

- Dungeon doors blending into the environment.
- Bomb locations being difficult to identify.
- Circuit wires becoming cluttered.
- Nodes overlapping or competing with the CRT.
- Insufficient indication of active node states.
- Difficulty tracking complicated simulations.

Visual improvements should address these issues without removing the game's physical, diegetic identity.

### Animation and Visual Effects

Interactions should feel responsive and physical.

Potential feedback includes:

- Devices shaking or moving during activation.
- Candle flames changing.
- Mechanical objects animating.
- Connector highlights.
- Wire signal effects.
- Door movement.
- Magical portal effects.
- CRT reactions.
- Exaggerated bomb explosions.

Visual spectacle should reinforce gameplay events rather than obscure them.

---

## 12. Audio Direction

Audio should play an important role in communicating the simulation.

Potential audio layers include:

- Workshop ambience.
- Magical machinery.
- Mechanical ticking.
- Electrical or magical signal sounds.
- Wire connection and disconnection sounds.
- Device-specific activation sounds.
- Dungeon movement.
- Door and teleporter sounds.
- Explosion sounds.
- Assistant dialogue.
- Success and failure feedback.

The contraption itself should feel like a machine coming alive.

Successful puzzle completion should receive particularly strong and recognizable audio feedback.

Failure should be informative and entertaining rather than punishing.

---

## 13. Feature Inventory

### Core Gameplay Features

- Handcrafted timing puzzles.
- Predefined node inventory per level.
- Physical circuit wiring.
- Multiple timing and logic devices.
- Directional signal propagation.
- Hero traversal simulation.
- Dungeon junction and connection system.
- Dynamic door states.
- Branching dungeon routes.
- Teleporters.
- Bomb activation.
- Success and failure evaluation.
- Simulation reset and experimentation.
- Level-specific configuration.

### Presentation Features

- Fixed-camera workshop.
- Physical workbench.
- CRT dungeon display.
- Distinctive node models.
- Connector and wire presentation.
- Magical environmental effects.
- Animated dungeon mechanisms.
- Explosion feedback.

### Tutorial and Information Features

- Wizard's field book.
- Dungeon blueprint information.
- Travel-time information.
- Node reference material.
- Contextual tutorial events.
- Magical assistant.
- Storybook introduction.
- Timeline or event-history presentation.

### Exploratory Features

- Optional side puzzles.
- Distributed narrative clues.
- Environmental mysteries.
- Additional simulation objectives.
- Advanced contraptions.
- More complex interactions between existing mechanics.

### Developer Tooling Opportunities

- Level configuration inspector.
- Level validation.
- Circuit event tracing.
- Simulation debugger.
- Known-solution recording and replay.
- Automated level generation from approved specifications.
- Regression testing.
- Alternative solution exploration.

Developer tools should support the existing game rather than introduce unnecessary new runtime architecture.

---

## 14. Design Pillars

### Simple Rules, Complex Interactions

Individual mechanics should be easy to understand. Interesting puzzles emerge when these mechanics interact.

### Physical Contraptions

The game should feel like manipulating real objects in a magical workshop rather than completing an abstract programming assignment.

### Predictable but Entertaining

The simulation should be reliable enough to reason about while remaining entertaining to observe.

### Experimentation Without Punishment

Players should feel comfortable attempting unusual solutions and learning from mistakes.

### Readability Before Decoration

Players must be able to understand what they are seeing, what changed and why.

### Satisfaction Through Execution

Watching a successful contraption execute should be as important as discovering the solution.

### Absurd Workplace Villainy

The world, dialogue, objects and presentation should reinforce the fantasy of working an ordinary job for an extraordinary evil organization.

### Compact and Focused

BIY should remain an achievable indie puzzle game.

Prioritize polishing the central experience over expanding the number of systems.

---

## 15. Non-Goals

Unless explicitly approved, BIY is not intended to become:

- An unrestricted sandbox circuit builder.
- A factory automation game.
- A traditional tower defence game.
- An action combat game.
- A dungeon construction simulator.
- A real-time strategy game.
- A procedural puzzle game.
- A large open-world adventure.
- A complex narrative RPG.
- A scientifically accurate electronics simulator.

The player solves authored logic and timing problems using physical contraptions and indirect manipulation of the dungeon.

---

## 16. Technical Context

The project is an existing Unity 6 game containing established scripts, scenes, prefabs, assets and gameplay systems.

Previously discussed technical elements include:

- ScriptableObject-based LevelData.
- Preconfigured node prefabs.
- Dungeon prefabs.
- Junction-based dungeon traversal.
- Signal-driven node behaviour.
- LineRenderer-based wires.
- Unity Input System.
- CRT rendering using RenderTextures.
- URP materials and shaders.
- Animated assistant sprites.
- Event-driven tutorial concepts.
- Simulation management.

These describe historical development context and must be verified against the repository.

The current project should not be rewritten to match an assumed architecture.

Existing working systems should be preserved and incrementally improved.

---

## 17. Instructions for Development Agents

This document describes the intended game, creative direction and previously discussed features.

It is not a reliable inventory of currently implemented functionality.

When onboarding:

1. Inspect the actual codebase.
2. Inspect existing scenes, prefabs and serialized configuration.
3. Compare implemented behaviour with this design document.
4. Document discrepancies.
5. Classify features as implemented, partial, planned, experimental or obsolete.
6. Identify existing systems that can be reused.
7. Preserve functioning gameplay.
8. Do not implement missing features without an approved task.
9. Do not introduce architectural changes solely because they appear in historical design discussions.
10. Raise unresolved design questions instead of silently inventing answers.

When implementing features, prioritize:

- Existing gameplay compatibility.
- Player comprehension.
- Predictable simulation.
- Simple interaction.
- Satisfying feedback.
- Maintainability.
- Efficient solo development.

Technical correctness does not automatically mean good game design. Puzzle difficulty, humour, aesthetics, pacing and enjoyment require human playtesting and approval.

The ultimate goal is to deliver a polished, memorable puzzle game where players feel clever for building absurd magical contraptions that actually work.