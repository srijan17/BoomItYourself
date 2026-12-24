using UnityEngine;

public sealed class AccumulatorTimer : ITimerNode
{
    public int Capacity => Mathf.Max(1, Mathf.CeilToInt(maxDuration));
    public int Charge { get; private set; }
    private bool emitting;

    public override void UpdateMaxDuration(float value)
    {
        maxDuration = value;
        Reset();
    }

    public override void Reset()
    {
        Charge = 0;
        timerState = TimerState.Idle;
        onNew.Invoke();
    }

    public override void PauseTimer() { }

    public override void StartTimer()
    {
        // A wire loop can synchronously return our own completion.
        if (emitting) return;
        if (timerState == TimerState.Completed) Charge = 0;
        Charge++;
        timerState = TimerState.Running;
        onStart.Invoke();
        if (Charge < Capacity) return;

        timerState = TimerState.Completed;
        emitting = true;
        try { onComplete.Invoke(); }
        finally { emitting = false; }
    }
}
