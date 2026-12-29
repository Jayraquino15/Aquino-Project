using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class Drops : MonoBehaviour
{
    [Header("🧱 Resource Drops")]
    public bool isResourceDrop = false;
    public int ultPoints = 0;
    public int currencyAmount = 0;

    [Header("🔫 Weapon Drop")]
    public bool isWeaponDrop = false;
    public Object weaponDrop;

    [Header("💥 Power-Up UI")]
    [SerializeField] private UIManager uiManager;
    [SerializeField] private Image hpBar;
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private Image xpBar;
    [SerializeField] private TextMeshProUGUI xpText;
    [SerializeField] private Image durationBar;

    [Header("⚡ Power-Up Settings")]
    public bool isPowerUp = false;
    public bool isPermanent = false;
    public float duration = 5f;

    public int increaseMaxHealth = 0;
    public int increaseMaxAmmo = 0;
    public float speedBoost = 0f;
    public float damageBoost = 0f;
    public float fireRateBoost = 0f;

    [Header("🔁 Stackable or Passive Power-Up")]
    public bool isActive = false;
    public bool heal = false;
    public bool ammo = false;
    public bool shield = false;
    public bool killAllEnemies = false;
    public bool slowTime = false;
    public bool invincibility = false;

    [Header("🧍 Player Ref (Assign in Inspector)")]
    [SerializeField] private PlayerHealth playerRef;

    public static Vector3 DefaultScale;

    [SerializeField] private float followSpeed = 3f;

    void Awake()
    {
        DefaultScale = transform.localScale;
        
        if (playerRef == null)
        {
            playerRef = FindFirstObjectByType<PlayerHealth>(); // Only use this if there's one player
        }
    }

    private void Update()
    {
        if (isResourceDrop && playerRef != null)
        {
            Vector3 targetPos = playerRef.transform.position;
            transform.position = Vector3.MoveTowards(transform.position, targetPos, followSpeed * Time.deltaTime);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        PlayerMovement playerMovement = collision.gameObject.GetComponent<PlayerMovement>();

        if (playerHealth == null || playerMovement == null) return;

        if (isPowerUp)
        {
            if (!isPermanent && playerHealth.isPowerUpActive && !isActive)
            {
                Debug.Log("Power-up skipped: already active.");
                Destroy(gameObject);
                return;
            }

            if (!isPermanent)
                playerHealth.isPowerUpActive = true;

            DropsTracker tracker = collision.gameObject.GetComponent<DropsTracker>();
            if (tracker == null)
                tracker = collision.gameObject.AddComponent<DropsTracker>();

            if (!isPermanent && tracker.CurrentPowerUpCoroutine != null)
            {
                tracker.StopCoroutine(tracker.CurrentPowerUpCoroutine);
                tracker.ResetToDefault(playerHealth, playerMovement);
            }

            tracker.CurrentPowerUpCoroutine = tracker.StartCoroutine(
                ApplyPowerUp(collision.transform, playerHealth, playerMovement, tracker)
            );

            DisableVisuals();
        }
        else if (ultPoints > 0)
        {
            playerHealth.ultPoints += ultPoints;

            playerHealth.UpdateUlt();

            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject); // Resource or item
        }
    }

    private void DisableVisuals()
    {
        foreach (var renderer in GetComponentsInChildren<Renderer>())
            renderer.enabled = false;

        foreach (var collider in GetComponentsInChildren<Collider2D>())
            collider.enabled = false;
    }

    private IEnumerator ApplyPowerUp(Transform playerTransform, PlayerHealth playerHealth, PlayerMovement playerMovement, DropsTracker tracker)
    {
        if (heal)
        {
            Debug.Log("HEALS ");
            playerHealth.currentHealth += 100;
            playerHealth.UpdateHp();
        }

        if (ammo)
        {
            Debug.Log("AMMO IGNORED");
        }

        if (slowTime)
            Time.timeScale = 0.5f;

        if (increaseMaxHealth > 0)
        {
            Debug.Log("increaseMaxHealth: " + increaseMaxHealth);
            playerHealth.maxHealth += increaseMaxHealth;
            playerHealth.UpdateHp();
        }

        if (speedBoost != 0f)
        {
            playerMovement.moveSpeed += speedBoost;
        }

        if (durationBar != null)
            StartCoroutine(AnimateDurationBar(duration));

        if (!isPermanent)
            yield return new WaitForSecondsRealtime(duration);

        if (!isPermanent)
        {
            tracker.ResetToDefault(playerHealth, playerMovement);
            playerHealth.isPowerUpActive = false;
        }

        if (slowTime)
            Time.timeScale = 1f;

        Destroy(gameObject);
    }

    private IEnumerator AnimateDurationBar(float time)
    {
        float elapsed = 0f;

        while (elapsed < time)
        {
            if (durationBar != null)
                durationBar.fillAmount = 1f - (elapsed / time);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        if (durationBar != null)
            durationBar.fillAmount = 0f;
    }
}
