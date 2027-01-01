using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorkbenchHud : MonoBehaviour
{
    public GameObject pause;
    public OptionsMenu options;
    public Button menu, resume, settings, quit;
    public TMP_Text clock;
    public CanvasGroup station;

    public GameObject toolbar;
    public TMP_Text level;
    public TMP_Text workOrder;
    public TMP_Text surveyNumber;
    public Button run;
    public TMP_Text runLabel;
    public Button reset;

    public GameObject overlay;
    public TMP_Text order;
    public TMP_Text headline;
    public TMP_Text message;
    public Image seal;
    public GameObject check;
    public GameObject cross;
    public Button retry;
    public Button next;
    public TMP_Text nextLabel;

    [Header("Level picker")]
    [SerializeField] private GameObject picker;
    [SerializeField] private Button levelsButton, closePicker;
    [SerializeField] private Button[] choices;
    private string[] captions;

    public bool PickingLevel => picker.activeSelf;

    public void BindLevelPicker(int count, UnityEngine.Events.UnityAction open,
        UnityEngine.Events.UnityAction close, System.Action<int> select)
    {
        picker.SetActive(false);
        levelsButton.onClick.AddListener(open);
        closePicker.onClick.AddListener(close);
        if (count > choices.Length)
            Debug.LogWarning("Assign a picker button for each work order in WorkbenchHUD.", this);

        captions = new string[choices.Length];
        for (int i = 0; i < choices.Length; i++)
        {
            int index = i;
            var button = choices[i];
            button.gameObject.SetActive(i < count);
            captions[i] = button.GetComponentInChildren<TMP_Text>(true).text;
            button.onClick.AddListener(() => select(index));
        }
    }

    public void SetPickerVisible(bool visible, int current)
    {
        picker.SetActive(visible);
        if (!visible)
            return;
        for (int i = 0; i < choices.Length; i++)
        {
            var label = choices[i].GetComponentInChildren<TMP_Text>(true);
            label.text = i == current ? $"CURRENT  {i + 1:00}" : captions[i];
            label.fontStyle = i == current ? FontStyles.Bold : nextLabel.fontStyle;
            label.color = i == current ? headline.color : nextLabel.color;
        }
    }

    public void SetRunning()
    {
        levelsButton.interactable = false;
        run.interactable = false;
        runLabel.text = "RUNNING";
    }

    public void ShowLevel(int number, int total)
    {
        level.text = $"{number:00} / {total:00}";
        workOrder.text = level.text;
        surveyNumber.text = $"SURVEY  /  {number:00}";
        order.text = $"EVIL INC.    /    WORK ORDER  {number:00}";
        overlay.SetActive(false);
        toolbar.SetActive(true);
        run.interactable = true;
        levelsButton.interactable = true;
        runLabel.text = "RUN";
    }

    public async System.Threading.Tasks.Task ShowMessageAsync(TutorialStep step,
        System.Threading.CancellationToken token)
    {
        var acknowledged = new System.Threading.Tasks.TaskCompletionSource<bool>(
            System.Threading.Tasks.TaskCreationOptions.RunContinuationsAsynchronously);
        void Continue() => acknowledged.TrySetResult(true);

        order.text = step.sender;
        headline.text = step.title;
        message.text = step.body;
        retry.gameObject.SetActive(false);
        next.gameObject.SetActive(true);
        nextLabel.text = string.IsNullOrWhiteSpace(step.reply) ? "CONTINUE" : step.reply;
        next.onClick.AddListener(Continue);
        overlay.SetActive(true);
        try
        {
            using (token.Register(() => acknowledged.TrySetCanceled(token)))
                await acknowledged.Task;
        }
        finally
        {
            if (next) next.onClick.RemoveListener(Continue);
            if (overlay) overlay.SetActive(false);
        }
    }

    public void ShowResult(bool won, bool last)
    {
        toolbar.SetActive(false);
        headline.text = won ? (last ? "Shift complete" : "Level complete") : "Hero escaped";
        message.text = won
            ? (last ? "Final order filed. Clock out, intern." : "Perfect timing, intern.\nManagement is mildly impressed.")
            : "Management noticed.\nCheck the travel times on the map.";
        check.SetActive(won);
        cross.SetActive(!won);
        seal.color = won ? new Color32(27, 104, 85, 255) : new Color32(161, 54, 43, 255);
        retry.gameObject.SetActive(!won);
        next.gameObject.SetActive(won);
        nextLabel.text = last ? "PLAY AGAIN" : "NEXT LEVEL";
        overlay.SetActive(true);
    }

    public void ShowMachineResult(MachineRoot machine, bool won, bool last)
    {
        toolbar.SetActive(false);
        headline.text = won ? (last ? "Shift complete" : machine.resultTitle) : MachineFailureTitle(machine.LastOutcome);
        message.text = won
            ? machine.successMessage
            : machine.LastDetail + "\n" + machine.failureMessage;
        check.SetActive(won);
        cross.SetActive(!won);
        seal.color = won ? new Color32(27, 104, 85, 255) : new Color32(161, 54, 43, 255);
        retry.gameObject.SetActive(!won);
        next.gameObject.SetActive(won);
        nextLabel.text = last ? "PLAY AGAIN" : "NEXT LEVEL";
        overlay.SetActive(true);
    }

    private static string MachineFailureTitle(MachineOutcome outcome)
    {
        switch (outcome)
        {
            case MachineOutcome.WrongStep: return "Wrong operation";
            case MachineOutcome.Early: return "Too early";
            case MachineOutcome.Late: return "Too late";
            case MachineOutcome.Busy: return "Machine busy";
            case MachineOutcome.Timeout: return "Order expired";
            case MachineOutcome.OutsideRun: return "Not running";
            default: return "Order failed";
        }
    }
}
