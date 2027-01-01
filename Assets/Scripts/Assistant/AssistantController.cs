
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum AssistantExpression
{
    Normal,
    LookAround,
    Blink,
    Laugh
}

public class AssistantController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private WireManager workbench;
    [SerializeField] private SimulationManager simulation;
    [SerializeField] private Camera dungeonCamera;
    [SerializeField] private TutorialDirector tutorial;

    [Header("CRT expressions")]
    [SerializeField] private Sprite glanceLeft;
    [SerializeField] private Sprite glanceRight;
    [SerializeField] private Sprite concentrating;
    [SerializeField] private Sprite skeptical;
    [SerializeField] private Sprite delighted;
    [SerializeField] private Sprite surprised;

    private Image eyes;
    private RectTransform perch;
    private RectTransform screen;
    private Camera tableCamera;
    private LevelLoader levels;
    private HeroRunner2 hero;
    private Vector2 velocity;
    private Vector2 lastPointer;
    private float lastMotion;
    private float nextWander;
    private float wanderX;
    private float reactionDuration;
    private float reactionRemaining;
    private float nextEditReaction;
    private Sprite reaction;
    private int gaze;

    public bool IsAmbient => workbench != null && simulation != null;
    public Sprite Portrait => eyes != null ? eyes.overrideSprite : null;

    public void ApproveTrainingStep()
    {
        if (IsAmbient)
        {
            nextEditReaction = Time.unscaledTime + 1.6f;
            React(delighted, .85f);
        }
    }

    public void ResetAttention()
    {
        hero = null;
        nextEditReaction = 0;
        if (tutorial == null || !tutorial.IsPlaying)
            Play(AssistantExpression.Normal);
    }

    [Header("Idle Behaviour")]
    [SerializeField] private float minBlinkInterval = 3f;
    [SerializeField] private float maxBlinkInterval = 7f;

    private float nextBlinkTime;
    private bool isVisible = true;

    private static readonly int NormalHash =
        Animator.StringToHash("Normal");

    private static readonly int LookAroundHash =
        Animator.StringToHash("LookAround");

    private static readonly int BlinkHash =
        Animator.StringToHash("Blink");

    private static readonly int LaughHash =
        Animator.StringToHash("Laugh");

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        ScheduleNextBlink();
        if (!IsAmbient)
            return;

        eyes = GetComponent<Image>();
        levels = workbench.GetComponent<LevelLoader>();
        screen = (RectTransform)eyes.canvas.transform;
        tableCamera = eyes.canvas.worldCamera;
        // Laugh animates the image's anchored position. Move its parent independently.
        perch = (RectTransform)transform.parent;
        wanderX = perch.anchoredPosition.x;
        nextWander = Time.unscaledTime + 3f;
    }

    private void OnEnable()
    {
        if (!IsAmbient)
            return;
        workbench.Edited += OnEdit;
        simulation.onNewEvent.AddListener(OnSimulation);
    }

    private void OnDisable()
    {
        if (workbench != null)
            workbench.Edited -= OnEdit;
        if (simulation != null)
            simulation.onNewEvent.RemoveListener(OnSimulation);
    }

    private void OnEdit(WireManager.Edit edit)
    {
        if (Time.unscaledTime < nextEditReaction || simulation.isSimulationRunning)
            return;

        nextEditReaction = Time.unscaledTime + 1.6f;
        switch (edit)
        {
            case WireManager.Edit.Connected: React(delighted, .48f); break;
            case WireManager.Edit.Removed: React(skeptical, .78f); break;
            case WireManager.Edit.Placed: React(concentrating, .52f); break;
        }
    }

    private void OnSimulation(SimulationEvent evt)
    {
        switch (evt.EventType)
        {
            case SimulationEventType.StartSimulation:
                hero = FindFirstObjectByType<HeroRunner2>();
                React(concentrating, .38f);
                break;
            case SimulationEventType.DoorToggle:
                React(surprised, .32f);
                break;
            case SimulationEventType.Explode:
                React(surprised, .45f);
                break;
            case SimulationEventType.HeroDied:
                React(delighted, 1.2f);
                break;
            case SimulationEventType.HeroEscaped:
                React(skeptical, 1.2f);
                break;
        }
    }

    private void React(Sprite expression, float duration)
    {
        if (tutorial != null && tutorial.IsPlaying)
            return;

        Play(AssistantExpression.Normal);
        reaction = expression;
        eyes.overrideSprite = expression;
        reactionRemaining = reactionDuration = duration;
        nextWander = Time.unscaledTime + duration + 3f;
    }

    private void LateUpdate()
    {
        if (!IsAmbient || (tutorial != null && tutorial.IsPlaying))
            return;

        float now = Time.unscaledTime;
        // Avoid skipping a reaction or jumping across the monitor after a stalled frame.
        float dt = Mathf.Min(Time.unscaledDeltaTime, .08f);
        var pointer = Pointer.current;
        if (pointer != null && (pointer.position.ReadValue() - lastPointer).sqrMagnitude > 9f)
        {
            lastPointer = pointer.position.ReadValue();
            lastMotion = now;
        }

        bool tracking = simulation.isSimulationRunning && hero != null && dungeonCamera != null;
        bool working = workbench.isActiveAndEnabled && (workbench.IsManipulating || now - lastMotion < 2.2f);
        float focusX;
        float targetX;
        if (tracking)
        {
            var point = dungeonCamera.WorldToViewportPoint(hero.transform.position);
            focusX = (point.x - .5f) * screen.rect.width;
            targetX = focusX * .64f;
        }
        else if (working && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                     screen, lastPointer, tableCamera, out var cursor))
        {
            focusX = cursor.x;
            targetX = cursor.x * .42f;
        }
        else
        {
            if (now >= nextWander)
            {
                nextWander = now + Random.Range(4f, 8f);
                wanderX = perch.anchoredPosition.x > 0 ? Random.Range(-635f, -240f) : Random.Range(140f, 465f);
                if (animator.GetCurrentAnimatorStateInfo(0).shortNameHash == NormalHash && reactionRemaining <= 0)
                    Play(AssistantExpression.LookAround);
            }
            focusX = 0;
            targetX = wanderX;
        }

        // Stay above the route and leave the recording indicator and exit clear.
        float height = tracking ? 373f : 295f + 28f * Mathf.Sin(now * .85f);
        float bounce = reactionRemaining > 0 ? Mathf.Sin(Mathf.PI * reactionRemaining / reactionDuration) : 0;
        var target = new Vector2(Mathf.Clamp(targetX, -665f, 502f), height + 28f * bounce);
        // The coffee labels occupy the usual wandering path. Keep reactions beside the machine.
        if (levels != null && levels.CurrentLevelIsMachine)
        {
            target = new Vector2(screen.rect.width * .37f, 125f + 28f * bounce);
            velocity = Vector2.zero;
            perch.anchoredPosition = target;
        }
        perch.anchoredPosition = Vector2.SmoothDamp(perch.anchoredPosition, target, ref velocity,
            tracking ? .32f : .52f, 800f, dt);
        perch.localRotation = Quaternion.Euler(0, 0, Mathf.Clamp(-velocity.x * .008f, -5f, 5f));

        float dx = focusX - perch.anchoredPosition.x;
        if (Mathf.Abs(dx) > 145f)
            gaze = dx > 0 ? 1 : -1;
        else if (Mathf.Abs(dx) < 82f)
            gaze = 0;

        Sprite look = gaze == 0 ? null : gaze > 0 ? glanceRight : glanceLeft;
        if (animator.GetCurrentAnimatorStateInfo(0).shortNameHash != NormalHash)
            look = null;
        eyes.overrideSprite = reactionRemaining > 0 ? reaction : look;
        reactionRemaining = Mathf.Max(0, reactionRemaining - dt);
    }

    private void Update()
    {
        if (!isVisible || animator == null)
            return;

        if (Time.unscaledTime < nextBlinkTime || reactionRemaining > 0 ||
            (tutorial != null && tutorial.IsPlaying))
            return;

        // Only interrupt the neutral idle state.
        if (animator.GetCurrentAnimatorStateInfo(0)
            .shortNameHash != NormalHash)
            return;

        Play(AssistantExpression.Blink);
        ScheduleNextBlink();
    }

    public void Play(AssistantExpression expression)
    {
        if (animator == null)
            return;

        int stateHash = expression switch
        {
            AssistantExpression.Normal => NormalHash,
            AssistantExpression.LookAround => LookAroundHash,
            AssistantExpression.Blink => BlinkHash,
            AssistantExpression.Laugh => LaughHash,
            _ => NormalHash
        };

        if (eyes != null)
            eyes.overrideSprite = null;
        reactionRemaining = 0;
        animator.Play(stateHash, 0, 0f);

        if (expression != AssistantExpression.Blink)
            ScheduleNextBlink();
    }

    public void Show()
    {
        isVisible = true;
        gameObject.SetActive(true);

        Play(AssistantExpression.Normal);
    }

    public void Hide()
    {
        isVisible = false;
        gameObject.SetActive(false);
    }

    private void ScheduleNextBlink()
    {
        nextBlinkTime = Time.unscaledTime +
            Random.Range(minBlinkInterval, maxBlinkInterval);
    }
}
