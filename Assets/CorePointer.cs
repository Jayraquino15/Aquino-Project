using UnityEngine;

public class CorePointer : MonoBehaviour
{
    [Header("Core Pointer System")]
    [SerializeField] private Transform coreObject;         // The target core to point to
    [SerializeField] private Transform corePointerEmpty;   // The pointer that rotates around the player

    private PlayerMovement playerMovement;

    private void Start()
    {
        playerMovement = GetComponentInParent<PlayerMovement>();
    }

    public void Update()
    {
        if (coreObject == null || corePointerEmpty == null)
            return;

        // Calculate direction and angle to core
        Vector2 direction = coreObject.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Rotate pointer to face the core
        corePointerEmpty.rotation = Quaternion.Euler(0, 0, angle);
    }

}