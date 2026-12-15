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
    public TMP_Text chapter, lesson, pageNumber;
    public Sprite startFlag, exitFlag, bombFlag;
    public RawImage spread;
    public GameObject bookPrefab;
    public Material[] illustrations;

    private BookAnimator book;
    private GameObject model;
    private Camera bookCamera;
    private RenderTexture pages;
    private int page;
    private bool turning;
    private System.Action<bool> setReading;

    private static readonly (string title, string body)[] Lessons =
    {
        ("First assignment", "The hero is heading for the exit. Your job is to time the blast for the moment they reach the bomb.\n\nOpen the map and add up the travel times to the bomb. Match that delay with the devices on your desk."),
        ("Making a circuit", "Click a blue output, then a red input. Start at the plunger, pass through a candle and finish at the bomb control.\n\nClick Run to test your timing. Right-click a wire to remove it, or right-click mid-connection to cancel."),
        ("The music box", "Send a signal to the start input to play the music box. A signal at its pause input stops the countdown.\n\nSend another start signal to resume from the time remaining. The box sends its output when the countdown finishes.")
    };

    public void Initialize(MapDrawer drawer, System.Action<bool> onReading)
    {
        setReading = onReading;
        drawer.SetSurveyFlags(startFlag, exitFlag, bombFlag);
        bookButton.onClick.AddListener(() => Open(true));
        mapButton.onClick.AddListener(() => Open(false));
        closeButton.onClick.AddListener(Close);
        previous.onClick.AddListener(() => StartCoroutine(Turn(-1)));
        next.onClick.AddListener(() => StartCoroutine(Turn(1)));

        // Keep the loader's live drawing surface. Only its old world-space backing is retired.
        var surface = (RectTransform)drawer.transform;
        var backing = surface.parent.Find("Quad");
        if (backing != null)
            backing.gameObject.SetActive(false);
        surface.SetParent(mapMount, false);
        surface.anchorMin = surface.anchorMax = new Vector2(.5f, .5f);
        surface.anchoredPosition3D = Vector3.zero;
        surface.localRotation = Quaternion.identity;
        surface.localScale = Vector3.one;
        surface.sizeDelta = new Vector2(drawer.maxWidth, drawer.maxHeight);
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
            if (book == null)
                CreateBook();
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

    private void CreateBook()
    {
        // Render the physical book and its page turns in an isolated, shallow camera volume.
        model = Instantiate(bookPrefab, new Vector3(0, -1000, 0), Quaternion.identity);
        book = model.GetComponentInChildren<BookAnimator>();
        for (int i = 0; i < Lessons.Length; i++)
            book.pages[i].transform.Find("page1").GetComponent<Renderer>().sharedMaterial = illustrations[i];

        pages = new RenderTexture(2048, 1024, 24);
        spread.texture = pages;
        bookCamera = new GameObject("Field book camera").AddComponent<Camera>();
        bookCamera.transform.SetParent(model.transform, false);
        bookCamera.transform.localPosition = Vector3.back * 2;
        bookCamera.orthographic = true;
        bookCamera.orthographicSize = .5f;
        bookCamera.farClipPlane = 4;
        bookCamera.clearFlags = CameraClearFlags.SolidColor;
        bookCamera.backgroundColor = new Color32(47, 27, 24, 255);
        bookCamera.targetTexture = pages;
    }

    private IEnumerator Turn(int direction)
    {
        if (turning || page + direction < 0 || page + direction >= Lessons.Length)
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
        chapter.text = Lessons[page].title;
        lesson.text = Lessons[page].body;
        pageNumber.text = $"{page + 1}   /   {Lessons.Length}";
        previous.interactable = page > 0;
        next.interactable = page < Lessons.Length - 1;
    }

    private void OnDestroy()
    {
        if (model != null)
            Destroy(model);
        if (pages != null)
            Destroy(pages);
    }
}
