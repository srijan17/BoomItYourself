using TMPro;
using UnityEngine;

[RequireComponent(typeof(AccumulatorTimer))]
public sealed class AccumulatorRenderer : MonoBehaviour
{
    public TMP_Text counter;
    public Transform fill;
    public ParticleSystem lightning;

    private AccumulatorTimer timer;

    private void Awake()
    {
        timer = GetComponent<AccumulatorTimer>();
        timer.onNew.AddListener(() => { lightning.Clear(); Refresh(); });
        timer.onStart.AddListener(() => { lightning.Emit(4); Refresh(); });
        Refresh();
    }

    private void Refresh()
    {
        counter.text = $"{timer.Charge}/{timer.Capacity}";
        fill.localScale = new Vector3(1, (float)timer.Charge / timer.Capacity, 1);
    }
}
