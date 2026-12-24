using UnityEngine;

[RequireComponent(typeof(SynchroniserTimer))]
public sealed class SynchroniserRenderer : MonoBehaviour
{
    public Transform blue, green;
    public ParticleSystem hearts, anger;
    public TMPro.TMP_Text counter;
    public float leanDegrees = 15f;

    private float blueLean, greenLean;
    private float blueUntil, greenUntil;
    private float recoilUntil;
    private SynchroniserTimer timer;

    private void Awake()
    {
        timer = GetComponent<SynchroniserTimer>();
        timer.onNew.AddListener(Clear);
        timer.onStart.AddListener(() => blueUntil = Time.time + (float)SynchroniserTimer.Window);
        timer.onPause.AddListener(() => greenUntil = Time.time + (float)SynchroniserTimer.Window);
        timer.onMiss.AddListener(Reject);
        timer.onMatch.AddListener(Kiss);
        Clear();
    }

    private void Reject()
    {
        recoilUntil = Time.time + 0.18f;
        anger.Emit(8);
    }

    private void Kiss()
    {
        recoilUntil = 0;
        anger.Clear();
        blueUntil = greenUntil = Time.time + 0.32f;
        hearts.Emit(6);
    }

    private void Clear()
    {
        recoilUntil = blueUntil = greenUntil = blueLean = greenLean = 0;
        ShowRemaining();
        blue.localRotation = green.localRotation = Quaternion.identity;
        hearts.Clear();
        anger.Clear();
    }

    private void ShowRemaining()
    {
        float remaining = timer.maxDuration - timer.timeElapsed;
        counter.SetText("{0:1}s", Mathf.Ceil(remaining * 10f) / 10f);
    }

    private void LateUpdate()
    {
        ShowRemaining();
        float rest = Time.time < recoilUntil ? -0.8f : 0;
        blueLean = Mathf.MoveTowards(blueLean, Time.time < blueUntil ? 1 : rest, Time.deltaTime * 14);
        greenLean = Mathf.MoveTowards(greenLean, Time.time < greenUntil ? 1 : rest, Time.deltaTime * 14);
        blue.localRotation = Quaternion.Euler(0, 0, -leanDegrees * blueLean);
        green.localRotation = Quaternion.Euler(0, 0, leanDegrees * greenLean);
    }
}
