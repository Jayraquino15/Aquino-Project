using UnityEngine;

public class DropsTracker : MonoBehaviour
{
    public Coroutine CurrentPowerUpCoroutine { get; set; }

    public void ResetToDefault(PlayerHealth playerHealth, PlayerMovement playerMovement)
    {
        if (playerMovement != null)
        {
            playerMovement.moveSpeed = PlayerMovement.DefaultSpeed;
            playerMovement.transform.localScale = PlayerMovement.DefaultScale;
        }

        if (playerHealth != null)
        {
            playerHealth.currentHealth = Mathf.Min(playerHealth.currentHealth, playerHealth.maxHealth);
            playerHealth.UpdateHp();
        }
    }
}
