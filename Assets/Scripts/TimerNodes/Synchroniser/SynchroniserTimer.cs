using UnityEngine;
using UnityEngine.Events;

public sealed class SynchroniserTimer : ITimerNode
{
    public const double Window = 0.2;
    public UnityEvent onMiss = new UnityEvent();
    public UnityEvent onMatch = new UnityEvent();
    private TimerPortType? pending;
    private double deadline;

    public override void UpdateMaxDuration(float value)
    {
        maxDuration = Mathf.Max(0, value);
        Reset();
    }

    public override void Reset()
    {
        pending = null;
        timeElapsed = 0;
        timerState = TimerState.Idle;
        onNew.Invoke();
    }

    public override void StartTimer() => Receive(TimerPortType.Start, Time.timeAsDouble);
    public override void PauseTimer() => Receive(TimerPortType.Pause, Time.timeAsDouble);

    private void Update() => Tick(Time.timeAsDouble);

    private void Tick(double now)
    {
        if (timerState == TimerState.Running)
        {
            timeElapsed = Mathf.Clamp((float)(now - (deadline - maxDuration)), 0, maxDuration);
            if (now < deadline) return;
            timerState = TimerState.Completed;
            onComplete.Invoke();
            return;
        }
        if (!pending.HasValue || now <= deadline) return;
        pending = null;
        timerState = TimerState.Idle;
        onMiss.Invoke();
    }

    // One pending pulse. Repeating a colour replaces its earlier pulse.
    private void Receive(TimerPortType input, double now)
    {
        Tick(now);
        if (timerState == TimerState.Running) return;
        bool match = pending.HasValue && pending.Value != input;
        pending = match ? (TimerPortType?)null : input;
        timeElapsed = 0;
        deadline = now + (match ? maxDuration : Window);
        timerState = match ? TimerState.Running : TimerState.Idle;
        (input == TimerPortType.Start ? onStart : onPause).Invoke();
        if (match) onMatch.Invoke();
    }
}
