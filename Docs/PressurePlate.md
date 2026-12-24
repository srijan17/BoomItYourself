# Pressure plate

Place PressurePlate.prefab under the dungeon root with its Box Collider trigger across the route. A collider tagged Hero entering the trigger presses the tread, flashes the lights and sends one signal. The Mage already has the required Rigidbody. Keep the trigger wide enough for the hero to enter during a physics step.

LevelLoader pairs active plates in hierarchy order with BeginTimerNodeSpawnPoints. Each plate creates its own PlateSignal under its assigned spawn and removes it when the dungeon is destroyed. Wire its output like Begin. Hovering the node highlights the plate. The map uses PlateMarker.prefab.

The three prefabs live in Assets/Prefabs/Dungeons/PressurePlate. CRT Artwork faces the camera at runtime. Pressed, Hover and the table pulse start hidden.
