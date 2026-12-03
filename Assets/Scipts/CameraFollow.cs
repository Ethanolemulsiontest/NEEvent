using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public BoxCollider2D cameraBounds;

    private Camera cam;
    private float originalSize;

    void Start()
    {
        cam = GetComponent<Camera>();
        originalSize = cam.orthographicSize;
    }

    void LateUpdate()
    {
        if (player == null || cameraBounds == null)
            return;

        Bounds bounds = cameraBounds.bounds;

        cam.orthographicSize = Mathf.Min(
            originalSize,
            bounds.size.y / 2f,
            bounds.size.x / (2f * cam.aspect)
        );

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float x = Mathf.Clamp(
            player.position.x,
            bounds.min.x + halfWidth,
            bounds.max.x - halfWidth
        );

        float y = Mathf.Clamp(
            player.position.y,
            bounds.min.y + halfHeight,
            bounds.max.y - halfHeight
        );

        transform.position = new Vector3(x, y, -10f);
    }
}