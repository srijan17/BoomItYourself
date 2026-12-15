# Unity and serialized setup

## Assets relevant to the design brief

Use [GameDesignDocument.md](GameDesignDocument.md) §§3, 6 and 10–12 to interpret the intended presentation. These checks distinguish available assets from integrated features.

- **Assistant.** Assets/Assistant/Assistant.controller names Normal, Blink, Laugh and LookAround. Matching .anim files exist alongside it. Additional proposed expressions such as eye rolls and squinting were not verified. Inspect the live Animator and voice AudioSource separately from the Mock sequence.
- **Hero.** The loader uses Assets/Prefabs/DungeonHeros/Mage.prefab. No named Sleep or Wake state appeared in the inspected Assets/Animation and Assets/Dungeon controllers. Check the actual prefab's Animator binding before estimating sleep animation work.
- **Workshop.** Inspect TableCam at both scroll extremes. Check connector colors on the actual nested timer prefabs and track valid directions through TimerPort. The design calls for blue outputs and red inputs. No green-port rule has been approved.
- **Dungeon.** Inspect DungeonCam through the TV surface at gameplay scale. Compare barrier visibility and bomb position against the map. Assets/Prefabs/Dungeons/Portal.prefab and Portal 1.prefab establish art availability only.
- **Reference material.** Compare Assets/Prefabs/Book/Book.prefab, the Pages object in lightingImprove, bookTest and the MapDrawer references. Check visible content separately from working page animation. No dedicated timeline board or storybook opening was established by the audit.

## Editor and packages

ProjectSettings/ProjectVersion.txt and MCP instance BoomItYourself@26230c3e68c07c27 agreed on Windows Editor 6000.5.6f1 (0e0577a1a2ac). ProjectSettings/ProjectSettings.asset sets product BoomItYourself and activeInputHandler 1. EditorSettings.asset uses serialization mode 2. GraphicsSettings.asset points to Assets/Settings/PC_RPAsset.asset.

Packages/manifest.json requests URP 17.7.0, Input System 1.20.2, uGUI 2.7.0, Splines 2.9.2, Test Framework 1.9.0, ProBuilder 6.1.4, AI Navigation 2.0.17, AI Assistant 2.17.0-pre.1, Inference 2.6.1, Visual Scripting 1.9.13, Multiplayer Center 1.0.0, Collab Proxy 2.15.0, Rider 3.0.38 and Visual Studio 2.0.29 plus engine modules. MCP is a local manifest addition. Packages/packages-lock.json exists locally and was absent from git ls-files. No dependency changes were made.

## Scene inventory under Assets/Scenes

| Scene | Evidence |
|---|---|
| LevelBasic.unity | Sole enabled entry in ProjectSettings/EditorBuildSettings.asset. StartTimer callback, WireManager, SimulationManager, LevelChecker, RouteManager, HeroRunner2 and CRT dependencies. No LevelLoader dependency. |
| lightingImprove.unity | Open, clean editor scene inspected through MCP. Dynamic levels, tutorial, map, book, CRT and workbench. Absent from build list. |
| SampleScene.unity | Disabled build entry. StartTimer and earlier wiring and simulation setup. |
| TikTok.unity | StartTimer, CRT and several hero prefab dependencies. |
| RoutePOC.unity | StartJourney callback and junction routing. |
| bookTest.unity | PreviousPage and NextPage callbacks. |

Inactive-scene evidence comes from MCP AssetDatabase dependency queries and scene YAML. Dependencies include inactive objects. Only lightingImprove was inspected as a live hierarchy.

## lightingImprove reference checks

- Systems has enabled WireManager, SimulationManager, RouteManager, LevelLoader and SimpleStartMenu. LevelChecker is disabled with simulationManager and simpleStartMenu assigned. Verify its Awake subscription in play.
- WireManager references TableCam, InteractionPlane (also WireInteractionBoundary), WirePrefab, Systems audio and MetalGrateMaterial. Pulse prefab and cursor textures are empty. TableCam has CameraMover with Workbench/Scroll. Build settings reference Assets/PlayerInput.inputactions. Assets/InputSystem_Actions.inputactions also exists.
- LevelLoader references DungeonRoot, Dungeon, HeroRoot, TimerParent, EndParent, five timer positions, three output positions, Bomb and MapDrawer. currLevelData is empty. BeginTimer is active. Several manually placed timer and dungeon examples are inactive.
- Systems RouteManager references RouteHover, RouteExplainer, RouteRenderer, RouteRender and A. routeDurationsText is empty. MapDrawer references MapPoint and Route with door and bomb sprites.
- DungeonCam targets Assets/Materials/TV/CRT.renderTexture. TV uses CRTCam.mat with Universal Render Pipeline/Lit and the CRT texture. CRT.shadergraph exists beside it. The inspected TV material does not select that graph.
