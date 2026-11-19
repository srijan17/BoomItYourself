
using UnityEngine;

public class AssistantTest : MonoBehaviour
{
    [SerializeField] private AssistantController assistant;

    public void TestNormal()
    {
        assistant.Play(AssistantExpression.Normal);
    }

    public void TestLookAround()
    {
        assistant.Play(AssistantExpression.LookAround);
    }

    public void TestBlink()
    {
        assistant.Play(AssistantExpression.Blink);
    }

    public void TestLaugh()
    {
        assistant.Play(AssistantExpression.Laugh);
    }
}
