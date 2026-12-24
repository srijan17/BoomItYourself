using UnityEngine;

[RequireComponent(typeof(HighLighter))]
public sealed class PlateSignal : ITimerNode
{
    public GameObject pulse;

    public override void StartTimer()
    {
        pulse.SetActive(true);
        onComplete.Invoke();
    }

    public override void Reset()
    {
        if (pulse) pulse.SetActive(false);
    }

    public override void PauseTimer() { }
    public override void UpdateMaxDuration(float value) { }
}
