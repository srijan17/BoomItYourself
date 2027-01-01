using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public enum MachineOutcome
{
    None,
    Success,
    WrongStep,
    Early,
    Late,
    Busy,
    Timeout,
    OutsideRun
}

// A machine operation terminal. EndTimer publishes a DoorToggle simulation event
// carrying this target's targetName; the command is evaluated by MachineRoot.
public class MachineTarget : ITarget
{
    [Header("Authored operation")]
    public string operationId = "boil";
    public string displayName = "Boil";
    [TextArea(1, 3)] public string description;
    public string feedbackText = "BOIL";
    public Color feedbackColor = new Color(0.95f, 0.61f, 0.26f);
    public Color workingColor = new Color(0.35f, 1f, 0.76f);
    public string WorkingText => $"ON  {TimeRemaining:0.0}s";

    [Header("CRT feedback")]
    public TMPro.TMP_Text partLabel;
    public Renderer[] litParts;
    public Material hoverMaterial;
    public Material workingMaterial;
    private Material[] idleMaterials;
    private bool wasHovered, wasOperating;

    [Header("Physical feedback")]
    [Tooltip("The physical prop in the machine prefab that moves or lights during this operation.")]
    public Transform mechanism;
    public Vector3 activeOffset = new Vector3(0, 0.16f, 0);
    public Vector3 activeRotation = Vector3.zero;
    public Vector3 activeScale = Vector3.one * 1.07f;
    public Vector3 activeSpin = Vector3.zero;
    [Min(0.05f)] public float effectDuration = 0.8f;

    public UnityEvent onOperationStarted = new UnityEvent();
    public UnityEvent onOperationFinished = new UnityEvent();
    public UnityEvent onOperationRejected = new UnityEvent();

    public bool IsOperating { get; private set; }
    public float TimeRemaining { get; private set; }
    public bool IsHovered => highlight != null && highlight.isHighlighted;
    private HighLightable highlight;

    private Vector3 restPosition;
    private Quaternion restRotation = Quaternion.identity;
    private Vector3 restScale = Vector3.one;
    private Coroutine effect;
    private bool hasPose;
    private bool subscribed;
    private MachineRoot machine;

    private void Awake()
    {
        targetType = TargetType.PressurePlate; // ITarget's serialized category; not a hero plate.
        if (machine == null)
            machine = GetComponentInParent<MachineRoot>();
        CapturePose();
        highlight = GetComponent<HighLightable>();
        if (litParts != null)
            idleMaterials = System.Array.ConvertAll(litParts, part => part != null ? part.sharedMaterial : null);
        RefreshVisuals();
    }

    private void LateUpdate()
    {
        if (wasHovered != IsHovered || wasOperating != IsOperating)
            RefreshVisuals();
        if (IsOperating && partLabel != null)
            partLabel.text = feedbackText + "\n" + WorkingText;
    }

    private void RefreshVisuals()
    {
        wasHovered = IsHovered;
        wasOperating = IsOperating;
        if (partLabel != null)
        {
            partLabel.text = feedbackText;
            partLabel.color = IsOperating ? workingColor : feedbackColor;
        }
        if (idleMaterials == null) return;
        var material = IsOperating ? workingMaterial : IsHovered ? hoverMaterial : null;
        for (int i = 0; i < litParts.Length; i++)
            if (litParts[i] != null) litParts[i].sharedMaterial = material != null ? material : idleMaterials[i];
    }

    private void OnEnable()
    {
        if (!subscribed && SimulationManager.Instance != null)
        {
            SimulationManager.Instance.onNewEvent.AddListener(NewEvent);
            subscribed = true;
        }
    }

    private void OnDisable()
    {
        if (subscribed && SimulationManager.Instance != null)
            SimulationManager.Instance.onNewEvent.RemoveListener(NewEvent);
        subscribed = false;
        CancelOperation();
    }

    public void Initialize(MachineRoot owner)
    {
        machine = owner;
        targetType = TargetType.PressurePlate;
        if (string.IsNullOrWhiteSpace(targetName))
            targetName = operationId;
        CapturePose();
    }

    private void CapturePose()
    {
        if (mechanism == null) return;
        restPosition = mechanism.localPosition;
        restRotation = mechanism.localRotation;
        restScale = mechanism.localScale;
        hasPose = true;
    }

    public override void NewEvent(SimulationEvent simEvent)
    {
        if (simEvent.EventType != SimulationEventType.DoorToggle || simEvent.TargetName != targetName)
            return;
        if (machine == null)
            machine = GetComponentInParent<MachineRoot>();
        if (machine == null)
        {
            Debug.LogError("MachineTarget has no MachineRoot. Load it from a machine level.", this);
            return;
        }
        machine.ReceiveCommand(this);
    }

    public void BeginOperation(float seconds)
    {
        IsOperating = true;
        TimeRemaining = seconds;
        PlayEffect();
        onOperationStarted.Invoke();
    }

    public void AdvanceOperation(float deltaTime)
    {
        if (!IsOperating) return;
        TimeRemaining = Mathf.Max(0f, TimeRemaining - deltaTime);
        if (TimeRemaining <= 0f) FinishOperation();
    }

    public void FinishOperation()
    {
        if (!IsOperating) return;
        IsOperating = false;
        TimeRemaining = 0f;
        onOperationFinished.Invoke();
    }

    public void CancelOperation()
    {
        IsOperating = false;
        TimeRemaining = 0f;
        StopEffect();
        RefreshVisuals();
    }

    public override void ResetTarget()
    {
        CancelOperation();
        if (highlight != null) highlight.Unhighlight();
        RefreshVisuals();
    }

    private void StopEffect()
    {
        if (effect != null)
        {
            StopCoroutine(effect);
            effect = null;
        }
        RestorePose();
    }

    private void RestorePose()
    {
        if (!hasPose || mechanism == null) return;
        mechanism.localPosition = restPosition;
        mechanism.localRotation = restRotation;
        mechanism.localScale = restScale;
    }

    private void PlayEffect()
    {
        if (mechanism == null || !hasPose || !isActiveAndEnabled) return;
        if (effect != null) StopCoroutine(effect);
        effect = StartCoroutine(EffectRoutine());
    }

    private IEnumerator EffectRoutine()
    {
        float enter = Mathf.Max(0.05f, effectDuration * 0.5f);
        Vector3 activePosition = restPosition + activeOffset;
        Quaternion activePoseRotation = restRotation * Quaternion.Euler(activeRotation);
        Vector3 activePoseScale = Vector3.Scale(restScale, activeScale);

        for (float t = 0f; t < enter; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / enter);
            mechanism.localPosition = Vector3.LerpUnclamped(restPosition, activePosition, k);
            mechanism.localRotation = Quaternion.SlerpUnclamped(restRotation, activePoseRotation, k);
            mechanism.localScale = Vector3.LerpUnclamped(restScale, activePoseScale, k);
            yield return null;
        }
        mechanism.localPosition = activePosition;
        mechanism.localRotation = activePoseRotation;
        mechanism.localScale = activePoseScale;

        while (IsOperating)
        {
            if (activeSpin.sqrMagnitude > 0.0001f)
                mechanism.Rotate(activeSpin * Time.deltaTime, Space.Self);
            yield return null;
        }

        Vector3 fromPosition = mechanism.localPosition;
        Quaternion fromRotation = mechanism.localRotation;
        Vector3 fromScale = mechanism.localScale;
        for (float t = 0f; t < enter; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / enter);
            mechanism.localPosition = Vector3.LerpUnclamped(fromPosition, restPosition, k);
            mechanism.localRotation = Quaternion.SlerpUnclamped(fromRotation, restRotation, k);
            mechanism.localScale = Vector3.LerpUnclamped(fromScale, restScale, k);
            yield return null;
        }
        RestorePose();
        effect = null;
    }

    public override string ToString() => $"{displayName} [{operationId}]";
}
