using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private Image healthBar_UI; // Health bar UI element
    [SerializeField] private TextMeshProUGUI healthText_UI; // Text UI to display health
    [SerializeField] private Image ultBar_UI; // Health bar UI element
    [SerializeField] private TextMeshProUGUI ultText_UI; // Text UI to display health
    public int maxHealth = 100;
    public int currentHealth;
    [SerializeField] private Transform spawnPoint; // Spawn location for respawn
    [SerializeField] private UIManager uiManager; // Reference to the UIManager for UI updates
    private EntityAnim entityAnim;
    public bool isAlive = true; // Player's alive status
    public bool isPowerUpActive = false; // Flag to check if a power-up is active
    public int ultPoints = 200;
    public int damage = 9; // Default damage value

    private void Awake()
    {
        PlayerWeapon.WeaponDamage = damage; // Initialize bullet damage
        entityAnim = gameObject.GetComponent<EntityAnim>();
        uiManager.ShowAliveUI(); // Show alive UI at the start
        currentHealth = maxHealth;
        UpdateHp();
        UpdateUlt();
    }

    public void TakeDamage(int damage)
    {
        if (!isAlive) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHp();

        if (currentHealth <= 0)
        {
            isAlive = false;
            Die();
        }
        else
        {
            Debug.Log($"{gameObject.name} took damage. Current health: {currentHealth}");
        }
    }


    private void Die()
    {
        Debug.Log($"{gameObject.name} has died.");
        uiManager.ShowDeathUI();
        //pause the game or trigger game over logic here


        if (spawnPoint != null)
        {
            uiManager.StartRespawnCountdown(this, 3); // Ask UIManager to handle the coroutine
            gameObject.SetActive(false); // Deactivate AFTER starting coroutine externally
        }
        else
        {
            Debug.LogWarning("Spawn point is not assigned. Cannot respawn.");
        }

        //kill ALL
        // EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        // foreach (EnemyHealth enemy in enemies)
        // {
        //     Destroy(enemy.gameObject);
        // }
    }

    public void Respawn()
    {
        transform.position = spawnPoint.position;
        transform.localScale = new Vector3(1f, 0.5f, 1f);
        currentHealth = maxHealth;
        UpdateHp();
        UpdateUlt();
        gameObject.SetActive(true);
        uiManager.ShowAliveUI(); // Show alive UI when player respawns
        isAlive = true;
        Debug.Log($"{gameObject.name} has respawned at {spawnPoint.position}.");
    }

    public void UpdateHp()
    {
        float hpPercent = Mathf.Clamp01((float)currentHealth / maxHealth);

        // UI Fill bar (Image)
        if (healthBar_UI != null)
        {
            healthBar_UI.fillAmount = hpPercent;
        }

        // Text UI (TextMeshPro)
        if (healthText_UI != null)
        {
            healthText_UI.text = $"{currentHealth}/{maxHealth}";
        }
    }
    
    public void UpdateUlt()
    {
        float ultPercent = Mathf.Clamp01((float)ultPoints / 100);

        // UI Fill bar (Image)
        if (ultBar_UI != null)
        {
            ultBar_UI.fillAmount = ultPercent;
        }

        // Text UI (TextMeshPro)
        if (ultPoints >= 100)
        {
            ultText_UI.text = "PRESS E";
        }
        else
        {
            ultText_UI.text = $"{ultPoints}/{100}";
        }
    }

}
