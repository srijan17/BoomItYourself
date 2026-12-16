using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Both transmissions live on the assistant's 1920 x 1080 world-space CRT.
internal sealed class TrainingCard
{
    private static readonly Color Ink = new Color32(16, 12, 43, 255);
    private static readonly Color Paper = new Color32(255, 243, 209, 255);
    private static readonly Color Gold = new Color32(255, 194, 87, 255);
    private readonly TMP_FontAsset font;
    private readonly GameObject cover, strip, skip;
    private readonly Image portrait;
    private readonly TMP_Text issue, body, note, advance, task, hint;

    public TrainingCard(Transform screen, TMP_FontAsset typeface, UnityAction next, UnityAction dismiss)
    {
        font = typeface;
        // The opaque tape replaces the dungeon picture and the roaming eyes during orientation.
        var tape = Block(screen, "HR training tape", 0, 0, 1920, 1080, Ink);
        cover = tape.gameObject;
        tape.raycastTarget = true;
        var page = tape.transform;
        Block(page, "Phosphor", 0, 50, 1920, 660, new Color32(32, 26, 88, 255));
        Block(page, "Bloom", 0, 100, 1920, 320, new Color32(47, 35, 117, 255));
        for (int y = -528; y < 540; y += 16)
            Block(page, "Scanline", 0, y, 1920, 4, new Color32(4, 0, 27, 50));

        Label(page, "<b><cspace=9>EVIL INC.</cspace></b>", 0, 446, 1100, 138, 122, Gold);
        Label(page, "REC", 694, 425, 205, 76, 57, new Color32(255, 92, 86, 255));
        Block(page, "Recording light", 596, 425, 32, 32, new Color32(255, 68, 60, 255));
        Rule(page, 312);
        issue = Label(page, "", 0, 312, 1230, 86, 62, Gold);
        portrait = Block(page, "Presenter", 0, 102, 610, 398, Color.white);
        portrait.preserveAspect = true;
        // The source sprites have transparent margins around the eyelids.
        portrait.rectTransform.localScale = new Vector3(1.35f, 1f, 1f);
        body = Label(page, "", 0, -136, 1660, 162, 67, Paper);
        note = Label(page, "", 0, -295, 1660, 148, 59, Gold);
        Block(page, "Tracking", 0, -381, 1580, 4, Gold);
        Button(page, "Skip training", -500, -448, 536, Paper, dismiss);
        advance = Button(page, "", 365, -448, 810, Gold, next);

        // Leave the live route visible. Only Skip takes pointer input during the practical.
        var bar = Block(screen, "Live captions", 0, -398, 1920, 284, new Color32(31, 12, 24, 245));
        strip = bar.gameObject;
        Block(bar.transform, "Brass rule", 0, 139, 1920, 6, Gold);
        task = Label(bar.transform, "", -150, 76, 1290, 88, 56, Gold, TextAlignmentOptions.Left);
        hint = Label(bar.transform, "", 0, -35, 1620, 143, 64, Paper);
        skip = Button(bar.transform, "Skip", 666, 76, 282, Gold, dismiss).transform.parent.gameObject;
        strip.SetActive(false);
    }

    private static void Rule(Transform page, float y)
    {
        foreach (int side in new[] { -1, 1 })
        {
            Block(page, "Rule", side * 741, y, 192, 5, Gold);
            Block(page, "Star", side * 645, y, 24, 24, Gold).transform.localRotation =
                Quaternion.Euler(0, 0, 45);
        }
    }

    public void SetPortrait(Sprite sprite)
    {
        portrait.enabled = sprite != null;
        portrait.sprite = sprite;
    }

    public void Briefing(string section, string text, string detail, string button)
    {
        issue.text = section;
        body.text = text;
        note.text = detail;
        advance.text = button;
    }

    public void Dispose()
    {
        Object.Destroy(cover);
        Object.Destroy(strip);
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
        Color foreground, UnityAction action)
    {
        var target = Block(parent, string.IsNullOrEmpty(text) ? "Advance tape" : text, x, y, width, 110, Color.clear);
        target.raycastTarget = true;
        var button = target.gameObject.AddComponent<Button>();
        var caption = Label(target.transform, text, 0, 0, width - 10, 96, 58, foreground);
        button.targetGraphic = caption;
        var colors = button.colors;
        colors.highlightedColor = new Color(1f, .76f, .55f);
        button.colors = colors;
        button.onClick.AddListener(action);
        return caption;
    }

    private TMP_Text Label(Transform parent, string text, float x, float y, float w, float h,
        float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.Center)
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
