using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FixedAspectRatio : MonoBehaviour
{
    [SerializeField] private float targetAspect = 16f / 9f;

    private Camera cam;
    private Vector2Int lastSize;

    private void OnEnable()
    {
        cam = GetComponent<Camera>();
        lastSize = default;
        UpdateViewport();
    }

    private void Update() => UpdateViewport();

    private void UpdateViewport()
    {
        var size = new Vector2Int(Screen.width, Screen.height);
        if (size == lastSize || size.x <= 0 || size.y <= 0)
            return;

        lastSize = size;
        float windowAspect = (float)size.x / size.y;
        float scaleHeight = windowAspect / targetAspect;

        if (scaleHeight < 1f)
        {
            // Screen is taller/narrower than target.
            // Add black bars top/bottom.
            cam.rect = new Rect(
                0,
                (1f - scaleHeight) / 2f,
                1f,
                scaleHeight
            );
        }
        else
        {
            // Screen is wider than target.
            // Add black bars left/right.
            float scaleWidth = 1f / scaleHeight;

            cam.rect = new Rect(
                (1f - scaleWidth) / 2f,
                0,
                scaleWidth,
                1
            );
        }
    }
}
