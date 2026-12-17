using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Menus disable wiring but still need pointer feedback.
[RequireComponent(typeof(WireManager))]
public class WorkbenchCursor : MonoBehaviour
{
    private WireManager wiring;
    private Texture2D hand;

    private void Awake() => wiring = GetComponent<WireManager>();

    private void LateUpdate()
    {
        var events = EventSystem.current;
        var mouse = Mouse.current;
        bool overUI = events != null && mouse != null && events.IsPointerOverGameObject(mouse.deviceId);
        bool interactive = wiring.UpdateHover(overUI || mouse == null || !Application.isFocused);
        if (overUI && Application.isFocused && events.currentInputModule is InputSystemUIInputModule module)
        {
            var hit = module.GetLastRaycastResult(mouse.deviceId).gameObject;
            var control = hit != null ? hit.GetComponentInParent<Selectable>() : null;
            interactive = control != null && control.isActiveAndEnabled && control.IsInteractable();
        }
        SetCursor(interactive);
    }

    private void SetCursor(bool interactive)
    {
        if (interactive == wiring.isHovering)
            return;

        wiring.isHovering = interactive;
        var texture = interactive ? wiring.grabCursorTexture : wiring.normalCursorTexture;
        var hotspot = wiring.hotSpot;
        if (interactive && texture == null)
        {
            if (hand == null)
                hand = CreateHand();
            texture = hand;
            hotspot = new Vector2(11, 2);
        }
        Cursor.SetCursor(texture, hotspot, wiring.cursorMode);
    }

    private void OnDisable()
    {
        if (wiring != null)
        {
            wiring.UpdateHover(true);
            SetCursor(false);
        }
    }

    private void OnDestroy()
    {
        if (hand != null)
            Destroy(hand);
    }

    private static Texture2D CreateHand()
    {
        string[] rows = {
            "....##..........",
            "...#++#.........",
            "...#++#.........",
            "...#++#.........",
            "...#++###.......",
            "...#++#++##.....",
            "...#++#++#+##...",
            ".###++#++#+++#..",
            "#++#+++++++++#..",
            "#++++++++++++#..",
            ".#+++++++++++#..",
            "..#+++++++++#...",
            "...#++++++++#...",
            "....#++++++#....",
            "....#++++++#....",
            "....########...."
        };
        var texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        for (int y = 0; y < 32; y++)
        for (int x = 0; x < 32; x++)
        {
            char pixel = rows[y / 2][x / 2];
            texture.SetPixel(x, 31 - y, pixel == '#' ? Color.black : pixel == '+' ? Color.white : Color.clear);
        }
        texture.Apply();
        return texture;
    }
}
