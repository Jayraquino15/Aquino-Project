using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SawSkill : MonoBehaviour
{
    [Header("🛠️ Damage Settings")]
    [SerializeField] private int initialDamage = 50;
    [SerializeField] private int damageOverTime = 5;
    [SerializeField] private float damageInterval = 0.5f;

    [Header("🧍 Player Reference")]
    [SerializeField] private PlayerHealth playerHealth; // Track player's position

    [Header("⚙️ Saw Settings")]
    public int rotationSpeed = 1;
    public bool isEnabled;

    private readonly HashSet<EnemyHealth> enemiesInContact = new();
    private Coroutine damageCoroutine;

    private void Update()
    {
        // Rotate the saw
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime * 360f);

        // Follow the player
        if (playerHealth != null)
        {
            transform.position = playerHealth.transform.position;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyHealth eh = collision.gameObject.GetComponent<EnemyHealth>();
            if (eh != null)
            {
                if (!enemiesInContact.Contains(eh))
                {
                    eh.TakeDamage(initialDamage); // Apply initial damage once
                    enemiesInContact.Add(eh);
                }

                // Start DOT coroutine if not already running
                if (damageCoroutine == null)
                    damageCoroutine = StartCoroutine(DamageOverTime());
            }
            else
            {
                Debug.LogWarning("EnemyHealth not found on: " + collision.gameObject.name);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyHealth eh = collision.gameObject.GetComponent<EnemyHealth>();
            if (eh != null && enemiesInContact.Contains(eh))
            {
                enemiesInContact.Remove(eh);
            }

            // Stop DOT if no more enemies in contact
            if (enemiesInContact.Count == 0)
                StopDamage();
        }
    }

    private IEnumerator DamageOverTime()
    {
        while (enemiesInContact.Count > 0)
        {
            yield return new WaitForSeconds(damageInterval);

            foreach (var eh in enemiesInContact)
            {
                if (eh != null)
                {
                    eh.TakeDamage(damageOverTime);
                }
            }
        }

        StopDamage(); // End coroutine cleanly if loop exits
    }

    private void StopDamage()
    {
        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }

        enemiesInContact.Clear(); // Clean up all tracked enemies
    }
}
