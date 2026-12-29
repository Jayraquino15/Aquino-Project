using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health & UI")]
    [SerializeField] private Image healthBar_UI;
    [SerializeField] private Canvas Canvas_UI;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float deathDelay = 0.75f; // Delay before destroying the enemy after death
    public int enemyDamage = 10;

    [Header("Spawn Types")]
    [SerializeField] private bool isGroundEnemy = true; // True for ground enemies, false for flying enemies
    [SerializeField] private bool isFlyingEnemy = false; // True for flying enemies,
    [SerializeField] private bool isBossEnemy = false; // True for boss enemies

    [Header("Drops")]
    [SerializeField] private GameObject dropPrefab_resource0;
    [SerializeField] private GameObject dropPrefab_resource1;
    [SerializeField] private GameObject[] dropPrefabs;

    private int currentHealth;
    private PlayerHealth playerHealth;
    private CoreHealth coreHealth;
    private Coroutine damageCoroutine;
    private EnemyMovement enemyMovement;
    private EntityAnim entityAnim;

    private GameEndStats gameStats;

    private void Awake()
    {
        currentHealth = maxHealth;
        Canvas_UI.gameObject.SetActive(false);

        gameStats = FindFirstObjectByType<GameEndStats>();

        enemyMovement = GetComponent<EnemyMovement>();
        entityAnim = GetComponentInChildren<EntityAnim>();

        // Safely deactivate UI
        if (Canvas_UI != null)
        {
            Canvas_UI.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Canvas_UI is not assigned on " + gameObject.name);
        }

        // Get required components
        enemyMovement = GetComponent<EnemyMovement>();
        if (enemyMovement == null)
        {
            Debug.LogWarning("EnemyMovement component not found on " + gameObject.name);
        }

        entityAnim = GetComponentInChildren<EntityAnim>();
        if (entityAnim == null)
        {
            Debug.LogWarning("EntityAnim component not found in children of " + gameObject.name);
        }

    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        float hpPercent = Mathf.Clamp01((float)currentHealth / maxHealth);
        healthBar_UI.fillAmount = hpPercent;

        if (currentHealth < maxHealth * 0.9f)
        {
            if (!Canvas_UI.gameObject.activeSelf)
            {
                Canvas_UI.gameObject.SetActive(true); // Show health bar UI when damaged
            }
            Debug.Log($"{gameObject.name} is damaged. Current health: {currentHealth}");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Enemy has died.");
        entityAnim.SetDeadAnimation(true);
        DropItems();

        gameStats.AddKill();

        enemyMovement.enabled = false; // Stop movement
        GetComponent<Rigidbody2D>().simulated = false; // Disable physics
        Canvas_UI.gameObject.SetActive(false);// Hide health bar UI

        Invoke(nameof(DestroySelf), deathDelay); // Delay for death animation
    }

    private void DestroySelf()
    {
        Debug.Log("Destroying enemy: " + gameObject.name);
        Destroy(gameObject);
    }

    private void DropItems()
    {
        // Only drop a random item if the array is not empty, and 20% chance to drop

        if (dropPrefabs != null && dropPrefabs.Length > 0 && Random.Range(0f, 1f) < 0.2f)
        {
            int index = Random.Range(0, dropPrefabs.Length);
            GameObject selectedDrop = dropPrefabs[index];
            Instantiate(selectedDrop, transform.position, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning($"{gameObject.name} has no dropPrefabs assigned.");
        }

        // Resource drop check
        GameObject resourceDrop = Random.Range(0, 2) == 0 ? dropPrefab_resource0 : dropPrefab_resource1;

        if (resourceDrop != null)
        {
            Instantiate(resourceDrop, transform.position, Quaternion.identity);
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
{
    // 2. Get the root object (e.g., DefaultPlayer)
    GameObject root = collision.transform.root.gameObject;

    // 3. Try to get PlayerHealth from the root, not the child
    playerHealth = root.GetComponent<PlayerHealth>();

    if (playerHealth != null && currentHealth > 0 && !collision.gameObject.CompareTag("Skill"))
    {
        playerHealth.TakeDamage(enemyDamage);
        entityAnim.SetAttackAnimation(true);

        if (damageCoroutine == null)
        {
            damageCoroutine = StartCoroutine(DamageOverTime());
        }

        return; // Exit after handling player
    }

    // 4. Handle Core damage separately
    if (collision.gameObject.CompareTag("Core"))
    {
        coreHealth = collision.gameObject.GetComponent<CoreHealth>();
        if (coreHealth != null)
        {
            coreHealth.TakeDamage(enemyDamage);
            entityAnim.SetAttackAnimation(true);
        }
        else
        {
            Debug.LogWarning("CoreHealth component not found on Core.");
        }
    }
}



    private void OnCollisionExit2D(Collision2D collision)
    {
        // Return only if it's not Player AND not Core (i.e. neither)
        if (!collision.gameObject.CompareTag("Player") && !collision.gameObject.CompareTag("Core")) return;
        StopDamage();
    }

    private IEnumerator DamageOverTime()
    {
        while (playerHealth != null && playerHealth.isAlive)
        {
            yield return new WaitForSeconds(1f);

            if (playerHealth != null && playerHealth.isAlive)
            {
                playerHealth.TakeDamage(enemyDamage);
            }
            else
            {
                break; // Exit loop if player is dead or null
            }
        }

        StopDamage();
    }

    private void StopDamage()
    {
        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }

        entityAnim.SetAttackAnimation(false);
        playerHealth = null;
    }
}
