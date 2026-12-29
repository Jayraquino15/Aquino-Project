using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;         // Drag your player here
    [SerializeField] private float smoothSpeed = 0.1f; // Optional: for smooth movement
    [SerializeField] private float followSpeedMultiplier = 5f; // Optional: for speed adjustment
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10); // Camera Z must stay behind

    void LateUpdate()
    {
        if (target != null)
        {
            // Calculate the desired position with offset
            Vector3 desiredPosition = target.position + offset;

            // Smoothly interpolate to the desired position
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime * followSpeedMultiplier);

            // Update camera position
            transform.position = smoothedPosition;
        }
        else
        {
            Debug.LogWarning("Target not set for CameraFollow2D.");
        }
    }
}
