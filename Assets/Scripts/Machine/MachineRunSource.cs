using UnityEngine;

// A blue workbench source supplied to machine work orders. It emits the existing
// Start/Complete timer pulse at Run, so the player can wire RUN into timers and
// command terminals with the normal TimerPort and WireNode system.
public class MachineRunSource : ITimerNode
{
    [Tooltip("Optional visual pulse shown briefly when RUN releases the source.")]
    public GameObject pulse;

    public override void StartTimer()
    {
        onStart.Invoke();
        onComplete.Invoke();
    }

    public override void PauseTimer() { }
    public override void UpdateMaxDuration(float value) => maxDuration = value;

    public override void Reset()
    {
        StopAllCoroutines();
        timeElapsed = 0f;
        timerState = TimerState.Idle;
        if (pulse != null) pulse.SetActive(false);
        onNew.Invoke();
    }

    private void OnEnable()
    {
        if (SimulationManager.Instance != null)
            SimulationManager.Instance.onNewEvent.AddListener(OnSimulationEvent);
    }

    private void OnDisable()
    {
        if (SimulationManager.Instance != null)
            SimulationManager.Instance.onNewEvent.RemoveListener(OnSimulationEvent);
    }

    private void OnSimulationEvent(SimulationEvent evt)
    {
        if (evt.EventType != SimulationEventType.StartSimulation) return;
        timerState = TimerState.Completed;
        timeElapsed = maxDuration;
        if (pulse != null)
        {
            pulse.SetActive(true);
            if (isActiveAndEnabled) StartCoroutine(FlashPulse());
        }
        StartTimer();
    }

    private System.Collections.IEnumerator FlashPulse()
    {
        yield return new WaitForSeconds(0.35f);
        if (pulse != null) pulse.SetActive(false);
    }
}
