using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorkbenchHud : MonoBehaviour
{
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

    private GameObject picker;
    private Button levelsButton;
    private Button[] choices;
    public bool PickingLevel => picker != null && picker.activeSelf;

    public void CreateLevelPicker(int count, UnityEngine.Events.UnityAction open,
        UnityEngine.Events.UnityAction close, System.Action<int> select)
    {
        // Reuse the memo's slot so the console keeps its original footprint.
        var memo = (RectTransform)toolbar.transform.Find("Safety memo");
        memo.gameObject.SetActive(false);
        levelsButton = MakeButton(toolbar.transform, "LEVELS", memo.anchoredPosition, open);
        levelsButton.transform.localScale = new Vector3(.76f, .94f, 1);
        levelsButton.GetComponentInChildren<TMP_Text>().fontSize = 24;

        picker = new GameObject("Level picker", typeof(Image));
        picker.transform.SetParent(transform, false);
        var shade = picker.GetComponent<Image>();
        shade.color = new Color(0, 0, 0, .72f);
        shade.rectTransform.anchorMin = Vector2.zero;
        shade.rectTransform.anchorMax = Vector2.one;
        shade.rectTransform.sizeDelta = Vector2.zero;

        var panel = new GameObject("Orders", typeof(Image)).GetComponent<Image>();
        panel.transform.SetParent(picker.transform, false);
        panel.color = new Color32(246, 217, 166, 255);
        var border = panel.gameObject.AddComponent<Outline>();
        border.effectColor = new Color32(99, 51, 29, 255);
        border.effectDistance = new Vector2(6, 6);
        int rows = (count + 1) / 2;
        panel.rectTransform.sizeDelta = new Vector2(620, 252 + rows * 78);
        var title = Instantiate(headline, panel.transform);
        title.text = "Select level";
        title.rectTransform.anchoredPosition = Vector2.up * (54 + rows * 39);

        choices = new Button[count];
        for (int i = 0; i < count; i++)
        {
            int index = i;
            var position = new Vector2(i % 2 == 0 ? -118 : 118, (rows - 1) * 39 - i / 2 * 78);
            choices[i] = MakeButton(panel.transform, $"LEVEL {i + 1:00}", position, () => select(index));
        }
        MakeButton(panel.transform, "CLOSE", Vector2.down * (48 + rows * 39), close);
        picker.SetActive(false);
    }

    private Button MakeButton(Transform parent, string caption, Vector2 position,
        UnityEngine.Events.UnityAction click)
    {
        var button = Instantiate(next, parent);
        button.name = caption;
        button.gameObject.SetActive(true);
        ((RectTransform)button.transform).anchoredPosition = position;
        button.GetComponentInChildren<TMP_Text>().text = caption;
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(click);
        return button;
    }

    public void SetPickerVisible(bool visible, int current)
    {
        picker.SetActive(visible);
        if (!visible)
            return;
        for (int i = 0; i < choices.Length; i++)
            choices[i].GetComponentInChildren<TMP_Text>().text =
                i == current ? $"CURRENT {i + 1:00}" : $"LEVEL {i + 1:00}";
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

    public void ShowResult(bool won, bool last)
    {
        toolbar.SetActive(false);
        headline.text = won ? "Level complete" : "Hero escaped";
        message.text = won
            ? (last ? "Last order filed. Your shift is over, intern." : "Perfect timing, intern. Management is mildly impressed.")
            : "The hero made it out. Management noticed.";
        check.SetActive(won);
        cross.SetActive(!won);
        seal.color = won ? new Color32(27, 104, 85, 255) : new Color32(161, 54, 43, 255);
        retry.gameObject.SetActive(!won);
        next.gameObject.SetActive(won);
        nextLabel.text = last ? "PLAY AGAIN" : "NEXT LEVEL";
        overlay.SetActive(true);
    }
}
