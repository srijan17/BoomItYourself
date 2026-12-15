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

    public void ShowLevel(int number, int total)
    {
        level.text = $"{number:00} / {total:00}";
        workOrder.text = level.text;
        surveyNumber.text = $"SURVEY  /  {number:00}";
        order.text = $"EVIL INC.    /    WORK ORDER  {number:00}";
        overlay.SetActive(false);
        toolbar.SetActive(true);
        run.interactable = true;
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
