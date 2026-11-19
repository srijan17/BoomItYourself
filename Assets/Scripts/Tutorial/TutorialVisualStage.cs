
using UnityEngine;
using UnityEngine.UI;

public enum ArtSlot
{
    Left,
    Center,
    Right
}

public class TutorialVisualStage : MonoBehaviour
{
    [SerializeField] private CanvasGroup overlay;
    [SerializeField] private Image leftImage;
    [SerializeField] private Image centerImage;
    [SerializeField] private Image rightImage;

    private void Awake()
    {
        Clear();
        ShowOverlay(false);
    }

    public void ShowOverlay(bool visible)
    {
        overlay.alpha = visible ? 1f : 0f;
        overlay.blocksRaycasts = visible;
        overlay.interactable = visible;
    }

    public void ShowArt(ArtSlot slot, Sprite sprite)
    {
        Image target = GetImage(slot);
        target.sprite = sprite;
        target.enabled = sprite != null;
    }

    public void HideArt(ArtSlot slot)
    {
        GetImage(slot).enabled = false;
    }

    public void Clear()
    {
        HideArt(ArtSlot.Left);
        HideArt(ArtSlot.Center);
        HideArt(ArtSlot.Right);
    }

    private Image GetImage(ArtSlot slot)
    {
        return slot switch
        {
            ArtSlot.Left => leftImage,
            ArtSlot.Right => rightImage,
            _ => centerImage
        };
    }
}
