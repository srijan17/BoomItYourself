using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class WorkbenchReferences : MonoBehaviour
{
    public Button bookButton, mapButton, closeButton;
    public GameObject tabs, panel, mapView;
    public Transform mapMount;
    public Sprite startFlag, exitFlag, bombFlag;
    [SerializeField] private BookAnimator book;

    private System.Action<bool> setReading;

    public void Initialize(MapDrawer drawer, System.Action<bool> onReading)
    {
        setReading = onReading;
        drawer.SetSurveyFlags(startFlag, exitFlag, bombFlag);
        bookButton.onClick.AddListener(() => Open(true));
        mapButton.onClick.AddListener(() => Open(false));
        closeButton.onClick.AddListener(Close);

        panel.SetActive(false);
    }

    private void Open(bool showBook)
    {
        if (panel.activeSelf)
            return;

        setReading(true);
        book.SetVisible(showBook);
        mapView.SetActive(!showBook);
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

    private void Update()
    {
        if (panel.activeSelf && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close();
    }
}
