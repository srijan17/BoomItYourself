using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class RoomSession : MonoBehaviour
{
    [SerializeField] private SimpleStartMenu workbench;
    [SerializeField] private CameraMover view;
    [SerializeField] private RoomViewpoint chair;
    [SerializeField, Min(.05f)] private float travelSeconds = .45f;
    [SerializeField] private Button leave, forward, back, left, right, interact;
    [SerializeField] private GameObject navigation, inspection;
    [SerializeField] private TMP_Text location, interactionLabel, inspectionText;
    [SerializeField] private TMP_Text discoveryNotice;
    [SerializeField] private GameObject discoveryNoticePanel;
    [SerializeField] private Transform viewpoints;

    private readonly HashSet<string> discoveries = new(System.StringComparer.Ordinal);
    private PlayerInputActions input;
    private RoomViewpoint current;
    private Pose seatedPose, travelStart, travelEnd;
    private float travelTime;
    private bool travelling, returning;

    public bool IsAway => current != null;
    private bool CanNavigate => IsAway && !travelling && !workbench.RoomPaused && !inspection.activeSelf;

    private void Awake()
    {
        if (!viewpoints) return;
        var ids = new HashSet<string>(System.StringComparer.Ordinal);
        foreach (var point in viewpoints.GetComponentsInChildren<RoomViewpoint>(true))
        {
            if (!string.IsNullOrWhiteSpace(point.DiscoveryId) && !ids.Add(point.DiscoveryId))
                Debug.LogError($"Duplicate room discovery ID '{point.DiscoveryId}'.", point);
        }
    }

    private void OnEnable()
    {
        input = new PlayerInputActions();
        input.Room.Enable();
    }

    private void OnDisable()
    {
        input?.Dispose();
        input = null;
    }

    private void Update()
    {
        bool canLeave = !IsAway && workbench.CanLeaveTable;
        leave.gameObject.SetActive(canLeave);
        if (discoveryNoticePanel)
            discoveryNoticePanel.SetActive(canLeave && discoveries.Count > 0);
        if (canLeave && input.Room.Leave.WasPressedThisFrame())
            LeaveTable();

        navigation.SetActive(CanNavigate);
        if (workbench.RoomPaused) return;
        if (travelling)
        {
            AdvanceTravel(Time.deltaTime);
            return;
        }
        if (!CanNavigate) return;

        if (input.Room.Interact.WasPressedThisFrame()) Interact();
        else if (input.Room.Forward.WasPressedThisFrame()) Forward();
        else if (input.Room.Back.WasPressedThisFrame()) Back();
        else if (input.Room.Left.WasPressedThisFrame()) Left();
        else if (input.Room.Right.WasPressedThisFrame()) Right();
    }

    public void LeaveTable()
    {
        if (IsAway || !workbench.CanLeaveTable) return;
        seatedPose = new Pose(view.transform.position, view.transform.rotation);
        view.HoldCurrentView();
        current = chair;
        workbench.RefreshRoomInput();
        TravelTo(chair);
    }

    public void Forward() { if (CanNavigate && current.forward) TravelTo(current.forward); }
    public void Back() { if (CanNavigate && current.back) TravelTo(current.back); }
    public void Left() { if (CanNavigate && current.left) TravelTo(current.left); }
    public void Right() { if (CanNavigate && current.right) TravelTo(current.right); }

    public void Interact()
    {
        if (!CanNavigate) return;
        if (current == chair)
        {
            returning = true;
            BeginTravel(seatedPose);
        }
        else if (!string.IsNullOrEmpty(current.inspection))
        {
            inspectionText.text = current.inspection;
            if (!string.IsNullOrWhiteSpace(current.DiscoveryId) && discoveries.Add(current.DiscoveryId) &&
                discoveryNotice)
                discoveryNotice.text = current.TableNote;
            navigation.SetActive(false);
            inspection.SetActive(true);
        }
    }

    public bool CloseInspection()
    {
        if (!inspection.activeSelf) return false;
        inspection.SetActive(false);
        return true;
    }

    public void BackToRoom() => CloseInspection();

    private void TravelTo(RoomViewpoint destination)
    {
        current = destination;
        BeginTravel(new Pose(destination.transform.position, destination.transform.rotation));
    }

    private void BeginTravel(Pose destination)
    {
        travelStart = new Pose(view.transform.position, view.transform.rotation);
        travelEnd = destination;
        travelTime = 0;
        travelling = true;
        navigation.SetActive(false);
        leave.gameObject.SetActive(false);
        if (discoveryNoticePanel) discoveryNoticePanel.SetActive(false);
    }

    private void AdvanceTravel(float delta)
    {
        travelTime = Mathf.MoveTowards(travelTime, 1, delta / travelSeconds);
        float t = Mathf.SmoothStep(0, 1, travelTime);
        view.transform.SetPositionAndRotation(Vector3.Lerp(travelStart.position, travelEnd.position, t),
            Quaternion.Slerp(travelStart.rotation, travelEnd.rotation, t));
        if (travelTime < 1) return;

        travelling = false;
        if (returning)
        {
            returning = false;
            current = null;
            workbench.RefreshRoomInput();
            return;
        }
        location.text = current.displayName;
        SetDestination(forward, current.forward, "W");
        SetDestination(back, current.back, "S");
        SetDestination(left, current.left, "A");
        SetDestination(right, current.right, "D");
        interact.gameObject.SetActive(current == chair || !string.IsNullOrEmpty(current.inspection));
        interactionLabel.text = current == chair ? "E  Sit at table" : "E  Inspect";
    }

    private static void SetDestination(Button button, RoomViewpoint destination, string key)
    {
        button.gameObject.SetActive(destination != null);
        if (destination)
            button.GetComponentInChildren<TMP_Text>().text = key + "  " + destination.displayName;
    }
}
