using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class CoreHealth : MonoBehaviour
{
    [SerializeField] private Image healthBar_UI;
    [SerializeField] private TextMeshProUGUI healthBar_Text;
    [SerializeField] private Canvas Canvas_UI;
    [SerializeField] private int maxHealth = 2500;
    public float healRate = 10f;
    private bool isHealing = false;
    private Coroutine damageCoroutine;
    [SerializeField] private int currentHealth;
    private float hp_percent;
    // Core's alive status

    private EnemyHealth attacker;

    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private UIManager uiManager;

    private void Awake()
    {
        currentHealth = maxHealth;
        Canvas_UI.gameObject.SetActive(false);

        // Try to find PlayerHealth and UIManager in the scene if not assigned
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (uiManager == null)
            uiManager = FindFirstObjectByType<UIManager>();
    }



    private void Update()
    {
        // Only start healing if not already healing AND health is below max
        if (!isHealing && currentHealth < maxHealth)
        {
            StartCoroutine(HealOverTime());
        }
        healthBar_UI.fillAmount = hp_percent;
        healthBar_Text.text = $"{currentHealth}/{maxHealth}";
    }

    private IEnumerator HealOverTime()
    {
        isHealing = true;

        while (currentHealth < maxHealth)
        {
            yield return new WaitForSeconds(2f); // Wait 5 seconds before each heal tick

            // Apply healing
            currentHealth = Mathf.Min(currentHealth + (int)healRate, maxHealth);
            hp_percent = Mathf.Clamp((float)currentHealth / maxHealth, 0f, 1f);
            healthBar_UI.fillAmount = hp_percent;
            healthBar_Text.text = $"{currentHealth}/{maxHealth}";
        }

        if (currentHealth >= maxHealth)
        {
            Canvas_UI.gameObject.SetActive(false); // Hide UI when fully healed
        }

        isHealing = false; // Done healing
    }


    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        hp_percent = Mathf.Clamp((float)currentHealth / maxHealth, 0f, 1f);
        healthBar_UI.fillAmount = hp_percent;

        if (currentHealth < maxHealth * 0.9f)
        {
            Canvas_UI.gameObject.SetActive(true);
            Debug.Log($"{gameObject.name} is damaged. Current health: {currentHealth}");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("CORE has died.");

        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }

        if (uiManager != null)
        {
            uiManager.ShowGameOverUI();
        }

        EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        foreach (EnemyHealth enemy in enemies)
        {
            Destroy(enemy.gameObject);
        }

        Destroy(playerHealth.gameObject);
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && currentHealth > 0)
        {
            attacker = collision.gameObject.GetComponent<EnemyHealth>(); // 🔍 Get the enemy script
            TakeDamage(10);

            if (attacker != null && damageCoroutine == null)
            {
                damageCoroutine = StartCoroutine(DamageOverTime());
            }
        }
    }


    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }
    }

    private IEnumerator DamageOverTime()
    {
        while (attacker != null && currentHealth > 0)
        {
            yield return new WaitForSeconds(1f);
            TakeDamage(attacker.enemyDamage);
        }

        damageCoroutine = null;
    }

}
