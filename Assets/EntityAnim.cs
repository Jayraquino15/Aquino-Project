using UnityEngine;

public class EntityAnim : MonoBehaviour
{
    [SerializeField] private Animator animator;

    // Animation states for ENEMIES
    public void SetAttackAnimation(bool state)
    {
        Debug.Log("Setting attack animation to: " + state);
        animator.SetBool("isAttack", state);
    }

    public void SetDeadAnimation(bool state)
    {
        Debug.Log("Setting dead animation to: " + state);
        animator.SetBool("isDead", state);
    }

    // enable animations
    public void enableAnimations(bool state)
    {
        if (state)
        {
            animator.enabled = true;
            Debug.Log("Animations enabled");
        }
        else
        {
            animator.enabled = false;
            Debug.Log("Animations disabled");
        }
    }


    //===============================================================================================
    // Animation states for PLAYER

    public void SetWalkAnimation(bool state)
    {
        Debug.Log("Setting walk animation to: " + state);
        animator.SetBool("isWalking", state);
    }

    public void SetWalkUpAnimation(bool state)
    {
        Debug.Log("Setting walk animation to: " + state);
        animator.SetBool("isWalkingUp", state);
    }
}