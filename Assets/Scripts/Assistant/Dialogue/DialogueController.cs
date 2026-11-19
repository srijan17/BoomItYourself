
using System;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueController : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Button continueButton;
    [SerializeField] private AssistantController assistant;

    private TaskCompletionSource<bool> continueSource;

    private void Awake()
    {
        dialoguePanel.SetActive(false);
    }

    public async Task ShowLineAsync(
        DialogueLine line,
        CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();

        assistant.Play(line.expression);

        dialogueText.text = line.text;
        dialoguePanel.SetActive(true);

        continueSource = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        void OnContinue()
        {
            continueSource.TrySetResult(true);
        }

        continueButton.onClick.AddListener(OnContinue);

        try
        {
            using (token.Register(
                () => continueSource.TrySetCanceled(token)))
            {
                await continueSource.Task;
            }
        }
        finally
        {
            continueButton.onClick.RemoveListener(OnContinue);
        }
    }

    public void Hide()
    {
        dialoguePanel.SetActive(false);
    }
}
