using System;
using UnityEngine;

// One requested operation. Duration belongs to the step, not to its wiring node.
[Serializable]
public class MachineStepDefinition
{
    public string stepName = "Operation";
    public string stepId = "operation";
    [Min(0f)] public float duration = 1f;
    [Min(0f)] public float minDelay = 0f;
    [Min(0f)] public float maxDelay = 1f;
}

[CreateAssetMenu(menuName = "BIY/Machine/Recipe", fileName = "NewMachineRecipe")]
public class MachineRecipe : ScriptableObject
{
    public string recipeName = "New machine recipe";
    [TextArea(2, 4)] public string description;
    [Tooltip("Zero disables the attempt deadline.")]
    [Min(0f)] public float attemptTimeout = 0f;
    [Tooltip("Starts at Run. Every later range is measured from the previous step's completion.")]
    public MachineStepDefinition[] steps = Array.Empty<MachineStepDefinition>();
}
