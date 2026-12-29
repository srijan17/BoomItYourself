using UnityEngine;
using UnityEngine.UI;

public class WorkbenchReferences : MonoBehaviour
{
    public Button bookButton, mapButton, closeButton;
    public GameObject tabs, panel, mapView;
    public Transform mapMount;
    public Sprite startFlag, exitFlag, bombFlag;
    [SerializeField] private BookAnimator book;

    public RectTransform dock;
    public GameObject logs;
    public Button logsButton;
    private System.Action<bool> setReading;

    public void Initialize(MapDrawer drawer, System.Action<bool> onReading)
    {
        setReading = onReading;
        drawer.SetSurveyFlags(startFlag, exitFlag, bombFlag);
        logsButton.onClick.AddListener(() => SelectTab(true));
        mapButton.onClick.AddListener(() => SelectTab(false));
        bookButton.onClick.AddListener(OpenBook);
        closeButton.onClick.AddListener(Close);
        SelectTab(false);
        mapView.SetActive(false);
        panel.SetActive(false);
    }

    private void SelectTab(bool showLogs)
    {
        logs.SetActive(showLogs);
        dock.parent.gameObject.SetActive(!showLogs);
        mapButton.interactable = showLogs;
        logsButton.interactable = !showLogs;
    }

    private void OpenBook()
    {
        if (panel.activeSelf) return;
        setReading(true);
        book.SetVisible(true);
        panel.SetActive(true);
    }

    public void Close()
    {
        if (!panel.activeSelf)
            return;

        panel.SetActive(false);
        book.SetVisible(false);
        setReading(false);
    }
}
