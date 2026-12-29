using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [Header("General Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;

    [Header("Fire Settings")]
    [SerializeField] private float fireRate = 0.5f;        // Time between shots
    [SerializeField] private float fireForce = 20f;        // Bullet speed
    [SerializeField] private float bulletLifetime = 1f;    // Bullet lifespan
    [SerializeField] private int bulletsPerShot = 1;       // Number of bullets per fire
    [SerializeField] private float spreadAngle = 5f;       // Angle variation per bullet
    [SerializeField] private int parallelBullets = 1;      // Bullets side-by-side
    [SerializeField] private float parallelSpacing = 0.2f; // Spacing between parallel bullets
    public static int WeaponDamage; // Damage dealt by the weapon

    [Header("Turret")]
    [SerializeField] private bool isTurret = false;        // Is this a turret weapon?

    [Header("Weapon Type Flags")]
    [SerializeField] private bool isLaser = false;
    [SerializeField] private bool isRocket = false;
    [SerializeField] private bool isAsualtRifle = false;
    [SerializeField] private bool isShotgun = false;
    [SerializeField] private bool isSniper = false;
    [SerializeField] private bool isPistol = false;

    private UIManager uiManager; // Reference to UIManager for pause state
    private PlayerMovement playerMovement; // Reference to PlayerMovement for speed control
    private PlayerHealth playerHealth;
    private float nextFireTime = 0f;

    private void Start()
    {
        playerMovement = GetComponentInParent<PlayerMovement>();
        playerHealth = GetComponentInParent<PlayerHealth>();

        if (playerMovement == null)
        {
            Debug.LogError("PlayerMovement component not found on PlayerWeapon.");
            enabled = false; // Disable the script if PlayerMovement is not found
            return;
        }

        G_Bullet.baseDamage = WeaponDamage; // Initialize damage from G_Bullet

        if (bulletPrefab == null || firePoint == null)
        {
            Debug.LogError("Bullet Prefab or Fire Point is not assigned in the PlayerWeapon script.");
            enabled = false; // Disable the script if essential components are missing
            return;
        }

    }

    private void Update()
    {
        uiManager = GetComponent<UIManager>();
        if (uiManager != null && uiManager.isPaused) return;
    
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 aimDirection = mouseWorldPos - (Vector2)transform.position;

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg; // weapon rotation angle

        // Flip the player sprite depending on mouse angle
        if (angle < -100 || angle > 100)
        {
            playerMovement.Flip(-1); // Face left
            transform.rotation = Quaternion.Euler(0, 0, angle); // Rotate weapon to face left
            transform.localScale = new Vector3(-.2f, -.2f, 1); // Flip weapon sprite
        }
        else
        {
            playerMovement.Flip(1); // Face right
            transform.rotation = Quaternion.Euler(0, 0, angle); // Rotate weapon to face right
            transform.localScale = new Vector3(0.2f, 0.2f, 1); // Flip weapon sprite
        }

        if (Input.GetMouseButton(0))
        {
            if (playerMovement != null && playerMovement.enabled)
            {
                playerMovement.enabled = false;                        // Disable movement script
                playerHealth.gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero; // Stop player movement
            }

            Fire();
        }
        else
        {
            if (playerMovement != null && !playerMovement.enabled)
            {
                playerMovement.enabled = true; // Re-enable movement when not firing
                playerHealth.gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero; // Reset player velocity
            }
        }
    }
    
    private void Fire()
    {
        if (Time.time < nextFireTime) return;

        //flip player sprite based on weapon direction
        PlayerMovement playerMovement = GetComponentInParent<PlayerMovement>();

        //playerMovement.Flip(0);// Flip player to face right when firing

        EntityAnim anim = GetComponentInParent<EntityAnim>();
        anim.SetWalkAnimation(false);
        anim.SetWalkUpAnimation(false);

        nextFireTime = Time.time + fireRate;

        for (int i = 0; i < bulletsPerShot; i++)
        {
            float spreadOffset = Random.Range(-spreadAngle, spreadAngle);
            Vector3 bulletDirection = Quaternion.Euler(0, 0, spreadOffset) * transform.right;

            for (int j = 0; j < parallelBullets; j++)
            {
                Vector3 parallelOffset = new Vector3(j * parallelSpacing - (parallelBullets - 1) * parallelSpacing / 2, 0, 0);
                GameObject bullet = Instantiate(bulletPrefab, firePoint.position + parallelOffset, Quaternion.identity);
                bullet.transform.localRotation = Quaternion.Euler(0, 0, transform.eulerAngles.z + spreadOffset - 90f);

                Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.AddForce(bulletDirection * fireForce, ForceMode2D.Impulse);
                }

                Destroy(bullet, bulletLifetime);
            }
        }
    }

    // equip the weapon
    public void EquipWeapon()
    {
        // Logic to equip the weapon, such as enabling the fire point or changing visuals
        firePoint.gameObject.SetActive(true);
        Debug.Log("Weapon equipped: " + gameObject.name);
    }
}
