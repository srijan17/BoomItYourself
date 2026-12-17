using UnityEngine;
using UnityEngine.UI;

// Authored pages on the world-space CRT. Only the presenter and visible step change.
public sealed class TrainingCard : MonoBehaviour
{
    [SerializeField] private GameObject cover, welcome, controls, strip, skip;
    [SerializeField] private Image portrait;
    public GameObject move, connect, finishCircuit, run, complete;

    public void SetPortrait(Sprite sprite)
    {
        portrait.enabled = sprite != null;
        portrait.sprite = sprite;
    }

    public void ShowWelcome() => ShowBriefing(true);
    public void ShowControls() => ShowBriefing(false);

    private void ShowBriefing(bool first)
    {
        welcome.SetActive(first);
        controls.SetActive(!first);
        cover.SetActive(true);
        strip.SetActive(false);
    }

    public void ShowPrompt(GameObject page)
    {
        move.SetActive(page == move);
        connect.SetActive(page == connect);
        finishCircuit.SetActive(page == finishCircuit);
        run.SetActive(page == run);
        complete.SetActive(page == complete);
        skip.SetActive(page != complete);
        strip.SetActive(true);
    }

    public void Hide()
    {
        cover.SetActive(false);
        strip.SetActive(false);
    }
}
