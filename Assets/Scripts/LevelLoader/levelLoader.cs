using UnityEngine;
using System.Collections.Generic;



public class LevelLoader : MonoBehaviour
{   public int currentLevelIndex=-1;
    public List<LevelData> levels; // List of levels to load

    public SimulationManager simulationManager; // Reference to the SimulationManager
    public RouteManager routeManager; // Reference to the RouteManager
    public GameObject levelParent; // Parent object to hold the loaded level
    public GameObject routeParent; // Parent object to hold the loaded route
    public GameObject heroParent; // Parent object to hold the loaded hero
    public LevelData currLevelData;
    public GameObject bombPrefab; // Reference to the bomb prefab

    public GameObject timerRoot; // Parent object to hold the loaded timer nodes
    public GameObject endTimerRoot; // Parent object to hold the loaded end timer nodes

    [SerializeField] public List<Transform> TimerNodeSpawnPoints;
    [SerializeField] public List<Transform> EndTimerNodeSpawnPoints;
    [SerializeField] public List<Transform> BeginTimerNodeSpawnPoints;
    [SerializeField] private Transform machineRunSourceSpawnPoint;
    [UnityEngine.Serialization.FormerlySerializedAs("machineOutputSpawnPoints")]
    [SerializeField] private List<Transform> machineTimerSpawnPoints = new List<Transform>();
    private GameObject machineRunSourceInstance;

    //parent for timer loading
    // level data needs all timer nodes
    // generate timer nodes based on the level data
    // reset handles that 
    
    

    //TEMPORARY  WILL ADD END NODE INSTANTIATE AND GAME NODE ISNTANTE
    // public EndTimer endTimer;

    //Temp Map Loader 
    public MapDrawer mapDrawer; // Reference to the MapDrawer for previewing the map

    public bool CurrentLevelIsMachine => currLevelData != null && currLevelData.machinePrefab != null;

    public MachineRoot CurrentMachine =>
        levelParent == null ? null : levelParent.GetComponentInChildren<MachineRoot>();

    public void ResetAndLoadHero()
    {
        MachineRoot machineRoot = CurrentMachine;
        if (currLevelData != null && machineRoot != null)
        {
            // Keep the workbench circuit and moved timers intact; reset their state in place.
            foreach (ITimerNode timer in timerRoot.GetComponentsInChildren<ITimerNode>(true))
                timer.Reset();
            foreach (EndTimer output in endTimerRoot.GetComponentsInChildren<EndTimer>(true))
                output.Reset();
            if (machineRunSourceInstance != null)
            {
                ITimerNode source = machineRunSourceInstance.GetComponent<ITimerNode>();
                if (source != null) source.Reset();
            }
            machineRoot.ResetAttempt();
            return;
        }
        DungeonRoot dungeonRoot = levelParent.GetComponentInChildren<DungeonRoot>();
        if(currLevelData != null && dungeonRoot != null)
        {
            ResetHero(currLevelData, dungeonRoot);
        }
        InstantiateTimerNodes();
        InstantiateBomb(currLevelData.bombNode, dungeonRoot);
        ResetTargets(currLevelData,dungeonRoot);
        InstantiateOutput();
    }

    // Stops pending timer work after a machine outcome while keeping wires and moved devices intact.
    public void HaltActiveTimers()
    {
        if (timerRoot != null)
        {
            foreach (ITimerNode timer in timerRoot.GetComponentsInChildren<ITimerNode>(true))
            {
                if (timer == null) continue;
                if (timer.timerState != TimerState.Idle)
                    timer.Reset();
            }
        }
        if (endTimerRoot != null)
        {
            foreach (EndTimer output in endTimerRoot.GetComponentsInChildren<EndTimer>(true))
                if (output != null) output.Reset();
        }
    }

    public void InstantiateOutput(){
        //Clear existing end nodes
        EndTimer[] existingendTimerNodes = endTimerRoot.GetComponentsInChildren<EndTimer>();

        List<ITarget> targets = new List<ITarget>(levelParent.gameObject.GetComponentsInChildren<ITarget>());

        if (existingendTimerNodes != null)
        {
            foreach (EndTimer timerNode in existingendTimerNodes)
            {
                Destroy(timerNode.gameObject);
            }
        }
        if(currLevelData != null)
        {
            var outputSpawns = EndTimerNodeSpawnPoints;
            for(int i = 0; i < currLevelData.outputSignals.Count; i++)
            {
                LevelOutputSignal endTimerNodeData = currLevelData.outputSignals[i];
                if(i >= outputSpawns.Count || outputSpawns[i] == null)
                {
                    Debug.LogError($"Missing EndTimer spawn point {i} for {currLevelData.name}.", this);
                    continue;
                }
                if (endTimerNodeData == null || endTimerNodeData.outputPrefab == null)
                {
                    Debug.LogError($"Missing output prefab {i} for {currLevelData.name}.", this);
                    continue;
                }
                Transform spawnPoint = outputSpawns[i];
                GameObject endTimerInstance = Instantiate(endTimerNodeData.outputPrefab, spawnPoint.position, Quaternion.identity);
                endTimerInstance.transform.SetParent(endTimerRoot.transform);

                EndTimer endTimerComponent = endTimerInstance.GetComponent<EndTimer>();
                HighLighter highLighterComponent = endTimerInstance.GetComponent<HighLighter>();

                //Find relevant target for the end timer node
                ITarget target = targets.Find(t => t.targetName == endTimerNodeData.targetName);
                if(target == null)
                {
                    Debug.LogError($"No target named '{endTimerNodeData.targetName}' for {currLevelData.name} output {i}.", this);
                    continue;
                }
                if (endTimerComponent != null)
                {
                    endTimerComponent.Target = target;
                    endTimerComponent.eventType = endTimerNodeData.outputType;
                }
                if (highLighterComponent != null)
                    highLighterComponent.highLightable = target.GetComponent<HighLightable>();
                if (target is MachineTarget operation && endTimerInstance.TryGetComponent(out MachineTerminalView view))
                {
                    endTimerInstance.name = operation.feedbackText + " input";
                    view.Bind(operation);
                }
            }
        }
    }

    public void InstantiateTimerNodes(){
        //Clear existing timer nodes
        ITimerNode[] existingTimerNodes = timerRoot.GetComponentsInChildren<ITimerNode>();
        if (existingTimerNodes != null)
        {
            foreach (ITimerNode timerNode in existingTimerNodes)
            {
                Destroy(timerNode.gameObject);
            }
        }
        if(currLevelData != null)
        {
            var timerSpawns = CurrentLevelIsMachine && machineTimerSpawnPoints.Count > 0
                ? machineTimerSpawnPoints : TimerNodeSpawnPoints;
            for(int i = 0; i < currLevelData.timerNodes.Count; i++)
            {
                LevelTimerNode timerNodeData = currLevelData.timerNodes[i];
                if(timerNodeData != null && timerNodeData.timer != null &&
                   timerNodeData.timer.timerNode != null &&
                   i < timerSpawns.Count && timerSpawns[i] != null)
                {
                    Transform spawnPoint = timerSpawns[i];
                    GameObject timerNodeInstance = Instantiate(timerNodeData.timer.timerNode, spawnPoint.position, Quaternion.identity);
                    timerNodeInstance.name = timerNodeData.timerName;
                    ITimerNode timerNodeComponent = timerNodeInstance.GetComponent<ITimerNode>();
                    if (timerNodeComponent != null)
                        timerNodeComponent.UpdateMaxDuration(timerNodeData.maxDuration);
                    timerNodeInstance.transform.SetParent(timerRoot.transform);
                }
            }
        }

    }
    private void ResetHero(LevelData levelData, DungeonRoot dungeonRoot)
    {
        
        // Destroy any existing hero instances
        HeroRunner2[] existingHeroes = heroParent.GetComponentsInChildren<HeroRunner2>();
        if (existingHeroes != null)
        {
            foreach (HeroRunner2 hero in existingHeroes)
            {
                Destroy(hero.gameObject);
            }
        }
        for (int i = 0; i < levelData.heroPrefabs.Length; i++)
        {
            GameObject heroInstance = Instantiate(levelData.heroPrefabs[i], heroParent.transform);
            heroInstance.name = "Hero";
            Junction startingJunction = dungeonRoot.GetJunctionByName(levelData.startingNodes[i]);
            HeroRunner2 heroRunner = heroInstance.GetComponent<HeroRunner2>();
            if (heroRunner != null){
                heroRunner.startingJunction = startingJunction; // Set the starting junction for the hero
                heroRunner.routeManager = routeManager; // Set the reference to the RouteManager
            }
            else{
                Debug.LogError("HeroRunner2 component not found on the hero prefab.");
            }
        }

        routeManager.startingJunction = dungeonRoot.Routes[0]; // Set the starting junction for the route manager
    }

    public void InstantiateBomb(string JunctionName,DungeonRoot dungeonRoot){
        //Delete ExistingBombs
         BombTarget[] existingBombs = dungeonRoot.gameObject.GetComponentsInChildren<BombTarget>();
        if (existingBombs != null)
        {
            foreach (BombTarget bomb in existingBombs)
            {
                // Exclude the previous target from this frame's output lookup.
                bomb.gameObject.SetActive(false);
                Destroy(bomb.gameObject);
            }
        }
        Junction targetJunction = dungeonRoot.GetJunctionByName(JunctionName);
        if(targetJunction != null){
            // Instantiate the bomb at the target junction
            // Assuming you have a bomb prefab and a method to place it at the junction
            GameObject bombInstance = Instantiate(bombPrefab, targetJunction.transform.position, Quaternion.identity);
            bombInstance.name = "Bomb";
            bombInstance.transform.SetParent(dungeonRoot.transform); // Set the bomb as a child of the dungeon root
            // endTimer.Target = bombInstance.GetComponent<BombTarget>();
        }
        else{
            Debug.LogError($"Junction with name {JunctionName} not found in the dungeon.");
        }
    }

    public void ResetTargets(LevelData levelData, DungeonRoot dungeonRoot)
    {
        if (dungeonRoot == null) return;
        ITarget[] targets = dungeonRoot.gameObject.GetComponentsInChildren<ITarget>();
        foreach (ITarget target in targets)
        {
            target.ResetTarget();
        }
    }
    public void LoadLevel(LevelData levelData)
    {
        LoadLevelAt(Mathf.Min(currentLevelIndex + 1, levels.Count - 1));
    }

    public void LoadLevelAt(int index)
    {
        if (index < 0 || index >= levels.Count)
            return;

        currentLevelIndex = index;
        var levelData = levels[index];
        // Destroy any existing level instances
        foreach (Transform child in levelParent.transform)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
        if (machineRunSourceInstance != null)
        {
            machineRunSourceInstance.SetActive(false);
            Destroy(machineRunSourceInstance);
            machineRunSourceInstance = null;
        }
        currLevelData = levelData;

        if (levelData.machinePrefab != null)
        {
            // A machine order has no hero; remove the previous dungeon's runner before it can be found.
            foreach (HeroRunner2 oldHero in heroParent.GetComponentsInChildren<HeroRunner2>(true))
            {
                oldHero.gameObject.SetActive(false);
                Destroy(oldHero.gameObject);
            }
            GameObject machineInstance = Instantiate(levelData.machinePrefab, levelParent.transform);
            machineInstance.name = levelData.levelName;
            machineInstance.transform.localPosition = levelData.machineOffset;
            machineInstance.transform.localRotation = Quaternion.identity;
            MachineRoot machineRoot = machineInstance.GetComponentInChildren<MachineRoot>(true);
            if (machineRoot == null)
            {
                Debug.LogError($"Machine level '{levelData.levelName}' prefab has no MachineRoot.", this);
            }
            else
            {
                if (levelData.recipeOverride != null)
                    machineRoot.Configure(levelData.recipeOverride);
                machineRoot.ResetAttempt();
            }
            InstantiateTimerNodes();
            InstantiateOutput();
            if (levelData.runSourcePrefab != null)
            {
                if (machineRunSourceSpawnPoint == null)
                {
                    Debug.LogError($"Missing RUN source spawn point for machine level '{levelData.levelName}'.", this);
                }
                else
                {
                    machineRunSourceInstance = Instantiate(levelData.runSourcePrefab,
                        machineRunSourceSpawnPoint.position + levelData.runSourceOffset, machineRunSourceSpawnPoint.rotation,
                        machineRunSourceSpawnPoint);
                    machineRunSourceInstance.name = "RunSource";
                    ITimerNode source = machineRunSourceInstance.GetComponent<ITimerNode>();
                    if (source != null) source.Reset();
                }
            }
            if (mapDrawer != null)
                mapDrawer.ClearCanvas();
            return;
        }

        // Load the level prefab
        GameObject levelInstance = Instantiate(levelData.dungeonPrefab, levelParent.transform);
        levelInstance.name = levelData.levelName;

        DungeonRoot dungeonRoot = levelInstance.GetComponent<DungeonRoot>();
        if (dungeonRoot != null && levelData.routeTimes.Count > 0)
        {
            // Allocate times to the routes in the dungeon
            dungeonRoot.AllocateTimesToRoute(levelData.routeTimes);
        }
        else
        {
            Debug.LogError("DungeonRoot component not found on the level prefab.");
        }
        var plates = dungeonRoot.GetComponentsInChildren<PressurePlate>();
        for (int i = 0; i < plates.Length; i++)
        {
            if (i < BeginTimerNodeSpawnPoints.Count && BeginTimerNodeSpawnPoints[i])
                plates[i].SpawnSignal(BeginTimerNodeSpawnPoints[i]);
            else
                Debug.LogError($"Missing BeginTimer spawn point for {plates[i].name}", plates[i]);
        }
        ResetHero(levelData, dungeonRoot);
        InstantiateBomb(levelData.bombNode, dungeonRoot);
        InstantiateTimerNodes();
        InstantiateOutput();
        if(mapDrawer != null){
            //Get all starting Junctions from levelData.startingstartingNodes 
            List<Junction> startingJunctions = new List<Junction>();
            foreach (var startJunctionName in levelData.startingNodes)
            {
                Junction startJunction = dungeonRoot.GetJunctionByName(startJunctionName);
                if (startJunction != null)
                {
                    startingJunctions.Add(startJunction);
                }
                else
                {
                    Debug.LogError($"Starting junction with name {startJunctionName} not found in the dungeon.");
                }
            }
                    mapDrawer.ClearCanvas();
                    if (startingJunctions.Count == 0)
                    {
                        Debug.LogError("No starting junctions found for the map.");
                        return;
                    }
                    mapDrawer.CalibrateMap(startingJunctions);

                    BombTarget[] existingBombs = dungeonRoot.gameObject.GetComponentsInChildren<BombTarget>();
                    List<ITarget> existingTargets = new List<ITarget>();
                    foreach (var bomb in existingBombs)
                    {
                        existingTargets.Add(bomb);
                    }
                    foreach (var target in dungeonRoot.GetTargets())
                    {
                        existingTargets.Add(target);
                    }
                    mapDrawer.DrawMap(startingJunctions, existingTargets);
                    

        }
        // dungeonRoot.Routes[0];
            
        // Load the route prefab
        // GameObject routeInstance = Instantiate(levelData.routePrefab, routeParent.transform);
        // routeInstance.name = levelData.levelName + "_Route";

        // Load the hero prefab

    }
}
