using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// One authored machine world. It has no dependency on heroes, routes or bombs.
// A MachineRecipe describes the expected ordered operations and their timing windows.
public class MachineRoot : MonoBehaviour
{
    [Header("Authored configuration")]
    public MachineRecipe recipe;
    public List<MachineTarget> operations = new List<MachineTarget>();

    [Header("Presentation")]
    public string resultTitle = "Order complete";
    [TextArea(2, 4)] public string successMessage = "Perfect timing, intern. Management is mildly impressed.";
    [TextArea(2, 4)] public string failureMessage = "Check the recipe and countdowns, then try again.";

    [Header("Events")]
    public UnityEvent onResultShown = new UnityEvent();
    public UnityEvent onReset = new UnityEvent();

    public bool IsRunning { get; private set; }
    public bool HasResult { get; private set; }
    public int CompletedSteps { get; private set; }
    public int CurrentStep => CompletedSteps;
    public float TimeSinceLastStep { get; private set; }
    public float Elapsed { get; private set; }
    public MachineOutcome LastOutcome { get; private set; }
    public string LastDetail { get; private set; } = "";
    public MachineTarget ActiveOperation { get; private set; }
    public bool CanRun => !configurationInvalid && recipe != null && recipe.steps != null &&
        recipe.steps.Length > 0 && !IsRunning && !HasResult;

    private readonly Dictionary<string, MachineTarget> byId = new Dictionary<string, MachineTarget>(StringComparer.Ordinal);
    private bool subscribed;
    private bool configurationInvalid;

    private void Awake()
    {
        BuildLookup();
        if (recipe == null)
            Debug.LogError("MachineRoot has no MachineRecipe assigned.", this);
    }

    private void OnEnable()
    {
        if (!subscribed && SimulationManager.Instance != null)
        {
            SimulationManager.Instance.onNewEvent.AddListener(OnSimulationEvent);
            subscribed = true;
        }
    }

    private void OnDisable()
    {
        if (subscribed && SimulationManager.Instance != null)
            SimulationManager.Instance.onNewEvent.RemoveListener(OnSimulationEvent);
        subscribed = false;
    }

    private void OnSimulationEvent(SimulationEvent evt)
    {
        if (evt.EventType == SimulationEventType.StartSimulation && !IsRunning && !HasResult)
            BeginAttempt();
    }

    // Called by LevelLoader when a level supplies a recipe override.
    public void Configure(MachineRecipe newRecipe)
    {
        recipe = newRecipe;
        BuildLookup();
    }

    public void BuildLookup()
    {
        configurationInvalid = false;
        byId.Clear();
        foreach (var target in operations)
        {
            if (target == null) continue;
            target.Initialize(this);
            if (string.IsNullOrWhiteSpace(target.operationId))
            {
                configurationInvalid = true;
                Debug.LogError($"{target.name} has no operationId.", target);
            }
            else if (!byId.TryAdd(target.operationId, target))
            {
                configurationInvalid = true;
                Debug.LogError($"Duplicate machine operationId '{target.operationId}' on {target.name}.", target);
            }
        }
        if (recipe == null)
        {
            configurationInvalid = true;
            return;
        }
        if (recipe.attemptTimeout < 0f)
        {
            configurationInvalid = true;
            Debug.LogError($"Recipe '{recipe.name}' has a negative attemptTimeout.", this);
        }
        if (recipe.steps == null || recipe.steps.Length == 0)
        {
            configurationInvalid = true;
            Debug.LogError($"Recipe '{recipe.name}' has no steps.", recipe);
            return;
        }
        for (int i = 0; i < recipe.steps.Length; i++)
        {
            var step = recipe.steps[i];
            if (step == null || string.IsNullOrWhiteSpace(step.stepId) || !byId.ContainsKey(step.stepId))
            {
                configurationInvalid = true;
                Debug.LogError($"Recipe '{recipe.name}' step {i + 1} has no matching MachineTarget operation.", this);
            }
            if (step != null && (step.minDelay < 0f || step.maxDelay < step.minDelay || step.duration < 0f))
            {
                configurationInvalid = true;
                Debug.LogError($"Recipe '{recipe.name}' step {i + 1} has invalid duration or delay range.", this);
            }
        }
    }

    public MachineTarget FindOperation(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        return byId.TryGetValue(id, out var target) ? target : null;
    }

    public void BeginAttempt()
    {
        if (configurationInvalid || recipe == null || recipe.steps == null || recipe.steps.Length == 0)
        {
            Debug.LogError("Cannot run a machine with an invalid recipe or operation list.", this);
            return;
        }
        ResetAttempt();
        IsRunning = true;
        HasResult = false;
        LastOutcome = MachineOutcome.None;
        LastDetail = "";
        Elapsed = 0f;
        TimeSinceLastStep = 0f;
    }

    public void ReceiveCommand(MachineTarget target)
    {
        if (target == null) return;
        if (HasResult)
        {
            target.onOperationRejected.Invoke();
            return;
        }
        if (!IsRunning || recipe == null)
        {
            LastOutcome = MachineOutcome.OutsideRun;
            LastDetail = $"{target.displayName} arrived while the machine was idle. Press RUN first.";
            target.onOperationRejected.Invoke();
            Debug.Log(LastDetail, target);
            return;
        }
        if (ActiveOperation != null)
        {
            Fail(MachineOutcome.Busy,
                $"{target.displayName} arrived while {ActiveOperation.displayName} had {ActiveOperation.TimeRemaining:0.0} s remaining.");
            target.onOperationRejected.Invoke();
            return;
        }
        if (CompletedSteps >= recipe.steps.Length)
        {
            Fail(MachineOutcome.WrongStep,
                $"{target.displayName} was an extra operation; the recipe was already finished.");
            target.onOperationRejected.Invoke();
            return;
        }

        var step = recipe.steps[CompletedSteps];
        if (step == null || !string.Equals(step.stepId, target.operationId, StringComparison.Ordinal))
        {
            Fail(MachineOutcome.WrongStep,
                $"Expected {DisplayStep(step)}; received {target.displayName}.");
            target.onOperationRejected.Invoke();
            return;
        }

        float since = TimeSinceLastStep;
        if (since + 0.0001f < step.minDelay)
        {
            Fail(MachineOutcome.Early,
                $"{target.displayName} arrived too early: {since:0.00} s after {(CompletedSteps == 0 ? "RUN" : "the previous completion")}; wait {step.minDelay:0.00}-{step.maxDelay:0.00} s.");
            target.onOperationRejected.Invoke();
            return;
        }
        if (since > step.maxDelay + 0.0001f)
        {
            Fail(MachineOutcome.Late,
                $"{target.displayName} arrived too late: {since:0.00} s after {(CompletedSteps == 0 ? "RUN" : "the previous completion")}; the window was {step.minDelay:0.00}-{step.maxDelay:0.00} s.");
            target.onOperationRejected.Invoke();
            return;
        }

        ActiveOperation = target;
        target.BeginOperation(step.duration);
        LastDetail = $"Accepted {target.displayName} (step {CompletedSteps + 1}/{recipe.steps.Length}) at {Elapsed:0.00} s.";
        Debug.Log(LastDetail, target);
    }

    private void Update()
    {
        if (!IsRunning) return;
        float scale = SimulationManager.Instance != null ? SimulationManager.Instance.simulationTimeScale : 1f;
        float delta = Time.deltaTime * scale;
        if (delta <= 0f) return;
        AdvanceAttempt(delta);
    }

    public void AdvanceAttempt(float deltaTime)
    {
        if (!IsRunning) return;
        Elapsed += deltaTime;
        TimeSinceLastStep += deltaTime;

        if (ActiveOperation != null)
        {
            var target = ActiveOperation;
            target.AdvanceOperation(deltaTime);
            if (!target.IsOperating)
            {
                ActiveOperation = null;
                CompletedSteps++;
                TimeSinceLastStep = 0f;
                LastDetail = $"{target.displayName} finished at {Elapsed:0.00} s (step {CompletedSteps}/{recipe.steps.Length}).";
                Debug.Log(LastDetail, target);
                if (CompletedSteps >= recipe.steps.Length)
                {
                    Succeed();
                    return;
                }
            }
        }

        if (IsRunning && recipe.attemptTimeout > 0f && Elapsed >= recipe.attemptTimeout)
        {
            var next = recipe.steps[Mathf.Min(CompletedSteps, recipe.steps.Length - 1)];
            Fail(MachineOutcome.Timeout,
                $"Order timed out at {Elapsed:0.00} s on {DisplayStep(next)}.");
        }
    }

    private void Succeed()
    {
        LastOutcome = MachineOutcome.Success;
        LastDetail = $"Order complete: {CompletedSteps} of {recipe.steps.Length} steps in {Elapsed:0.00} s.";
        ShowResult();
    }

    private void Fail(MachineOutcome outcome, string detail)
    {
        if (!IsRunning || HasResult) return;
        LastOutcome = outcome;
        LastDetail = detail;
        ShowResult();
    }

    private void ShowResult()
    {
        if (HasResult) return;
        HasResult = true;
        IsRunning = false;
        if (ActiveOperation != null)
        {
            ActiveOperation.CancelOperation();
            ActiveOperation = null;
        }
        if (SimulationManager.Instance != null)
            SimulationManager.Instance.isSimulationRunning = false;
        Debug.Log($"Machine result: {LastOutcome}. {LastDetail}", this);
        onResultShown.Invoke();
    }

    public string DisplayStep(MachineStepDefinition step)
    {
        if (step == null) return "nothing";
        var target = FindOperation(step.stepId);
        if (target != null) return target.displayName;
        return string.IsNullOrWhiteSpace(step.stepName) ? step.stepId : step.stepName;
    }

    public void ResetAttempt()
    {
        IsRunning = false;
        HasResult = false;
        CompletedSteps = 0;
        Elapsed = 0f;
        TimeSinceLastStep = 0f;
        LastOutcome = MachineOutcome.None;
        LastDetail = "";
        ActiveOperation = null;
        foreach (var target in operations)
            if (target != null) target.ResetTarget();
        onReset.Invoke();
    }
}
