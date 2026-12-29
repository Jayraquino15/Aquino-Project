using UnityEngine;

public class G_Bullet : MonoBehaviour
{
    public static int baseDamage = 10; // Damage dealt by the bullet
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If the bullet collides with the enemy , you can handle damage or other effects here

        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Assuming the enemy has a script with a method to take damage
            EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(baseDamage); // Adjust damage value as needed
            }
            Destroy(gameObject); // Destroy the bullet on collision with enemy
        }

        else if (!collision.gameObject.CompareTag("Enemy")) // not equal to enemy
        {
            Destroy(gameObject); // Destroy the bullet on collision
        }

    }
}
