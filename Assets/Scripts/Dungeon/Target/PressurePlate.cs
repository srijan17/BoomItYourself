using UnityEngine;

[RequireComponent(typeof(HighLightable))]
public sealed class PressurePlate : ITarget
{
    public PlateSignal signalPrefab;
    public RectTransform mapMarker;
    public Transform artwork;
    public Transform tread;
    public GameObject activeLights;
    public float travel = .16f;
    public float flashSeconds = .4f;

    private Vector3 raised;
    private PlateSignal signal;

    private void Awake()
    {
        targetType = TargetType.PressurePlate;
        // Dungeon roots have different yaw. The CRT looks along world +Z.
        artwork.rotation = Quaternion.identity;
        raised = tread.localPosition;
    }

    public void SpawnSignal(Transform spawn)
    {
        signal = Instantiate(signalPrefab, spawn.position, spawn.rotation, spawn);
        signal.GetComponent<HighLighter>().highLightable = GetComponent<HighLightable>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Hero")) return;
        tread.localPosition = raised + Vector3.down * travel;
        activeLights.SetActive(true);
        CancelInvoke(nameof(ResetTarget));
        Invoke(nameof(ResetTarget), flashSeconds);
        if (signal) signal.StartTimer();
    }

    private void OnDestroy()
    {
        if (signal) Destroy(signal.gameObject);
    }

    public override void ResetTarget()
    {
        tread.localPosition = raised;
        activeLights.SetActive(false);
        if (signal) signal.Reset();
    }

    public override void NewEvent(SimulationEvent simEvent) { }
}
