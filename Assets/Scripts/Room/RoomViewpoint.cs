using UnityEngine;

public sealed class RoomViewpoint : MonoBehaviour
{
    public string displayName;
    public RoomViewpoint forward, back, left, right;
    [TextArea] public string inspection;
    [Tooltip("Stable identifier for an optional discovery. Leave empty for ordinary inspections.")]
    [SerializeField] private string discoveryId;
    [SerializeField] private string tableNote;

    public string DiscoveryId => discoveryId;
    public string TableNote => tableNote;
}
