using UnityEngine;

public sealed class RoomViewpoint : MonoBehaviour
{
    public string displayName;
    public RoomViewpoint forward, back, left, right;
    [TextArea] public string inspection;
}
