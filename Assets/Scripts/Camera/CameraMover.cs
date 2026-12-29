using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMover : MonoBehaviour
{
    [SerializeField] private InputActionReference scrollAction;

    [SerializeField] private float scrollSensitivity = 0.002f;
    [SerializeField] private float transitionSpeed = 2f;

    [Tooltip("Cut to a close-up of the CRT and zoom the dungeon feed on a successful explosion.")]
    [SerializeField] private bool zoomOnVictory;
    private Camera victoryFeed;
    private Vector3 feedHome, focusOffset;
    private float feedSize;

    // Both cameras in lightingImprove carry MainCamera.
    public static Camera DungeonFeed
    {
        get
        {
            foreach (var camera in Camera.allCameras)
                if (camera.orthographic && camera.targetTexture && camera.name == "DungeonCam")
                    return camera;
            return null;
        }
    }

    // Keep the tumble in frame even at junctions near the edge of the CRT.
    public static Vector3 LaunchDirection(Camera feed, Vector3 position)
    {
        if (!feed)
            return Vector3.right;
        return feed.WorldToViewportPoint(position).x > .5f ? -feed.transform.right : feed.transform.right;
    }

    public Vector3 tvLocation = new(-1.6f, 7.7f, -18.2f);
    public Vector3 tableLocation = new(-1.6f, 17.29f, -13.19f);

    public Quaternion tvRotation = Quaternion.Euler(10.586f, -0.688f, 0f);
    public Quaternion tableRotation = Quaternion.Euler(44.722f, -0.688f, 0f);

    private float targetT = 0f;
    private float currentT = 0f;

    private void Awake()
    {
        // Initialize based on the camera's current position
        Vector3 direction = tableLocation - tvLocation;

        currentT = Mathf.Clamp01(
            Vector3.Dot(transform.position - tvLocation, direction)
            / direction.sqrMagnitude
        );

        targetT = currentT;
    }

    private void OnEnable()
    {
        scrollAction.action.Enable();
        scrollAction.action.performed += OnScroll;
    }

    private void OnDisable()
    {
        scrollAction.action.performed -= OnScroll;
        scrollAction.action.Disable();
    }

    private void OnScroll(InputAction.CallbackContext ctx)
    {
        float scroll = ctx.ReadValue<Vector2>().y;

        targetT = Mathf.Clamp01(
            targetT + scroll * scrollSensitivity
        );
    }

    public void HoldCurrentView()
    {
        targetT = currentT;
    }

    // The menu suspends scrolling for the shot. Update resumes the player's view afterwards.
    public void FrameVictory(Vector3 impact)
    {
        victoryFeed = DungeonFeed;
        if (victoryFeed)
        {
            feedHome = victoryFeed.transform.position;
            feedSize = victoryFeed.orthographicSize;
            Vector3 direction = LaunchDirection(victoryFeed, impact);
            focusOffset = Vector3.ProjectOnPlane(impact - feedHome + Vector3.up * 2.2f + direction * 2,
                victoryFeed.transform.forward);
        }

        if (!zoomOnVictory)
        {
            transform.SetPositionAndRotation(tvLocation, tvRotation);
            return;
        }

        var tv = GameObject.Find("TV");
        if (tv == null || !tv.TryGetComponent<Renderer>(out var screen) || !TryGetComponent<Camera>(out var view))
        {
            transform.SetPositionAndRotation(tvLocation, tvRotation);
            return;
        }

        var bounds = screen.bounds;
        float halfHeight = Mathf.Max(bounds.extents.y, bounds.extents.x / view.aspect);
        float distance = 1.12f * halfHeight / Mathf.Tan(view.fieldOfView * .5f * Mathf.Deg2Rad);
        transform.SetPositionAndRotation(bounds.center - tv.transform.forward * distance, tv.transform.rotation);
    }

    public void UpdateVictory(float elapsed)
    {
        if (!victoryFeed)
            return;

        float zoom = zoomOnVictory ? Mathf.SmoothStep(1, 0, (elapsed - .65f) / .95f) : 0;
        float kick = .42f * Mathf.Exp(-5.5f * elapsed);
        Vector3 shake = victoryFeed.transform.right * Mathf.Sin(89 * elapsed) + Vector3.up * Mathf.Cos(71 * elapsed);
        victoryFeed.orthographicSize = feedSize * (1 - .32f * zoom);
        victoryFeed.transform.position = feedHome + focusOffset * zoom + shake * kick;
    }

    public void EndVictory()
    {
        if (!victoryFeed)
            return;

        victoryFeed.transform.position = feedHome;
        victoryFeed.orthographicSize = feedSize;
        victoryFeed = null;
    }

    private void Update()
    {
        // Smoothly move toward target
        currentT = Mathf.MoveTowards(
            currentT,
            targetT,
            transitionSpeed * Time.deltaTime
        );

        transform.position = Vector3.Lerp(
            tvLocation,
            tableLocation,
            currentT
        );

        transform.rotation = Quaternion.Slerp(
            tvRotation,
            tableRotation,
            currentT
        );
    }
}
