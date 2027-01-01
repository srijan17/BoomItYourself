using UnityEngine;
using System.Collections.Generic;
[System.Serializable]
public class RouteTime
{
    public float time;
    public string routeId;
}
[System.Serializable]
public class LevelTimerNode
{
    public TimerNodeDefinition timer;
    public string timerName;
    public float maxDuration;
}



[System.Serializable]
public class LevelOutputSignal
{
    public GameObject outputPrefab;
    public SimulationEventType outputType;
    public string targetName;
}

[CreateAssetMenu]
public class LevelData : ScriptableObject
{
    public string[] startingNodes;
    public string bombNode;
    public string levelName;

    public GameObject dungeonPrefab;
    public GameObject[] heroPrefabs;
    public List<RouteTime> routeTimes; // List of times for each route in the level
    public float targetTime;
    public List<LevelTimerNode> timerNodes;

    //Add output signals for each level: prefab and type and target name
    //End timer,  gate1 Timer etc

    // Fix Initialize for timer nodes currently max Timer working incorrectly 

    // Plumb the workshop ouput trigger to dungeon gate etc. cause effect change routes etc 
    [SerializeField]
    public List<LevelOutputSignal> outputSignals;

    [Header("Machine world (empty = dungeon level)")]
    [Tooltip("An authored MachineRoot prefab, interchangeable like a dungeon prefab.")]
    public GameObject machinePrefab;
    [Tooltip("Assign this to use a recipe on the prefab instance. Leave empty to use its own recipe.")]
    public MachineRecipe recipeOverride;
    [Tooltip("Local offset from the levelParent origin; keep the machine's native prefab coordinates.")]
    public Vector3 machineOffset;
    [Tooltip("Optional blue RUN source terminal instantiated on the workbench for machine levels.")]
    public GameObject runSourcePrefab;
    [Tooltip("Offset from the workbench RUN socket in world units.")]
    public Vector3 runSourceOffset;
}
