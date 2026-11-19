
using UnityEngine;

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
    }

    private void Update()
    {
        if (!isVisible || animator == null)
            return;

        if (Time.unscaledTime < nextBlinkTime)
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
