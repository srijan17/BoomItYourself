using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Runtime-only placeholder artwork and copy, using the HUD's existing canvas and typeface.
internal sealed class TrainingCard
{
    private static readonly Color Ink = new Color32(22, 52, 51, 255);
    private static readonly Color Paper = new Color32(255, 243, 209, 255);
    private static readonly Color Gold = new Color32(255, 202, 105, 255);
    private readonly TMP_FontAsset font;
    private readonly GameObject cover, strip;
    private readonly RectTransform page;
    private readonly Image portrait, icon;
    private readonly TMP_Text issue, title, body, note, advance, task, hint;
    private readonly GameObject skip;

    public TrainingCard(WorkbenchHud hud, UnityAction next, UnityAction dismiss)
    {
        font = hud.runLabel.font;
        var shade = Block(hud.transform, "HR orientation", 0, 0, 0, 0, new Color32(7, 18, 23, 178));
        shade.raycastTarget = true;
        shade.rectTransform.anchorMin = Vector2.zero;
        shade.rectTransform.anchorMax = Vector2.one;
        cover = shade.gameObject;
        page = Block(shade.transform, "Induction file", 0, 0, 756, 398, Paper).rectTransform;
        Block(page, "Header", 0, 171, 756, 56, Ink);
        Label(page, "EVIL INC.    /    HR", -253, 171, 196, 36, 19, Gold);
        issue = Label(page, "", 109, 171, 473, 36, 17, Paper, TextAlignmentOptions.Right);
        Block(page, "Portrait frame", -258, 29, 172, 182, Ink);
        portrait = Block(page, "Manager", -258, 30, 150, 150, Color.white);
        Label(page, "YOUR MANAGER", -258, -84, 178, 28, 16, Ink, TextAlignmentOptions.Center);
        title = Label(page, "", 101, 99, 486, 55, 36, Ink);
        body = Label(page, "", 101, 26, 486, 94, 22, Ink);
        note = Label(page, "", 101, -71, 486, 93, 20, Ink);
        Block(page, "Rule", 0, -121, 690, 2, Ink);
        Button(page, "SKIP TRAINING", -245, -159, 202, Ink, Paper, dismiss);
        advance = Button(page, "CONTROLS", 225, -159, 240, Ink, Gold, next);

        // Stay over the decorative banner, clear of the monitor and workbench.
        var bar = Block(hud.transform, "Practical", 0, 0, 326, 156, Ink);
        bar.rectTransform.anchorMin = bar.rectTransform.anchorMax = new Vector2(0, 1);
        bar.rectTransform.anchoredPosition = new Vector2(177, -92);
        strip = bar.gameObject;
        Block(bar.transform, "Edge", -161, 0, 4, 156, Gold);
        icon = Block(bar.transform, "Manager", -121, 44, 58, 58, Color.white);
        task = Label(bar.transform, "", -14, 44, 146, 48, 17, Gold);
        hint = Label(bar.transform, "", 2, -28, 294, 86, 18, Paper);
        skip = Button(bar.transform, "SKIP", 110, 44, 76, Gold, Ink, dismiss).transform.parent.gameObject;
        strip.SetActive(false);
        SetPortrait(null);
    }

    public void SetPortrait(Sprite sprite)
    {
        if (cover.activeSelf)
        {
            var bounds = ((RectTransform)cover.transform).rect;
            page.localScale = Vector3.one * Mathf.Min(1f, Mathf.Min(bounds.width / 790f, bounds.height / 430f));
        }
        if (portrait.sprite == sprite && portrait.enabled == (sprite != null))
            return;
        portrait.enabled = icon.enabled = sprite != null;
        portrait.sprite = icon.sprite = sprite;
        portrait.preserveAspect = icon.preserveAspect = true;
    }

    public void Briefing(string section, string heading, string text, string detail, string button)
    {
        issue.text = section;
        title.text = heading;
        body.text = text;
        note.text = detail;
        advance.text = button;
    }

    public void Prompt(string heading, string text, bool canSkip = true)
    {
        task.text = heading;
        hint.text = text;
        skip.SetActive(canSkip);
        strip.SetActive(true);
    }

    public void Hide()
    {
        cover.SetActive(false);
        strip.SetActive(false);
    }

    private TMP_Text Button(Transform parent, string text, float x, float y, float width,
        Color background, Color foreground, UnityAction action)
    {
        var target = Block(parent, text, x, y, width, 46, background);
        target.raycastTarget = true;
        var button = target.gameObject.AddComponent<Button>();
        button.targetGraphic = target;
        button.onClick.AddListener(action);
        return Label(target.transform, text, 0, 0, width - 10, 40, 18, foreground, TextAlignmentOptions.Center);
    }

    private TMP_Text Label(Transform parent, string text, float x, float y, float w, float h,
        float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.Left)
    {
        var label = Rect(parent, "Label", x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.text = text;
        label.alignment = align;
        label.enableAutoSizing = true;
        label.fontSizeMax = size;
        label.fontSizeMin = size * .75f;
        label.color = color;
        label.raycastTarget = false;
        return label;
    }

    private static Image Block(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        var image = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(w, h);
        rect.anchoredPosition = new Vector2(x, y);
        return rect;
    }
}
