using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// One scene-owned pointer controller; respects the topmost UI and disabled controls.
public class WorkbenchPointer : MonoBehaviour
{
    [SerializeField] private Texture2D hand;
    [SerializeField] private Camera workbenchCamera;
    private readonly List<RaycastResult> hits = new();
    private PointerEventData pointer;
    private bool clicking;
    private EventSystem eventSystem;

    private void LateUpdate()
    {
        if (Mouse.current == null || EventSystem.current == null) { Set(false); return; }
        if (pointer == null || eventSystem != EventSystem.current)
        {
            eventSystem = EventSystem.current;
            pointer = new PointerEventData(eventSystem);
        }
        pointer.position = Mouse.current.position.ReadValue();
        hits.Clear();
        EventSystem.current.RaycastAll(pointer, hits);
        if (hits.Count > 0)
        {
            var selectable = hits[0].gameObject.GetComponentInParent<Selectable>();
            Set(selectable != null && selectable.IsActive() && selectable.IsInteractable());
            return;
        }
        bool interactive = false;
        if (workbenchCamera && Physics.Raycast(workbenchCamera.ScreenPointToRay(pointer.position), out var hit))
            interactive = hit.collider.GetComponentInParent<WireNode>() ||
                hit.collider.GetComponentInParent<MovableWireObject>() ||
                hit.collider.GetComponentInParent<WireClickProxy>() ||
                hit.collider.GetComponentInParent<WireCollider>();
        Set(interactive);
    }

    private void Set(bool value)
    {
        if (clicking == value) return;
        clicking = value;
        Cursor.SetCursor(value ? hand : null, value ? new Vector2(8, 2) : Vector2.zero, CursorMode.Auto);
    }

    private void OnDisable() { clicking = false; Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto); }
    private void OnApplicationFocus(bool focused) { if (!focused) Set(false); }
}
