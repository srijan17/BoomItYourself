using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BookAnimator : MonoBehaviour
{
    public float AnimationDuration = 0.3f;
    [SerializeField] private GameObject firstPage, lastPage;
    [SerializeField] private GameObject display;
    [SerializeField] private Camera bookCamera;
    [SerializeField] private Button previous, next;

    private PageAnimate[] pages;
    private int index;
    private bool turning;

    private void Awake()
    {
        // Include hidden pages so the editor preview never changes the reading order.
        pages = GetComponentsInChildren<PageAnimate>(true);
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetSpeed(AnimationDuration);
            pages[i].gameObject.SetActive(i == 0);
        }

        if (previous) previous.onClick.AddListener(PreviousPage);
        if (next) next.onClick.AddListener(NextPage);
        if (firstPage) firstPage.SetActive(true);
        RefreshControls();
    }

    public void SetVisible(bool visible)
    {
        display.SetActive(visible);
        bookCamera.enabled = visible;
    }

    public void NextPage()
    {
        if (!turning && index + 1 < pages.Length)
            StartCoroutine(Turn(index + 1));
    }

    public void PreviousPage()
    {
        if (!turning && index > 0)
            StartCoroutine(Turn(index - 1));
    }

    private IEnumerator Turn(int destination)
    {
        turning = true;
        RefreshControls();
        var from = pages[index];
        var to = pages[destination];
        to.gameObject.SetActive(true);
        if (destination > index)
            from.AnimatePageFlip();
        else
            to.AnimatePageFlipBack();

        yield return new WaitForSeconds(AnimationDuration);
        from.gameObject.SetActive(false);
        index = destination;
        turning = false;
        RefreshControls();
    }

    private void RefreshControls()
    {
        if (previous) previous.interactable = !turning && index > 0;
        if (next) next.interactable = !turning && index + 1 < pages.Length;
        if (lastPage) lastPage.SetActive(index == pages.Length - 1);
    }
}
