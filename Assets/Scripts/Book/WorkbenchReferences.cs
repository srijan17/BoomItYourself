using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class WorkbenchReferences : MonoBehaviour
{
    public Button bookButton, mapButton, closeButton, previous, next;
    public GameObject tabs, panel, bookView, mapView;
    public Transform mapMount;
    public TMP_Text pageNumber;
    public Sprite startFlag, exitFlag, bombFlag;
    [SerializeField] private GameObject[] lessons;
    [SerializeField] private BookAnimator book;
    [SerializeField] private Camera bookCamera;

    private int page;
    private bool turning;
    private System.Action<bool> setReading;

    public void Initialize(MapDrawer drawer, System.Action<bool> onReading)
    {
        setReading = onReading;
        drawer.SetSurveyFlags(startFlag, exitFlag, bombFlag);
        bookButton.onClick.AddListener(() => Open(true));
        mapButton.onClick.AddListener(() => Open(false));
        closeButton.onClick.AddListener(Close);
        previous.onClick.AddListener(() => StartCoroutine(Turn(-1)));
        next.onClick.AddListener(() => StartCoroutine(Turn(1)));

        panel.SetActive(false);
        bookCamera.enabled = false;
    }

    private void Open(bool showBook)
    {
        if (panel.activeSelf)
            return;

        setReading(true);
        bookView.SetActive(showBook);
        mapView.SetActive(!showBook);
        if (showBook)
        {
            bookCamera.enabled = true;
            UpdatePage();
        }
        panel.SetActive(true);
    }

    public void Close()
    {
        if (!panel.activeSelf)
            return;

        panel.SetActive(false);
        if (bookCamera != null)
            bookCamera.enabled = false;
        setReading(false);
    }

    private void Update()
    {
        if (panel.activeSelf && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close();
    }

    private IEnumerator Turn(int direction)
    {
        if (turning || page + direction < 0 || page + direction >= lessons.Length)
            yield break;

        turning = true;
        page += direction;
        if (direction > 0)
            book.NextPage();
        else
            book.PreviousPage();
        yield return new WaitForSeconds(book.AnimationDuration);
        turning = false;
        UpdatePage();
    }

    private void UpdatePage()
    {
        book.firstPage.SetActive(true);
        for (int i = 0; i < lessons.Length; i++)
            lessons[i].SetActive(i == page);
        pageNumber.text = $"{page + 1}   /   {lessons.Length}";
        previous.interactable = page > 0;
        next.interactable = page < lessons.Length - 1;
    }
}
