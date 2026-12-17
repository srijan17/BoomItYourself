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
        picker.transform.SetParent(overlay.transform.parent, false);
        var shade = picker.GetComponent<Image>();
        shade.color = overlay.GetComponent<Image>().color;
        shade.rectTransform.anchorMin = Vector2.zero;
        shade.rectTransform.anchorMax = Vector2.one;
        shade.rectTransform.sizeDelta = Vector2.zero;

        var panel = new GameObject("Orders", typeof(Image)).GetComponent<Image>();
        panel.transform.SetParent(picker.transform, false);
        var report = headline.transform.parent;
        panel.sprite = report.GetComponent<Image>().sprite;
        int rows = (count + 1) / 2;
        panel.rectTransform.sizeDelta = new Vector2(642, 304 + rows * 78);
        var paper = Instantiate(report.GetComponentInChildren<RawImage>(true), panel.transform);
        paper.rectTransform.sizeDelta = panel.rectTransform.sizeDelta - new Vector2(38, 40);
        var title = Instantiate(headline, panel.transform);
        title.text = "Select a level";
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
        {
            var label = choices[i].GetComponentInChildren<TMP_Text>();
            label.text = i == current ? $"CURRENT  {i + 1:00}" : $"LEVEL  {i + 1:00}";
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
}
