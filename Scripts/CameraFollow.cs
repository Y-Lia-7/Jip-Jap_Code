using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target1;         // Player
    public Transform target2;
    public SpriteRenderer background; // Drag background here
    public float smoothSpeed = 5f;

    private float camHalfHeight;
    private float camHalfWidth;

    private Vector2 minBounds;
    private Vector2 maxBounds;

    void Start()
    {
        Camera cam = Camera.main;

        // Camera size in world units
        camHalfHeight = cam.orthographicSize;
        camHalfWidth = camHalfHeight * cam.aspect;

        // Background bounds
        Bounds bgBounds = background.bounds;

        minBounds = bgBounds.min;
        maxBounds = bgBounds.max;
    }

    void LateUpdate()
    {
        if (target1 == null) return;

        Vector3 desiredPosition = new Vector3(
            target1.position.x,
            target1.position.y,
            transform.position.z
        );

        // Clamp camera inside background
        float clampedX = Mathf.Clamp(
            desiredPosition.x,
            minBounds.x + camHalfWidth,
            maxBounds.x - camHalfWidth
        );

        float clampedY = Mathf.Clamp(
            desiredPosition.y,
            minBounds.y + camHalfHeight,
            maxBounds.y - camHalfHeight
        );

        Vector3 finalPosition = new Vector3(clampedX, clampedY, transform.position.z);

        transform.position = Vector3.Lerp(
            transform.position,
            finalPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}