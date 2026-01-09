using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Offset")]
    public Vector3 offset = new Vector3(0f, 2f, -10f);

    [Header("Smooth Settings")]
    [Tooltip("Lower = snappier, Higher = more floaty")]
    public float smoothTime = 0.25f;

    [Header("Limits (Optional)")]
    public bool lockZ = true;

    Vector3 velocity; // required by SmoothDamp

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        if (lockZ)
            desiredPosition.z = transform.position.z;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            smoothTime
        );
    }
}
